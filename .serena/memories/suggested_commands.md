# Suggested Commands

Run from repo root (`C:\Users\Daniel\Antigravity\VintageStoryMods\TallGrassForFertility`):

- Build (1.23.0-pre.3 default): `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release`
- Build (1.22.7): `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release -p:VINTAGE_STORY="L:\Vintage Story\Vintagestory1.22"`
- Unit tests: `dotnet test TallGrassForFertility.Tests/TallGrassForFertility.Tests.csproj -c Release`
- Mod validation (metadata, `.csproj`, BR-05 CIL isolation): MCP `vs_validate_mod` on `TallGrassForFertility/`
- Smoke test: MCP `vs_run_smoke_test` (if needed for target VS install)
