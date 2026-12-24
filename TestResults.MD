# TestResults — TallGrassForFertility

## Build & Static Validation
- `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release` (VS `1.23.0-pre.3`): **PASS** (0 warnings, 0 errors; produces `TallGrassForFertility.zip`)
- `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release -p:VINTAGE_STORY="L:\Vintage Story\Vintagestory1.22"` (VS `1.22.7`): **PASS** (0 warnings, 0 errors; produces `TallGrassForFertility.zip`)
- `vs_validate_mod` on `TallGrassForFertility.zip` (`pre123`): **PASS** (3 files, 0 errors, 0 warnings, `BR-05` clean)

## Unit Tests
- `dotnet test TallGrassForFertility.sln --no-restore --collect:"XPlat Code Coverage"` (`coverlet.collector` `6.0.4`, offline NuGet cache):
  - **Passed: 50, Failed: 0, Skipped: 0, Total: 50** (39 ms)

## Smoke Tests (`vs_run_smoke_test`, `TallGrassForFertility.zip`, `side: "Universal"`, `buildCode: false`)
- **Client** VS `1.23.0-pre.3`: **PASS** (24.10s, Exit 0, TargetErrors: 0, TargetWarnings: 0, BackgroundErrors: 0, BackgroundWarnings: 0, Crashes: 0)
- **Server** VS `1.23.0-pre.3`: **PASS** (19.49s, Exit 0, TargetErrors: 0, TargetWarnings: 0, BackgroundErrors: 0, Crashes: 0)
- **Server** VS `1.22.7`: **PASS** (20.27s, Exit 0, TargetErrors: 0, TargetWarnings: 0, BackgroundErrors: 0, Crashes: 0)
- `ValidatePatchTargets` confirmed `GenBlockLayers` private fields (`api`, `rnd`, `mapheight`) present on both versions with zero error logs.

## `/ub-mode` Review
- **crapper** (`TallGrassForFertility/src TallGrassForFertility.Tests` via `TallGrassForFertility.sln`):
  - `FertilityGrassMapper`: `TryGetTargetStage` (CC=9, **100.0%**, CRAP **9.0**), `TryGetMaxStage` (CC=8, **100.0%**, CRAP **8.0**), `TryCapStage` (CC=6, **100.0%**, CRAP **6.0**), `TryExtractSoilFertility` (CC=5, **100.0%**, CRAP **5.0**), `BuildTallGrassCode` (CC=3, **100.0%**, CRAP **3.0**), `GetStageRank` (CC=3, **100.0%**, CRAP **3.0**).
  - Runtime classes (`TallGrassForFertilityModSystem`, `TallGrassForFertilityClientModSystem`, `FertilityMapLayer`, Harmony patches): 0% unit coverage (verified via live client/server play + headless smoke/probe tests).
- **dryer**: 1 structural override pair (`FertilityMapOverlayClient.cs:119-123` `Dispose` vs `125-129` `OnShutDown`, both calling `ClearTextures()` + `base.*()`).
- **mutator**: **38 Killed / 0 Non-Equivalent Survived / 174 Uncovered / 1 Unkillable** (raw tool output: `38 Killed / 1 Survived / 174 Uncovered`, **97.4%** score; uncovered sites are inside VS runtime hooks and `FertilityMapLayer`).

### `Unkillable` (Equivalent Mutant) Proof
1. `FertilityGrassMapper.cs:111` (`false -> true` when `string.IsNullOrEmpty(soilBlockCode)`): if `TryExtractSoilFertility` returns `true` with `fertility = ""`, both callers (`TryGetTargetStage`, `TryGetMaxStage`) hit the `default:` switch arm and still return `false`.

## Live In-Game Gameplay Verification (Temp Probe `tgffprobe`)
- **VS `1.23.0-pre.3` server** (`20261224_195543_9242cc84`, `server-main.log:388-402`): **14 passed, 0 failed**.
  - Regrowth (`tryTransition`): `verylow→veryshort`, `low→short`, `medium→medium`, `high→verytall`, `farmland-moist-high→medium` (untouched), `compost` (30 trials: `tall=18`, `verytall=12`, `other=0`).
  - Pass 2 (`TryPlaceBlockForWorldGen`): all 5 soils capped accurately; `veryshort` on `medium` preserved.
  - Fresh 3×3 spawn chunk scan: `scanned=832`, `mismatched=0`, `pairs=[low->short, 827], [low->veryshort, 5]`.
- **VS `1.22.7` server + real `+210h` clock advance** (`20261224_195825_fed8e709`, `server-main.log:246-270`): **21 passed, 0 failed** (`SUMMARY-210H: passed=6, failed=0`).
  - Real `Calendar.Add(210f)` (`36.33d → 45.08d`, `temp=10.5°C`) + `BlockEntityTransient.CheckTransition`: `verylow→veryshort`, `low→short`, `medium→medium`, `compost→tall` (`tall|verytall`), `high→verytall`, `farmland-moist-high→medium` (untouched).
  - Regrowth `compost` (30 trials): `tall=15`, `verytall=15`, `other=0`.
  - Fresh 3×3 spawn chunk scan: `scanned=346`, `mismatched=0`, `pairs=[medium->medium, 346]`.

## Manual Visual Check (Optional)
- Purely visual client check of rendered grass blade heights in a GUI window.
