# Core — TallGrassForFertility

Vintage Story code mod (`modid: "tallgrassforfertility"`, `side: "Universal"`, `authors: ["FNXR"]`).
Repo: `https://github.com/FenixR/GrassFertility` (`master` + `dev`, release `v1.0.0`).

## Scope & Invariants
- Adjusts `tallgrass-*` height to match underlying **`soil-*`** (`BlockSoil`) fertility ONLY.
- **Never touches `farmland-*`** (`BlockFarmland`), non-soil blocks, scythe/hand air breaks, or existing untouched tallgrass.
- Zero ongoing tick overhead:
  1. **Regrowth**: `BlockEntityTransient.tryTransition` Prefix rewrites `toCode` for `tallgrass-eaten-*` after vanilla 200 in-game hours (>8°C).
  2. **Worldgen Pass 1**: `GenBlockLayers.PlaceTallGrass` Postfix (`Terrain`) replaces placed `tallgrass-*` with target stage for `soil-*` below.
  3. **Post-Deposit Sync**: `SyncGrassToSoilAfterDeposits` (`EnumWorldGenPass.Vegetation`, `ExecuteOrder = 0.3`) updates tallgrass orphaned when `GenDeposits` (`TerrainFeatures`) places `soil-compost-*` discs under existing grass, without re-rolling `tall`/`verytall`.
  4. **Worldgen Pass 2**: `BlockRequireFertileGround.TryPlaceBlockForWorldGen` Postfix (`Vegetation`, `0.5`) **caps** decorative clumps (keeps shorter flavor clumps).
- **Debug Map Overlay**: `TallGrassForFertilityClientModSystem` (`EnumAppSide.Client`) registers `FertilityMapLayer` (`Active = false`, no config file, toggleable in World Map `M`).

## Soil → Tallgrass Mapping
| Soil (`soil-{fertility}-*`) | In-game Name | Fert | Target Stage | Pass 2 Cap | Overlay Color |
| :--- | :--- | ---: | :--- | :--- | :--- |
| `verylow` | Barren soil | 100 | `veryshort` | `veryshort` | Gray |
| `low` | Low fertility soil | 150 | `short` | `short` | Yellow |
| `medium` | Medium fertility soil | 200 | `medium` | `medium` | Green |
| `compost` | High fertility soil | 250 | `tall` or `verytall` (50/50) | `verytall` | Bright Cyan |
| `high` | Terra preta | 300 | `verytall` | `verytall` | Bright Magenta |

See also: `mem:tech_stack`, `mem:suggested_commands`, `mem:conventions`, `mem:task_completion`.
