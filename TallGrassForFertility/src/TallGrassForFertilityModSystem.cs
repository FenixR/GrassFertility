using System;
using System.Collections.Concurrent;
using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;
using Vintagestory.ServerMods;

namespace TallGrassForFertility;

public sealed class TallGrassForFertilityModSystem : ModSystem
{
    private Harmony? _harmony;
    private string? _harmonyId;
    private static readonly ConcurrentDictionary<(string Domain, string Stage, string Cover), int> BlockIdCache = new();
    internal static ICoreServerAPI? ServerApi { get; private set; }

    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Server;

    public override void StartServerSide(ICoreServerAPI api)
    {
        ServerApi = api;
        BlockIdCache.Clear();

        ValidatePatchTargets(api);

        _harmonyId = Mod?.Info?.ModID ?? "tallgrassforfertility";
        _harmony = new Harmony(_harmonyId);
        _harmony.PatchAll(typeof(TallGrassForFertilityModSystem).Assembly);
    }

    public override void Dispose()
    {
        if (_harmonyId != null)
        {
            _harmony?.UnpatchAll(_harmonyId);
        }
        _harmony = null;
        _harmonyId = null;
        BlockIdCache.Clear();
        ServerApi = null;
        base.Dispose();
    }

    internal static int GetCachedTallGrassBlockId(ICoreServerAPI api, string domain, string stage, string cover)
    {
        return BlockIdCache.GetOrAdd((domain, stage, cover), key =>
        {
            string code = FertilityGrassMapper.BuildTallGrassCode(key.Domain, key.Stage, key.Cover);
            Block? replacement = api.World.GetBlock(new AssetLocation(code));
            return replacement?.BlockId ?? 0;
        });
    }

    private static void ValidatePatchTargets(ICoreServerAPI api)
    {
        string[] requiredFields = ["api", "rnd", "mapheight"];
        foreach (string fieldName in requiredFields)
        {
            if (AccessTools.Field(typeof(GenBlockLayers), fieldName) == null)
            {
                api.Logger.Error(
                    "[tallgrassforfertility] Expected private field '{0}' not found on {1}. Vintage Story internals may have changed.",
                    fieldName,
                    typeof(GenBlockLayers).FullName);
            }
        }
    }
}

[HarmonyPatch(typeof(BlockEntityTransient), "tryTransition")]
internal static class BlockEntityTransientTryTransitionPatch
{
    private static void Prefix(BlockEntityTransient __instance, ref string toCode)
    {
        ICoreAPI? api = __instance.Api;
        if (api == null)
        {
            return;
        }

        Block? block = api.World.BlockAccessor.GetBlock(__instance.Pos);
        if (block == null || block.FirstCodePart() != "tallgrass")
        {
            return;
        }

        if (!block.Variant.TryGetValue("tallgrass", out string? stage) || stage != "eaten")
        {
            return;
        }

        BlockPos belowPos = __instance.Pos.DownCopy();
        Block? soil = api.World.BlockAccessor.GetBlock(belowPos);
        if (soil?.Code == null)
        {
            return;
        }

        if (!FertilityGrassMapper.TryGetTargetStage(soil.Code.Path, () => api.World.Rand.NextDouble(), out string targetStage))
        {
            return;
        }

        string cover = block.Variant.TryGetValue("cover", out string? c) && !string.IsNullOrEmpty(c) ? c : "free";
        toCode = FertilityGrassMapper.BuildTallGrassCode(block.Code.Domain, targetStage, cover);
    }
}

[HarmonyPatch(typeof(GenBlockLayers), "PlaceTallGrass")]
internal static class GenBlockLayersPlaceTallGrassPatch
{
    private static void Postfix(
        int x,
        int posY,
        int z,
        IServerChunk[] chunks,
        ICoreServerAPI ___api,
        LCGRandom ___rnd,
        int ___mapheight)
    {
        if (posY < 1 || posY >= ___mapheight - 1)
        {
            return;
        }

        int grassY = posY + 1;
        int grassChunkIndex = grassY / 32;
        int grassLocalIndex = (32 * (grassY % 32) + z) * 32 + x;
        int placedBlockId = chunks[grassChunkIndex].Data[grassLocalIndex];
        if (placedBlockId == 0)
        {
            return;
        }

        Block? placedBlock = ___api.World.Blocks[placedBlockId];
        if (placedBlock == null || placedBlock.FirstCodePart() != "tallgrass")
        {
            return;
        }

        if (!placedBlock.Variant.TryGetValue("tallgrass", out string? currentStage) || currentStage == "eaten")
        {
            return;
        }

        int soilBlockId = chunks[posY / 32].Data[(32 * (posY % 32) + z) * 32 + x];
        Block? soilBlock = ___api.World.Blocks[soilBlockId];
        if (soilBlock?.Code == null)
        {
            return;
        }

        if (!FertilityGrassMapper.TryGetTargetStage(soilBlock.Code.Path, ___rnd.NextDouble, out string targetStage))
        {
            return;
        }

        if (string.Equals(currentStage, targetStage, StringComparison.Ordinal))
        {
            return;
        }

        string cover = placedBlock.Variant.TryGetValue("cover", out string? c) && !string.IsNullOrEmpty(c) ? c : "free";
        int replacementId = TallGrassForFertilityModSystem.GetCachedTallGrassBlockId(___api, placedBlock.Code.Domain, targetStage, cover);
        if (replacementId != 0)
        {
            chunks[grassChunkIndex].Data[grassLocalIndex] = replacementId;
        }
    }
}

[HarmonyPatch(typeof(BlockRequireFertileGround), "TryPlaceBlockForWorldGen")]
internal static class BlockRequireFertileGroundTryPlacePatch
{
    private static void Postfix(
        BlockRequireFertileGround __instance,
        bool __result,
        IBlockAccessor blockAccessor,
        BlockPos pos)
    {
        if (!__result || __instance.FirstCodePart() != "tallgrass")
        {
            return;
        }

        if (!__instance.Variant.TryGetValue("tallgrass", out string? currentStage) || currentStage == "eaten")
        {
            return;
        }

        Block? soil = blockAccessor.GetBlock(pos.DownCopy(), 1);
        if (soil?.Code == null)
        {
            return;
        }

        if (!FertilityGrassMapper.TryCapStage(soil.Code.Path, currentStage, out string cappedStage))
        {
            return;
        }

        ICoreServerAPI? api = TallGrassForFertilityModSystem.ServerApi;
        if (api == null)
        {
            return;
        }

        string cover = __instance.Variant.TryGetValue("cover", out string? c) && !string.IsNullOrEmpty(c) ? c : "free";
        int replacementId = TallGrassForFertilityModSystem.GetCachedTallGrassBlockId(api, __instance.Code.Domain, cappedStage, cover);
        if (replacementId != 0)
        {
            blockAccessor.SetBlock(replacementId, pos, 1);
        }
    }
}
