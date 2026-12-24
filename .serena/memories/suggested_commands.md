# Suggested Commands

Run from repo root (`C:\Users\Daniel\Antigravity\VintageStoryMods\TallGrassForFertility`):

- Build + package `.zip` (`1.23.0-pre.3` default): `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release`
- Build + package `.zip` (`1.22.7`): `dotnet build TallGrassForFertility/TallGrassForFertility.csproj -c Release -p:VINTAGE_STORY="L:\Vintage Story\Vintagestory1.22"`
- Unit tests (offline cache): `dotnet test TallGrassForFertility.sln -c Release --no-restore`
- Restore tests offline: `dotnet restore TallGrassForFertility.Tests/TallGrassForFertility.Tests.csproj --source "$env:USERPROFILE\.nuget\packages"`
- Mod validation (metadata, `.csproj`, BR-05): MCP `vs_validate_mod` on `TallGrassForFertility/bin/Release/net10.0/TallGrassForFertility.zip`
- Smoke test: MCP `vs_run_smoke_test` (`buildCode: false`) on `TallGrassForFertility/bin/Release/net10.0/TallGrassForFertility.zip`
- Quality checks: `crapper`, `dryer`, `mutator` with `PYTHONUTF8=1` on `TallGrassForFertility/src TallGrassForFertility.Tests`
