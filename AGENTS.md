# Tall Grass For Fertility — Project Instructions

Vintage Story code mod (`modid: "tallgrassforfertility"`, `side: "Universal"`, `authors: ["FNXR"]`, `net10.0`) targeting `1.22.7` and `1.23.0-pre.3`. Remote: `https://github.com/FenixR/GrassFertility` (`master` + `dev`, tagged `v1.0.0`).

Last update-context: 26-12-24 17:10

## Key Paths
- `TallGrassForFertility/modinfo.json` — metadata (`side: "Universal"` avoids singleplayer `SIDE-DISABLED` warning).
- `TallGrassForFertility/TallGrassForFertility.csproj` — `net10.0`, auto-packages `TallGrassForFertility.zip` on Release build.
- `TallGrassForFertility/src/FertilityGrassMapper.cs` — pure static mapping/capping helper (100% covered, CRAP ≤ 9).
- `TallGrassForFertility/src/TallGrassForFertilityModSystem.cs` — server-only `ModSystem`, Harmony patches, `ConcurrentDictionary` block ID cache, `SyncGrassToSoilAfterDeposits`.
- `TallGrassForFertility/src/FertilityMapOverlayClient.cs` — client-only `ModSystem` registering off-by-default `FertilityMapLayer` (`Active = false`).
- `TallGrassForFertility.Tests/` + `TallGrassForFertility.sln` — xUnit + `coverlet.collector` `6.0.4`.

## Gotchas
- **Worldgen order**: `GenBlockLayers` (`Terrain`) runs before `GenDeposits` (`TerrainFeatures`, which places `soil-compost-*` discs under existing grass). `SyncGrassToSoilAfterDeposits` runs at `EnumWorldGenPass.Vegetation` (`ExecuteOrder = 0.3`) before `GenVegetationAndPatches` (`0.5`).
- **1.22 compat**: Use `mapElem.ZoomLevel` (not `ScaledZoomLevel`, which is `1.23`-only).
- **Texture byte order**: `LoadOrUpdateTextureFromRgba` expects `ColorUtil.ColorFromRgba(r, g, b, a)` (not `ToRgba(a, r, g, b)`).
- **Packaging**: Always distribute/validate `TallGrassForFertility.zip` (VS's Roslyn source loader lacks `0Harmony.dll` and `<ImplicitUsings>`).
- **Deep details**: See Serena memories `mem:core`, `mem:tech_stack`, `mem:suggested_commands`, `mem:conventions`, `mem:task_completion`.
