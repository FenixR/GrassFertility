# Tall Grass For Fertility

A lightweight **Vintage Story** code mod that makes tall grass height match the underlying soil fertility during world generation and when regrowing after being cut with a knife.

- **Mod ID:** `tallgrassforfertility`
- **Version:** `1.0.0`
- **Game Version:** Vintage Story `1.22.7` & `1.23.0-pre.3` (`net10.0`)
- **Side:** Universal (`ShouldLoad => EnumAppSide.Server` for gameplay logic; optional off-by-default client fertility map overlay)
- **Author:** FNXR

---

## Features

- **Fertility-matched grass height:** Every `soil-*` fertility tier maps to its matching `tallgrass-*` stage.
- **Zero ongoing tick overhead:** Regrowth runs only inside vanilla's single `BlockEntityTransient` transition (after 200 in-game hours above 8°C).
- **Worldgen Pass 1 (`GenBlockLayers.PlaceTallGrass`):** Adjusts spawned tall grass height to match the soil directly beneath.
- **Post-deposit sync (`EnumWorldGenPass.Vegetation`):** Re-syncs tall grass sitting on top of `soil-compost-*` deposits placed by `GenDeposits` (`TerrainFeatures`) before `BlockPatches` run.
- **Worldgen Pass 2 (`BlockPatches` cap):** Caps decorative clumps at the soil's maximum allowed height while preserving shorter flavor clumps (e.g., `veryshort` under trees).
- **Untouched behavior:** Ignores `farmland-*` blocks, non-soil blocks, scythe/hand air breaks, and pre-existing grass in old chunks.
- **Toggleable Fertility Map Overlay (off by default):** Client-only map layer (`Fertility (Debug)`) in the World Map (`M`) with hover tooltips. No config file needed.

---

## Soil → Tall Grass Mapping

| Soil Variant (`soil-{fertility}-*`) | In-Game Name | Fertility | Target Grass Stage | Pass 2 Cap | Map Overlay Color |
| :--- | :--- | ---: | :--- | :--- | :--- |
| `verylow` | Barren soil | 100 | `veryshort` | `veryshort` | Gray |
| `low` | Low fertility soil | 150 | `short` | `short` | Yellow |
| `medium` | Medium fertility soil | 200 | `medium` | `medium` | Green |
| `compost` | **High fertility soil** | 250 | **`tall` or `verytall` (50/50)** | `verytall` | Bright Cyan |
| `high` | **Terra preta** | 300 | `verytall` | `verytall` | Bright Magenta |

---

## Installation

1. Download `TallGrassForFertility.zip` from Releases (or the Vintage Story Mod DB).
2. Drop the `.zip` into your Vintage Story `Mods` folder (do **not** extract it).
3. Enable **Tall Grass For Fertility** in the Mod Manager.

---

## Building & Testing from Source

Requires the **.NET 10.0 SDK** and a Vintage Story `1.22.7` or `1.23.0-pre.3` installation.

```powershell
# Build Release DLL + packaged TallGrassForFertility.zip (default: 1.23.0-pre.3)
dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release

# Build against VS 1.22.7
dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release -p:VINTAGE_STORY="C:\Path\To\Vintagestory1.22"

# Run unit tests (50 tests)
dotnet test TallGrassForFertility.sln -c Release --no-restore
```

---

## License

MIT License — see `LICENSE`.
