# TestResults — TallGrassForFertility

## Build & Static Validation
- `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release` (VS `1.23.0-pre.3`): **PASS** (0 warnings, 0 errors)
- `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release -p:VINTAGE_STORY="L:\Vintage Story\Vintagestory1.22"` (VS `1.22.7`): **PASS** (0 warnings, 0 errors)
- `vs_validate_mod` (`pre123`, `stable122`): **PASS** (0 errors, 0 warnings, `BR-05` clean)

## Unit Tests
- `dotnet test TallGrassForFertility.Tests/TallGrassForFertility.Tests.csproj -c Release --no-restore` (offline NuGet cache):
  - **Passed: 32, Failed: 0, Skipped: 0, Total: 32** (36 ms)

## Smoke Tests (`vs_run_smoke_test`, `mode: "server"`, `buildCode: true`)
- VS `1.23.0-pre.3`: **PASS** (19.59s, Exit 0, TargetErrors: 0, TargetWarnings: 0, BackgroundErrors: 0, Crashes: 0)
- VS `1.22.7`: **PASS** (55.71s, Exit 0, TargetErrors: 0, TargetWarnings: 0, BackgroundErrors: 0, Crashes: 0)
- Note: Running `vs_run_smoke_test` with `buildCode: false` fails because VS treats the unpacked source folder as a source mod (Roslyn lacks `0Harmony.dll` and `<ImplicitUsings>`). Package compiled DLL + `modinfo.json` for distribution.

## `/ub-mode` Review
- **crapper** (`TallGrassForFertility/src TallGrassForFertility.Tests`):
  - `TallGrassForFertilityModSystem`: `ShouldLoad` (CC=1), `StartServerSide` (CC=2), `Dispose` (CC=2)
  - `FertilityGrassMapper`: `TryGetTargetStage` (CC=9), `TryGetMaxStage` (CC=8), `TryCapStage` (CC=6), `TryExtractSoilFertility` (CC=5), `BuildTallGrassCode` (CC=3), `GetStageRank` (CC=3)
  - Harmony patches (guard chains interacting with VS server types): `GenBlockLayersPlaceTallGrassPatch.Postfix` (CC=14), `BlockRequireFertileGroundTryPlacePatch.Postfix` (CC=11), `BlockEntityTransientTryTransitionPatch.Prefix` (CC=10)
  - Coverage reported `0%` because `coverlet.collector` is not installed/configured offline.
- **dryer**: **PASS** — No duplicate candidates found.
- **mutator**: **0 Killed / 0 Survived / 87 Uncovered / 0 Unkillable** (all 87 sites marked `Uncovered` because `XPlat Code Coverage` / `coverlet.collector` is absent offline).

## Manual Verification (Pending)
- In-game knife cut → `/time add 210h` (>8°C) regrowth across `soil-verylow`, `soil-low`, `soil-medium`, `soil-compost`, `soil-high`, and `farmland-*`.
- Visual check of worldgen Pass 1 (`PlaceTallGrass`) and Pass 2 (`BlockPatch` capping) on fresh chunks.
