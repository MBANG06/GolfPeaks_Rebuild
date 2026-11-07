# Golf Peaks — Reconstruction Workspace

Unity 2022.3.62f2 IL2CPP reconstruction of `com.Afterburn.GolfPeaks` v3.63.

## Status

| Phase | Description | State |
|-------|-------------|-------|
| P0 | Backup + git baseline | done |
| P1 | Project shell compiles in Unity | done |
| P2 | Merge recovered method bodies | done |
| P3 | Compile-fix + Ghidra-assisted logic restore | in progress |
| P4 | Stub Play Games / license / cloud save | pending |
| P5 | Build APK arm64 + device smoke test | pending |
| P6 | 100% logic cross-check | pending |

## Decisions

- Target: working APK **and** accurate C# source (both, 100%).
- Online services: stubbed (Play Games login, license verification, cloud save).
- Broken bodies: resolved with Ghidra + `dump.cs`.

## Source inputs (read-only, outside this repo)

`../GolfPeaks_analysis/`:
- `assetripper_project/ExportedProject/` — original import (copied here as baseline).
- `decompiled_src/` — clean signature skeletons.
- `decompiled_recovered3/` — Cpp2IL IL-recovered bodies (messy).
- `decompiled_recovered3_cs9/` — same, regenerated with `ilspycmd -p -lv CSharp9_0` (block namespaces, explicit ctors) — the source used for merging.
- `cpp2il_ilrecovery3/` — recovered DLLs.
- `il2cpp_dump/` — `dump.cs`, `script.json`, `DummyDll`, `il2cpp.h`, `stringliteral.json`.
- `ghidra_seeds.txt` — 66,961 function seeds.
- `il2cpp-evidence.json` — REA evidence.

## Toolchain

- Unity 2022.3.62f2 (AndroidPlayer SDK/NDK/OpenJDK bundled).
- Cpp2IL built from source: `C:\Users\vclmi\Tools\Cpp2IL-src\Cpp2IL\bin\Release\net10.0\Cpp2IL.exe`.
- Ghidra 12.1.4: `C:\Users\vclmi\Tools\ghidra_12.1.4_PUBLIC`.
- Il2CppDumper v6.7.46: `C:\Users\vclmi\Tools\Il2CppDumper\Il2CppDumper.exe`.
- ilspycmd 11.2.

## P2 — body merge (reproducible)

Tool: `_Reconstruction/tools/MergeTool/` (Roslyn; references Unity's own
`Editor/Data/DotNetSdkRoslyn/Microsoft.CodeAnalysis*.dll`). Merge is body-only:
skeleton keeps signatures/attributes/`.meta` GUIDs; recovered supplies
`Body`/`ExpressionBody`/accessor bodies/field initializers. Bodies matching
`Cpp2ILHelpers.NoteDecompilerIssue`, `unsafe`, `__BackingField`, `Il2Cpp`,
pointer casts are skipped (stub kept).

```powershell
$tool = ".\_Reconstruction\tools\MergeTool\bin\Release\net10.0\MergeTool.dll"
$rec  = "..\GolfPeaks_analysis\decompiled_recovered3_cs9"
dotnet $tool Assets\Scripts\Assembly-CSharp                "$rec\Assembly-CSharp"                --apply --label game
dotnet $tool Assets\Plugins\Assembly-CSharp-firstpass      "$rec\Assembly-CSharp-firstpass"      --apply --label firstpass
# union recovered usings (skeleton from AssetRipper dropped unused ones)
dotnet $tool Assets\Scripts\Assembly-CSharp                "$rec\Assembly-CSharp"                --apply --add-usings --label game
dotnet $tool Assets\Plugins\Assembly-CSharp-firstpass      "$rec\Assembly-CSharp-firstpass"      --apply --add-usings --label firstpass
# revert members that still fail to compile back to their stub body
dotnet $tool --revert-failures --project . --log _Reconstruction\tmp\unity_P2.log `
  --current-root Assets\Scripts\Assembly-CSharp `
  --stub-root ..\GolfPeaks_analysis\assetripper_project\ExportedProject\Assets\Scripts\Assembly-CSharp --apply
dotnet $tool --revert-failures --project . --log _Reconstruction\tmp\unity_P2.log `
  --current-root Assets\Plugins\Assembly-CSharp-firstpass `
  --stub-root ..\GolfPeaks_analysis\assetripper_project\ExportedProject\Assets\Plugins\Assembly-CSharp-firstpass --apply
```

Result of P2: scene loads in Unity 2022.3.62f2, both assemblies compile with
**0 errors**; ~1,600 member bodies recovered (rest remain stubs). Known manual
fixes: `ES2Type.cs` → `UnityEngine.Component`; `ES3Prefab.cs` → `UnityEngine.Object`
(ambiguity after adding `using System;`).

## Layout

- `Assets/` — Unity project (`.meta` GUIDs must never be regenerated).
- `_Reconstruction/` — docs, merge scripts, reports (not imported by Unity).
- `_Reconstruction/tools/` — Roslyn MergeTool (build output ignored).
- `_Reconstruction/reports/` — merge dry-run/applied reports and skipped lists.
- `_Reconstruction/tmp/` — Unity compile logs (ignored).
