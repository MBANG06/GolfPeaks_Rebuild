# Golf Peaks — Reconstruction Workspace

Unity 2022.3.62f2 IL2CPP reconstruction of `com.Afterburn.GolfPeaks` v3.63.

## Status

| Phase | Description | State |
|-------|-------------|-------|
| P0 | Backup + git baseline | done |
| P1 | Project shell compiles in Unity | done |
| P2 | Merge recovered method bodies | done |
| P3 | Compile-fix + Ghidra-assisted logic restore | done |
| P4 | Stub Play Games / license / cloud save | done |
| P5 | Build APK arm64 + device smoke test | skipped (device smoke test & post-Wave-4 APK build not requested; batch 61 APK built earlier) |
| P6 | 100% logic cross-check | partial (name-level coverage + Wave 1-5 & Batch 65 body/audit checks done) |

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

## P3 progress (handoff notes, updated 2026-11-11)

### Compile check

```powershell
& "C:\Program Files\Unity\Hub\Editor\2022.3.62f2\Editor\Unity.exe" -batchmode -nographics -quit `
  -projectPath "C:\Users\vclmi\Documents\ProjectGame\TestRV\GolfPeaks_Rebuild" `
  -logFile "C:\Users\vclmi\Documents\ProjectGame\TestRV\GolfPeaks_Rebuild\_Reconstruction\tmp\unity_p3_batchN.log"
```

Success = exit 0, log contains `Exiting batchmode successfully now!`, and no `error CS`.
The log file is created late: re-check it if an immediate read says missing.

### Batches completed (all 0 `error CS`)

| Batch | Files |
|-------|-------|
| 1-5 | `AAction`, `ActionQueue`, `AMoveAction`, `AResetMoveAction`, `ABlock.GetVisualElevation`, `EasingHelper`, `EnterMoveAction`, `EndMoveAction`, `ExitMoveAction`, `BrokenIceResetMoveAction`, `HoleResetMoveAction`, `PortalMoveAction`, `TeleportMoveAction`, `QuicksandResetMoveAction`, `SandRollMoveAction`, `SmallBounceMoveAction`, `WaterResetMoveAction`, `PortalExitMoveAction`, `VoidResetMoveAction`, `Ball` |
| 6 | `ABlock` |
| 7 | `Level` |
| 8 | `LevelManager`, `BlockData` |
| 9 | `HoleBlock`, `WaterBlock`, `VoidBlock`, `StartBlock`, `EndBlock`, `SandBlock`, `IceBlock`, `SpringBlock`, `ConveyorBlock`, `PortalBlock`, `QuicksandBlock`, `BrokenIceBlock` |
| 10 | `GameplayState`, `AState` (ctor), `AGameState` (ctor + binder), `PlaySelectState`/`PlayExecuteState`/`PlayVictoryState`/`PlayForceUndoState`/`PlayMenuTransitionState` ctor IDs |
| 11 | `GolfManager` (registered modules, init/shutdown, static SFX, scene reset) |
| 12 | `SaveManager` (ES3 file load/backup, save/settings read-write, best-move records) |
| 13 | `OptionsManager` (language/volume/vibration/mute settings, display resolution + window mode) |
| 14 | `PlatformManager` (platform queries, screen orientation, Play Games sign-in) |
| 15 | `InitManager` (boot sequence, cloud-save retry, scene routing) |
| 16 | `GameFlow` (load/gameplay/unload FSM, level chaining, scene exits) |
| 17 | `MenuFlow` (menu FSM, panels, transitions to game/credits, quit) |
| 18 | `CameraController` (per-level cam data, intro/outro, backdrop lerp, confetti) |
| 19 | `LoadState` + `UnloadState` (game FSM load/unload side effects) |
| 20 | `MusicPlayer` + `CreditsManager` (music fade, credits scene hops) |
| 21 | `CreditsUIManager` (credits layout swap, scroll input, transition color) |
| 22 | `UITransitionPanel` (eased iris transition coroutine, raycast lock) |
| 23 | `UITopPanel` (back/undo/restart inputs, level info, DEBUG unlock, palette) |
| 24 | `UITutorialPanel` (tutorial window spawn/despawn, per-reason hide timers) |
| 25 | `UILevelButton` (level visuals, unlock gating, invalid-input flash) |
| 26 | `UIOptionShuffle` (shuffle option row, side-button input, animator triggers) |
| 27 | `AUIBehaviour` (fade visibility core) + vtable-stub audit of `MusicPlayer`/`BallAimVisual`/`UICardView` |
| 28 | `UIMenuCreditsPanel` (credits list build, autoscroll, special level button) |
| 29 | `UIVictoryPanel` (victory layout, next-world/credits buttons, level button row) |
| 30 | `UIHandPanel` (card views/anchors, sorting, shake invalid animation) |
| 31 | `UICardView` (card setup/palette, hop animation, invalid-color flash) |
| 32 | `UICardAnchor` (offset/selection/despawn, position change event) |
| 33 | `FadeAnimation` (palette-driven full/faded colors, fixed-update fades) |
| 34 | `Taptic` (tapticOn/isEditor guard, Android haptic mapping) |
| 35 | `AndroidTaptic` (SDK-gated VibrationEffect patterns, cctor static data) |
| 36 | `UIMenuOptionsPanel` (options list build, shuffle/option/button factories, scroll follow, audio/mute/accessibility handlers) |
| 37 | `LSDebug` + `DebugWord` (debug overlay list, fade-out timing, temp StringBuilder/Vector3) |
| 38 | `LicenseManager` (Android LVL check, RSA/SHA1 response verification, license/grace expiry paywall, extras decode) |
| 39 | `GKNativeExtensions` (Game Center marshalling callbacks, in-flight guards, conflict/save/load P/Invoke stubs) |
| 40 | `APoolable`/`AComponentPool`/`AComponentPoolFactory` (HashSet+Stack pool, spawn/despawn parenting, factory `AddComponent`) |
| 41 | `LS*Ext` helpers (`LSImageExt`, `LSParticleExt`, `LSRectTransformExt`, `LSTransformExt`, `LSStringExt`, `LSVectorExt`, `LSIListExt`, `LSQueueExt`) |
| 42 | Credits cluster (`CreditsData`, `CreditsSection`, `LocalizationCreditsSection`, `AssetsCreditsSection`) + `UIMenuMainPanel.ResizeAfterReparenting` |
| 43 | GridTools (grid math), APair<T0,T1>, ASingleton<T> getter, TintSpriteBlockRenderer/AdditionalColorSpriteBlockRenderer init, RSA.SimpleParseASN1 (reflective Mono ASN.1 parse) |
| 44 | Restored missing root-namespace helper files: `LSMath` (Map x3), `RectTools` (SplitHorizontal/SplitVertical extensions), `DirectionHelper`, `SortHelper` |
| 45 | Mesh block renderers (`AMeshBlockRenderer`, `TintMeshBlockRenderer`), `BlockMesh`, `SpriteScroller`, `AnimatedSpriteScroller` |
| 46 | Sprite/decal block renderers: `ASpriteBlockRenderer.FindReferences`, `RandomSpriteBlockRenderer.Initialize`, `DirectionalSpriteBlockRenderer` (+`BlockSpriteData`), `DecalBlockRenderer` (prefab spawn retry loop + overlap test, clear) |
| 47 | `BillboardDecal` (random sprite pick, `PaletteData.TopColorLow` tint, cached `Billboard`/`SpriteRenderer`) |
| 48 | `OutlineSpriteBlockRenderer` (blend/pillar/slope-line checks, outline blend alpha table, higher-neighbour pushback) |
| 49 | `TintSpriteBlockRenderer.Initialize` (palette tint multiply), `RampBlock.HandleEnter` (roll launch move), `DiagonalBlock` (diagonal reflection + allowed-direction table) |
| 50 | Block-family verification pass: `HoleBlock` (added missing `PrevLogicBlock` store), `VoidBlock`, `WaterBlock`, `SandBlock`, `ConveyorBlock`, `QuicksandBlock`, `SpringBlock` re-checked line-by-line against arm64 |
| 51 | Ice/portal/end verification pass: `IceBlock` (`ShouldSlide`), `BrokenIceBlock`, `DiagonalIceBlock`, `EndBlock`, `PortalBlock` (added missing `PrevLogicBlock` store in `HandleEnter`) |
| 52 | P6 coverage cross-check + `InputManager` stubs replaced (`GetRewiredPlayer`, `GetLastActiveControllerType`, `GetTouchCount`, `GetUILeftDirInput`/`GetUIRightDirInput`/`GetUIDirInput` with repeat delay, `GetLStickDirection` octant map, `m_InputTime = -1f`) |
| 53 | `GameplayState` body verification (`InitializeUI` nested `!= null` guards, `HandleRestartRequested` uses `FSM.CurrentStateId != (int)EGameStateID.PlayVictoryState`, cs9 `//IL_0016` comment stripped from `HandleLeave`); `InitManager` verified untouched; `GameFlow` verified (`HandleNextWorldRequested` nested `!= null` guards, wrong `scene.name` check removed from `HandleMenuSceneLoaded`) |
| 54 | `GolfManager` verification pass: all 30 method bodies re-decoded against arm64 (`Initialize`/`Uninitialize`, `RegisterMenu`/`RegisterGame`/`RegisterCredits`/`RegisterAudio`, `Update` cursor lock/visibility, `ForceReinitialization`, `ClearSaveDataAndReloadGame`, `AddModule`/`RemoveModule`/`ClearModules`, static `PlaySFX`/`StopSFX`, `DEBUG_*`, `HandleQuitRequested`, `InitializeLocalization`, `.ctor`) — no source changes needed |
| 55 | `SaveManager` body verification: `Uninitialize` sync order swapped (`m_SaveFile` before `m_SettingsFile`), both `TryLoadSaveFile` catches now log `ex.Message` (`Exception.get_Message`, slot 19) instead of a literal, the named overload builds its backup name from `path` (not `DEFAULT_FILE`), parameterless `new ES3File()` (`0x157DBC4`) replaces `new ES3File(DEFAULT_FILE)`, the quoted `m_*File == null` early-outs were removed from `Load`/`LoadSetting` (asm dereferences `m_*File.settings` directly), `SetLevelCompleted(string,int)` restructured (asm keeps a dead `Load` call and has no best-move comparison), `ClearSaveData` sets `m_SaveFile = null`, and `WriteCloudSave`/`DeleteCloudSave` now call `CloudSaveManager.UploadSave()`/`DeleteSave()` behind `Platform`/`CloudSaveManager` `!= null` guards |
| 56 | `OptionsManager` body verification: `UpdateMusicVolume`/`UpdateSFXVolume` no longer test `GolfManager.Instance != null` (asm dereferences the singleton, the only Unity null test is `Audio != null`), `AvailableResolutions` rebuilds when the cache is null **or empty**, matches refresh rates with `Math.Abs(double) < 0.0001` (not `Mathf 0.01f`), re-reads `Screen.resolutions` per access, falls back to the width/height scan only when the first pass added nothing and adds `Screen.currentResolution` only when the list is still empty (no `List.Contains` test), `Str2Res` drops the `Count > 0` guard (asm indexes `Count - 1` unconditionally) and reads `AvailableResolutions` twice (contains + body), `WindowMode` tests `== -1` not `<= -1`, `UpdateWindowMode` reads `GolfManager.Instance.Platform` (field load `0x58`, result unused) before `Screen.fullScreenMode`, and `MuteSound` stores/loads its volume pair as `SaveSetting<List<int>>`/`LoadSetting<List<int>>` (distinct generic-method cells, no `as` cast) |
| 57 | `PlatformManager` body verification: `WidescreenPhoneCheck` is `Screen.width / Screen.height < 1` (was `>`), the `Screen.dpi == 0` fallback is **72f** (float `0x42900000`, was 160f), `HandleUninitialization`/`Update` now call their empty `UninitializeAndroid`/`UpdateAndroid` counterparts inside the `!Application.isEditor` guard, and `InitializeAndroid`'s sign-in callback is implemented (`<InitializeAndroid>b__33_0`: failure logs the status and sets `CloudSaveManager.LoadFinished = true`, success logs and, when `!IsHorizontal`, starts `((AndroidCloudSaveManager)CloudSaveManager).RequestSaveMultipleTimes()`); verified unchanged: `IsHorizontal` static accessors, `IsDesktop`/`IsMobile`/`IsSteamDeck` constants, `IsTablet`/`CheckHorizontal`, `IsEditorOrNotMobile` (`get_isEditor`), `IsDevelopmentBuildOrEditor` (`Debug.isDebugBuild || Application.isEditor`), `InitializeScreen` orientation/auto-rotate matrix, `IsSteamInitialized`, the Steam/iOS/Android empty pairs, `OnApplicationQuit` and `.ctor` |
| 58 | `MenuFlow` body verification: added the missing `.ctor` (`0x15D6C1C`: `OnQuitRequested = new AEvent()` at `0x40`, `m_StateBinder = new AEventBinder()` at `0x78`, then the base ctor) — the reconstructed readonly fields were left unassigned, so every menu bind would have thrown; `HandleGameSceneLoaded` now guards positively with `scene.name == GAME_SCENE` (`String.op_Equality` `0x289CB20` + skip body on false, not `op_Inequality` + early return). Verified unchanged against arm64: `HandleInitialization`/`Update`/`HandleUninitialization` base-call order, the five state creations (`MenuLevelSelectState`/`MenuOptionsState`/`MenuOtherGamesState`/`MenuGameTransitionState`/`MenuQuitConfirmState` + `FSM.AddState`) and the six `CurrentPanel` binds (incl. the `as UIMainMenuHorizontalPanel` re-check with `Object.op_Inequality`), `ShowLevelSelect`/`ShowOptions` bind sets, `ShowCredits` (`TargetLevel = null` then `Unbind`, `Color.black`, `ShowTransition(3)`), `HandleAchievementMenuRequested` (`AchievementManager.ShowUI`), `HandleOtherGamesRequested`/`HandleQuitPopupRequested` (`FSM.CurrentStateId == 1 ? ShowOptions : ShowLevelSelect`, `OnYesRequested` → `OnQuitRequested.Invoke()`), `ShowTransition(2)` (`OnFinished` bind, level-select/options `SetShouldHidePanel(false)`, `MenuGameTransitionState.SetShow`, `FSM.TransitionTo`), `ShowTransition(3)` (`SetPanelColor` inlined to `m_Panel.SetColor`, `0x15FC2AC`), `HandleLevelRequested`/`HandleTransitionFromGame`/`HandleTransitionFromCredits`, `HandleTransitionToGameFinished`/`...ToCreditsFinished` (`m_Binder` then `m_StateBinder` unbind, `FSM.Reset`, `sceneLoaded += -= HandleGameSceneLoaded`, `SceneManager.LoadSceneAsync`) and `GameFlow.LoadLevel(TargetLevel, false, true)` |
| 59 | `CameraController` body verification: orientation no longer reads `PlatformManager.IsHorizontal` directly - both `Awake` (`0x15CC7AC`) and `SetCameraIntro` (`0x15CCA3C`) call `ASISingleton<GolfManager>.get_Instance` (`0x1D8C00C`) and then fold the tiny instance getter `GolfManager.get_IsHorizontal` (`0x15CC930` = a static read of the `PlatformManager` statics cell `0x342A778` +`0xB8`), so the source uses `GolfManager.Instance.IsHorizontal`; `SetCameraIntro` evaluates it **once** into a local (one singleton call, one static read, three uses); the iterator's explicit `IEnumerator.Reset` (`0x15CD560`) throws `NotSupportedException` (was empty). Verified unchanged against arm64: `SetOrthographicSize` (three `m_Lens.OrthographicSize` stores at `+0xBC`), `FixedUpdate` (4-byte tail into `FixedUpdateBackgroundColor`), `FixedUpdateBackgroundColor` (`Color.op_Equality` as squared distance < `1e-10` at `0x859C70`, else `current += (target - current) * 0.03` (`0x859E40`) then `SetBackgroundColor`), empty `HandleInitialization`/`HandleUninitialization`, `SetCameraIntro` order (camera-data pick, vcam `SetActive` triple, `LevelData.GetPalette` `0x15CCDB0` + `BackgroundColor` `0x18`, `SetBackgroundColor` when `isFromMain`, `InitialGameCameraPos + Offset` on `localPosition`, `(6/5) + Zoom`, `DEFAULT_INTRO_Y_POS + IntroOffset`, `PlaySFX(CameraIntro)` when `!isRestarting`, `StopCoroutine(m_IntroCoroutine)`, reduced-motion vs `StartCoroutine(DelayedCameraIntro)`), `DelayedCameraIntro` iterator (state `+0x10`, `<>4__this` `+0x20`, two `null` yields then `m_GameVCamera.gameObject.SetActive(true)`), `SetCameraXPosition` (local `Vector3`, two `get_transform`), `ForceBackgroundColor` (`m_TargetBackgroundColor = col` then `SetBackgroundColor`), `SetCameraPositions` (intro `localPosition.y = yPos`, same vector onto the outro), `SetCameraOutro` (outro `SetActive(true)` only, else the reduced-motion branch), confetti `PlayWorldEndConfetti`/`PauseWorldEndConfetti`/`StopWorldEndConfetti`/`SetConfettiEmission`, `SetParticleEmission` (`op_Inequality` + `isPlaying` guard + `emission.enabled`), `SetBackgroundColor` (`m_CurrentBackgroundColor` then `Camera.backgroundColor`) and `.ctor` (8-byte `b AModule..ctor`) |
| 60 | P4 offline stubs (deliberate divergence from the shipped APK, not a body reconstruction): `LicenseManager.HandleLicenseCheck` no longer binds Android LVL (`com.unity3d.plugin.lvl.ServiceBinder`) - it clears `m_RunningOnAndroid`, writes `DateTime.MaxValue` to `LICENSEVALIDITY_TIMESTAMP_KEY`/`GRACEPERIOD_TIMESTAMP_KEY` (so `IsPermanentLicense()` is true), then sets `IsProcessingFinished = true` and invokes `OnProcessingFinished`; `PlatformManager.InitializeAndroid` no longer calls `PlayGamesPlatform.Activate()`/`Authenticate()` and instead calls `CloudSaveManager.Initialize()`; `AndroidCloudSaveManager.Initialize` sets `CloudInitialized = true` and `LoadFinished = true` (unblocks `InitManager.CheckServiceInit` without the 5x1 s retry loop; `UploadSave`/`DeleteSave`/`ShowCloudSaveUI`/`RequestSave` stay empty). The LVL `Process`/`ProcessResponse`/`Hash`/`UpdateLicenseTimestamps` half remains in the file unused. Side effect: `Social.localUser.authenticated` stays false, so the achievements button ships disabled |
| 61 | P5 linker unblock (build tooling, not a body batch): every AssetRipper-exported DLL in `Assets/Plugins` carried PE `Characteristics = 0x0022` (missing `IMAGE_FILE_DLL` `0x2000`), so Cecil read them as `Console`/`Windows` images instead of `Dll` and `ResolveFromAssemblyStep.ProcessExecutable` dereferenced a null `assembly.EntryPoint` (no plugin DLL has an entry point). All ten were patched to `0x2022` (the eight left in `Assets/Plugins`, plus `__Generated.dll` and `System.Runtime.CompilerServices.Unsafe.dll` restored from `_Reconstruction/tmp/dll_probe`). The next failure was `IL1005 ... Error processing method ... in assembly 'Rewired_Core.dll'` from `MarkStep.ProcessInteropMethod`, because 110 obfuscated `jvgHHvwGODRJNtypauswQVTMccIk/rWNkoYpfogGYKSzrtUGCPtXNATWm` methods keep `MethodImplAttributes.PInvokeImpl` but lost their `ImplMap` row and body (AssetRipper drops P/Invoke info), which also trips `PInvokeInfo::get_Module`; each had the flag cleared and a throwing `System.Exception` body substituted through Mono.Cecil (the original native module/entry-point names `Libs/Rewired_Windows`, `Libs/Rewired_OSX`, `Libs/Rewired_Linux` are present only as data, so per-method mapping is unrecoverable and these are unreachable on Android anyway). `P5Build.BuildArm64` then reported `Build Finished, Result: Success` (36,746,817-byte APK) with badging identical to the shipped APK |
| 62 | Level-select cluster + TMP shader fix + cleanup (`Assets/Scripts/Assembly-CSharp/LSTools/UICarousel.cs`, `LevelSelectData.cs`, `UILevelCompletionCounter.cs`, `UIWorldButtonsPanel.cs`, `UILevelSelectPanel.cs`): transcribed full `UICarousel` from arm64 (`m_ElementWidth = -4f` sentinel, `m_WrapCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f)`, `CheckElementWidth` `-0.0001f` nudge, `SetPosition` `[-0.5, Count-1+0.5]` clamp, `UpdatePosition` `0.4f` damping, `OnDrag` rubber-banding, `OnEndDrag` `0.12f` velocity threshold, `AddElement` reparent + zero `sizeDelta` + `(1,1,0)` `localScale`), implemented all 6 `LevelSelectData` lookups and `.ctor`, `UILevelCompletionCounter.UpdateLevelCompletionCounter` (with `m_CreditsLevel` secret-level total/completed rule), `UIWorldButtonsPanel` (`.ctor`, `OnDestroy`, `Initialize` preserving left-arrow binding quirk in `m_RightArrowButton` guard, `LoadWorlds`, `RequestWorld`, `ClearList`), and the remaining 17 `UILevelSelectPanel` navigation/drag/world handlers (removing broken cs9 `(List<object>)(object)` / `(AEvent<object>)(object)` casts). Replaced the 11 AssetRipper `tmp_*.shader` stubs in `Assets/Resources/shaders/` in-place (preserving `.meta` GUIDs) plus 4 `TMPro*.cginc` files from TMP Essential Resources, and stripped temporary `Debug.Log("P5 ...")` instrumentation across `InitManager.cs` (4), `MenuManager.cs` (1), `MenuUIManager.cs` (3), and `UITransitionPanel.cs` (`Initialize` restored to `0x15FC094` + ILSpy comment removed). Play-verified in `Assets/Scenes/menu.unity` (`0` errors, `0 / 120` counter, 10 world dots, carousel drag/arrow/dot navigation) |
| 63 | Wave 1-2 ARM64 reconstruction across gameplay states (`PlaySelectState`, `PlayExecuteState`, `PlayForceUndoState`, `PlayMenuTransitionState`, `PlayVictoryState`), actions (`CompleteLevelAction`, `BallBlinkAction`, `SpringAnimateBounceAction`, `BallWallbounceAnimAction`, `SetBallShadowVisibilityActon`, `TeleportMoveAction`), `Ball`, touch/aim/camera helpers (`UIGameTouchPanel`, `UITouchMarkerWidget`, `BallAimVisual`, `CameraBackgroundManager`, `CameraBackgroundPlane`, `CameraShaker`), UI widgets/panels (`UIYesNoPanel`, `UIOtherGamesPanel`, `UIOtherGamesSection`, `UIGolfButton`, `UIGameBlackBarsPanel`, `UIGameInputView`, `UIButtonPaletteWidget`, `UIInputView`, `UIMoveAnimWidget_Golf`, `UIPlatformImageView`, `UITutorialWindow`, `UIGameDebugPanel`, `UICardView`, `UIHandPanel`, `UIOptionShuffle`, `UIVictoryPanel`, `FadeAnimation`), `LSTools` (`AGameManager`, `ASceneManager`, `AUIManager`, `APoolable`, `AUIAnimWidget`, `UIMoveAnimWidget`, `UIScaleAnimWidget`, `Billboard`, `SafeAreaHelper`, `SpriteFadeAnim`, `EventCollider`, `EventCollider2D`, `FiniteStateMachine`, `AFSMModule`), `LevelManager`, `MenuLevelSelectState`, `CreditsManager`, `CreditsUIManager`, `MusicPlayer`, data/audio/platform classes (`BlockList`, `LevelList`, `WorldPaletteData`, `TerrainTypePaletteData`, `Card`, `UndoData`, `VibrationsManager`, `AchievementManager`, `LSGamepad`, `NavMeshTools`, `GameAudioManager`, `GitData`, `PatchNotesData`), `ACloudSaveManager`, `LocalizationSync`, `Rewired\ComponentControls\TouchPad.cs`, `Assets/Scenes/game.unity` (`&659` GUID swap fix), and removal of all `)(object)` casts and `//IL_`/`//ILSpy`/`Cpp2IL` comments across `Assembly-CSharp` (excluding `ES2*`, `Agens/`, `GolfEditor/`, `Rewired/`) |
| 64 | Wave 3-5 completion: APK-derived custom shaders (`Assets/Shader/GolfCards_Block.shader`, `Assets/Shader/Sprites_Z Write.shader`, `Assets/Shader/Sprites_Z Write Fog.shader`), local `ES3` persistence (`Assets/Plugins/Assembly-CSharp-firstpass/ES3.cs`, `ES3File.cs`), `CameraController` Cinemachine fallback driver, `Rewired/Player.cs` keyboard/mouse bindings, Wave 4 runtime fixes (`LocalizationManager`, `DecalBlockRenderer`, `GameFlow`, `UICardView`, `LevelManager`, `PlatformManager`, and disabling `DummyShaderTextExporter`-backed `PostProcessLayer` in `Assets/Scenes/game.unity`), full 4-scene UnityMCP Play verification (`0` compile/shader/runtime errors, `roll_1` launch, Undo restore, Victory progression to `roll_2`, `ES3` `SaveData` persistence `0/120` -> `1/120` with `roll_2` unlocked, visual inspection of 3 screenshots, `persistentDataPath` cleanup, Editor returned to idle Edit mode on `Assets/Scenes/menu.unity`), and Wave 5 final code audit |
| 65 | Phase 1 gameplay/UI/audio/save fixes (`game.unity`, `credits.unity`, `mix_main.mixer`, `Rewired/ComponentControls/TouchPad.cs`, `Rewired/ReInput.cs`, `GolfManager.cs`, `Rewired/Player.cs`, `MenuFlow.cs`, `MenuLevelSelectState.cs`, `MenuOptionsState.cs`, `MenuClearSaveState.cs`, `MenuQuitConfirmState.cs`, `MenuOtherGamesState.cs`, `CreditsUIManager.cs`, `OutlineSpriteBlockRenderer.cs`, `LevelData.cs`, `LocalizedTMP_Text.cs`, `UIMenuOptionsPanel.cs`, `SaveManager.cs`), Phase 2 unityMCP 4-scene Play verification (`0` compile/shader/runtime errors, `39` passed / `2` failed findings), and Phase 3 final code audit |
| 66 | Full project audit, user bug fixes & live UnityMCP verification: restored untrimmed canvas rects (`m_Rect`), zeroed `m_Offset`, centered `m_Pivot` `{0.5, 0.5}`, and padded `m_RD.textureRectOffset` on 18 UI-only `Assets/Sprite/*.asset` files + set `m_PreserveAspect: 1` on `Base`/`Active`/`InvalidImage` (`game.unity`); fixed `CardAnchors`/`HorizontalLayoutGroup`/`HorizontalCardViewTemplate` bounds in `game.unity` and `OptionsPanel` `LabelButtonTemplate`/`ShuffleButtonTemplate` wrapping/anchors in `menu.unity`; removed `UnityEngine-Recorder`/`6e24685dc4a4335498259089eeee8368`/`PostProcessVolume` subtrees across all 4 scenes and `PostProcessLayer` in `game.unity`; removed unresolved `path_0x3FED566A_OTwMnQH` scale curve from `ac_LevelButton` clips (`Normal_0`/`Highlighted_0`/`Pressed_0`/`Disabled_0`); cleared broken `_controllerDataFiles` GUID in `RewiredInputManager.prefab`; fixed doubled braces in 10 Rewired `.meta` files (preserving GUIDs); stripped 7 null slots from `_LevelList.asset`; normalized `SaveData.ES3` in `ES3 Default Settings.prefab`; deleted 59 unused assets (+59 `.meta`s: DOTweenSettings, ProBuilder materials/shaders/`GridBox_Default.png`, `PostProcessResources.asset`, `Hidden_PostProcessing_*` shaders, `ComputeShader/*.asset`); fixed C# issues across `AModule`, `AUIBehaviour`, `UIMenuOptionsPanel`, `LicenseManager`, `CreditsUIManager`, `UITopPanel`, `PlatformManager`, `AUIManager`, `GolfManager`, `CreditsManager`, `AUIMainMenuPanel`, `GameFlow`, `UILevelSelectPanel`, `UIHandPanel`, `UIGameInputView`, `LevelList`, `Rewired/ReInput`, and `Agens/Stickers/StickerPackIcon`; cleaned 12 `Assembly-CSharp-firstpass` ES3 files; normalized 74 lone-LF files in `Assembly-CSharp` to CRLF; passed live UnityMCP Checks 1-6 (`0` compile/shader/console errors, `0` failed checks, `6/6` screenshots verified); and passed Phase 5 code/`.meta`/hygiene audit |
| 67 | Menu/Credits transition color, Options/CardAnchors layout, Sprite rects, ARM64 parity, ES3/Cpp2IL & hygiene fixes + live UnityMCP verification: replaced `Color.black` with `CreditsUIManager.TRANSITION_COLOR` in `MenuFlow.ShowCredits`/`HandleTransitionFromCredits`; updated `OptionsPanel` anchors/min-size and restored inactive `Keyboard` RectTransform (`&1092`) in `menu.unity`; adjusted `CardAnchors`/`HorizontalLayoutGroup`/`HorizontalCardViewTemplate` in `game.unity` so cards clear `level1_9` (`roll_9`) `EndBlock`; restored untrimmed rects/pivots/offsets on `tex_ui_worldselect_frame.asset` and `tex_arrow_v2_drag.asset`; aligned `AUIBehaviour` fade epsilon (`float.Epsilon`, `0x1618D6C`) and `UICardView` `m_Frame`/divisor (`ANIMATION_SPEED` `250f`, `0x15EA9F8`/`0x15EAE78`) to ARM64; snapshotted `ReInput` controller-changed delegates + removed listener in `MenuLevelSelectState.HandleLeave`; added null/empty guards in `OptionsManager` and `LocalizationManager`; fixed `ES3`/`ES3File` directory path helper, JSON `null` `defaultValue`, `JsonKind` checks, sibling cache sync, and `.bak` write rollback + fixed Cpp2IL artifacts across 9 `ES3Internal`/`ES3Types` files; stripped ILSpy comments from 7 `ES2*` files in `firstpass`; applied 3 runtime fixes during live UnityMCP verification (`AchievementManager` Editor guard, `GolfManager` `[NonSerialized] m_IsInitialized` + quitting SFX guard, `ASISingleton` quitting guard); passed all 23 live UnityMCP checks (`1920x1080`, `0` compile/shader/console/warning errors, `7/7` screenshots); and completed final code/`.meta`/hygiene audit |


Working tree is intentionally uncommitted unless the user asks for a commit.

### Critical address mapping (do not re-derive)

- `dump.cs` VA == `decomp_core\<VA>_<Class>__<Method>.c` filename == `llvm-objdump` VMA.
- **Ghidra address = VMA + 0x100000**; constants read in Ghidra must be shifted by -0x100000.
- `decompiled_recovered3_cs9` RVA = VMA - 0x4000; reverse lookup with `method_rva.tsv` (`^<RVA>\t`).
- Sections: `.text` vaddr `0x12B8B14` (file offset = vaddr - 0x4000); `.rodata` vaddr == file offset == `0x859C60`; `.data` vaddr `0x34765F8`; `.bss` `0x3635400`.
- String literals: `stringliteral.json` address + 0x100000 == Ghidra address; read text from the JSON (do not decode `.bss` slots).
  The `.so` contains no literal text (it lives in `global-metadata.dat`), so raw-string search and ADRP+ADD/LDR
  scans of `libil2cpp.so` cannot associate literals with methods. `cpp2il_ilrecovery3\Assembly-CSharp.dll` is also
  useless for bodies: every recovered method is a `Cpp2ILHelpers.NoteDecompilerIssue` stub (IL length 3-8).
- `ReadClassName.java` cannot resolve classes from `PTR_DAT_*`; resolve via ctor address -> `method_rva.tsv`.
- **Disassembly without Ghidra**: `python %TEMP%\opencode\dar.py <VA>:<len> [...]` (arm64 `capstone`)
  reads `libil2cpp.so` at `VA - 0x4000` and prints real VA-space. `bl` targets are dump VAs;
  `adrp` data targets are dump VAs too, so read a `.rodata` constant at file offset == VA
  (segment 1) and code at file offset `VA - 0x4000`. This resolves garbled cs9 float math
  (`Color` lerps, lens fields) that `Cpp2IL` renders as `(Vector3)0` / `0f`.

- **3-instruction `br` bodies are virtual tail-calls, not empty.** `ldr x8,[x0]; ldp x2,x1,[x8,#slot]; br x2` means `this.<virtual>()`. Resolve `slot` with dump.cs `Slot: N` and the verified formula `vtable_offset = 0x178 + (N - 4) * 16`: `AUIBehaviour.Awake`/`OnValidate` -> `FindReferences` (slot 12, `0x1F8`); `MusicPlayer.Awake`/`OnValidate` -> `FindReferences` (slot 5, `0x188`); `BallAimVisual.OnValidate` -> `FindReferences` (slot 5); `UICardView.OnValidate` -> `FindReferences` (slot 12); `ABlock.Exit` -> `HandleExit` (slot 10, `0x1D8`); `ABlock.Reset` -> `HandleReset` (slot 11, `0x1E8`); `AMoveAction.HandleUpdate` -> `UpdateBallPosition(m_Ratio)` (slot 8, `0x1B8`, float at `+0x18`). `br` bodies that also load a float register pass that value as the first argument. Do not assume such a body is empty.
- `LoadState.HandleEnter` acts only when `GolfManager.Instance.Game` and `Game.LevelMgr` are non-null:
  `LoadLevel(data, false)`, camera intro (skipped when `Game.Camera` is null), tutorial window spawn,
  world `BGMusic` through `Audio.MusicPlayer.PlayClip`, and `Save.LastPlayedLevel = data.GetDisplayName()`;
  it always invokes `OnLoadFinished`. `UnloadState` mirrors it with `UnloadLevel(false)` and
  `UI.TutorialPanel.DespawnCurrentWindow()`.
- `MusicPlayer` fades with `Mathf.Lerp(startVolume, 0f, timer / m_FadeOutDuration)` per frame and clears
  `m_ActiveCoroutine` when done; `PlayClip` bails when the same clip is already playing.
- `CreditsManager` hops scenes by subscribing to `SceneManager.sceneLoaded` *before* `LoadSceneAsync`:
  credits→`"game"` (then `Game.Flow.LoadLevel(target, false, true)`) and back→`"menu"` (then
  `Menu.Flow.HandleTransitionFromCredits()`). Each handler unsubscribes on entry.

- `CreditsUIManager.TRANSITION_COLOR` is the literal float color `(0.827451, 0.972549, 1, 1)` stored by the
  static ctor from `.rodata` `0x8928E0`; `PreparePanel` toggles the horizontal/vertical canvas groups by
  `GolfManager.Instance.IsHorizontal`, reparents `m_CreditsPanel` to the matching direction rect, and
  binds back buttons to `HandleBackSelected`/`HandleBackRequested`. `StartTransition` unbinds the binder,
  fades music out, re-binds `m_TransitionPanel.OnFinished`, then starts a transition at
  `Vector3(Screen.width, Screen.height, 0)`.
- Rewired action names inside reconstructed UI scroll/back code are inferred (strings live only in
  metadata). `CreditsUIManager` uses `act_UIVer`/`act_UIHor` plus `act_UIUp * -50f` on wheel idle, and
  `act_B`/`act_A` for back.

- `UITransitionPanel` grows/shrinks `m_TransitionImage` with `sizeDelta = (v, v)` where `v` comes from
  `EasingHelper.EaseInCirc` when showing and `EaseOutQuad` when hiding, interpolating from `0`→`5000f` or
  `5000f`→`0` over `TRANSITION_DURATION = 1f`; while hiding it disables `m_RaycastLock` past 50% progress,
  and on completion sets `IsTransitioning = false`, invokes `OnFinished`, then disables the lock.

- `UITopPanel` caches `GolfManager.Instance.Game.LevelMgr` in `Initialize` and subscribes to `OnLevelLoaded`/`OnUndoStackUpdated`; each `UIGameInputView` is initialised and its `Button` bound through `InitializeButton` (`OnEnter`/`OnSelected` -> `HandleButtonSelected` playing `ESFXType.ButtonClick` only when `InputManager.GetTouchCount() == 0`). On level load it disables undo, writes `LevelData.GetDisplayName()` into the TMP label (hiding `m_LevelInfoDir` when empty), toggles `m_LevelCompleteImage` from `SaveManager.IsLevelCompleted`, and repaints label + complete image with `WorldPaletteData.LevelTextColor`; undo button interactable = `CurrentUndoStack` non-null and `Count > 0`. `DEBUG_HandleEnableClicked` unlocks `GolfManager.DEBUG_SetActive()` after 11 taps on the active complete image.

- `UITutorialPanel` caches `Game.UI.TouchPanel`/`HandPanel` and `Game.LevelMgr` in `Initialize`, initialises `m_UndoPanel` and hides it. `RequestWindowSpawn(prefab)` despawns the current window, stores the prefab and zeroes `m_WindowSpawnTimer`/`m_WindowShowTimer` with `m_SpawnedWindow = false`; `UpdateWindowSpawning` instantiates after `WINDOW_SPAWN_DELAY = 1.3f` (`m_WindowSpawnTimer >` delay), then sets `m_WindowShowTimer = 1.5f`. `UpdateWindowHide` dispatches on `UITutorialWindow.HideReason`: `PlayerAim` waits for `!UIGameTouchPanel.IsAiming`, `CardSelection` waits for `UIHandPanel.SelectedCard == null`, `CardUsed` only shows when `LevelManager.CurrentUndoStack.Count == 0` (and hides immediately for that reason when `Count >= 1`); the aim/selection variants reset the show timer while the window is visible and the hide trigger is active.

- `UILevelButton`: statics `UNLOCKED_COLOR = (1,1,1,1)`, `LOCKED_COLOR = (0,0,0.1,0.5)`, `INVALID_INPUT_COLOR = (1,0.3,0.3,0.5)`, `COLOR_FLASH_DURATION = 0.3f`. `SetLevel` caches `Level`/`IsUnlocked`, then binds `GolfManager.OnDebugLevelUnlockEnabled` and `SaveManager.OnSaveLoaded` to visual refreshes. Clicking a locked level plays `ESFXType.ButtonInvalid` (2), raises `OnClicked`, fires `GolfManager.Instance.Vibrations.MediumImpact()` and starts the flash, which lerps alpha with `Clamp01(sin(t * PI))`. Visuals: thumbnail texture/color, BG+fog from `palette.BackgroundColor`, flag for completed levels, bonus for `Level.ParentWorld.BonusLevels.Contains(Level)` dimmed at alpha 0.5 when locked, last-played marker via `Save.LastPlayedLevel == Level.GetDisplayName()`.
- `UIOptionShuffle`: `Selectable` row with `AEvent<UIOptionShuffle> OnEnter/OnSelected` and `AEvent<int> OnShuffleButtonClicked`. `Initialize(text, labelKey, key=false)` binds left/right `UIButton` OnClicked/OnDown, sets `m_ValueLocText` via `SetKey`/`SetStaticText`, then activates both sides and sets `m_Label.SetText(labelKey, isKey: true)`. `Update` routes `InputManager.GetUILeftDirInput/GetUIRightDirInput` (when this row is selected and the side is active) to `HandleButtonClicked(+1/-1)`; the handler plays ButtonClick/ButtonInvalid, fires `Vibrations.Selection` and invokes `OnShuffleButtonClicked`. Button press binds OnUp/OnExit to `LeftButtonUp`/`RightButtonUp` (which unbind themselves). Animator trigger names come from `ac_OptionButton` (`Selected`/`Normal`/`Pressed`) but the per-method literal slots are in `.bss`, so the mapping is inferred semantically.
- `AUIBehaviour` (base of every UI panel/button): `Show` sets `blocksRaycasts`/`interactable` true, calls `HandleShow`, sets `Target=1`, and when `!m_UseFade || force` also sets `Current=Prev=1`, calls `HandleVisibilityUpdate(1)` and raises `OnShown`; `Hide` is the mirror with `0` and `OnHidden`. `UpdateVisibility` (only when `m_UseFade`) steps `Current` by `dt/(duration+1)` toward `Target` (`FadeInDuration` when rising, `FadeOutDuration` falling), clamps 01, and fires the event once the target is reached. `IsVisible => Current > 0`. `RectTransform` caches `(RectTransform)transform`; `FindReferences` caches `GetComponent<CanvasGroup>()` and is called from `Awake` and `OnValidate`. Ctor defaults both fade durations and `Target` to `1`.
- `UIMenuCreditsPanel` hides the four templates in `Initialize` (`SetActive(false)`, not `Destroy`). `PrepareCredits` runs only on first show or when `LocalizationManager.Language` differs from `m_PrevLanguage`; it destroys the tracked objects, emits `Developers.GetCredits()` then the eleven sections in field order (`Music`..`Assets`), a separator block, `AndYou.Name`, a separator, the special level row and a final separator, then stores the language. Separator text is a runtime literal slot (`0x342BBF8`), reconstructed as a single newline. Scroll speed is `min(|factor|,1)*1450+50` with the sign of `factor`; `UpdateScroll` adds `Time.deltaTime*speed` to `m_CreditsDir` local `y`. The special row duplicates `m_LevelButtonContainer` under `m_CreditsDir`, instantiates `UILevelButton` inside it, binds `OnEnter`/`OnSelected` to the selection SFX and `OnLevelRequested` to the level callback, forces width `300` keeping `sizeDelta.y`, and records its GameObject. `HandleScrollValueChanged` clears the selection at the special button above the threshold and restores it below.
- `UIVictoryPanel`: `Initialize` binds the three main `UIPaletteButton`s through `InitializeButton` (OnEnter/OnSelected → `HandleButtonSelected`, OnClicked → event) and hides `m_LevelButtonTemplate`. `HandleShow` reveals title/primary groups, reveals secondary only when `!GolfManager.Instance.IsHorizontal`, applies `SetWorldPalette` and plays `ESFXType.WorldComplete`. `EnableSecondaryButtonGroup(data)` activates the secondary group and rebuilds the overflow row via `LoadLevelButtons`, which instantiates `UIVictoryLevelButton` under the primary group when horizontal else the secondary, calls `Initialize` + `SetLevel`, binds OnEnter/OnSelected/OnLevelRequested through `m_LevelButtonBinder`, activates it and tracks it in `m_ActiveButtons[level]`; NextWorld/Credits are moved last. `ClearLevelButtons` destroys tracked buttons, unbinds the binder and clears the dictionary. `UpdateMainButtonVisibility(set)` shows NextWorld or Credits and moves `EventSystem` selection to the visible one. `SetWorldPalette` takes `Game.LevelMgr.CurrentLevel.Data.GetPalette()`, returns early when it is null, colors `m_TitleLabel`, applies it to LevelSelect/Credits, resolves the next world via `LevelMgr.GetNextWorld(data.ParentWorld)` for NextWorld, and re-applies to all active victory level buttons.
- `UIHandPanel`: `Initialize` clears `SortedCards`, deactivates the anchor/horizontal/vertical templates, resets selection, resolves `Game.LevelMgr` and binds its `OnCardAdded`/`OnCardRemoved`/`OnCurrentExecutedCardSet`/`OnLevelLoaded` events, caches `m_CardAnchorsDir.localPosition` and initializes the gamepad view. `HandleCardAdded` instantiates an anchor + horizontal/vertical `UICardView` (depending on `IsHorizontal`), calls `Setup(card, anchor, m_CardsAddedThisFrame)`, binds OnEnter/OnSelected/OnClicked, applies the current level palette, increments that frame counter and inserts into `m_CardViews` before `SortCardViews`. Sorting rebuilds `SortedCards` from `CurrentCards` with `Card.CardSorter`, applies `SetSiblingIndex` to both view and anchor, and enables the gamepad view when the dictionary has more than one card. `HandleCardRemoved` unbinds the three events, removes and unparents the view, calls `Anchor.SetDespawn()`, re-sorts, then either finishes immediately or hides the view (OnHidden + finalize) and plays `CardRemove`. `FlashInvalid` starts the 0.6 s shake coroutine (curve evaluated over `SHAKE_DURATION`, displaced by `SHAKE_STRENGTH * curve * RectTransform.lossyScale.x` on the anchors' local x) and plays `CardInvalid`. `SelectCard` matches by `Card.Id`, toggles view/anchor selection, stores `SelectedCard` and plays `CardClick` unless skipped; `ResetCardSelection` clears all. Clicking vibrates and raises `OnCardClicked`.
- `UICardView`: `Setup` stores anchor/card, binds `anchor.OnPositionChanged`, spawns at `Anchor.GetPosition() + (0, -200 - 50*extraOffset, 0)`, initializes counters/background, clears selection and starts `HandleDelayedInitialization`; that iterator yields two frames then calls `ResetPosition` again. `InitializeBackground` chooses `m_AirBGSet` when `Roll < 1`, `m_RollBGSet` when `Air < 1`, else `m_BothBGSet`, then seeds target colors from `m_CardColor`/`m_InvalidColor`. `InitializeCounters` only shows/topples the Air/Roll groups when the value is `>= 1` (`TMP_Text.text = value.ToString()`). `HandleAnchorPositionChanged` resets `m_AnimStartPos`/`m_AnimTimer` and sets `m_AnimDuration = Clamp(distance/500, 0.01, 1)`; `UpdatePosition` stays idle under a `1e-10` squared distance, otherwise advances the timer and interpolates `Transform.position` from `m_AnimStartPos` to the anchor through `Anchor.MovementCurve`. `SetSelection` toggles `m_Background` (inverse) and `m_FrameSelected`. `SetPalette` copies `CardColor`/`CardInvalidColor` into the targets, recolors the three images and sets `m_Frame.color = CardFrameColor`. `HandleFlashingInvalidColor` drives a `sin(pi*timer/0.4)` blend from `m_TargetBGColor` to `m_TargetInvalidColor` and restores the background when done. `OnDestroy` is compiled as another `onClick.AddListener` (not `RemoveListener`) before `m_Binder.Unbind()` and `StopAllCoroutines()` — an original game quirk, reproduced faithfully.
- `UICardAnchor`: `Awake` caches `Transform.localPosition` into `m_LastPos` and resolves the `LayoutElement`. `Update` raises `OnPositionChanged` only when the local position moved by at least `1e-10` squared magnitude, then re-caches it. `ResetSelection`/`SetSelection` set `Offset.y` to `0`/`60` (`DESELECTED_OFFSET`/`SELECTED_OFFSET`) and raise the event; `SetDespawn` only writes `Offset.y = -120` (`DESPAWN_OFFSET`) with no event. `GetPosition` returns `Transform.position + Vector3.Scale(Offset, Transform.lossyScale)`. The ctor seeds `OnPositionChanged` and a linear `(0,0)-(1,1)` movement curve.
- `FadeAnimation`: `StartFadeInAnimation` returns early when `m_FadedIn`, stops any waiting fade-out coroutine, copies the default full/faded colors, and (when `GolfManager.Instance.Game` and its `LevelMgr` resolve) replaces them with the current `LevelData.GetPalette().BackgroundColor` plus an alpha-0 variant. It then shows `m_FullColor`, arms `m_IsFadingIn` and enables the image object. `StartFadeOutAnimation` just stores `StartCoroutine(StartFadeOutCoroutine(delay))`; that iterator waits `WaitForSeconds(delay)` once and calls `StartFadeOut`, which mirrors the same palette logic but starts on `m_FadedColor` and always re-activates the image. `FixedUpdate` advances each active fade with `m_Timer += Time.deltaTime` and `Color.Lerp` through `m_FadeInCurve`/`m_FadeOutCurve` clamped with `Mathf.Clamp01`; the fade-in branch snaps to `m_FadedColor` and deactivates the image at `m_Timer >= 1`, the fade-out branch snaps to `m_FullColor`.
- `Taptic`: every haptic entry point returns unless `tapticOn` (static, set to `true` in the cctor) and `!Application.isEditor`; they then forward to `AndroidTaptic`: `Warning`/`Failure`/`Success`/`Selection` as `HapticTypes.Warning`/`Failure`/`Success`/`Selection`, `Light`/`Medium`/`Heavy` as `LightImpact`/`MediumImpact`/`HeavyImpact`, `Vibrate` to `AndroidTaptic.Vibrate()` and `Default` to `Handheld.Vibrate()`. `iPhone6s` compares `SystemInfo.deviceModel` against the two literal slots (zeroed at rest, inferred `iPhone8,1`/`iPhone8,2`); no taptic entry point calls it.
- `AndroidTaptic`: the cctor seeds `LightDuration=20`, `MediumDuration=40`, `HeavyDuration=80`, amplitudes `40/120/255`, `_sdkVersion=-1`, then the pattern arrays (`_successPattern` `{0,20,20,80}` with `{0,40,0,255}`, `_warningPattern` `{0,80,20,40}` with `{0,255,0,120}`, `_failurePattern` `{0,40,20,40,20,80,20,20}` with `{0,120,0,120,0,255,0,40}`) and the Android bridge `AndroidJavaClass("com.unity3d.player.UnityPlayer")` -> `currentActivity` -> `getSystemService("vibrator")`. `Vibrate()` forwards `MediumDuration`; `AndroidVibrate(ms)` calls `"vibrate"` directly; the amplitude/waveform overloads use `VibrationEffect` only above SDK 25 (`createOneShot`/`createWaveform`) and otherwise fall back (`AndroidVibrate(ms)` or a plain pattern `"vibrate"`); `Haptic` is a jump-table switch where `Selection` and `LightImpact` share the light pair. `AndroidSDKVersion` parses three chars after `-` in `SystemInfo.operatingSystem`; `DefaultAmplitude` stays 0.
- `UIMenuOptionsPanel`: this APK build only ever creates the language, music, SFX, mute, vibration, battery, unlock-levels, reduced-motion, achievements, clear-data and debug LVL-test rows. `m_CategoryDisplay`, `m_ResolutionShuffle`, `m_WindowModeShuffle`, `m_ApplyChangesButton`, `m_VSyncButton`, `m_LoginButton` and `m_ExpoModeButton`/`m_ExpoClearAndPlayButton` are never instantiated (no call sites, no stores to those offsets), so `HandleResolutionChanged`/`HandleWindowModeChanged`/`HandleVSyncChanged`/`HandleApplyChangesRequested`/`HandleLoginRequested`/`HandleExpoModeToggled`/`HandleExpoClearAndPlay` are unreachable, but their bodies are reconstructed faithfully. `InitializeOptions` builds: language shuffle (`LANGUAGE_LABEL`/`LANGUAGE_BUTTON`) + `LANGUAGE_MESSAGE`, `SetShuffleState(..., LANGUAGE_ORDER.IndexOf(Language), Count-1)`; `CATEGORY_AUDIO`; music/SFX shuffles with `GetAudioButtonLabel` and `SetShuffleState(..., value, 100)`; `MUTE_LABEL` with `GetToggleButtonLabel(IsMute())`; `CATEGORY_ACCESSIBILITY`; pull-controls ternary label (`PULL_CONTROLS_LABEL`, keys for true/false are the two adjacent slots `0x342BCE8`/`0x342BCF8`, assignment inferred); `UNLOCK_LEVELS_LABEL`; `REDUCED_MOTION_ACCESSIBILITY`; `CATEGORY_OTHER`; achievements row only when `!PlatformManager.IsTablet`, with `SetInteractable(Social.localUser.authenticated)`; vibration/battery rows; `CLEAR_LABEL`; and the LVL-test row only when `IsDebugActive`. The ctor creates `OnClearSaveRequested` plus `m_QualityList = {Low,Medium,High}` and `m_WindowModesList = {ExclusiveFullScreen,FullScreenWindow,MaximizedWindow,Windowed}`. `Instantiate*` helpers build each row, bind its events through `m_Binder`, call `AdjustScrollRectPosition` and record `m_PrevCreatedSelectable = button.Button`. `HandleButtonClicked` plays `ESFXType.ButtonClick`; `HandleShuffleSelected` only plays `ButtonSelect`. `GetAudioButtonLabel` returns `value + "%"` with `isKey = false`; `GetToggleButtonLabel` maps the bool to the `ENABLED_BUTTON`/`DISABLED_BUTTON` localization keys (callers pass `isKey: true`). `HandleMusicValueChanged`/`HandleSFXValueChanged` clamp to `100`, unmute when the slider moves and the result is above zero, then call `CheckForMute`, which forces mute (`ForceMute(true)`, label = enabled) when either volume reached `0`.

### Ghidra pipeline

- `DumpDecomp.java <list.tsv> <outDir>` with `-scriptPath ...\tools\ghidra` on project `GolfPeaks`, `-process libil2cpp.so`, ~40 s per run.
- List TSV header: `rva<TAB>name<TAB>signature`; name from `method_rva.tsv` (`Class$$Method`) becomes the output filename.
- Helpers: `ReadConst.java`, `ReadStr.java`, `ReadClassMethods.java`, `Probe.java`.

### Recurring IL2CPP facts

- 3rd argument of an IL2CPP call is `MethodInfo*`, not a bool.
- Auto-property getters/setters are inlined; write to the public property, never the private field.
- `if (x != 0) { ... } else il2cpp_throw_nullref` is a compiler null check, not a source guard.
  A source guard exists only when the null path *skips* work (e.g. `m_Animator`, `m_RippleParticles`).
- `Il2CppClass.static_fields` = +0xB8; vtable base = klass+0x138, entry 16 bytes, index == dump.cs `Slot`.
- Cross-class field writes mean the field is public in the original: `AMoveAction.m_ToRoot`,
  `EnterMoveAction.m_SlowDownMovement` were widened to public for this reason.
- `Card` has only `.ctor(int id, int air, int roll)`; setter accessors are private.
- `Stack<T>.Clear()` needs a `!= null` guard (asm checks +0xB0).
- `PTR_DAT_*` delegate slots are empty in the `.so`; `.rela.dyn` `R_AARCH64_RELATIVE` supplies
  the addend. Resolve slot -> addend -> (if code) `method_rva.tsv`, else treat as class/metadata.
  `GameplayState` handler slots resolve this way (e.g. `0x342AD50` = `HandleLevelSelectRequested`).
- `AState(int id)` creates `OnStateEntered`, `OnStateLeft`, `ParentFSM`, `FSM` and sets `Id` in
  the ctor body; `AGameState(id)` has a field initializer `m_Binder = new AEventBinder()` and
  passes `id` to `base`. Do not pass `0`.
- Enum literals: `EGameStateID.Gameplay = 120`; the five play sub-states are
  `PlaySelect 121`, `PlayExecute 122`, `PlayForceUndo 123`, `PlayVictoryState 124`,
  `PlayMenuTransitionState 125` (their ctors previously all passed `MenuLevelSelect`).
- `GameplayState.HandleRestartRequested` compares `FSM.CurrentStateId != 124` (victory), then
  plays `ESFXType.Restart` and raises `OnRestartRequested`.
- `GolfManager` field initializers (ctor body): `OnDebugEnabled`, `OnDebugLevelUnlockEnabled`,
  `m_InitializedModules`, `m_Binder`. Do not leave them null.
- `GolfManager.Initialize`: `Debug.Log("Golf Manager Initialize " + IsInitialized)`, early-return
  if initialized, `LocalizationManager.Read("Assets/Resources/Localization")`, then
  `new GameObject("Platform").AddComponent<PlatformManager>()` (parented to self),
  `Vibrations`, `Save`, `Options(Save)`, `Achievements`, `License(Save)`; set `IsInitialized`.
- `GolfManager.IsHorizontal => PlatformManager.IsHorizontal` (static auto-property).
- `PlaySFX`/`StopSFX` are static and guard `Instance != null && Instance.Audio != null`.
- `ForceReinitialization` reloads `SceneManager.GetActiveScene().buildIndex` (not `default`).
- `SaveManager` ctor initializes `OnSaveLoaded`, `OnCloudSaveOpened`, `m_Binder`, sets
  `m_CloudSaveLoadedOnStart = false`, then calls `LoadLocalSaveData()` (settings file first,
  then `SaveData.ES3`). Both `ES3File`s are static.
- `SaveManager.Save<T>`: `m_SaveFile.Save<T>(key, value)`, `ES3.Save<T>(key, value, m_SaveFile.settings)`,
  `m_SaveFile.Sync()`. `SaveSetting<T>` does the same on `m_SettingsFile` but never calls `Sync()`.
- `Load`/`LoadSetting` gate on `ES3.KeyExists(key, file.settings)` and then use `ES3File.Load<T>`;
  the decompiler's `throw NullReferenceException` path is just a null check.
- `LastPlayedLevel` = `Load(LAST_PLAYED, string.Empty)` / `Save<object>(LAST_PLAYED, value)`;
  `IsLevelCompleted` = `Load(levelKey, -1) != -1`.
- `SetLevelCompleted(string, int)` keeps the best score: reject empty key and negative moves, then
  save only when unset or `moveCount < stored`. `GetLevelKey` = `string.Format("lev_{0}", data.GetDisplayName())`
  and returns empty for null data.
- `TryLoadSaveFile` falls back on exception: log `"Something is wrong with save manager"`, copy the
  file to `DateTime.Now.ToFileTime() + "-SaveData.ES3"`, `ES3.DeleteFile`, then recreate `ES3File`.
  The no-arg overload also sets `IsSaveLoaded` and invokes `OnSaveLoaded`.
- `Uninitialize` syncs both files then `m_Binder.Unbind()`; `ClearSaveData` calls `ES3.DeleteFile()`,
  `DeleteCloudSave()` and recreates `m_SaveFile`. `OpenCloudSave` is a genuinely empty body;
  `WriteCloudSave`/`DeleteCloudSave` only log for now (P4 stubs).
- `OptionsManager` is a plain class (not a `MonoBehaviour`), built by `GolfManager.Initialize` as
  `new OptionsManager(Save)`. All settings go through `SaveManager.LoadSetting<T>/SaveSetting<T>`
  (i.e. the separate `SaveSettings.ES3` file), keys `opt_language`/`opt_musicvolume`/`opt_sfxvolume`/
  `opt_vibration`/`opt_pull_controls`/`opt_battery`/`opt_vsync`/`opt_expo`/`opt_unlock_all` and
  `setting_resolution`/`setting_window_mode`/`setting_mute`.
- Defaults: `Language` = `LocalizationCodes.GetCodeForLanguage(Application.systemLanguage)`,
  `MusicVolume`/`SFXVolume` = 70 (default volume text is `value + "%"`), all boolean settings false.
  `DEBUG_ExpoMode` is a genuinely empty pair (`get` returns `false`, `set` does nothing).
- `MuteSound(bool mute, bool loadValues = true)`: saves the mute flag, and on mute stores
  `[MusicVolume, SFXVolume]` under `mute` then sets both to 0; on unmute it restores that list
  (default `[50, 50]`) unless `loadValues` is false. `ForceMute` only writes the flag; `IsMute`
  reads it.
- `UpdateVibrations` calls `GolfManager.Instance.Vibrations.TurnOn/OffVibrations`;
  `UpdateMusicVolume`/`UpdateSFXVolume` call `GolfManager.Instance.Audio.Update*Volume()` when present.
  `UpdateBatterySaver` sets `Application.targetFrameRate` to 30, else `min(refreshRate, 120)`.
- `AvailableResolutions` caches `Screen.resolutions` filtered to the current refresh rate, deduped by
  width/height, with the current resolution guaranteed present. The cache is rebuilt when it is null
  **or empty**; the refresh-rate test is `Math.Abs(double) < 0.0001` on `RefreshRate.value`
  (`fabd` against the double at file offset `0x859F68`, not a `Mathf` float compare), `Screen.resolutions`
  is re-read on every access (no array local), the width/height dedupe pass runs only when the
  first pass added nothing, and `Screen.currentResolution` is appended only when the list is still
  empty (there is no `List.Contains` guard). `Resolution` is a `"WxH"` string (`Res2Str`/`Str2Res`)
  defaulting to `BiggestResolution`; `WindowMode` is an `int` cached in `m_DirtyWindowMode`
  (sentinel `-1` = not loaded, tested with `==`). `Str2Res` splits on `'x'` with
  `String.Split(char, StringSplitOptions.None)`, uses `Convert.ToInt32` (correct, `0x2AA24F4`),
  copies `Screen.currentResolution.refreshRateRatio`, and when the rebuilt resolution is not in
  `AvailableResolutions` copies the refresh ratio of `AvailableResolutions[Count - 1]` with no
  `Count > 0` guard (an empty list would throw, matching the shipped build). The window-mode labels
  are localization keys `window_mode_exclusivefullscreen`/`window_mode_borderless`/
  `window_mode_maximized_window`/`window_mode_windowed` (from `loc_All.txt`).
- `ApplyChanges` saves resolution + window mode, applies `Screen.SetResolution` /
  `Screen.fullScreenMode`, then clears `m_DirtyVisuals`. The ctor also pins
  `QualitySettings.vSyncCount = 0`. `UpdateWindowMode` first loads
  `GolfManager.Instance.Platform` (field `0x58`) and discards it, then tail-calls
  `Screen.set_fullScreenMode(0x302CF84)` with `(FullScreenMode)WindowMode`; `UpdateResolution`
  decompiles `Str2Res(Resolution)` and `WindowMode` before calling
  `Screen.SetResolution(w, h, (FullScreenMode)mode)` (`0x302D100`).
- `OptionsManager` field offset layout: `m_Save` 0x10, `m_DirtyVisuals` 0x18,
  `m_AvailableResolutions` 0x20, `m_DirtyResolution` 0x28, `m_DirtyWindowMode` 0x30,
  `m_WindowsModesDictionary` 0x38 (`Dictionary<FullScreenMode, string>`, four keys 0-3 added in
  the ctor). `MuteSound` stores and reads its saved pair as `List<int>`
  (`SaveSetting<List<int>>` `0x199F…` at cell `0x342B690`, `LoadSetting<List<int>>` at
  `0x342B688`), not `object` + `as List<int>`: the asm passes the `List<int>` class/method-info
  pair and never emits an `isinst`, and its `None` cell differs from the `object` instantiations
  used by `Language`/`Resolution`.
- IL2CPP emits a distinct generic-method metadata cell per `T` even when the code body is shared,
  so literal-cell equality identifies `T`: the `RESOLUTION` and `LANGUAGE` save calls share cell
  `0x342B5A8`, while the `MUTE` pair uses `0x342B688`/`0x342B690` with the `List<int>` klass at
  `0x342B668`/`0x342B680`. Literal cells in this class: `0x342B5A0` `opt_language`,
  `0x342B5B8` `opt_musicvolume`, `0x342B5D0` `opt_sfxvolume`, `0x342B5E0` `opt_vibration`,
  `0x342B5F0` `opt_pull_controls`, `0x342B5F8` `opt_battery`, `0x342B600` `opt_vsync`,
  `0x342B608` `opt_unlock_all`, `0x342B648` `setting_resolution`, `0x342B650` `setting_window_mode`,
  `0x342B660` `setting_mute`, `0x342B698` `mute`, `0x342B6A0` `reduce_motion_accessibility`,
  `0x342B638` `"{0}x{1}"`, `0x342B5C8` `"%"`.
- `PlatformManager` is the Android-target build's platform layer: `IsMobile => true`,
  `IsDesktop => false`, `IsSteamDeck => false`, `IsEditorOrNotMobile => Application.isEditor`,
  `IsDevelopmentBuildOrEditor => Debug.isDebugBuild || Application.isEditor`.
  `IsTablet`/`CheckHorizontal` are both `DeviceDiagonalSizeInInches() >= 7.5f`, where the diagonal
  uses `Screen.dpi` (fallback **72** when zero, the float at `0x42900000`) and
  `Mathf.Sqrt((w/dpi)² + (h/dpi)²)`; `WidescreenPhoneCheck` is
  `Screen.width / Screen.height < 1` (`sdiv` then `cset lt`).
- `InitializeScreen` stores that diagonal test in the static `IsHorizontal` and picks
  `Portrait` when small, otherwise `LandscapeRight` then `AutoRotation` with portrait autorotate
  disabled. `HandleInitialization` calls `InitializeScreen()` then `InitializeAndroid()` unless
  `Application.isEditor`; `HandleUninitialization`/`Update` are the same editor guard around the
  empty `UninitializeAndroid`/`UpdateAndroid` (the shipped build inlined those empties, leaving only
  the `get_isEditor` call). `InitializeAndroid` is `PlayGamesPlatform.Activate()` +
  `PlayGamesPlatform.Instance.Authenticate(<InitializeAndroid>b__33_0)`: on
  `status != SignInStatus.Success` it logs `"Cloud initialization - Failure..." + status.ToString()`
  and sets `CloudSaveManager.LoadFinished = true`, otherwise logs
  `"Cloud initialization - Success!"` and, when `!IsHorizontal`, starts
  `((AndroidCloudSaveManager)CloudSaveManager).RequestSaveMultipleTimes()` as a coroutine. The two
  log strings are the adjacent literals at `0x34FD018`/`0x34FD010`; which cell binds which is not
  resolvable from the stripped `.so`, so the assignment follows their meaning. The Steam/iOS paths
  are compiled-out empties.
  Ctor sets `CloudSaveManager = new AndroidCloudSaveManager()`.
- `InitManager` (intro scene) runs `GolfManager.Instance.Initialize()`, then polls
  `GolfManager.Instance.Platform.CloudSaveManager.LoadFinished` every 1 s, retrying at most
  `GAME_SERVICE_INIT_ATTEMPTS = 5` times through `StartCoroutine(DelayedServiceInitCheck())`.
  Afterwards it routes: an unloaded save (`Save != null && !Save.IsSaveLoaded`) starts a new game,
  otherwise the menu. Both paths subscribe to `SceneManager.sceneLoaded`, filter on
  `scene.name` (`"game"` / `"menu"`), unsubscribe, then call
  `GolfManager.Instance.Game.Flow.LoadLevel(m_StartupLevel, false, true)` or
  `GolfManager.Instance.Menu.Flow.HandleTransitionFromGame(null)`. Modules are reached through
  `GolfManager`'s `Game`/`Menu` scene managers, not static `Instance` members.
- `GameFlow` is a three-state FSM (`LoadState` → `GameplayState` → `UnloadState`).
  `LoadLevel` unloads first when already playing, forwards `(data, isRestarting, isFromMain)` to
  `LoadState.SetLevelData`, binds `OnLoadFinished`, and transitions. `HandleLoadFinished` rebinds
  the six `GameplayState` requests (`OnRestartRequested` → `ReloadLevel`, next level, level
  request, next world, level select, credits), enters gameplay, then fires `OnLoadFinished`.
  `UnloadLevel` unbinds those, sets `UnloadState.SetReloading`, and `HandleUnloadFinished` calls
  `FSM.Reset()` + `OnUnloadFinished`. Level chaining reads
  `GolfManager.Instance.Game.LevelMgr` (`GetNextLevel`, `CurrentLevel.Data.ParentWorld` →
  `GetNextWorld` → `Levels[0]`); level select loads `"menu"` then
  `MenuFlow.HandleTransitionFromGame(m_LevelData)`; credits calls `Uninitialize()` and loads
  `"credits"`.
- `MenuFlow` mirrors that with five menu states. `InitializeStates` binds the four
  `MenuUIManager.CurrentPanel` events and, when the panel is a `UIMainMenuHorizontalPanel`, its
  `OnAchievementMenuRequested`/`OnQuitRequested` (`AchievementManager.ShowUI` via
  `GolfManager.Instance.Achievements`). `ShowLevelSelect`/`ShowOptions` swap the state binder;
  other-games and quit-confirm close callbacks return to options when
  `FSM.CurrentStateId == (int)EGameStateID.MenuOptions`, otherwise level select. Transitions use
  `MenuGameTransitionState` (`SetShow`, `SetPanelColor`, `OnFinished`), hide/show the level-select
  and options panels through `SetShouldHidePanel`, then load `"game"`/`"credits"` and call
  `GameFlow.LoadLevel(TargetLevel, false, true)`.
  `MenuFlow` fields: `OnQuitRequested` `0x40`, `m_GameTransitionState` `0x48`,
  `m_LevelSelectState` `0x50`, `m_OptionsState` `0x58`, `m_OtherGamesState` `0x60`,
  `m_QuitConfirmState` `0x68`, `<TargetLevel>` `0x70`, `m_StateBinder` `0x78`; the inherited
  `m_Binder` sits at `0x28` and `FSM` at `0x38`, which is why `HandleTransitionTo*Finished`
  unbinds `0x28` before `0x78`. Both `OnQuitRequested` and `m_StateBinder` are created by the
  explicit `.ctor` (`0x15D6C1C`), so the class has no field initializers in IL. `ShowTransition`
  (3-arg) folds `MenuGameTransitionState.SetPanelColor` (`0x15D6914`) into
  `m_GameTransitionState.m_Panel.SetColor(col)` (`UITransitionPanel.SetColor` `0x15FC2AC`).
  `HandleGameSceneLoaded` compares with `String.op_Equality` (`0x289CB20`).
  Approximations: the credits/achievements menu shortcuts read `act_LB`/`act_RB` and
  `act_Settings`/`act_Select` (literal strings are metadata-only, inferred; cells
  `0x342AEC8`/`0x342AD98` and `0x342AED0`/`0x342AED8` cannot be bound to the blob text), and
  credit transitions use `Color.black`.
- `CameraController` picks its `LevelCameraData` by orientation (`GolfManager.Instance.IsHorizontal`
  -> `HorizontalCameraData`, else `PlatformManager.WidescreenPhoneCheck` -> `VerticalIPXCameraData`, else
  `VerticalCameraData`) and applies `Offset.x` to the intro/outro vcams, `InitialGameCameraPos
  + Offset` to the game vcam, `Zoom` on top of the 6/5 default orthographic size, and
  `IntroOffset` on top of `DEFAULT_INTRO_Y_POS` (13). Cameras are zoomed through
  `m_Lens.OrthographicSize`; fading is `FadeAnimation.StartFadeInAnimation` /
  `StartFadeOutAnimation(0f)`. Backdrop colour lerps at `0.03` per fixed step unless the colour
  already equals the target (Unity `Color` equality epsilon `1e-10`), and confetti uses the
  `EmissionModule.enabled` flag with `Play()` when it was stopped. `Awake` also hides the
  thumbnail camera and forces `PostProcessLayer.Antialiasing.None`. `GolfManager.get_IsHorizontal`
  (`0x15CC930`) is an instance property whose body is exactly `return PlatformManager.IsHorizontal;`,
  so IL2CPP emits the singleton call followed by the inlined static read; `SetCameraIntro` caches
  it in a local (three uses, one load). Field map: `m_Camera` `0x38`, `m_ThumbnailCamera` `0x40`,
  `m_PostLayer` `0x48`, `m_IntroVCamera` `0x50`, `m_GameVCamera` `0x58`, `m_OutroVCamera` `0x60`,
  `m_WorldEndConfetti` `0x68`, `m_WorldEndStreakConfetti` `0x70`, `m_FadeAnimation` `0x78`,
  `<InitialGameCameraPos>` `0x80`, `m_TargetBackgroundColor` `0x8C`, `m_CurrentBackgroundColor` `0x9C`,
  `m_IntroCoroutine` `0xB0`; `FadeAnimation` stores its own fade coroutine at `+0xC0`, which is why
  `StartFadeOutAnimation(0f)` looks like an out-of-line store there.

- `LicenseManager` is the Android LVL flow. The ctor creates `OnProcessingFinished`, sets the three
  URL/file fields to `string.Empty`, keeps `save`, then tail-calls `HandleLicenseCheck`; that method
  returns early unless `new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetRawClass() != IntPtr.Zero`,
  and otherwise resolves `currentActivity`, `getPackageName`, a `System.Random().Next()` nonce,
  `ServiceBinder` + `checkLicense(nonce, new AndroidJavaRunnable(Process))`.
- `Process` sets `m_LVL_Received`, then (in this order) null `m_LVLCheck` -> invalid; reads
  `Get<int>("responseCode")` / `Get<string>("data")` / `Get<string>("signature")`, clears `m_LVLCheck`,
  stores `responseCode.ToString()`, and rejects negative codes or empty data/signature. It then
  UTF8-encodes the data, Base64-decodes the signature, `ImportParameters(PUBLIC_KEY)`,
  `new SHA1Managed().ComputeHash(bytes)`, and `VerifyHash(hash, CryptoConfig.MapNameToOID("SHA1"), sig)`.
  On success it splits the payload at the first `':'` into `text` + `extraData`, `text.Split('|')`,
  compares `parts[0].CompareTo(responseCode.ToString())`, fills the `_Received` fields (timestamp via
  `new DateTime(ConvertEpochSecondsToTicks(...)).ToLocalTime()`), then `ParseExtraData` +
  `HandleProcessingSuccessful`.
- `ConvertEpochSecondsToTicks` clamps `Math.Max(secs, 0)` then `Math.Min(..., (DateTime.MaxValue.Ticks -
  epoch.Ticks) / 10000)` and returns `epoch.Ticks + clamped * 10000` (epoch = `1970-01-01 00:00:00Z`).
- `ParseExtraData` bails on empty extras, then every one of the 11 fields is a **ternary**, not a
  guard: `m_X = dictionary.ContainsKey(K) ? <convert> : <default>` with defaults `0` (ints),
  `DateTime.MinValue` (VT/GT/UT), `string.Empty` (FILE_URL1/2, LU) and `null` (FILE_NAME1/2).
- `DecodeExtras` is `internal static`: outer `while (num <= query.Length)`, inner scan to `'='` then
  `'&'`, `-1` sentinel when the scan hits the end, `num4 = (flag && query[num]=='?') ? num+1 : num`,
  `key == null` when no `'='` was seen, `WWW.UnEscapeURL` on both halves, `break` on the `-1`
  sentinel, and `flag` cleared after the first pair.
- `ShowPaywall` nests `using` blocks: `Uri` class -> `CallStatic<AndroidJavaObject>("parse", url)` ->
  `new AndroidJavaObject("android.content.Intent", VIEW, uri)` -> `Call<AndroidJavaObject>("setPackage",
  "com.android.vending")` -> `m_Activity.Call("startActivity", intent)`.
- `ToString` is a debug dump: it returns early when `m_LVLCheck == null && !m_LVL_Received`, prints the
  "Requesting" block (returning at `m_LVLCheck != null` or `!m_LVL_Received`), then the "Received"
  block, truncating the three URL fields with `Substring(0, Math.Min(len, 50))` + `"..."` and boxing
  the `DateTime`s through `Append(object)`.
- LVL literal note: `"lic_validity"`, `"lic_graceperiod"`, `"AQAB"`, the RSA modulus, the
  `"com.unity3d.plugin.lvl.ServiceBinder"`/`"getPackageName"`/`"signature"`/`"data"`/`"currentActivity"`
  strings and all extras keys (`VT`/`GT`/`GR`/`UT`/`LU`/`FILE_*`) were recovered from
  `stringliteral.json`. Slot -> literal mapping is provably unavailable (zeroed non-relocated usage table),
  so these remain inferred and were chosen from semantics: `"responseCode"`/`"checkLicense"`, the
  `parts[0]` mismatch message, the ToString label padding and the nonce `"X8"` format are best guesses.
- IL2CPP notes for this class: `Call<T>` (`0x168E07C`) is one shared instantiation for reference types,
  `Get<int>` = `0x168FE30` / `Get<string>` = `0x168FE70`, a no-arg `params object[]` argument is
  `EmptyArray<object>` (`0x3429F38`), `Int32.ToString()` = `0x2ACEE34` vs `Int32.ToString(string)` =
  `0x2ACEEC8`, and the cctor writes `RSAParameters` as `Exponent` (offset 0, `"AQAB"`) then `Modulus`
  (offset 8) with the remaining six pointers zeroed.

- `GKNativeExtensions` is an **iOS-only Game Center plugin reached through `[MonoPInvokeCallback]`
  native callbacks**. It declares **no `extern`/`DllImport`**: every public method only stores the
  managed callback in a static field, sets its own `isRunning*` flag and returns, and the marshalled
  buffer it allocates with `Marshal.AllocHGlobal` is never handed to native code nor freed. Nothing in
  the rebuild tree calls it, so it is dead code on Android — the reconstructed bodies are still the
  faithful ones.
- In-flight guard pattern (each method): `if (isRunning<Op>) { callback(<failure>); return; }` then store
  the callback, raise the flag; the matching `[MonoPInvokeCallback]` clears the flag and invokes it.
  `<failure>` is `null` for the array/object callbacks and `false` for the `Action<bool>` ones.
  `GKInit` is guarded by `isInited` instead and also installs `modifiedCallback`; on the re-init path it
  calls `conflictCallback(null)`.
- The two array callbacks (`fetchSavesCompleteCalled`, `conflictCallbackCalled`) share a body: log the
  count, allocate `new SavedGameDataGameCenter[length]` (**`uint` loop counter**, array index `uint`),
  then walk the raw pointer with `PtrToStructure` and advance it by
  `new IntPtr(games.ToInt64() + Marshal.SizeOf(typeof(SavedGameDataGameCenter)))`. Only the fetch
  variant clears `isRunningFetchGames`.
- `SavedGameDataGameCenter` is a **reference type** (`[Serializable]`, `[StructLayout(Sequential)]:
  `string deviceName`, `string name`, `double modificationDate`), which is why the callbacks use
  `Marshal.PtrToStructure(ptr, typeof(...))` + a cast, `saveCallback(null)` compiles, and `GKLoadGame`
  can call the generic `Marshal.SizeOf<T>(T)` overload — that overload derives the layout from the
  runtime type of its argument, so the address of the type handle is passed as the method info.
- `saveCompleteCalled` additionally accepts a `null` save pointer (`savePtr == IntPtr.Zero` compares via
  `IntPtr.op_Equality`) and forwards `null`; `modifiedCallbackCalled` has no such branch but logs the
  shared "no callback registered" message when its callback is missing. `saveCompleteCalled` clears the
  flag *before* the null-callback test.
- `GKResolveConflicts` ignores its `saveArray` argument, logs `sgData.Length` boxed into
  `Debug.Log(object)`, allocates `SizeOf(...) * length` (left operand first) and writes each element with
  the generic `StructureToPtr` while advancing a `long` cursor; `GKSaveGame` ignores `data` and only logs
  its name; `GKDeleteGame` ignores the game name entirely.
- Literal note: the three `Debug.Log` prefixes live in slots `0x3429FA0` (both array callbacks, appended
  with `length.ToString()`), `0x3429FC8` (both missing-callback paths) and `0x3429FD8` (`GKSaveGame` +
  `savedGameName`). Contextual candidates in the sorted literal blob are `"Save Length: "`,
  `"Save complete called but there's no callback registered yet."` and `"SaveName: "`; the shared
  message is confirmed by its game-specific wording, the other two remain best guesses.

- `APoolable.Create` is only `m_ParentPool = pool; HandleCreation();` (tail virtual call). `Spawn` =
  virtual `HandleSpawn` (slot 0x188) + `IsSpawned = true`; `PoolDespawn` = virtual `HandleDespawn`
  (slot 0x198) + `IsSpawned = false`; `Despawn` = `m_ParentPool.Despawn(this)`; `Update` runs the
  virtual `HandleUpdate` (slot 0x1A8) only while `IsSpawned`. Slots below 0x1A8 on this hierarchy are
  `APoolable`'s own: 0x178 `HandleCreation`, 0x188 `HandleSpawn`, 0x198 `HandleDespawn`, 0x1A8
  `HandleUpdate`.
- `AComponentPool` keeps `m_ActiveObjects` as a **`HashSet<APoolable>`** (0x38) and
  `m_InactiveObjects` as a **`Stack<APoolable>`** (0x40); the ctor initializes `m_InitialCount = 4`
  then both collections, so they are field initializers in that declaration order (the
  `IsInitialized` auto-property must be declared before them to keep the backing field at 0x35).
  `Initialize(template, initialCount, spawnAtRootLevel)` **ignores `initialCount` entirely** (the
  binary never stores it) and just parents the template, stores the root-level flag and calls the
  parameterless `Initialize()`, which bails unless `m_Template != null && !IsInitialized`, hides the
  template, runs `Create()` `m_InitialCount` times and sets `IsInitialized`.
- `Spawn` creates a spare when the stack is empty (`Count <= 0`), returns `null` if it is still empty
  (`< 1`), then `Pop` -> `Spawn()` -> `HashSet.Add` -> `SetActive(true)` -> `Transform.parent = null`
  when `m_SpawnAtRootLevel`. `Despawn` bails unless the set contains the object, then removes it,
  deactivates it, `PoolDespawn()`, `Stack.Push` and re-parents to the pool `Transform` when the flag
  is set. `ForceDespawnAll` is a `foreach` over the set (HashSet enumerator, try/finally Dispose) that
  skips Unity-null entries, deactivates + `PoolDespawn` + pushes each, then `Clear()`s the set.
  `Create` = `Instantiate(m_Template, Transform)` (generic `Object.Instantiate<T>`), deactivate,
  `aPoolable.Create(this)` (the pool cannot touch the private `m_ParentPool` directly), `Stack.Push`.
- `AComponentPoolFactory.Create` = `new GameObject()`, rename to `template.gameObject.name + " Pool"`,
  `AddComponent<AComponentPool>()` (generic shared `GameObject.AddComponent<object>`), then
  `Initialize(template, initialCount, spawnAtRootLevel)`. Note the binary passes an unset register for
  `initialCount` because `Initialize` ignores it; the literal after the template name is not
  recoverable, `" Pool"` is a guess. Unity property setters (`Transform.parent`) and methods
  (`Transform.SetParent`) both appear in this cluster — check the call site address (`0x3056370`
  = `set_parent`, `0x30564C0` = `SetParent(Transform)`) instead of assuming.

- `LS*Ext` extension helpers use one property read per replaced component, so the six
  `LSTransformExt`/`LSRectTransformExt` setters and the four `LSImageExt` setters each call the getter
  two or three times (`new Vector3(x, t.localPosition.y, t.localPosition.z)` etc.); the `a` channel of
  `Color` survives from the last `Image.color` read. `LSParticleExt.SetStartColor` is
  `main.startColor = col` through `MainModule.set_startColor` + `MinMaxGradient.op_Implicit(Color)`
  (and mutates only the struct copy). `LSStringExt` uses `IndexOf`/`LastIndexOf` + two `Substring`s +
  3-arg `String.Concat`. `LSVectorExt.NormalizeValues` is `new Vector2Int(Math.Sign(v.x), Math.Sign(v.y))`
  (inlined `Math.Sign`), `SwapValues` is `new Vector2Int(v.y, v.x)`. `LSIListExt.Shuffle` draws a byte
  from `RNGCryptoServiceProvider.GetBytes` (not `System.Random`; `0x28B9A68`), rejects with
  `255 / i * i <= b`, then swaps `list[num % i]` with `list[i - 1]` for `i = Count..2`;
  `GetRandom` is `list[UnityEngine.Random.Range(0, list.Count)]`. `LSQueueExt.Enqueue` is an indexed
  `for` loop over `list.Count`.

- Credits cluster: `CreditsData.GetAllCredits` appends the virtual `GetCredits()` of fields
  `0x18`..`0x70` (developers/music/sound/tools/additional production/additional art/promo art/
  localization/testers/special/cats/assets) into one `StringBuilder`; `AndYou` (`0x78`) is never
  appended. All three `GetCredits` overrides share one shape: `list = Credits`, optional
  `Credits.OrderBy(x => x.Name).ToList()` (cached `<>9__N_0` lambda reading
  `CreditsEntry.Name` at `+0x10`), then `new StringBuilder()` + indexed `for` with a
  `null`-skip (`cbz -> loop increment`). `CreditsSection` writes `AppendLine(Name)`;
  `LocalizationCreditsSection` writes `Name`, then `AppendLine()` when `LanguageKey` is empty,
  else `string value = string.Empty` (String statics `0x3427250` field 0), 
  `LocalizationManager.GetLanguage(LanguageKey)` (`0x15E3BB4`), `Dictionary<string,string>.TryGetValue
  ("language_name_en", out value)` (shared generic `0x1DAEAAC`; key literal read with the
  *double* `ldr` used by string-literal cells), and
  `AppendFormat(" - {0}{1}{2}\n", "<i>", value, "</i>")` — the newline is inside that format
  (no `AppendLine` on this path). `AssetsCreditsSection` writes `"<line-height=50%>"` + `Name`,
  then when `AssetLink` is non-empty
  `AppendFormat("{0}{1}{2}{3}{4}", "<size=70%>", "<i>", AssetLink, "</i>", "</size>")`
  (params array = `newarr` + 5 write-barrier element stores), then `AppendLine("</line-height>")`.
  `<i>`/`</i>` cells (`0x342A988`/`0x342A980`) are shared by both sections because
  `CreditsData.ITALICS_START`/`ITALICS_END` are public consts; `AssetsCreditsSection`'s own
  `LINE_HEIGHT_*`/`SIZE_*` consts are private, so they appear as separate cells. 
  `UIMenuMainPanel.ResizeAfterReparenting` = `RectTransform r = Transform as RectTransform;`
  (`0x16166AC` + klass compare/`csel`), then if non-null `r.localPosition = Vector3.zero`
  (Vector3 static field 0 = `zeroVector`) and `r.sizeDelta = Vector2.zero` (Vector2 static
  field 0 = `zeroVector`; tail call to `0x30550CC`).

- Grid/singleton/block-renderer/RSA batch: `GridTools` is a single core
  `GetLocalPosition(x, y, size, cellSize, cellOffset)` —
  `new Vector3(cellSize.x*x + cellOffset.x*(x+1) - (size.x-cellSize.x)*0.5f,
  (size.y-cellSize.y)*0.5f - (cellSize.y*y + cellOffset.y*(y+1)), 0f)` — with the other three
  overloads forwarding `(cellSize,cellSize)`/`Vector2.zero`, and
  `GetGridSize = (count*cellSize + (count+1)*cellOffset)` per axis. `APair<T0,T1>..ctor` is
  `stp w1,w2,[x0]`. `ASingleton<T>.Instance` reads the per-instantiation `m_Instance`
  (rgctx `+0x10` static field), compares it with `Object.op_Equality(x, null)`, assigns
  `Object.FindObjectOfType<T>()` (`0x197BC6C`) when null, and returns it. Renderers set
  `m_Block` (`0x28`) then call the base `FindReferences()` (`0x15C955C`, must be `protected`:
  both subclasses call it); `TintSpriteBlockRenderer` guards `m_Renderer != null` and writes
  `m_Renderer.color * block.PaletteData.TopColorLow` (palette field `0x1C`), while
  `AdditionalColorSpriteBlockRenderer` writes `m_Block.GetAdditionalColor()` unguarded
  (`SpriteRenderer.set_color` `0x3057508`). `RSA.SimpleParseASN1` is verbatim the Unity
  "GooglePlayLicenseVerification" helper: `Convert.FromBase64String`,
  `Type.GetType("Mono.Security.ASN1")`, `GetConstructor(new[]{typeof(byte[])})`,
  `GetProperty("Value")`/`GetProperty("Item")`, `Item.GetValue(asn, new object[]{1})`,
  strip the BIT STRING's first byte with `Array.Copy`, re-invoke the ctor on the inner
  SEQUENCE, then `Item[0]`/`Item[1]` → `Value` → `modulus`/`exponent`.

- Mesh-renderer/scroller batch (45): `AMeshBlockRenderer.Initialize` is `m_Block = block;
  FindReferences();` then `if (m_Material == null) { m_Material = new Material(m_Renderer.material);
  m_Renderer.material = m_Material; }` (`Renderer.get_material` `0x30305D0`,
  `Material..ctor(Material)` `0x3030BDC`, `Renderer.set_material` `0x303060C`, material type cell
  `0x34260E20`); `FindReferences` is `if (m_Renderer == null) m_Renderer =
  GetComponent<MeshRenderer>();` (klass cell `0x342A628`), and `OnValidate` is a 4-byte
  `FindReferences()` tail. `TintMeshBlockRenderer.Initialize` calls `base.Initialize(block)`, then
  inside `if (m_Material != null)` it sets `_TopColorLow`/`_TopColorHigh`/`_SideColor` from
  `block.PaletteData` (getter `0x15C83D4` re-invoked per color; palette fields `0x1C`/`0x2C`/`0x3C`)
  and `_FogColor` from `block.Level.Data.GetPalette().BackgroundColor` (`Level` backing field
  `0x80`, `Level.<Data>` `0x30`, `LevelData.GetPalette` `0x15CCDB0`, `WorldPaletteData.BackgroundColor`
  `0x18`) behind an explicit `if (palette != null)` because `WorldPaletteData` is a
  `ScriptableObject` (`Object.op_Inequality`). Note `ABlock.Data` is a **struct** value inlined at
  `0x40` (0x18 bytes; `get_Data` returns it through sret `x8` as `q0`=`0x40..0x4F` + `x9`=`0x50`),
  so `get_X`/`get_Y` are plain `[+0x40]`/`[+0x44]` loads - this supersedes the older note that put
  the palette fields at `0x18`/`0x20`. `BlockMesh.Initialize(ABlock, Level)` and `Uninitialize()` are
  plain indexed `for` loops over `m_Renderers` that `op_Inequality(x, null)`-guard each element and
  call virtual slots 4/5 (the `Level` argument is unused). `SpriteScroller` ctor defaults are
  `m_ScrollSpeed = Vector2.one`, `m_TilingModX/Y = 2f`, `m_SinMod = Vector2.one`,
  `m_AllowRotation = true` (`movi v1.2s,#0x40,lsl #24` is 2.0f; cs9's `m_TilingModX = 64f` is a
  misdecode). `Initialize` clones `m_Renderer.material` into `m_Material`, writes
  `mainTextureScale = (1/modX, 1/modY)` and
  `mainTextureOffset = (X % modX / modX, -(Y % modY) / modY)`, then when `!m_AllowRotation` writes
  `transform.rotation = Quaternion.Euler(new Vector3(transform.eulerAngles.x, 0f,
  transform.eulerAngles.z))` (x and z come from two separate `eulerAngles` reads;
  `Quaternion.Internal_FromEulerRad` inlined with the `0.017453292` xyz-to-radian factor).
  `UpdateScroll` scrolls by `Time.deltaTime * m_ScrollSpeed.[xy] * m_TilingMod[XY]` and, under
  `m_UseSineMovement`, multiplies the axes by `(sin(Time.time*m_SinMod.x)+1)*0.5` and
  `(1-sin(Time.time*m_SinMod.y)+1)*0.5`. `FindReferences`/`UpdateScroll` must be `protected`
  (dump.cs says `private`, but `AnimatedSpriteScroller` calls both directly).
  `AnimatedSpriteScroller` ctor is `m_FrameDuration = 1f/12f; m_AnimationDuration = 1f` (one 8-byte
  constant at `0x85A4B8`), `Awake` is `FindReferences(); m_AnimationDuration = m_FrameDuration *
  m_AnimationFrames.Count + 1f;`, `Update` is `UpdateScroll(); UpdateAnimation();`, and
  `UpdateAnimation` snapshots `Mathf.FloorToInt(timer/frameDuration)`, advances and wraps
  (`timer += Time.deltaTime; if (timer > duration) timer -= duration;`), then only assigns
  `m_Material.mainTexture = m_AnimationFrames[index]` when the index changed and is `< Count`.
  PLT plumbing worth reusing: external libc imports are `adrp x16,#0x3471000; ldr x17,[x16,#off]`
  stubs whose GOT slot names come from `.rela.plt` (pyelftools) - `0x3471380 memcpy`,
  `0x34713A8 atan2f`, `0x34713B0 fmodf` (`0x32767C0`), `0x34713B8 sinf` (`0x32767D0`),
  `0x34713C8 powf`, `0x34713D0 cosf` - so a float `%` shows up as a `fmodf` PLT call.

- Batch 46/47 (sprite + decal renderers): `m_Block.Data.Direction` compiles to `[ABlock+0x50]` (the `BlockData`
  struct sits inline at `ABlock+0x40`: `X` 0x40, `Y` 0x44, `Type` 0x48, `Elevation` 0x4C, `Direction` 0x50,
  `Additional` 0x54), so read directions through `Data`. `ASpriteBlockRenderer.FindReferences` guards
  `m_Renderer == null` (`Object.op_Equality`) and assigns `GetComponent<SpriteRenderer>()`.
  `RandomSpriteBlockRenderer.Initialize` picks `((int)block.Data.Direction & ~1) == (int)EDirection.SE &&
  m_UseDirectionOverride ? m_SouthSpriteList : m_SpriteList`, bails when `Count < 1`, takes
  `list[Random.Range(0, list.Count)]`, and applies `m_RandomXFlip`/`m_RandomYFlip` as
  `Random.Range(0f, 1f) > 0.5f`. `DirectionalSpriteBlockRenderer.Initialize` returns unless
  `m_UseDirectionOverride`, then switches `Data.Direction` onto `m_NWSprite`/`m_NESprite`/`m_SESprite`/`m_SWSprite`
  through `SetSpriteData(BlockSpriteData)` (sprite/flipX/flipY; the 4-entry jump table at `0x893271` is
  readable: `[0,5,7,9]`, an identity mapping). `DecalBlockRenderer` ctor is `m_DecalCount = 4` +
  `m_SpawnedDecals = new List<BillboardDecal>()`; `SpawnDecal` bails on `if (!(m_DecalPrefab != null)) return;`
  (only `op_Inequality` appears), then a `do/while` retrying up to `POSITION_SEARCH_THRESHOLD = 5` times with
  `x/z = Random.Range(-(0.5f - SIZE_MARGIN), 0.5f - SIZE_MARGIN)` (`SIZE_MARGIN = 0.1f`),
  `y = IsSloped ? -(Mathf.Clamp01((x + 0.4f) / 0.8f) * 0.4f) : 0f`, rejecting a position when any
  `Vector3.Distance(pos, decal.Transform.localPosition) < MIN_DECAL_OFFSET` (`0.2f`); on success
  `Object.Instantiate(m_DecalPrefab, base.Transform)`, `.Transform.localPosition = pos`, `.Initialize(m_Block)`,
  `m_SpawnedDecals.Add(decal)`. `ClearDecals` destroys `decal.gameObject` for non-null entries, then `Clear()`.
  `BillboardDecal.Initialize` picks `m_Sprites[Random.Range(0, m_Sprites.Count)]` when `Count >= 1` and paints
  `m_Renderer.color = block.PaletteData.TopColorLow`; its `Awake`/`OnValidate` are 4-byte `b FindReferences` stubs.

- Batch 48 (`OutlineSpriteBlockRenderer`) is the outline/pillar blend logic. It declares
  `private new ABlock m_Block` at `+0x48`, shadowing the `protected` base field at `+0x28`, which is why
  `Initialize` shows two stores: `base.Initialize(block)` (writes `+0x28`), `FindReferences()`, then
  `m_Block = block` (`+0x48`) - every other method reads the shadow. Statics are
  `OUTLINE_BLEND_DEFAULT = (0.1f, 1f)` (`.rodata 0x85A0E0`) and `OUTLINE_BLEND_PILLAR = (0.1f, 0.6f)`
  (`0x85A6C8`), written by the cctor to class static fields `+0`/`+8`. `SetOutlineBlend` uses an
  **asymmetric** alpha table - non-pillar `set ? DEFAULT.y (1f) : DEFAULT.x (0.1f)`, pillar
  `set ? PILLAR.x (0.1f) : PILLAR.y (0.6f)` - and then `m_Renderer.color = new Color(0f, 0f, 0f, alpha)`
  (RGB is literally zero). `Initialize` runs `CheckBlackPillar()` (and skips blending entirely) when
  `m_IsBlackPillar`, otherwise `bool flag = CheckBlend(m_OutlineBlendDirection); if (m_IsPillar)
  flag |= CheckBlend(m_PillarBlendDirection); SetOutlineBlend(flag);` - the `or` in the IL is a bool `|=`,
  not a `||` short-circuit - and finally tail-calls `HandleHigherNeighborPushback(m_OutlineBlendDirection)`
  under `m_PushBackIfHigherNeighbor`. `CheckBlackPillar` is
  `flag = own > neighborPillar && own > neighborOutline`, `gameObject.SetActive(flag)`, and when set
  rewrites `m_Renderer.size = new Vector2(size.x, (own - Math.Max(n1, n2)) * 0.5f)`. `CheckBlend` rotates
  `dir` by `m_Block.Data.Direction`, takes `GetNeighborBlock`, returns false for a Unity-null neighbour or a
  differing `TerrainType`, returns true for `m_IsPillar`, and otherwise dispatches
  `CheckDirectionBlend(neighbor, dir, 0, 0, -1)` when `!m_IsSlopeLine || m_Block.Data.Direction == rotated`,
  `(1, 1, 0)` when the neighbour faces the reverse of `rotated`, else requires a sloped neighbour with an equal
  `Data.Direction` and compares `GetVisualElevation()` on both blocks. `CheckDirectionBlend` always compares
  `m_Block.GetVisualElevation()` with `neighbor.GetVisualElevation() + offset` (no-slope / reverse / rotated).
  `GetNeighborElevation` returns `BLACK_PILLAR_HOLE_DIFF = -30` for `IsHole`, and both it and `GetOwnElevation`
  contain a **discarded** `DirectionHelper.GetReverseDirection(DirectionHelper.GetRotatedDirection(
  m_PillarBlendDirection, <block>.Data.Direction))` call inside their `IsSloped` branch (cs9 keeps it as an
  unused local); it is kept as an expression statement. All `ABlock` data is reached through the public API
  (`TerrainType`, `IsSloped`, `Data`, `GetNeighborBlock`, `IsHole`, `GetVisualElevation`) because
  `m_VisualElevationOffset` is private - `GetVisualElevation()` (`0x15C3C74`) is
  `m_VisualElevationOffset + Data.Elevation` and inlines into callers. `HandleHigherNeighborPushback` mirrors
  the block's local `z` (`localPosition.z = -localPosition.z`) when the neighbour's `Data.Elevation` is higher.

- Batch 49 (tint renderer + ramp/diagonal blocks): `Ball` exposes `Air` (`+0x9C`), `Roll` (`+0xA0`) and
  `Direction` (`+0x98`) as auto-properties, and its public `AddAction(AAction)` (`0x15C75C4`) is just
  `m_ActionQueue.AddAction(action)` - it inlines to a call to `ActionQueue.AddAction` (`0x15C3AC8`) on
  `ball+0xE0`, so a direct `ball.m_ActionQueue` decompile means the source used `ball.AddAction(...)`.
  `TintSpriteBlockRenderer.Initialize` reads `m_Renderer.color` **once** into a `Color` local and stores
  `color * block.PaletteData.TopColorLow` (component-wise `Color * Color`, four `fmul`, closing tail `b
  set_color`). `RampBlock.HandleEnter` is `if (ball.Air <= 0 && ball.Roll > 1)` -> `new EnterMoveAction(this,
  ball)` + `ball.AddAction(action)`, `ball.Air = ball.Roll`, `ball.Roll = 0` (the pair lowers to one `stp`),
  else `base.HandleEnter(ball)`. `DiagonalBlock.HandleExit` only acts when `ball.Air <= 0`: it keeps
  `bool flag = ball.Direction == reflected` across the `ball.Direction = reflected` store, and on mismatch
  queues `new BallWallbounceAnimAction(ball, EDirection.None)` - the ctor (`0x15C4638`) inlines to a
  `System.Object..ctor` call plus direct stores at `+0x20`/`+0x28`, which is why cs9 reports it as
  `new object()`; the class never gets an explicit managed ctor in the dump, so this is expected.
  `DiagonalBlock.CheckElevationDifference` returns false when the base check fails, delegates to
  `CheckAllowedDirection` when `block.Data.Direction == Data.Direction ||
  ((int)block.Data.Direction - 1 == (int)Data.Direction && block.IsSloped)`, else true. Both
  `GetReflectedDirection` and `CheckAllowedDirection` switch on `Data.Direction` with the **readable** jump
  tables at `.rodata 0x893275` (`[0,4,10,16]`, arm spacing `0x10`) and `0x893279` (`[0,4,8,12]`), unlike the
  zeroed table used by `DirectionHelper.GetReverseDirection`. The reflection is a mirror per block facing:
  NW `{NW<->SW, NE<->SE}`, NE `{NE<->NW, SE<->SW}`, SE `{SE<->NE, SW<->NW}`, SW `{NW<->NE, SW<->SE}`, with
  `return ballDirection` after the switch. `CheckAllowedDirection` allows the two enum-adjacent directions
  (`NW|NE`, `NE|SE`, `SE|SW`, `SW|NW`) and `false` otherwise; its `||` chains are range-folded by Clang
  (`cset lo`, `(x & ~1) == 2`), which is normal InstCombine output for two adjacent enum cases, so keep the
  plain `||` source form.

- Batch 50 (block-family verification): batches 9 decoded the block classes before the disassembler workflow
  existed, so every body was re-read from arm64. Only one real defect was found: `HoleBlock.HandleEnter`
  stores `ball.PrevLogicBlock = ball.CurrentLogicBlock` *before* `ball.CurrentLogicBlock = ball.StartMoveBlock`
  (one `stp x9, x8, [ball+0xA8]`), so both `Ball.PrevLogicBlock` (0xB0) and `CurrentLogicBlock` (0xA8) are written.
  Confirmed unchanged: `SandBlock` (`air` branch plays `PlaySFXAction(SandStop=0xD2)` then, only when
  `ball.Roll >= 1`, `Roll = 0` + `SandRollMoveAction`; `HandleExit` with `Air >= 1` adds
  `PlaySFXAction(SandLaunch=0xD3)` only when `ball.StartMoveBlock == this` via `Object.op_Equality`, then tail
  `base.HandleExit`), `ConveyorBlock` (`GolfManager.Instance.Options.IsReduceMotionOn` - `GolfManager+0x48` ->
  `OptionsManager.get_IsReduceMotionOn` `0x15E72BC`; `SetActive(!reduce)` is `mvn`+`and #1`, the scroller
  `Initialize` only when motion is allowed, the reduced-motion renderer gets `reduce`), `QuicksandBlock`
  (`HandleEnter` returns when `Air != 0 || Roll != 0`, `HandleReset` has **no** `base.HandleReset()` call and
  tails `GolfManager.StopSFX(QuicksandSwallow=0xD4)`, `PlaySwallowAnim` = `Animator.SetTrigger` when the
  `Animator` is live + `GolfManager.PlaySFX(0xD4)`), `SpringBlock` (`Air >= 1` -> tail `base.HandleEnter`;
  otherwise `EnterMoveAction`, a single `SpringAnimateBounceAction` ctor whose `smallBounce` (`+0x28`) is set
  per branch, large branch `LastSafeBlock = this` then `stp` `Air = roll`, `Roll = 0`, small branch a trailing
  `SmallBounceMoveAction`; `HandleReset` has no base call and issues `StopSFX(SpringSmall=0xD6)` then
  `StopSFX(SpringLarge=0xD7)`), `VoidBlock`/`WaterBlock`/`HoleBlock` accessors (all `CanBeSafe => false`,
  `IsHole => true` for hole/void, `CheckElevationDifference => true`, `WaterBlock.AvoidBounceWhenLanding => true`).
  `GolfManager.PlaySFX` is `0x15CCF0C` and `StopSFX` `0x15CC3AC`; `Animator.get_isInitialized` `0x3019CE4`,
  `Animator.Rebind` `0x301A2A0`, `Animator.SetTrigger` `0x3019D20`.

- Batch 51 (ice/portal/end verification): `IceBlock.ShouldSlide` (`0x15CAF10`) reads
  `ball.JustBouncedOffWall` (`+0xA6`) first, then `ball.InAir` (`+0xA4`) / `ball.Air` (`+0x9C`), and returns
  `ball.Roll == 0` (`+0xA0`). `IceBlock.HandleEnter` = `base.HandleEnter(ball)` + a **virtual** call to
  `HandleIceSlide` (vtable slot 13, `0x208`/`0x210` pair); both `IceBlock.HandleIceSlide` and
  `DiagonalIceBlock.HandleEnter` lower the increment to `ldr [ball+0xA0]` / `add #1` / `str`.
  `BrokenIceBlock` fields are `m_IcePatternScroller` (inherited `+0x88`), `m_IceBreakRenderer` `+0x90`,
  `m_ClosedSprite` `+0x98`, `m_OpenSprite` `+0xA0`, auto-property `IsBroken` `+0xA8`; `SetBrokenState` (`0x15C494C`)
  is `IsBroken = set; m_IceBreakRenderer.sprite = set ? m_OpenSprite : m_ClosedSprite;` via a `csel` on the field
  offset and a tail `b SpriteRenderer.set_sprite` (`0x305730C`). `BrokenIceBlock.HandleIceSlide` zeroes `Air`/`Roll`
  with one `stp wzr, wzr` only when `ball.InAir && ball.Air <= 0`. `EndBlock.HandleEnter` (`0x15CAF64`) uses
  `EnterMoveAction` with `m_SlowDownMovement` (`+0x53`) cleared and `m_ToRoot.y` (`+0x40`) `+= -0.2f`
  (float cell `0x859E60`), then `Air`/`Roll` = 0 and `new CompleteLevelAction(this, ball)` - the dump ctor order is
  `(EndBlock block, Ball ball)` with fields `m_Ball` `+0x20`, `m_EndBlock` `+0x28`. `PortalBlock.HandleEnter`
  writes `ball.PrevLogicBlock` (`+0xB0`) and `ball.CurrentLogicBlock` (`+0xA8`) in one `stp` (old value read first),
  matching `HoleBlock`; `FindConnectedPortal` is a `YSize`-outer/`XSize`-inner loop over `Blocks[x, y]` (2-D `madd`
  index), `as PortalBlock` via a klass compare against `0x342A700`, `!= this` via `Object.op_Inequality`, and
  `Data.Additional` (`+0x54`) equality, ending in `Debug.LogErrorFormat` with `new object[]{Data.X, Data.Y}`
  (box `0x146E870`). `PortalBlock.HandleSecondInitialization` is a 4-byte `b FindConnectedPortal`;
  `SetHasBallExited` is a single `strb` to `+0x90`.

- Batch 52 (`InputManager`, static game input facade): `GetRewiredPlayer` = `ReInput.players.GetPlayer(0)`
  (`get_players` `0x2D1E83C`, `PlayerHelper.GetPlayer` `0x2D2B27C`, id `0`); `GetLastActiveControllerType` =
  `ReInput.controllers.GetLastActiveControllerType()` (`get_controllers` `0x2D1E914`, `ControllerHelper.GetLastActiveControllerType`
  `0x2D2B27C`); `GetTouchCount` = `ReInput.touch.touchCount` (`get_touch` `0x2D1EA3C`, `UnityTouch.get_touchCount` `0x2B5E17C`).
  `GetUIDirInput(string, float)` = `GetButtonRepeating` (`0x2CDB310`) -> store `m_InputTime = Time.time`, `m_LastDir = dir`,
  `true`; else `m_LastDir == dir && Time.time - m_InputTime < 0.2f` -> `false`; else `GetAxisRaw` (`0x2CDE590`) sign
  (`|axis| > 0.1f`) compared against `dir` for a repeat press. `GetUILeftDirInput`/`GetUIRightDirInput` are tail calls
  with `-1f`/`+1f`; the four string cells (`0x342B020`/`0x342B030`/`0x342B040`/`0x342B048`) are NO-RELOC metadata-usage
  slots, so `ACT_UI_RIGHT`/`ACT_UI_LEFT`/`ACT_LSTICK_HOR`/`ACT_LSTICK_VER` are assigned by semantics (the axis cell must be
  horizontal for the `-1/+1` comparison). `GetLStickDirection` returns `None` when `GetRewiredPlayer() == null`, else maps
  `GetAxis(HOR)`/`GetAxis(VER)` with `0.1f` deadzone to `SE/NE/SW/NW` (`csinc`/`csel` with 2/3 constants means the
  non-negative arms are `NE`/`NW`). `.cctor` writes one 8-byte cell (`-1.0f`, `0.0f`) - `m_InputTime = -1f`.
  P6 coverage cross-check (script over `dump.cs` Image 6/7 boundaries): all Assembly-CSharp + firstpass classes with
  methods have a matching `.cs`, and every non-accessor method name is present; the only unmatched dump entries are
  compiler-generated (`UnitySourceGeneratedAssemblyMonoScriptTypes_v1`, `<>f__AnonymousType0`, `<PrivateImplementationDetails>`).
  This proves name-level coverage only, not body accuracy.

- Batch 53 state-machine facts. `GameplayState` (`AGameState : AState`, so base holds `OnStateEntered` 0x10,
  `OnStateLeft` 0x18, `ParentFSM` 0x20, `FSM` 0x28, `<Id>` 0x30, `m_Binder` 0x38) has `OnRestartRequested` 0x40,
  `OnNextLevelRequested` 0x48, `OnLevelRequested` (`AEvent<LevelData>`) 0x50, `OnLevelSelectRequested` 0x58,
  `OnNextWorldRequested` 0x60, `OnCreditsRequested` 0x68, `m_SelectState` 0x70, `m_ExecuteState` 0x78,
  `m_VictoryState` 0x80, `m_ForceUndoState` 0x88, `m_MenuTransitionState` 0x90, `m_LevelMgr` 0x98,
  `m_TopPanel` 0xA0, `m_CurrentCard` 0xA8, `m_CurrentDirection` 0xB0. `AGameState..ctor(EGameStateID)` lives at
  `0x15D2844`; `FiniteStateMachine.AddState` `0x1615834`, `.TransitionTo` `0x1617804`, `.GetCurrentState` `0x16177FC`,
  `.Reset` `0x1615814`, `<CurrentStateId>` int at 0x28; `AEventBinder` no-arg `Unbind()` `0x1615498`,
  `.Bind` `0x161569C`, `.Unbind(event,handler)` `0x16156A0`; `AEvent.Invoke` `0x1615250`, `AEvent..ctor` `0x1615350`;
  `AEvent<T>.Invoke` `0x1D79814`, `AEvent<T>..ctor` `0x1D79A90`, `AEvent<T1,T2>.Bind` `0x168AB94`,
  `.Unbind` `0x168AD94`; `Action..ctor` `0x29C0A4C`, `Action<T>..ctor` `0x1D915AC`; `AModule.Uninitialize` `0x1615C6C`;
  `AState.HandleUpdate` base `0x1616390`; `AUIBehaviour.Show(bool force = false, bool sendEvent = true)` `0x1618F90`,
  `.Hide(...)` `0x1618E84` (the `(0,1)` argument pair in `GameplayState.InitializeUI` is just the defaults).
  Enum tables confirmed complete: `EGameStateID` = MenuLevelSelect 0, MenuOptions 1, MenuClearSave 2,
  MenuOtherGames 3, MenuQuitConfirm 4, MenuGameTransition 5, Load 100, Gameplay 120, PlaySelect 121,
  PlayExecute 122, PlayForceUndo 123, PlayVictoryState 124, PlayMenuTransitionState 125, Unload 190;
  `ESFXType` adds CardInvalid 224, Undo 225, Restart 226 after CardRemove 223. `ControllerType` is **not** in the
  rebuild sources (it comes from the precompiled Rewired plugin DLL); `ControllerType.Custom == 20` per `cmp w0,#0x14`.
  `InputManager.GetLastActiveControllerType()` is `ControllerHelper.GetLastActiveControllerType` `0x2D2B27C`.
- `GameFlow : AFSMModule` layout: binder 0x28, `FSM` 0x38, `OnLoadFinished` 0x40, `OnUnloadFinished` 0x48,
  `m_LevelData` 0x50, `m_LoadState` 0x58, `m_GameplayState` 0x60, `m_UnloadState` 0x68. `LoadState`:
  `OnLoadFinished` 0x40, `isRestarting` 0x48, `isFromMain` 0x49, `m_LevelData` 0x50 (its `SetLevelData` is the
  4-store body at `0x15D2F7C`). `UnloadState`: `OnUnloadFinished` 0x40, `isReloading` 0x48.
  `GameFlow.HandleLoadFinished` binds exactly six events in this order: `OnRestartRequested`, `OnNextLevelRequested`,
  `OnLevelRequested`, `OnNextWorldRequested`, `OnLevelSelectRequested`, `OnCreditsRequested`; `UnloadLevel` unbinds
  only the first five (the game itself leaks the credits binding, reproduced faithfully).
  `GameFlow.HandleMenuSceneLoaded` (RVA `0x15D37FC`) has **no** scene-name check - it unconditionally unsubscribes,
  then calls `GolfManager.Instance.Menu.Flow.HandleTransitionFromGame(m_LevelData)` (`MenuFlow.HandleTransitionFromGame`
  `0x15D38DC`); the name check only exists in `InitManager.HandleMenuSceneLoaded` (`0x15DC574`, `"menu"` literal cell
  `0x342AD28`) and `InitManager.HandleGameSceneLoaded` (`0x15DC454`, `"game"` literal `0x342AA38`).
  `HandleCreditsRequested` = `AModule.Uninitialize()` (`0x1615C6C`) then `SceneManager.LoadSceneAsync("credits")`;
  `LoadLevel` (`0x15D02B8`) compares `FSM.GetCurrentState()` by raw pointer against `m_GameplayState` before
  `UnloadLevel(isRestarting)`, writes `m_LevelData` only when `data != null`, then
  `m_LoadState.SetLevelData(m_LevelData, isRestarting, isFromMain)`, binds `OnLoadFinished`, and transitions.
- `InitManager : MonoBehaviour` verified: `m_StartupLevel` at 0x20, `m_GameServiceInitCounter` at 0x28, six
  `StartCoroutine`-free attempts (`GAME_SERVICE_INIT_ATTEMPTS = 5`), `CheckServiceInit` tests
  `GolfManager.Instance.Platform` (+0x58) -> `CloudSaveManager` (+0x38) -> `LoadFinished` (+0x10) and retries
  after `WaitForSeconds(1f)`; `LoadTargetScene` branches to `StartNewGame` only when
  `Save != null && !Save.IsSaveLoaded`, otherwise `LoadMainMenu`; both scene handlers call
  `GolfManager.Instance.Game.Flow.LoadLevel` after their name check.
- `GolfManager` verified (batch 54). Layout: `OnDebugEnabled` 0x30, `OnDebugLevelUnlockEnabled` 0x38, `Save` 0x40,
  `Options` 0x48, `Achievements` 0x50, `Platform` 0x58, `License` 0x60, `Menu` 0x68, `Game` 0x70, `Credits` 0x78,
  `Audio` 0x80, `Vibrations` 0x88, `IsInitialized` 0x90, `IsDebugActive` 0x91, `m_InitializedModules` 0x98,
  `DEBUG_IsLevelUnlockActive` 0xA0, `m_LastControllerType` 0xA4, `m_Binder` 0xA8, `DEBUG_ExpoTimer` 0xB0.
  `Initialize` (`0x15DB848`) order: `Debug.Log("Golf Manager Initialize " + IsInitialized)` -> guard ->
  `InitializeLocalization` (`LocalizationManager.Read`, `0x15E2D7C`) -> `new GameObject("Platform")` +
  `AddComponent<PlatformManager>()` (parented to this transform) -> `VibrationsManager` (`0x15FC778`) ->
  `SaveManager` (`0x15E7C64`) -> `OptionsManager(Save)` (`0x15E551C`) -> `AchievementManager` (`0x15C3360`) ->
  `LicenseManager(Save)` (`0x15DF6F8`) -> `IsInitialized = true`. `RegisterMenu`/`RegisterGame`/`RegisterCredits`
  call `Initialize()` first; `RegisterAudio` (RVA `0x15CFFB4`) **does not** — it only swaps and re-initializes the
  audio module. `Uninitialize` (`0x15DB6D4`, the target of the 4-byte `OnDestroy` forwarder) is
  `ClearModules(); Save.Uninitialize(); IsInitialized = false;`. `Update` toggles `Cursor.lockState`/`Cursor.visible`
  when `InputManager.GetLastActiveControllerType()` differs from the cached value (Rewired `ControllerType`
  Keyboard 0, Mouse 1, Joystick 2, Custom 20), then caches it. `ClearModules` walks the list backwards so each
  `RemoveModule(module, true)` skips the `List.Remove`, then `List.Clear()`. `get_IsHorizontal` is a plain
  static-bool read (`ldrb` off `[klass->static_fields]`), not an instance field.

- `SaveManager` verified (batch 55). Layout: `OnSaveLoaded` 0x10, `OnCloudSaveOpened` 0x18, `m_Binder` 0x20,
  `IsSaveLoaded` 0x28, `WasCloudSaveSynced` 0x29, `m_CloudSaveLoadedOnStart` 0x2A; statics `m_SettingsFile` at
  static offset 0 and `m_SaveFile` at 8. Easy Save 3 anchors: `ES3File()` `0x157DBC4`, `ES3File(string)`
  `0x157E128`, `ES3File.Sync()` `0x157E9E0`, `ES3.DeleteFile()` `0x157B260`, `ES3.DeleteFile(string)` `0x157B384`,
  `ES3.CopyFile(string,string)` `0x157B508`, `ES3.KeyExists(string,ES3Settings)` `0x157C134`; the generic bodies
  are `Save<int>` `0x199F2F8`, `Load<int>` `0x199EB04`, `SaveSetting<bool>` `0x199F5A0`, `LoadSetting<bool>`
  `0x199EE24`. Every `Save<T>`/`SaveSetting<T>` is `m_*File.Save<T>(key, value)` then
  `ES3.Save<T>(key, value, m_*File.settings)`; only the save-file variant appends `m_SaveFile.Sync()`. Every
  `Load<T>`/`LoadSetting<T>` is `ES3.KeyExists(key, m_*File.settings) ? m_*File.Load<T>(key) : defaultValue`
  with an **implicit** dereference (the C# source has no `== null` early-out; a null file throws NRE).
  `Uninitialize` syncs `m_SaveFile` first, then `m_SettingsFile`, then `m_Binder.Unbind()`. Both
  `TryLoadSaveFile` catches are `catch (Exception ex)` and `Debug.LogError(ex.Message)` (the virtual call is
  `Exception.get_Message`, vtable slot 19 / offset 0x268), not a string literal as cs9 claimed. The named
  overload's backup name is `<FileTime>-<path>` (the concat's third operand is the `path` parameter), the
  unnamed overload's is the constant-folded `<FileTime>-SaveData.ES3`. `ClearSaveData` is
  `ES3.DeleteFile(); DeleteCloudSave(); m_SaveFile = null;` (no `new ES3File`). `SetLevelCompleted(string,int)`
  runs `IsNullOrEmpty` -> `Load` (result unused, but the call is real) -> `moveCount < 0` -> `Save<int>`, so it
  overwrites the record unconditionally; cs9's "only if better" comparison does not exist in the binary.
  `WriteCloudSave`/`DeleteCloudSave` log then call `CloudSaveManager.UploadSave()` (slot 6, `0x198`) /
  `DeleteSave()` (slot 7, `0x1A8`) behind `GolfManager.Instance.Platform != null && ...CloudSaveManager != null`
  guards; `OpenCloudSave` is empty and `RequestWriteCloudSave` (`0x15E8654`) is a 4-byte forwarder to
  `WriteCloudSave`.

- Helper files restored in batch 44 (the rebuild tree was missing them entirely): `LSMath.Map` is
  `out_min + (out_max-out_min)*(val-in_min)/(in_max-in_min)` in `int`/`float`/`double` forms;
  `RectTools` is six `Rect` extensions where `SplitHorizontal(Rect)`/`SplitVertical(Rect)` forward
  `new float[]{0.5f}` and the `params float[]` overloads build `new Rect[len+1]` with a running
  ratio accumulator (`ratio = i < ratios.Length ? ratios[i] : 1f - acc`, `acc += ratio`; x/width for
  horizontal, y/height for vertical). `DirectionHelper.GetReverseDirection` is a 4-arm switch
  (NE<->SW, SE<->NW, default NW->SE; its 3-entry int jump table at `0x8952A0` reads as zeros in the
  shipped `.so`, so the arm values are inferred from enum semantics plus the proven default),
  `GetDirectionFromVector` tests `x > 0f` then `y > 0f` (NE/SE/NW/SW), and
  `GetRotatedDirection = (EDirection)(((int)dir + (int)mod) % 4)` (the `srem`-by-4 lowering is the
  `x - ((x<0 ? x+3 : x) & ~3)` sequence). `SortHelper.GetSorting = -(int)(y * 1000f)` (truncating
  `fcvtzs`, saturating at `int.MinValue` for `+Infinity`).

- P4 offline stubs (batch 60). Boot chain: `InitManager.Start` -> `GolfManager.Initialize` ->
  `PlatformManager.Initialize` -> `HandleInitialization` (`InitializeScreen`, then `InitializeAndroid` when
  `!Application.isEditor`) and `LicenseManager(SaveManager)` -> `HandleLicenseCheck`; `InitManager.CheckServiceInit`
  then polls `PlatformManager.CloudSaveManager.LoadFinished` up to 5 times with a 1 s delay before loading the
  menu/game scene. Stubs: `HandleLicenseCheck` grants a permanent license (`DateTime.MaxValue` timestamps,
  `IsProcessingFinished = true`, `OnProcessingFinished.Invoke()`), `InitializeAndroid` only calls
  `CloudSaveManager.Initialize()`, and `AndroidCloudSaveManager.Initialize` sets `CloudInitialized`/`LoadFinished`
  so boot proceeds immediately. `ACloudSaveManager.RequestSaveMultipleTimes` is no longer started by anyone; its
  hand-written iterator class still returns `null` (unused). `AchievementManager.ShowUI` calls
  `Social.ShowAchievementsUI()` and `UIMenuOptionsPanel` reads `Social.localUser.authenticated`, but with no active
  Play Games platform that is always false, so the achievements button is created non-interactable.
  `CheckLVLButton` (debug-only LVL probe UI) keeps its own revoked copy of the LVL flow and is likewise inert.

- P5 build (row 61). Two AssetRipper losses block Unity's IL2CPP linker and both are silent in the
  exported project: the plugin DLLs are PE32 images written with `Characteristics = 0x0022` (no
  `IMAGE_FILE_DLL`), which Cecil maps to `ModuleKind.Console`/`Windows`, and 110 obfuscated
  `Rewired_Core` stubs keep the `PInvokeImpl` flag with no `ImplMap` row. `UnityLinker` fails first in
  `ResolveFromAssemblyStep.ProcessExecutable` (null `EntryPoint`) and then in
  `MarkStep.ProcessInteropMethod` (null `PInvokeInfo.Module`); the reported error count is not one per
  assembly (`errors=13` before moving two DLLs, `errors=1` after, with the same failure). The fix is
  metadata-only: set bit `0x2000` in each plugin's PE `Characteristics` and rewrite the 110 Rewired
  stubs as flag-cleared methods whose body throws `System.Exception`. `UNITYLINKER_ADDITIONAL_ARGS`
  (e.g. `--verbose`) does reach UnityLinker, and the per-build RSP plus `Temp/StagingArea` XMLs are
  regenerated each run, so a captured RSP cannot be replayed after the build ends. The resulting APK
  matches the shipped identity (`com.Afterburn.GolfPeaks`, 415, 3.63, minSdk 22, targetSdk 36,
  arm64-v8a) but differs in packaging: no `libAPKVISION.so`/`libstub.so` protection libraries,
  `classes.dex` 58 KB vs 2.74 MB (no Play Games/LVL Java), `libil2cpp.so` 28.0 MB vs 56.8 MB,
  `libunity.so` 25.2 MB vs 18.9 MB, and split `sharedassets*.assets.split*` instead of
  `data.unity3d`.

- Level-select & Editor/Play verification notes (Batch 62):
  - **TMP shader swap & GUID preservation:** Embedded `com.unity.textmeshpro` is active and `Unity.TextMeshPro.dll` (+`.meta`) lives in `_Reconstruction/removed/tmp/`, while fonts/materials in `Assets/` reference shaders in `Assets/Resources/shaders/`. All 11 `tmp_*.shader` files (`tmp_bitmap-custom-atlas`, `tmp_bitmap-mobile`, `tmp_bitmap`, `tmp_sdf overlay`, `tmp_sdf-mobile masking`, `tmp_sdf-mobile overlay`, `tmp_sdf-mobile`, `tmp_sdf-surface-mobile`, `tmp_sdf-surface`, `tmp_sdf`, `tmp_sprite`) were AssetRipper `//DummyShaderTextExporter` stubs rendering opaque `_MainTex` rectangles without SDF alpha/blending. Replacing those 11 `.shader` files in-place (preserving filenames and `.meta` GUIDs) plus adding `TMPro.cginc`, `TMPro_Mobile.cginc`, `TMPro_Properties.cginc`, and `TMPro_Surface.cginc` extracted from `TMP Essential Resources.unitypackage` fixed all 57/57 scene `TMP_Text` components cleanly.
  - **`Assets/Plugins/UnityEngine.UI.dll` retained:** Although `UnityEngine.UI.dll.meta` sets `Editor: enabled: 0` (so the Editor compiles cleanly against `com.unity.ugui`), 551 active component `m_Script` references across `menu.unity` (366), `game.unity` (117), `credits.unity` (47), `intro.unity` (5), `UITutorialCardSelectPanel.prefab` (5), and `UITutorialSwipePanel.prefab` (11) still reference GUID `d3e719b59ab71ba3f6b398058c866280`. Moving it to `_Reconstruction/removed/` without a full YAML GUID remap to `com.unity.ugui` would break UI components.
  - **Environment / stripped DLL / stub caveats:** `Assets/Plugins/` contains AssetRipper-stripped plugin DLLs (`Cinemachine.dll`, `Unity.Postprocessing.Runtime.dll`, `Unity.Timeline.dll`, `Google.Play.Games.dll` with `Editor: enabled: 0` in their `.meta`s); Rewired assets/plugins/scripts were moved to `_Reconstruction/removed/rewired/` and replaced by `Assets/Scripts/Assembly-CSharp/Rewired/ReInput.cs` shim (mouse/touch work via Unity Input, while gamepad UI navigation remains inert). `loc_All.txt` footer rows 64-66 log a benign `"Duplicate localization key found: "` message on boot (keep parity; do not edit). `SaveManager` currently runs against ES3 stubs (`IsLevelCompleted` returns false -> `0 / 120` in Editor Play mode). Tooling reminders: when multiple Unity Editors are open, always pin UnityMCP with `set_active_instance` to `GolfPeaks_Rebuild@dd33df77fc1ea99d`; and `dump.cs` omits some `.ctor` entries, so always grep `method_rva.tsv` for `<Type>$$.ctor`.
  - **`UICarousel` layout & math rules:** `UILevelSelectPanel.SpawnLevelButtonsPanel` uses single-arg `Object.Instantiate(m_LevelButtonsPanelTemplate)` (so spawned `LevelsPanel(Clone)` instances rely on `UICarousel.AddElement` to reparent to `m_CarouselDir`, zero `localPosition`/`sizeDelta` so stretch anchors fill parent size, and set `localScale = new Vector3(1f, 1f, 0f)` — shipped widened `Vector2.one`). The `.ctor` initializes `m_ElementWidth = -4f` (`0xC0800000`, making the `m_ElementWidth == -1f` check in `AddElement` dead in the shipped build); real element width is captured on the first `LateUpdate` via `CheckElementWidth()`, which nudges `SetPosition(Position + (-0.0001f))` and marks `IsDirty` for `RepositionElements()`. `SetPosition` clamps to `[-0.5f, Count - 1 + 0.5f]`, `OnDrag` scales over-drag by `m_WrapCurve` (`AnimationCurve.Linear(0f, 1f, 1f, 0f)`), `OnEndDrag` uses velocity threshold `0.12f` (`delta / m_ElementWidth / Time.deltaTime`), and `UpdatePosition` eases toward `TargetPosition` with factor `0.4f`.
  - **Level-select cluster details (`UIWorldButtonsPanel`, `UILevelCompletionCounter`, `LevelSelectData`, `UILevelSelectPanel`):** `UIWorldButtonsPanel.Initialize` faithfully preserves the shipped copy-paste quirk in `0x15FA17C` where the `if (m_RightArrowButton != null)` branch binds `m_LeftArrowButton.OnEnter` and `m_LeftArrowButton.OnSelected` before `m_RightArrowButton.OnClicked`. `UILevelCompletionCounter.UpdateLevelCompletionCounter` counts all non-null levels across `m_SelectData.Worlds` and checks `m_CreditsLevel`: if completed it increments both `completed` and `total`, otherwise it increments `total` only when `total == completed` (initial count `0 / 120`). `LevelSelectData` provides `GetWorld`, `GetPrevLevel`, `GetNextLevel`, `GetNextBaseLevel` (iterates `BaseLevels`), `GetNextWorld`, and `GetLevelFromDisplayName`. `UILevelSelectPanel` wires world selection, arrow offsets (`Floor(selected / 3f) * 3` for next, `+ 2` for prev), carousel drag syncing (`SelectWorldFromPos(..., callback: false)`), and haptic selection (`Vibrations.Selection()` on drag end).
- Wave 3-5 completion & audit notes (Batches 63-64):
  - **Custom shaders, persistence, camera, input, and runtime fixes:** Restored `GolfCards/Block`, `Sprites/Z Write`, and `Sprites/Z Write Fog` shaders; replaced `ES3.cs`/`ES3File.cs` stubs with functional local `ES3` persistence in `Application.persistentDataPath`; added Cinemachine fallback driving to `CameraController` and keyboard/mouse bindings to `Rewired/Player.cs`; fixed `LocalizationManager` empty-key skip, `DecalBlockRenderer` unsigned/underflow loop, `GameFlow` missing constructor, `UICardView` `SetSelection`/`OnDestroy`, `LevelManager` `ParseLevelData` bottom/right void borders and `GenerateCards` length check, `PlatformManager` Editor horizontal layout detection, and disabled `DummyShaderTextExporter`-backed `PostProcessLayer` in `Assets/Scenes/game.unity`.
  - **4-scene Play verification (Wave 4):** Passed cleanly across all 4 scenes (`0` compile, shader, and runtime console errors), covering `roll_1` launch, Undo restore, Victory progression to `roll_2`, `ES3` `SaveData` persistence (`0/120` -> `1/120` with `roll_2` unlocked), visual inspection of 3 screenshots, cleanup of `.ES3` files in `persistentDataPath`, and return to idle Edit mode on `Assets/Scenes/menu.unity`.
  - **Wave 5 audit:** All 78 unique `.cs` files touched across Waves 1-4 passed with `0` LF-only files (100% CRLF) and `0` C# comments (`//` or `/* */`); `Assets/Scripts/**/*.cs` has `0` `"P5 "` debug logs; all 250 `.cs` files in `Assets/Scripts/Assembly-CSharp` (excluding `ES2*`, `Agens/`, `GolfEditor/`, `Rewired/`) have `0` remaining `)(object)` casts and `0` `//IL_`/`//ILSpy`/`Cpp2IL` comments (untouched `ES3Cloud.cs`/`ES3Reader.cs`/`ES3Writer.cs` retain decompiler comments). Intentionally-stubbed offline/editor-only classes remaining: `AndroidCloudSaveManager`, `ACloudSaveManager`, `IOSCloudSaveManager`, `CheckLVLButton`, `LocalizationSync`, `GolfEditor` (7 files), and `ES2*` (8 files).

- Batch 65 (Phase 1 fixes, Phase 2 unityMCP verification, Phase 3 audit):
  - **Phase 1 root-cause fixes (19 files):**
    - `Assets/Scenes/game.unity` & `Assets/Scenes/credits.unity`: replaced `RewiredStandaloneInputModule` (`b5a076c1f3ef504faef355940bb6cf59`) with Unity `StandaloneInputModule` (`1077351063`) on `EventSystem` (all 4 scenes now use `1077351063`); set `m_ForceIntoRT: 0` on `game.unity` cameras.
    - `Assets/AudioMixerController/mix_main.mixer`: restored exposed parameter names from `lwLnjmJ` / `WMvlnkH` to `mus_volume` / `sfx_volume`.
    - `Rewired/ComponentControls/TouchPad.cs`: `ApplyVisibility()` sets `_targetGraphic.color` alpha to `0f` when `!_visible` (preserving raycasts) and implements `IPointerDownHandler`/`IDragHandler`/`IPointerUpHandler` (`PressDownEvent`, `ValueChangedEvent`, `PressUpEvent`).
    - `Rewired/ReInput.cs`, `Rewired/Player.cs`, `GolfManager.cs`: keyboard/mouse action bindings (`act_A`, `act_Start`, etc.) in `Player.cs`; `GolfManager.Update` updates `Cursor.lockState` / `Cursor.visible` for non-Joystick controllers (`lastActiveControllerType != ControllerType.Joystick`); `ClearSaveDataAndReloadGame()` calls `Save.ClearSaveData()` then `ForceReinitialization()`.
    - `MenuFlow.cs`, `MenuLevelSelectState.cs`, `MenuOptionsState.cs`, `MenuClearSaveState.cs`, `MenuQuitConfirmState.cs`, `MenuOtherGamesState.cs`, `CreditsUIManager.cs`: menu FSM state lifecycle/input bindings, 1-frame input guard (`m_OneFrameInputWaitFinished`) in `MenuClearSaveState`/`MenuQuitConfirmState`, `MenuOptionsState` clear-save confirmation + `ResetSelectionToClearSave()`, and `CreditsUIManager` back button / `act_B` / `act_Start` handling.
    - `OutlineSpriteBlockRenderer.cs`, `LevelData.cs`, `LocalizedTMP_Text.cs`, `UIMenuOptionsPanel.cs`, `SaveManager.cs`: outline blend rules (`OUTLINE_BLEND_DEFAULT` `(0.1f, 1f)`, `OUTLINE_BLEND_PILLAR` `(0.1f, 0.6f)`, slope/pillar checks, `CheckBlackPillar`, `HandleHigherNeighborPushback`); `LevelData.GetPalette`/`IsUnlocked`; `LocalizedTMP_Text` live `LocalizationManager.LocalizationChanged` subscription and font updates; `UIMenuOptionsPanel` language/audio/mute (`CheckForMute` forcing mute on zero)/accessibility/unlock/clear-save handlers; `SaveManager` null-safe `ES3File` lazy-load and `Sync()` in `Save`/`SaveSetting`/`Load`/`LoadSetting` plus `ClearSaveData()` deleting the default file and clearing `m_SaveFile = null`.
  - **Phase 2 unityMCP verification (`GolfPeaks_Rebuild@dd33df77fc1ea99d`, `files_modified: []`):**
    - `compile_errors: 0`, `shader_errors: 0`, `console_errors: 0`; `39` assertions passed and `2` checks failed: (1) `Check5_CardView_ClippedOffScreen` (`Screen=612x344 Corners=[(242.3,-7.7), (242.3,87.9), (369.7,87.9), (369.7,-7.7)]`, plus visual observation in `play_v2_options.png` that the `UNLOCK ALL LEVELS` label wraps onto 2 lines and slightly touches its bottom edge); (2) `Check6_ClearSave_Yes` (progress reset cleanly: `lev_1-1`/`sav_lastplayed` cleared, `1-2` locked, `0 / 120`, while `ForceReinitialization()` ran `LicenseManager.HandleLicenseCheck`, immediately recreating `SaveData.ES3` with only `lic_validity` and `lic_graceperiod`).
    - Verified runtime metrics: intro->menu boot `7.28s` (InitManager 5x1s CloudSave wait), live language switch (`Options -> Opcje`, `pl-PL`) + restore (`en-US`), AudioMixer dB at 60% `-4.44dB` vs `-4.44dB` and muted `(-100.0, -100.0)`, Battery Saver `30` FPS, Lv1 outlines `outer=24` (`alpha>=0.99`) and `startInterior=8` (`alpha<=0.15`), NW shot `49` positions + Undo + Restart, `0/120` -> `1/120` + flag + `1-2` unlock persisted in `SaveData.ES3`.
    - Report & screenshots: `C:\Users\vclmi\.gemini\antigravity\brain\189b7ce5-6264-4387-8cd1-ba511d59be28\scratch\verify_report.json`, `play_v2_options.png`, `play_v2_credits.png`, `play_v2_lv1_idle.png`, `play_v2_lv1_aim.png`, `play_v2_lv1_anim.png`, `play_v2_lv1_victory.png`, `play_v2_menu_saved.png` (under `C:\Users\vclmi\.gemini\antigravity\brain\189b7ce5-6264-4387-8cd1-ba511d59be28\scratch\`).
  - **Phase 3 audit metrics:** `0/16` Phase 1 `.cs` files with lone LF (`74` untouched pre-Batch-65/baseline `.cs` files in `Assembly-CSharp` excluding `ES2*`, `Agens/`, `GolfEditor/` have lone LF and were left untouched per Rule 5); `0` Phase 1 `.cs` files with `//` or `/* */` comments; `0` `)(object)` casts in `Assembly-CSharp` (excluding `ES2*`, `Agens/`, `GolfEditor/`); `0` `"P5 "` logs in `Assets/Scripts`; `0` `b5a076c1f3ef504faef355940bb6cf59` and `1` `1077351063` in all 4 scenes (`intro.unity`, `menu.unity`, `game.unity`, `credits.unity`); `mixer_ok: True` (`mus_volume`, `sfx_volume`); `leftover_editor_runner: False`.

- Batch 66 (Phases 1-3 audit & fixes, Phase 4 live UnityMCP verification, Phase 5 audit):
  - **Asset, scene, prefab, animation & `.meta` fixes:**
    - `Assets/Sprite/*.asset` (18 UI-only sprites: `tex_afterburn_white`, `tex_arrow_v2_active`, `tex_arrow_v2_invalid`, `tex_arrow_v2_nonactive`, `tex_card_v6_icon_air`, `tex_card_v6_icon_roll`, `tex_ui_buttons_credits`, `tex_ui_buttons_exit`, `tex_ui_buttons_options`, `tex_ui_buttons_play`, `tex_ui_flag`, `tex_ui_hud_buttons_backtomenu`, `tex_ui_hud_buttons_restart`, `tex_ui_hud_buttons_undo`, `tex_ui_tutorial_swipe_arrow`, `tex_ui_tutorial_swipe_hand`, `tex_ui_tutorial_tap`, `tex_ui_worldselect_diamond`): restored untrimmed canvas `m_Rect`, zeroed `m_Offset`, centered `m_Pivot` `{x: 0.5, y: 0.5}`, and padded `m_RD.textureRectOffset` while preserving atlas `textureRect`/`atlasRectOffset`/`uvTransform`/`m_PixelsToUnits` and all `.meta` GUIDs; enabled `m_PreserveAspect: 1` on `Base` (`&618`), `Active` (`&626`), and `InvalidImage` (`&735`) in `Assets/Scenes/game.unity`.
    - `Assets/Scenes/game.unity` & `Assets/Scenes/menu.unity` UI layouts: updated `Hand/CardAnchors` (`&488`: `m_AnchoredPosition {0, 0}`, `m_SizeDelta {0, 0}`; `HorizontalLayoutGroup` `&689`: `m_Top: 20`, `m_Bottom: 20`) and `HorizontalCardViewTemplate` (`&521`: `m_Pivot {0.5, 0.5}`, `m_AnchoredPosition {250, 0}`) in `game.unity`; updated `OptionsPanel` `LabelButtonTemplate`/`ShuffleButtonTemplate` labels (`&877`/`&1200`, `&990`/`&1227`: `m_AnchorMax.x: 0.46`, `m_enableWordWrapping: 0`, `m_fontSizeMin: 20`) and right-side containers (`&742`/`&924`: `m_AnchorMin.x: 0.49`) in `menu.unity`.
    - Scene & asset hygiene: removed unused `UnityEngine-Recorder` / `Settings` / `6e24685dc4a4335498259089eeee8368` / `RecordingSessions` subtrees (plus `PostProcessVolume` `e161fae64b898bc22624d03ed611378f` in `menu.unity`) across all 4 scenes (`intro.unity`, `menu.unity`, `game.unity`, `credits.unity`), and removed `PostProcessLayer` / cleared `m_PostLayer: {fileID: 0}` (`&625`) in `game.unity`; removed unresolved `path_0x3FED566A_OTwMnQH` scale curve from `Normal_0.anim`, `Highlighted_0.anim`, `Pressed_0.anim`, and `Disabled_0.anim`; cleared broken `_controllerDataFiles` GUID in `Assets/GameObject/RewiredInputManager.prefab`; removed 7 `{fileID: 0}` null slots from `Assets/MonoBehaviour/_LevelList.asset` (14 valid entries left); normalized `path: SaveData.ES3` in `Assets/Resources/es3/ES3 Default Settings.prefab`; fixed doubled curly braces in the 10 `Assets/Scripts/Assembly-CSharp/Rewired/**/*.meta` files with GUIDs preserved; and deleted 59 unused assets (+59 `.meta`s: `DOTweenSettings.asset`, 14 `Assets/Resources/materials/*.mat` + `GridBox_Default.png` + 6 ProBuilder shaders, `PostProcessResources.asset`, 24 `Hidden_PostProcessing_*.shader` stubs, and 12 `Assets/ComputeShader/*.asset` stubs).
  - **C# fixes (Phases 1-3; `extra_fixes_applied: []` in Phase 4):**
    - `AModule.cs` & `AUIBehaviour.cs` (`LSTools/`) and `StickerPackIcon.cs` (`Agens/Stickers/`): fixed decompiled bitwise-not conditions (`~(flag ? 1u : 0u) == 0` -> `if (!IsInitialized)`/`if (IsInitialized)` in `AModule.cs`, `if (m_UseFade)` in `AUIBehaviour.cs`, and `if (Override)` in `StickerPackIcon.cs`), and completed `AUIBehaviour` `RectTransform`/`IsVisible`/`Awake`/`Show`/`Hide`/`UpdateVisibility`.
    - `PlatformManager.cs`, `GolfManager.cs`, `AUIManager.cs`, `AUIMainMenuPanel.cs`, `CreditsManager.cs`, `GameFlow.cs`: guarded `PlatformManager.IsTablet` with `!Application.isEditor` (preventing large Editor Game View diagonals from hiding `HorizontalPanel`'s Quit button); added `PlatformManager.RefreshEditorScreen()` invoked by `GolfManager.RegisterMenu`/`RegisterGame`/`RegisterCredits`; added null guards in `AUIManager` (`m_Scaler`/`AddPanel`/`RemovePanel`) and `AUIMainMenuPanel` (`m_ButtonTemplate`); guarded `CreditsManager.HandleMenuSceneLoaded` with `scene.name == "menu"` (deliberately keeping `SceneManager.sceneLoaded` self-unsubscription in the loaded handlers rather than `OnDestroy()`, which runs before the target scene loads); restored `GameFlow.UnloadLevel` event unbinding and `m_UnloadState` transition.
    - `UIMenuOptionsPanel.cs`, `LicenseManager.cs`, `CreditsUIManager.cs`, `UITopPanel.cs`, `UILevelSelectPanel.cs`, `UIHandPanel.cs`, `UIGameInputView.cs`, `LevelList.cs`, `Rewired/ReInput.cs`: fixed `UIMenuOptionsPanel` `PullControls` labels (`Regular` when `false`, `Inverted` when `true`) and `ResetSelection()`; changed `LicenseManager.HandleLicenseCheck()` so offline runs do not write `lic_validity`/`lic_graceperiod` into `SaveData.ES3`; verified `ESFXType.ButtonSelect` on selection in `CreditsUIManager.HandleBackSelected` and `UITopPanel.HandleButtonSelected`; added null guards across `UILevelSelectPanel`, `UIHandPanel`, `UIGameInputView`, and `LevelList.GetLevel`; added `ControllerType.Custom` (`Input.touchCount > 0`) handling to `Rewired/ReInput.cs`.
    - Hygiene: cleaned decompiler comments (and `)(object)` casts where present) across 12 `Assembly-CSharp-firstpass` ES3 files (`ES3Writer.cs`, `ES3Reader.cs`, `ES3Cloud.cs`, `ES3Reflection.cs`, `ES3Data.cs`, `ES3IdRefDictionary.cs`, `ES3RefIdDictionary.cs`, `UnbufferedCryptoStream.cs`, `ES3WebClass.cs`, `ES3JSONReader.cs`, `ES3ComponentType.cs`, `ES3CollectionType.cs`) and normalized the remaining 74 lone-LF `.cs` files in `Assets/Scripts/Assembly-CSharp/` to CRLF.
  - **Phase 4 live UnityMCP verification (`GolfPeaks_Rebuild@dd33df77fc1ea99d` at `1920x1080` Landscape, `diag=15.30"`):**
    - `compile_errors: 0`, `shader_errors: 0`, `console_errors: 0`; `failed_checks: []`, `passed_checks: 6` (Checks 1-6 passed, `extra_fixes_applied: []`); all 208 `Assets/Sprite/*.asset` files stayed byte-identical across `refresh_unity` reimport.
    - Verified Check 1 (`IsHorizontal=true`, `IsTablet=false`, `HorizontalPanel` + Quit button active/interactable on boot, after Credits Back, after Credits secret level round-trip, and after Play restart), Check 2 (all 4 scenes `intro.unity=6 GO`, `menu.unity=399 GO`, `game.unity=193 GO`, `credits.unity=60 GO` with `0` Missing Scripts and `0` hex/GUID or `UnityEngine-Recorder` objects), Check 3 (`roll_1` `UITutorialSwipePanel` + `roll_4` `UITutorialCardSelectPanel` `200x200` bounds), Check 4 (`UITouchMarkerWidget` + `BallAimVisual` NE `markerZ=270, aimY=90` and NW `markerZ=0, aimY=0`), Check 5 (`UNLOCK ALL LEVELS` `lineCount=1, fontSize=29.95`, `PullControls` `Regular`/`Inverted`, `en-US`->`pl-PL` (`Polski`/`Normalne`)->`en-US`, AudioMixer `mus_volume`/`sfx_volume` `-3.10 dB`->`-4.44 dB`->`-100.00 dB`->restored, BatterySaver `30`<->`120` FPS, `UICardView` corners `[760.0..1160.0, 73.2..373.2]` inside `[0..1920, 0..1080]`, NW shot + Undo + Restart, NE shot victory unlocking `1-2`, `SaveData.ES3` persisting `lev_1-1` without `lic_validity`/`lic_graceperiod`, `1 / 120` -> `ClearSaveDataAndReloadGame` `0 / 120` with no recreated `SaveData.ES3`), and Check 6 (visual inspection of all 6 screenshots + deletion of temporary `Assets/Editor/TempVerifyB66.cs(.meta)` and test `.ES3` files, Editor returned to idle Edit mode on `Assets/Scenes/menu.unity`).
    - Report & screenshots (`C:\Users\vclmi\.gemini\antigravity\brain\afdf6455-d156-4aee-bf4c-cbd7cd3fcd17\scratch\`): `verify_b66_report.txt`, `verify_b66_menu_quit.png`, `verify_b66_credits.png`, `verify_b66_lv1_tutorial.png`, `verify_b66_lv1_aim_ne.png`, `verify_b66_lv1_aim_nw.png`, `verify_b66_options.png`.
  - **Phase 5 final audit counts:** across all `282` `.cs` files in `Assets/Scripts/Assembly-CSharp/` (`260` non-excluded = `250` core + `10` `Rewired`, `22` excluded = `8` `ES2*` + `7` `Agens/` + `7` `GolfEditor/`): `0` lone-LF files, `0` C# comments (`UIOtherGamesSection.cs` has only `"https://afterburn.games"` inside a string literal), `0` `)(object)` casts in the `260` non-excluded files (only untouched `GolfEditor/GolfEditor.cs` [2] and `GolfEditor/TileElement.cs` [1] retain `)(object)`), and `0` `"P5 "` debug logs across `Assets/Scripts/**/*.cs`. In `Assets/Plugins/Assembly-CSharp-firstpass/` (`277` `.cs` files): `0` lone-LF files, and all `ES3` files (including the `12` Batch 66 cleaned files) have `0` comments and `0` `)(object)` casts (only `7` untouched `ES2*` files retain comments and `8` retain `)(object)` casts). Across `Assets/` (`1464` remaining `.meta` files): `0` `.meta` GUIDs changed during Batch 66 (the `10` Rewired `.meta` brace cleanups preserved all GUIDs; `59` deleted `.meta`s match Batch 66's `59` deleted unused assets alongside `207` Batch 62 `_Reconstruction/removed/` `.meta`s and `2` Batch 61 plugin DLL `.meta`s); `0` leftover temporary verification scripts in `Assets/Editor/` (`P5Build.cs`, `P5PlayTest.cs`, `AudioMixerPostprocessor.cs` are pre-existing); `0` `.ES3` files in `LocalLow`; no APK built during Batch 66; and `git log -1` remains `0c0443d` (no new commit).

- Batch 67 (Scene/UI/ARM64/ES3/Cpp2IL fixes, live UnityMCP verification, final audit):
  - **Scene, sprite & transition fixes:**
    - `Assets/Scripts/Assembly-CSharp/MenuFlow.cs`: replaced `Color.black` with `CreditsUIManager.TRANSITION_COLOR` in `ShowCredits()` (line 140) and `HandleTransitionFromCredits()` (line 235) per ARM64 `0x15D62CC` & `0x15D0594`, eliminating the black flash/iris transition between Menu and Credits.
    - `Assets/Scenes/menu.unity`: restored `ShuffleContents` (`&924`) and `LabelButtonTemplate/Button` (`&742`) `m_AnchorMin` to `{x: 0.45, y: 0}`; set `LabelButtonTemplate/Label` (`&877`) and `ShuffleButtonTemplate/Label` (`&990`) `m_AnchorMax` to `{x: 0.43, y: 1}`; kept `m_enableWordWrapping: 0` and set `m_fontSizeMin: 18` on `&1200`/`&1227`; restored inactive `Keyboard` RectTransform (`&1092`) `m_AnchoredPosition {x: 50, y: -42.5}` and `m_SizeDelta {x: 100.21021, y: 85}` to `ExportedProject` values.
    - `Assets/Scenes/game.unity`: restored `CardAnchors` (`&488`) `m_AnchoredPosition {x: 0, y: -200.00002}` / `m_SizeDelta {x: 0, y: -399.99997}`, `HorizontalLayoutGroup` (`&689`) `m_Top: 50` / `m_Bottom: 100`, and `HorizontalCardViewTemplate` (`&521`) `m_AnchoredPosition {x: 250, y: -74}` / `m_Pivot {x: 0.5, y: 0.25}` so hand cards do not overlap `EndBlock` in `level1_9` (`roll_9`).
    - `Assets/Sprite/tex_ui_worldselect_frame.asset` & `Assets/Sprite/tex_arrow_v2_drag.asset`: restored untrimmed `m_Rect` (`128x128` and `256x256`), zeroed `m_Offset`, centered `m_Pivot {x: 0.5, y: 0.5}`, and restored `m_RD.textureRectOffset` (`{0.0267, 0}` and `{26.0267, 196.0267}`).
  - **ARM64 parity, input/lifecycle & null-safety fixes:**
    - `Assets/Scripts/Assembly-CSharp/LSTools/AUIBehaviour.cs`: changed fade denominator offset (line 152) from `+ 1f` to `+ float.Epsilon` per ARM64 `0x1618D6C` (`0x00000001`), keeping constructor defaults `(1f, 1f, 1f)` (`0x1618878`).
    - `Assets/Scripts/Assembly-CSharp/UICardView.cs`: changed `InitializeBackground()` (line 352) to activate `m_Frame.gameObject` instead of `m_Background.gameObject` (`0x15EA9F8`) and `HandleAnchorPositionChanged()` (line 394) divisor to `ANIMATION_SPEED` (`250f`, `0x15EAE78`).
    - `Assets/Scripts/Assembly-CSharp/Rewired/ReInput.cs` & `MenuLevelSelectState.cs`: snapshotted `m_LastActiveControllerChanged` to an array in `NotifyActiveControllerChanged()` while retaining `Contains()` deduplication; added `RemoveLastActiveControllerChangedDelegate(HandleInputSourceChanged)` in `MenuLevelSelectState.HandleLeave()`.
    - `Assets/Scripts/Assembly-CSharp/OptionsManager.cs` & `LocalizationManager.cs`: added null/empty guards in `Language` getter/setter, `Str2Res`, `MuteSound` (`Count >= 2`), `Localize()`, `GetLanguage()`, and `GetTextForLanguage()`, keeping `QualitySettings.vSyncCount = 0` untouched.
  - **ES3, Cpp2IL & ES2 comment cleanup (`Assets/Plugins/Assembly-CSharp-firstpass/`):**
    - `ES3.cs` & `ES3File.cs`: added `ES3Storage.GetDirectoryTargetPath()` for settings-only directory overloads, `ES3Storage.DecodeEntry<T>(ES3Data, T)` JSON `null` -> `defaultValue` handling, `JsonKind` validation + `JsonKind.Object` custom object support, `UsesCache()` exclusion during `SyncCache`, and rollback-safe `.bak` move in `WriteRawBytesInternal`.
    - Fixed leftover Cpp2IL artifacts across 9 files: `ES3Data.cs` (direct null check), `ES3JSONReader.cs` (removed boxed-int-difference/bitwise-not checks), `ES3JSONWriter.cs` (`float`/`double`/`char` parameter writes), `ES3FileStream.cs` (wired `base(...)`, `GetPath`, `GetFileAccess`, `!isDisposed`), `UnbufferedCryptoStream.cs` (field init + `!isReadStream && alg != null && stream != null`), `ES3IdRefDictionary.cs` (`a == b`), `ES3RefIdDictionary.cs` (`a == b`), `ES3Reflection.cs` (`throw new NullReferenceException()`), and `ES3CollectionType.cs` (`eS3Type == null` + `elementTypes.Length > 0`).
    - Removed ILSpy `//` comments across 7 `ES2*` files (`ES2Auto.cs`, `ES2AutoSaveManager.cs`, `ES2FilenameData.cs`, `ES2Keys.cs`, `ES2Reader.cs`, `ES2Web.cs`, `ES2Writer.cs`) with CRLF and stub bodies preserved.
  - **Live UnityMCP verification & extra runtime fixes:**
    - Extra fixes applied during verification: `AchievementManager.cs` (`Application.isEditor` early return in `UnlockAchievement()`), `GolfManager.cs` (`[NonSerialized] m_IsInitialized` backing field for `IsInitialized` + `s_ApplicationIsQuitting` guard in `PlaySFX`/`StopSFX`), and `LSTools/ASISingleton.cs` (`m_ApplicationIsQuitting` guard in `Instance` getter).
    - Verification (`1920x1080` Landscape, `verify_b67_report.json`): `compile_errors: 0`, `shader_errors: 0`, `console_errors: 0`, `warnings_count: 0`, `23` passed checks (`Check0`..`Check4`), `0` failed checks, and `7/7` screenshots verified (`C:\Users\vclmi\.gemini\antigravity\brain\7eb1bb2b-bbba-4faf-a3a0-45adabaea127\scratch\verify_b67_*.png`).
  - **Final audit counts:**
    - `Assets/Scripts/Assembly-CSharp/**/*.cs` (`282` files): `0` lone-LF files, `0` C# comments outside string literals, `0` `)(object)` casts in non-excluded files (`GolfEditor/GolfEditor.cs` [2] and `GolfEditor/TileElement.cs` [1] retain `)(object)` as excluded files), and `0` `"P5 "` logs across `Assets/Scripts/**/*.cs`.
    - `Assets/Plugins/Assembly-CSharp-firstpass/**/*.cs` (`277` files): `0` lone-LF files, `0` comments in `ES3*` files (and `0` comments across all `277` files after cleaning the `7` `ES2*` files; `8` `ES2*` files retain `)(object)` casts).
    - `.meta` GUIDs across `Assets/` (`1464` `.meta` files): `0` `.meta` GUID changes in Batch 67 (`0` `.meta` files touched on `2026-11-22`; `git diff -- "*.meta"` shows only the `266` previously deleted `.meta`s and the `2` pre-existing `2026-11-11` Batch 61 plugin `.meta`s `System.Runtime.CompilerServices.Unsafe.dll.meta` and `__Generated.dll.meta` with `0` references to old HEAD GUIDs in `Assets/`). `Assets/Plugins/UnityEngine.UI.dll` (`d3e719b59ab71ba3f6b398058c866280`) and all authentic quirks/offline stubs remain intact.
    - `Assets/Editor/`: `0` leftover `TempVerify*` scripts (`P5Build.cs`, `P5PlayTest.cs`, `AudioMixerPostprocessor.cs` are pre-existing). `%USERPROFILE%\AppData\LocalLow\Afterburn\Golf Peaks\`: `0` leftover `.ES3` files (test `SaveData.ES3` and `Settings.ES3` written during Play-mode teardown were cleaned up). No APK built; `git log -1` remains `0c0443d`.

### Reference data (outside repo)

- `../GolfPeaks_analysis/il2cpp_dump/`: `dump.cs`, `method_rva.tsv` (`rva<TAB>name<TAB>signature`), `stringliteral.json`.
- `../GolfPeaks_analysis/ghidra_project/`: project + `decomp_core/`, `decomp_easing/`, `list_*.tsv`.
- `../GolfPeaks_analysis/decompiled_recovered3_cs9/Assembly-CSharp/`: scaffolding only (mangled, RVA -0x4000).
- `../GolfPeaks_analysis/libil2cpp.so`; LLVM tools under Unity's AndroidPlayer NDK `...\llvm\prebuilt\windows-x86_64\bin`.

### Next steps

1. P3 Editor-playable rebuild is **done** (Batches 1-67): Batch 62 completed the level-select cluster and TMP
   shader replacement; Batch 63 (Waves 1-2) reconstructed the remaining gameplay states, actions, `Ball`, touch/aim,
   UI widgets, `LSTools`, data/audio/platform classes, `Rewired\ComponentControls\TouchPad.cs`, and fixed the
   `Assets/Scenes/game.unity &659` GUID swap; Batch 64 (Waves 3-5) restored custom shaders (`GolfCards/Block`,
   `Sprites/Z Write`, `Sprites/Z Write Fog`), local `ES3` persistence (`ES3.cs`/`ES3File.cs`), `CameraController`
   Cinemachine fallback driving, `Rewired/Player.cs` keyboard/mouse bindings, and Wave 4 runtime fixes; Batch 65
   completed gameplay/UI/audio/save fixes and initial 4-scene Play verification; Batch 66 resolved UI `Sprite` rects/pivots,
   layout bounds, `IsTablet`/Quit persistence, scene missing scripts/`UnityEngine-Recorder` cleanup, unused asset deletions,
   and C# fixes; and Batch 67 fixed Menu/Credits transition color (`CreditsUIManager.TRANSITION_COLOR`), Options/CardAnchors
   layouts & inactive `Keyboard` RectTransform, `tex_ui_worldselect_frame`/`tex_arrow_v2_drag` rects, `AUIBehaviour`/`UICardView`
   ARM64 parity, `ReInput`/`MenuLevelSelectState` delegate handling, `OptionsManager`/`LocalizationManager` null guards,
   `ES3`/`ES3File` + 9 `ES3Internal`/`ES3Types` Cpp2IL fixes, 7 `ES2*` comment cleanups, and 3 Play-mode runtime fixes
   (`AchievementManager`, `GolfManager`, `ASISingleton`), passing all 23 live UnityMCP checks at `1920x1080` Landscape
   (`0` compile/shader/console/warning errors, `0` failed checks, `7/7` screenshots verified).
2. P6 status is **partial**: name-level coverage cross-check is done (every `Assembly-CSharp`/`Assembly-CSharp-firstpass`
   class with methods has a matching `.cs` and every non-accessor method name is present), Wave 1-5 & Batches 65-67
   ARM64 body reconstruction/audits covered the gameplay/UI/LSTools/data/ES3 clusters, and Batch 67 final audit verified
   across all `282` `Assets/Scripts/Assembly-CSharp/**/*.cs` files (`0` lone-LF, `0` C# comments, `0` `)(object)` casts in
   non-excluded files; only excluded `GolfEditor/GolfEditor.cs` [2] and `GolfEditor/TileElement.cs` [1] retain `)(object)`),
   all `277` `Assets/Plugins/Assembly-CSharp-firstpass/**/*.cs` files (`0` lone-LF, `0` C# comments in `ES3*` or any `firstpass`
   file after cleaning the 7 `ES2*` files; `8` `ES2*` files retain `)(object)`), `0` `"P5 "` debug logs in `Assets/Scripts/**/*.cs`,
   `0` Batch 67 `.meta` GUID changes, `0` leftover `TempVerify*` scripts in `Assets/Editor/`, and `0` leftover `.ES3` files in `%USERPROFILE%\AppData\LocalLow\Afterburn\Golf Peaks\`.
   Intentional offline/editor-only stubs remain in `AndroidCloudSaveManager`, `ACloudSaveManager`, `IOSCloudSaveManager`,
   `CheckLVLButton`, `LocalizationSync`, `GolfEditor`, and `ES2*`.
3. P4 offline stubs are **done** (batch 60): `LicenseManager.HandleLicenseCheck` grants a permanent license,
   `PlatformManager.InitializeAndroid` bypasses Play Games sign-in, and `AndroidCloudSaveManager.Initialize` sets
   `CloudInitialized`/`LoadFinished` immediately.
4. P5 status is **skipped** for the current post-Wave-4 pass: APK rebuild and on-device smoke testing were not
   requested/skipped after Wave 4 (Batch 61 earlier built an arm64 APK at `_Reconstruction/tmp/GolfPeaks-rebuild.apk`
   before Waves 1-4; `Libs/Rewired_*` P/Invoke module names remain unrecoverable and no Android device smoke test
   has been run).

Known literal values already confirmed: `"Hide"` (EndBlock), `"IsSwallow"` (QuicksandBlock),
`"SetBounce"` / `"SetSmallBounce"` (SpringBlock), and the portal error format
`"[PortalBlock] No connected portal found for block <{0},{1}>!"`.
