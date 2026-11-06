# Golf Peaks — Reconstruction Workspace

Unity 2022.3.62f2 IL2CPP reconstruction of `com.Afterburn.GolfPeaks` v3.63.

## Status

| Phase | Description | State |
|-------|-------------|-------|
| P0 | Backup + git baseline | done |
| P1 | Project shell compiles in Unity | in progress |
| P2 | Merge recovered method bodies | pending |
| P3 | Compile-fix + Ghidra-assisted logic restore | pending |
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

## Layout

- `Assets/` — Unity project (`.meta` GUIDs must never be regenerated).
- `_Reconstruction/` — docs, merge scripts, reports (not imported by Unity).
