# Conventions

- **Author**: Always `"FNXR"` (never `Daniel`).
- **ModID**: Lowercase alphanumeric (`"tallgrassforfertility"`).
- **Gitflow**: `main` + `dev` branches; feature/bugfix/chore branches merge via PR into `dev`; `docs/` stays local-only in `.gitignore`.
- **VS 1.23 Server Side Isolation (`BR-05`)**: No `Vintagestory.API.Client`, `Cairo`, or `OpenTK` references anywhere in server-reachable code/CIL.
- **Harmony Hygiene**: Patch with ID `Mod.Info.ModID`; `Dispose()` must call `harmony?.UnpatchAll(Mod.Info.ModID)` (never parameterless `UnpatchAll()`).
- **`.csproj` References**: Every VS/Lib `<Reference>` must set `<Private>false</Private>`.
- **Decompile First**: Always inspect target vanilla methods (`vs_decompile_type`) before writing or changing Harmony patches.
