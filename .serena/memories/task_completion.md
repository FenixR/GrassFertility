# Task Completion Checklist

1. `dotnet build -c Release` succeeds against **1.23.0-pre.3** (default).
2. `dotnet build -c Release -p:VINTAGE_STORY="L:\Vintage Story\Vintagestory1.22"` succeeds against **1.22.7**.
3. `dotnet test` passes all unit tests in `TallGrassForFertility.Tests`.
4. `vs_validate_mod` passes on `TallGrassForFertility/` with zero `1.23-SIDE-VIOLATION` errors.
5. Git commit matches active branch (`feature/*`, `bugfix/*`, `chore/*`).
