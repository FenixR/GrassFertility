# TestResults — TallGrassForFertility

## Build & Static Validation
- `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release` (VS `1.23.0-pre.3`): **PASS** (0 warnings, 0 errors; produces `TallGrassForFertility.zip`)
- `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release -p:VINTAGE_STORY="L:\Vintage Story\Vintagestory1.22"` (VS `1.22.7`): **PASS** (0 warnings, 0 errors; produces `TallGrassForFertility.zip`)
- `vs_validate_mod` on `TallGrassForFertility.zip` (`pre123`): **PASS** (3 files, 0 errors, 0 warnings, `BR-05` clean)

## Unit Tests
- `dotnet test TallGrassForFertility.sln --no-restore --collect:"XPlat Code Coverage"` (`coverlet.collector` `6.0.4`, offline NuGet cache):
  - **Passed: 50, Failed: 0, Skipped: 0, Total: 50** (39 ms)

## Smoke Tests (`vs_run_smoke_test`, `TallGrassForFertility.zip`, `buildCode: false`)
- **Client (`side: "Universal"`)** VS `1.23.0-pre.3`: **PASS** (24.10s, Exit 0, TargetErrors: 0, TargetWarnings: 0, BackgroundErrors: 0, BackgroundWarnings: 0, Crashes: 0)
- **Server** VS `1.23.0-pre.3`: **PASS** (18.71s, Exit 0, TargetErrors: 0, TargetWarnings: 0, BackgroundErrors: 0, Crashes: 0)
- **Server** VS `1.22.7`: **PASS** (19.98s, Exit 0, TargetErrors: 0, TargetWarnings: 0, BackgroundErrors: 0, Crashes: 0)
- `ValidatePatchTargets` confirmed `GenBlockLayers` private fields (`api`, `rnd`, `mapheight`) present on both versions with zero error logs.

## `/ub-mode` Review
- **crapper** (`TallGrassForFertility/src TallGrassForFertility.Tests` via `TallGrassForFertility.sln`):
  - `FertilityGrassMapper`: `TryGetTargetStage` (CC=9, **100.0%**, CRAP **9.0**), `TryGetMaxStage` (CC=8, **100.0%**, CRAP **8.0**), `TryCapStage` (CC=6, **100.0%**, CRAP **6.0**), `TryExtractSoilFertility` (CC=5, **100.0%**, CRAP **5.0**), `BuildTallGrassCode` (CC=3, **100.0%**, CRAP **3.0**), `GetStageRank` (CC=3, **100.0%**, CRAP **3.0**).
  - `TallGrassForFertilityModSystem`: `ShouldLoad` (CC=1), `StartServerSide` (CC=2), `Dispose` (CC=2), `GetCachedTallGrassBlockId` (CC=2), `ValidatePatchTargets` (CC=3) — 0% unit coverage (VS runtime lifecycle).
  - Harmony patches: `GenBlockLayersPlaceTallGrassPatch.Postfix` (CC=14), `BlockRequireFertileGroundTryPlacePatch.Postfix` (CC=11), `BlockEntityTransientTryTransitionPatch.Prefix` (CC=10) — 0% unit coverage (VS runtime hooks; verified loaded via headless server smoke tests).
- **dryer**: **PASS** — No duplicate candidates found.
- **mutator**: **35 Killed / 0 Non-Equivalent Survived / 52 Uncovered / 4 Unkillable** (raw tool output: `35 Killed / 4 Survived / 52 Uncovered`, 89.7% score; all 52 uncovered sites live inside VS runtime hooks in `TallGrassForFertilityModSystem.cs`).

### `Unkillable` (Equivalent Mutant) Proofs
1. `FertilityGrassMapper.cs:111` (`false -> true` when `string.IsNullOrEmpty(soilBlockCode)`): if `TryExtractSoilFertility` returns `true` with `fertility = ""`, both callers (`TryGetTargetStage`, `TryGetMaxStage`) hit the `default:` switch arm and still return `false`.
2. `FertilityGrassMapper.cs:131` (`fertility.Length > 0` → `>= 0`): `fertility = ""` still hits `default:` in both callers and returns `false`.
3. `FertilityGrassMapper.cs:131` (`fertility.Length > 0` → `> 1`): no valid fertility code (`verylow`, `low`, `medium`, `compost`, `high`) has length 1, so 1-char strings still hit `default:` and return `false`.
4. `FertilityGrassMapper.cs:144` (`return -1` → `return 0` in `GetStageRank`): `TryCapStage` checks `currentRank <= maxRank`; since every valid `maxRank >= 0`, mapping unknown `currentStage` to `0` still yields `0 <= maxRank == true` and returns `false`.

## Manual Verification (Pending — Requires Interactive GUI)
- In-game knife cut → `/time add 210h` (>8°C) regrowth across `soil-verylow`, `soil-low`, `soil-medium`, `soil-compost`, `soil-high`, and `farmland-*`.
- Visual check of worldgen Pass 1 (`PlaceTallGrass`) and Pass 2 (`BlockPatch` capping) on fresh chunks.
