using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace TallGrassForFertility;

public sealed class TallGrassForFertilityClientModSystem : ModSystem
{
    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Client;

    public override void StartClientSide(ICoreClientAPI api)
    {
        WorldMapManager? mapManager = api.ModLoader.GetModSystem<WorldMapManager>();
        mapManager?.RegisterMapLayer<FertilityMapLayer>("fertility", 0.5);
    }
}

public sealed class FertilityMapLayer : MapLayer
{
    private const int ChunkSize = 32;
    private readonly ICoreClientAPI _capi;
    private readonly Dictionary<FastVec2i, LoadedTexture> _chunkTextures = new();
    private readonly HashSet<FastVec2i> _visibleChunks = new();
    private readonly BlockPos _tmpPos = new(0);
    private readonly Vec3d _tmpWorldPos = new();
    private Vec2f _tmpViewPos = new();

    public override string Title => "Fertility (Debug)";
    public override string LayerGroupCode => "fertility";
    public override EnumMapAppSide DataSide => EnumMapAppSide.Client;

    public FertilityMapLayer(ICoreAPI api, IWorldMapManager mapSink) : base(api, mapSink)
    {
        _capi = (ICoreClientAPI)api;
        ZIndex = 2;
        Active = false;
    }

    public override void OnViewChangedClient(List<FastVec2i> nowVisible, List<FastVec2i> nowHidden)
    {
        foreach (FastVec2i coord in nowVisible)
        {
            _visibleChunks.Add(coord.Copy());
        }

        foreach (FastVec2i coord in nowHidden)
        {
            _visibleChunks.Remove(coord);
            if (_chunkTextures.TryGetValue(coord, out LoadedTexture? tex))
            {
                tex.Dispose();
                _chunkTextures.Remove(coord);
            }
        }
    }

    public override void Render(GuiElementMap mapElem, float dt)
    {
        if (!Active)
        {
            return;
        }

        foreach (FastVec2i coord in _visibleChunks)
        {
            if (!_chunkTextures.TryGetValue(coord, out LoadedTexture? tex))
            {
                tex = BuildChunkTexture(coord.X, coord.Y);
                if (tex == null)
                {
                    continue;
                }
                _chunkTextures[coord] = tex;
            }

            if (tex.TextureId == 0)
            {
                continue;
            }

            _tmpWorldPos.Set(coord.X * ChunkSize, 0, coord.Y * ChunkSize);
            mapElem.TranslateWorldPosToViewPos(_tmpWorldPos, ref _tmpViewPos);
            _capi.Render.Render2DTexture(
                tex.TextureId,
                (int)(mapElem.Bounds.renderX + _tmpViewPos.X),
                (int)(mapElem.Bounds.renderY + _tmpViewPos.Y),
                (int)(tex.Width * mapElem.ZoomLevel),
                (int)(tex.Height * mapElem.ZoomLevel),
                50f);
        }
    }

    public override void OnMouseMoveClient(MouseEvent args, GuiElementMap mapElem, StringBuilder hoverText)
    {
        if (!Active)
        {
            return;
        }

        Vec2f viewPos = new(args.X - (float)mapElem.Bounds.absX, args.Y - (float)mapElem.Bounds.absY);
        Vec3d worldPos = new();
        mapElem.TranslateViewPosToWorldPos(viewPos, ref worldPos);

        int wx = (int)Math.Floor(worldPos.X);
        int wz = (int)Math.Floor(worldPos.Z);
        Block? surface = GetSurfaceSoilBlock(wx, wz);
        if (surface?.Code == null || !surface.Variant.TryGetValue("fertility", out string? fertility))
        {
            return;
        }

        hoverText.AppendLine($"Fertility: {fertility} ({surface.Code.Path})");
    }

    public override void Dispose()
    {
        ClearTextures();
        base.Dispose();
    }

    public override void OnShutDown()
    {
        ClearTextures();
        base.OnShutDown();
    }

    private LoadedTexture? BuildChunkTexture(int cx, int cz)
    {
        IMapChunk? mapChunk = _capi.World.BlockAccessor.GetMapChunk(cx, cz);
        if (mapChunk?.RainHeightMap == null)
        {
            return null;
        }

        int[] pixels = new int[ChunkSize * ChunkSize];
        bool hasAny = false;
        int baseX = cx * ChunkSize;
        int baseZ = cz * ChunkSize;

        for (int lz = 0; lz < ChunkSize; lz++)
        {
            for (int lx = 0; lx < ChunkSize; lx++)
            {
                int y = mapChunk.RainHeightMap[lz * ChunkSize + lx];
                if (y <= 0 || y >= _capi.World.BlockAccessor.MapSizeY)
                {
                    continue;
                }

                _tmpPos.Set(baseX + lx, y, baseZ + lz);
                Block? block = _capi.World.BlockAccessor.GetBlock(_tmpPos);
                if (block?.FirstCodePart() == "tallgrass" && y > 1)
                {
                    _tmpPos.Y = y - 1;
                    block = _capi.World.BlockAccessor.GetBlock(_tmpPos);
                }

                int argb = GetFertilityColorArgb(block);
                if (argb != 0)
                {
                    pixels[lz * ChunkSize + lx] = argb;
                    hasAny = true;
                }
            }
        }

        if (!hasAny)
        {
            return new LoadedTexture(_capi);
        }

        LoadedTexture texture = new(_capi) { Width = ChunkSize, Height = ChunkSize };
        _capi.Render.LoadOrUpdateTextureFromRgba(pixels, false, 0, ref texture);
        return texture;
    }

    private Block? GetSurfaceSoilBlock(int wx, int wz)
    {
        IMapChunk? mapChunk = _capi.World.BlockAccessor.GetMapChunk(wx >> 5, wz >> 5);
        if (mapChunk?.RainHeightMap == null)
        {
            return null;
        }

        int lx = GameMath.Mod(wx, ChunkSize);
        int lz = GameMath.Mod(wz, ChunkSize);
        int y = mapChunk.RainHeightMap[lz * ChunkSize + lx];
        if (y <= 0 || y >= _capi.World.BlockAccessor.MapSizeY)
        {
            return null;
        }

        _tmpPos.Set(wx, y, wz);
        Block? block = _capi.World.BlockAccessor.GetBlock(_tmpPos);
        if (block?.FirstCodePart() == "tallgrass" && y > 1)
        {
            _tmpPos.Y = y - 1;
            block = _capi.World.BlockAccessor.GetBlock(_tmpPos);
        }

        return block?.FirstCodePart() == "soil" ? block : null;
    }

    private static int GetFertilityColorArgb(Block? block)
    {
        if (block?.FirstCodePart() != "soil" || !block.Variant.TryGetValue("fertility", out string? fertility))
        {
            return 0;
        }

        return fertility switch
        {
            "verylow" => ColorUtil.ColorFromRgba(128, 128, 128, 110),  // Gray
            "low" => ColorUtil.ColorFromRgba(230, 194, 41, 130),       // Yellow
            "medium" => ColorUtil.ColorFromRgba(76, 175, 80, 130),     // Green
            "compost" => ColorUtil.ColorFromRgba(0, 229, 255, 190),    // Bright cyan (rare High fertility)
            "high" => ColorUtil.ColorFromRgba(224, 64, 251, 210),      // Bright magenta (Terra preta)
            _ => 0
        };
    }

    private void ClearTextures()
    {
        foreach (LoadedTexture tex in _chunkTextures.Values)
        {
            tex.Dispose();
        }
        _chunkTextures.Clear();
        _visibleChunks.Clear();
    }
}
