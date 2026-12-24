# Conventions

- **Author**: Always `"FNXR"` (never `Daniel`).
- **ModID**: Lowercase alphanumeric (`"tallgrassforfertility"`).
- **Gitflow**: `master` + `dev` branches; feature/bugfix/chore branches merge into `dev`; `docs/` and `_notes/` stay local-only in `.gitignore`.
- **Git Author Email**: `FenixR@users.noreply.github.com` (GitHub `GH007` email privacy).
- **VS 1.23 Server Side Isolation (`BR-05`)**: Isolate all `Vintagestory.API.Client` / `Cairo` / `OpenTK` types in `TallGrassForFertilityClientModSystem` (`ShouldLoad => EnumAppSide.Client`).
- **1.22 Map Compat**: Use `mapElem.ZoomLevel` (not `ScaledZoomLevel`, which is `1.23`-only).
- **Texture Byte Order**: `LoadOrUpdateTextureFromRgba` expects `ColorUtil.ColorFromRgba(r, g, b, a)` (not `ToRgba(a, r, g, b)`).
- **Harmony Hygiene**: Patch with ID `_harmonyId`; `Dispose()` must call `_harmony?.UnpatchAll(_harmonyId)` and clear `BlockIdCache`.
- **`.csproj` References**: Every VS/Lib `<Reference>` must set `<Private>false</Private>`.
- **Decompile First**: Always inspect target vanilla methods (`vs_decompile_type`) before writing or changing Harmony patches.
