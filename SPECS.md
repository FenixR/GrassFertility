# Tall Grass For Fertility — Technical Specification (`SPECS.md`)

- **Mod Name:** Tall Grass For Fertility
- **Mod ID:** `tallgrassforfertility`
- **C# Namespace:** `TallGrassForFertility`
- **Author:** FNXR
- **Repository:** `https://github.com/FenixR/GrassFertility`
- **Target Game Versions:** Vintage Story `1.22.7` & `1.23.0-pre.3` (`net10.0`)
- **Side:** `Universal` (gameplay logic in server-only `ModSystem`; optional off-by-default map overlay in client-only `ModSystem`)
- **Status:** Implemented (`dev`)

---

## 1. Purpose & Intent

Ensure `tallgrass-*` height matches the underlying **`soil-*`** (`BlockSoil`) fertility block during world generation and after being cut with a knife (`tallgrass-eaten-*` regrowth), with zero ongoing tick overhead.

---

## 2. Non-Goals

1. **No farmland modification:** `farmland-{dry|moist}-{fertility}` (`BlockFarmland`) is explicitly ignored.
2. **No scythe/hand break regrowth:** Removing grass to air remains vanilla behavior.
3. **No retroactive world scanning:** Existing tallgrass in already-generated chunks is untouched until cut with a knife.
4. **No configuration file:** All mappings and the off-by-default debug map layer are fixed with zero config overhead.

---

## 3. Soil → Tallgrass Mapping (`BR-01`)

| Soil (`soil-{fertility}-*`) | In-Game Name (`game:lang/en.json`) | Fertility | Target Stage | Pass 2 Cap |
| :--- | :--- | ---: | :--- | :--- |
| `verylow` | Barren soil | 100 | `veryshort` | `veryshort` |
| `low` | Low fertility soil | 150 | `short` | `short` |
| `medium` | Medium fertility soil | 200 | `medium` | `medium` |
| `compost` | High fertility soil | 250 | `tall` or `verytall` (50/50) | `verytall` |
| `high` | Terra preta | 300 | `verytall` | `verytall` |

- **EARS-01.1:** `WHEN` resolving a target stage for `soil-{fertility}-*`, `the system SHALL` return the mapped stage above and preserve the grass block's `domain` and `cover` variant (`free`, `snow*`).
- **EARS-01.2:** `WHEN` the underlying block is `farmland-*`, non-soil, or an unrecognized fertility variant, `the system SHALL` leave vanilla behavior unchanged.

---

## 4. Lifecycle Hooks & Worldgen Order (`BR-02`)

1. **Regrowth (`BlockEntityTransient.tryTransition` Prefix):**
   - Runs once after vanilla's 200 in-game hours (above 8°C) when `tallgrass-eaten-*` transitions.
   - Rewrites `toCode` to `tallgrass-{targetStage}-{cover}` when the block below is `soil-*`.
2. **Worldgen Pass 1 (`GenBlockLayers.PlaceTallGrass` Postfix, `EnumWorldGenPass.Terrain`):**
   - Replaces placed `tallgrass-*` (non-`eaten`) with the target stage for the `soil-*` block below.
3. **Post-Deposit Sync (`ChunkColumnGeneration` on `EnumWorldGenPass.Vegetation`, `ExecuteOrder = 0.3`):**
   - Runs **after** `GenDeposits` (`TerrainFeatures`, which places `soil-compost-*` discs beneath already-generated grass) and **before** `GenVegetationAndPatches` (`0.5`).
   - Re-syncs orphaned `tallgrass-*` on top of replaced soil via `RainHeightMap` (without re-rolling `compost` grass already set to `tall`/`verytall`).
4. **Worldgen Pass 2 (`BlockRequireFertileGround.TryPlaceBlockForWorldGen` Postfix, `Vegetation`):**
   - Option B cap: replaces newly placed `tallgrass-*` only when its height exceeds the soil's max stage; shorter flavor clumps remain untouched.

---

## 5. Architecture & Isolation (`BR-03`)

- `TallGrassForFertility/src/FertilityGrassMapper.cs` — Pure static mapping/capping logic (unit tested).
- `TallGrassForFertility/src/TallGrassForFertilityModSystem.cs` — Server-only `ModSystem` (`ShouldLoad => EnumAppSide.Server`). Uses thread-safe `ConcurrentDictionary` block ID cache, validates `GenBlockLayers` private fields (`api`, `rnd`, `mapheight`) before `PatchAll`, and calls `harmony?.UnpatchAll(_harmonyId)` in `Dispose()`.
- `TallGrassForFertility/src/FertilityMapOverlayClient.cs` — Client-only `ModSystem` (`ShouldLoad => EnumAppSide.Client`) registering toggleable `FertilityMapLayer` (`Active = false`, `ColorUtil.ColorFromRgba(r, g, b, a)`, `mapElem.ZoomLevel` for `1.22` + `1.23` compatibility).
