# Task Completion Checklist

1. `dotnet build -c Release` succeeds against **1.23.0-pre.3** (default) and **1.22.7** (0 warnings, 0 errors; produces `TallGrassForFertility.zip`).
2. `dotnet test TallGrassForFertility.sln -c Release --no-restore` passes all unit tests.
3. `vs_validate_mod` passes on `TallGrassForFertility.zip` for both `pre123` and `stable122` (`BR-05` clean).
4. `crapper`, `dryer`, and `mutator` run on changed code paths; results recorded in `TestResults.MD`.
5. `vs_run_smoke_test` (`buildCode: false`) passes on the packaged `.zip` when runtime hooks change.
6. Git commit matches active branch (`feature/*`, `bugfix/*`, `chore/*`).
