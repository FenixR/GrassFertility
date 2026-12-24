# Core — TallGrassForFertility

Vintage Story C# code mod (`modid: "tallgrassforfertility"`, `side: "Universal"`, `ShouldLoad => forSide == EnumAppSide.Server`, `authors: ["FNXR"]`).

## Scope & Invariants
- Adjusts `tallgrass-*` height to match underlying **`soil-*`** (`BlockSoil`) fertility ONLY.
- **Never touches `farmland-*`** (`BlockFarmland`), non-soil blocks, scythe/hand air breaks, or existing untouched tallgrass.
- Zero ongoing tick overhead:
  1. **Regrowth**: `BlockEntityTransient.tryTransition` Prefix rewrites `toCode` for `tallgrass-eaten-*` after vanilla 200 in-game hours.
  2. **Worldgen Pass 1**: `GenBlockLayers.PlaceTallGrass` Postfix replaces placed `tallgrass-*` with target stage for `soil-*` below.
  3. **Worldgen Pass 2**: `BlockRequireFertileGround.TryPlaceBlockForWorldGen` Postfix **caps** (Option B) decorative clumps at soil's max stage (keeps shorter flavor clumps).

## Soil → Tallgrass Mapping
| Soil (`soil-{fertility}-*`) | In-game Name | Fert | Target Stage | Pass 2 Cap |
| :--- | :--- | ---: | :--- | :--- |
| `verylow` | Barren soil | 100 | `veryshort` | `veryshort` |
| `low` | Low fertility soil | 150 | `short` | `short` |
| `medium` | Medium fertility soil | 200 | `medium` | `medium` |
| `compost` | High fertility soil | 250 | `tall` or `verytall` (50/50) | `verytall` |
| `high` | Terra preta | 300 | `verytall` | `verytall` |

## Source Map
- `TallGrassForFertility/modinfo.json` — mod metadata (`side: "Universal"` avoids singleplayer `SIDE-DISABLED` warning while staying server-only at runtime).
- `TallGrassForFertility/TallGrassForFertility.csproj` — `net10.0` project referencing `$(VINTAGE_STORY)`, auto-packages `TallGrassForFertility.zip` on Release build.
- `TallGrassForFertility/src/FertilityGrassMapper.cs` — pure static mapping/capping helper.
- `TallGrassForFertility/src/TallGrassForFertilityModSystem.cs` — server-only `ModSystem` & Harmony patches (`ConcurrentDictionary` block ID cache + `ValidatePatchTargets`).
- `TallGrassForFertility.Tests/` — xUnit tests (`coverlet.collector` `6.0.4`, `TallGrassForFertility.sln`).

See also: `mem:tech_stack`, `mem:suggested_commands`, `mem:conventions`, `mem:task_completion`.
