# Legacy-to-canonical reuse audit

Audit date: 2026-10-12. Read-only: no source, test, golden, plan or progress file was changed, and no test, build, native process or Unity run was executed. Every pass cited here is **historical and scoped** to its pinned artifact. Nothing here promotes a stage, closes a gate or authorizes implementation. C3 remains OPEN; C4 remains gated.

Companion design input: [ProductionActivationInventory](ProductionActivationInventory.md), which lists the canonical owner chain and its fixture seams. This audit asks which **earlier (legacy) production components** can carry over into that chain.

## 1. The two implementations

| | Legacy production path ("shipping179") | Canonical native-VM path |
|---|---|---|
| Host / builder | [TitleScreen.cs](<../Ported Game/Assets/Scripts/TitleScreen.cs>) (12,452 lines, MonoBehaviour) → [GameSession.cs](<../Ported Game/Assets/Scripts/GameSession.cs>) | Probe-only builder [NativeJoinedRawBinding.cs](<../Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs>) (`--native-startup-title364`) |
| VM | shared [Sys4Vm.cs](<../Ported Game/Assets/Scripts/Sys4Vm.cs>) with legacy state owners ([Sys4Vm.cs:666-696](<../Ported Game/Assets/Scripts/Sys4Vm.cs#L666>)) | same `Sys4Vm`, plus native seams attached by `AttachRecordedNativePresentation` ([Sys4Vm.cs:309](<../Ported Game/Assets/Scripts/Sys4Vm.cs#L309>)) |
| Rendering | CPU compositor `Sys4RenderPreview` + `Sys4RenderState`/`Sys4FieldRenderState` | `Sys4PreparedTargetRaster` (native GPU plugin `Tools/Native/TargetRaster`) + record/range/queue/transition owners |
| Text | `Sys4TextState`, `Sys4MessagePresentationModel`, `Sys4GlyphRasterizer` | `Sys4NativeAdvText` + sealed prepared font graph |
| Audio | `Sys4AudioState` → Unity `Sys4AudioPresenter` ([TitleScreen.cs:159](<../Ported Game/Assets/Scripts/TitleScreen.cs#L159>)) | native Sound boot/bank/PCM/WavePCM/Ogg owners, proven in probes under diagnostic mute (Progress492–497) |
| Startup | host title buttons; `StartNewGame` uses a bootstrap VM running INIT/INIT2, then **transplants** globals and pre-resolves SC0000/SC2000/SC2500/SC4500 ([GameSession.cs:749-817](<../Ported Game/Assets/Scripts/GameSession.cs#L749>)) | SYSTEM4 → authored TITLE → GAMESTART → SC0000 → FIELD → scheduled SC2000/SC2500 (Progress498–519) |
| Furthest reach | First battle complete, animated and compact, **from the protected checkpoint** (Load Data): nine 0x236 movies, strikes 6/1/6, REWARD/ADDITEM item624, 13 SC4500 acknowledgements, controllable FIELD `C8@5284`, savev4 replay ([CombatRequirements.md:2321](CombatRequirements.md), Build179 section at [CombatRequirements.md:1622](CombatRequirements.md)) | Fresh start to the turn-2 FIELD wait. Selecting the actor opens SELBOMB, which stops at the 0xA3 tag-12 read (Progress520). Type3 queue and blur are **unwired** (521/522) |
| Working binary | `Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll` SHA-256 `5a652190…c6e37f53`, rehashed today. It equals the Build179 identity in [Build179AnimatedComparison.json](<../Tools/Artifacts/CombatC3Animated/Unity/Build179AnimatedComparison.json>). The working tree has changed since. | No production binary. Evidence is probe manifests `Tools/Artifacts/CombatC3Animated/Native*5xxAcceptance.json` |

Production never connects the canonical chain. `GameSession.NativePresentationFactory` ([GameSession.cs:415](<../Ported Game/Assets/Scripts/GameSession.cs#L415>)) is never set by `TitleScreen`, and `AttachRecordedNativePresentation`, `Sys4NativeAdvText` and `Sys4PreparedTargetRaster` have no production consumer. A grep across `Assets/Scripts`, `Assets/Editor` and the probe confirms this.

**Working implementation vs historical proof.** The only *working* artifact is the Build179 player above, which is legacy presentation. All canonical results, and all legacy results from builds after 179, are historical probe/Unity-Tier2 proofs. None is a runnable production feature.

## 2. Reuse matrix

Class: **1** directly reusable · **2** reusable with integration changes · **3** superseded by canonical VM functionality · **4** uncertain/unverified.

### Gameplay state, combat and scheduling

| Component | Files | Class | Evidence / tests | Notes |
|---|---|---|---|---|
| Parser + VM core (integer/pointer/array/control flow, 0x12F stable pair-key sort, instruction indices) | [Sys4ScriptParser.cs](<../Ported Game/Assets/Scripts/Sys4ScriptParser.cs>), [Sys4Vm.cs](<../Ported Game/Assets/Scripts/Sys4Vm.cs>), `Sys4Integer*.cs`, [Sys4IndexReader.cs](<../Ported Game/Assets/Scripts/Sys4IndexReader.cs>) | 1 | C2 217-assertion exchange fixture (`ExchangeFixtureProof.cs`, `ExchangeCalculationTrace.cs`); `IntegerCellTests.cs`, `PairKeySortTests.cs`; in-player `TestVmValueOperations`/`TestVmControlFlow` ([TitleScreen.cs:11811](<../Ported Game/Assets/Scripts/TitleScreen.cs#L11811>), [12034](<../Ported Game/Assets/Scripts/TitleScreen.cs#L12034>)); NativeStartupParser333 | Already shared by both paths. No second combat engine exists: authored CALCDMG/COMMITBTL/ADDEXP/REWARD/ADDITEM own outcomes ([CombatFirstBattleIntegration.md](CombatFirstBattleIntegration.md)). |
| Legacy first-battle route as structural oracle | `RunCompactBattleProbe` [TitleScreen.cs:3211](<../Ported Game/Assets/Scripts/TitleScreen.cs#L3211>), `RunWorkspacePathProbe` [2893](<../Ported Game/Assets/Scripts/TitleScreen.cs#L2893>); `Tools/Automation/Test-C3Player.ps1` | 2 | Route1–3, Route4Journal; `CombatC3Compact/*`; Build179 comparisons | Use it to check sequence, movie count, reward path and acknowledgement count on the canonical route. **Numbers transfer only under matched RNG/state:** legacy seeds from the checkpoint, while the canonical route uses the synthetic `Sys4NativeConstructorRandom.Prepare(1000u)`. |
| Battle movie runtime + catalog + journal | [Sys4PreparedBattleMovieRuntime.cs](<../Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs>), [Sys4BattleMovieCatalog.cs](<../Ported Game/Assets/Scripts/Sys4BattleMovieCatalog.cs>), [WorkspaceMovieJournal.cs](<../Ported Game/Assets/Scripts/WorkspaceMovieJournal.cs>) | 1 (component) / 2 (wiring) | Production attaches it on Load ([TitleScreen.cs:1781-1786](<../Ported Game/Assets/Scripts/TitleScreen.cs#L1781>)); the probe attaches it too (inventory step 8); `PreparedNativeMovie*Tests.cs`; [CombatC3Timing.md](CombatC3Timing.md) | Do not rebuild it. The canonical route has not reached 0x236. Default-vs-SystemClock cadence is still unaccepted. |
| Legacy new-game bootstrap (bootstrap VM, INIT/INIT2 snapshot transplant, pre-resolved SC scripts, fixed contexts 29/30/31) | [GameSession.cs:749-893](<../Ported Game/Assets/Scripts/GameSession.cs#L749>) | 3 | [SrpgRuntime.md](SrpgRuntime.md) | Replaced by canonical SYSTEM4 scheduling (517/519). Gate 3 forbids legacy checkpoint reconstruction. |
| Legacy scheduling heuristics (512-continuation safeguard, 16 ms animation ageing per StepLimit continuation) | `GameSession.Tick`, `StepFrame` | 3 | [CombatRequirements.md:2321](CombatRequirements.md) records both as non-authored | Replaced by the native 00411A40 pass driver and the manager clock. |
| Session shell (recorded inputs/host events, frame limits, v5 native policy seam) | [GameSession.cs:404-540](<../Ported Game/Assets/Scripts/GameSession.cs#L404>), [1038-1100](<../Ported Game/Assets/Scripts/GameSession.cs#L1038>) | 2 | NativeSession204 (`NativeSessionSaveTests.cs`, `Test-UnityNativeSessionSave.ps1`) | Install the factory here. Its strict non-rendering fixture rejects raster/movie/window work. |

### Rendering and text

| Component | Files | Class | Evidence / tests | Notes |
|---|---|---|---|---|
| CPU compositor and field replay caches | [Sys4RenderPreview.cs](<../Ported Game/Assets/Scripts/Sys4RenderPreview.cs>), [Sys4RenderState.cs](<../Ported Game/Assets/Scripts/Sys4RenderState.cs>), `Sys4SpriteBatchState`, `Sys4TransitionState` | 3 | `TestVmRenderState`/`TestVmFieldRenderState` ([TitleScreen.cs:9020](<../Ported Game/Assets/Scripts/TitleScreen.cs#L9020>), [10096](<../Ported Game/Assets/Scripts/TitleScreen.cs#L10096>)); Build46/125/179 pixel hashes | Keep as legacy regression only. Its user-accepted FIELD/forecast pixels are not native-presentation proof. |
| Legacy text/glyph stack | `Sys4TextState`, `Sys4MessagePresentationModel`, `Sys4GlyphRasterizer`, `BattleCodePreparation` | 3 | `TestVmTextDraw`, `TestVmFurigana` | Replaced by `Sys4NativeAdvText` (503–512, [NativeAdvText.md](NativeAdvText.md)). |
| SRPG objective overlay | [SrpgObjectivePresentation.cs](<../Ported Game/Assets/Scripts/SrpgObjectivePresentation.cs>) (`SrpgObjectivePresentationModel`, TitleScreen only) | 3 | `TestSrpgObjectivePresentation` | Canonical AIM draws its own objective panel through direct text (Progress517). |
| VFS and media header cache | [ReadOnlyVfs.cs](<../Ported Game/Assets/Scripts/ReadOnlyVfs.cs>) (`LegacyGameVfs`), [VfsMediaCache.cs](<../Ported Game/Assets/Scripts/VfsMediaCache.cs>) | 1 / 2 | `TestVfsPrecedence`; header-cache override/restore fixtures (CombatRequirements.md:2321) | The VFS is already shared. The header cache is production-only and could reduce canonical cold preparation (fonts ≈12 s; post-C3 target ≤2 s). |

### Audio

| Component | Files | Class | Evidence / tests | Notes |
|---|---|---|---|---|
| Audio bank state, plus native forwarding for 0xB4/B5/BA/B6 | [Sys4AudioState.cs](<../Ported Game/Assets/Scripts/Sys4AudioState.cs>) | 2 | `TestVmAudioState` and BGM tests ([TitleScreen.cs:9476-9849](<../Ported Game/Assets/Scripts/TitleScreen.cs#L9476>)); Progress494–496 | Shared. `ValidateNativeSoundSave` is already in the save path. |
| Unity audible output | [Sys4AudioPresenter.cs](<../Ported Game/Assets/Scripts/Sys4AudioPresenter.cs>) | 4 | ConfigurationAudioParity (user-accepted legacy gate) | It is the only audible production output. The native ring/DirectSound owners are proven only in probes and under mute. **Which object owns the audible device is undecided.** |
| Configuration gain contract (`master*category/10000`, enable Off → 0) | [ConfigurationAudioParity.md](ConfigurationAudioParity.md); [Sys4NativeSoundGain.cs](<../Ported Game/Assets/Scripts/Sys4NativeSoundGain.cs>) | 2 | SoundGain491 | The same arithmetic now exists twice. Reconcile it to one owner. |

### Configuration and input

| Component | Files | Class | Evidence / tests | Notes |
|---|---|---|---|---|
| CONFIG1–5 authored behavior and native current-data/volume/enable/binding opcodes (0xC5/C6/C7/1BA/1A2/106/107) | VM handlers in `Sys4Vm.cs`; host entry `StartConfiguration` [GameSession.cs:664-695](<../Ported Game/Assets/Scripts/GameSession.cs#L664>) | 1 (opcodes) / 2 (entry) | `TestVmConfigurationAndBits` [TitleScreen.cs:8829](<../Ported Game/Assets/Scripts/TitleScreen.cs#L8829>); `Ported Game/TestArtifacts/visible-configuration-*`; [ConfigurationCharacterParity.md](ConfigurationCharacterParity.md), [ConfigurationGamepadParity.md](ConfigurationGamepadParity.md) | The legacy host launches CONFIG.BIN through a bootstrap-VM transplant. On the canonical route it must be reached through the authored TITLE item, which has never been exercised. Disk persistence is PP3. |
| Legacy input and gamepad | [Sys4InputState.cs](<../Ported Game/Assets/Scripts/Sys4InputState.cs>), [LegacyGamepadDevice.cs](<../Ported Game/Assets/Scripts/LegacyGamepadDevice.cs>), [UnitySys4InputAdapter.cs](<../Ported Game/Assets/Scripts/UnitySys4InputAdapter.cs>) | 2 | `TestVmInputState` [TitleScreen.cs:10347](<../Ported Game/Assets/Scripts/TitleScreen.cs#L10347>), `TestLegacyGamepadDetection` [12282](<../Ported Game/Assets/Scripts/TitleScreen.cs#L12282>); physical TITLE/VN/CONFIG/Combat checks (user-accepted) | The canonical side is `Sys4NativeDeviceInput`/`Sys4NativeJoystickInput`/`Sys4NativeWindowInput`. The WinMM contract is the same, so connect the accepted device to the native owners rather than reimplementing it. |
| Host-clock helpers | [CombatHostClock.cs](<../Ported Game/Assets/Scripts/CombatHostClock.cs>), [ForecastHostClock.cs](<../Ported Game/Assets/Scripts/ForecastHostClock.cs>), [ImmediatePresentationWork.cs](<../Ported Game/Assets/Scripts/ImmediatePresentationWork.cs>) | 3 (clocks) / 2 (atomic-publication pattern) | `ForecastClockTests.cs`, `ContinuationClockTests.cs` | Recorded native clocks ([WorkspaceHostClockJournal.cs](<../Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs>)) replace these clocks. The immediate-publication requirement stays. |

### Gallery / Eushully's Room

| Component | Files | Class | Evidence / tests | Notes |
|---|---|---|---|---|
| Opaque catalogs (Gallery/Replay/BGM) | [GalleryCgCatalog.cs](<../Ported Game/Assets/Scripts/GalleryCgCatalog.cs>), [ReplaySceneCatalog.cs](<../Ported Game/Assets/Scripts/ReplaySceneCatalog.cs>), [BgmRoomCatalog.cs](<../Ported Game/Assets/Scripts/BgmRoomCatalog.cs>) | 1 | `TestCollectionCatalogPredicates` [TitleScreen.cs:8398](<../Ported Game/Assets/Scripts/TitleScreen.cs#L8398>); `Test-CgmodeViewerControlFlow.ps1`, `Test-MmodeCatalogControlFlow.ps1` | These are numeric predicates from authored INIT2/CGINIT and do not depend on presentation. |
| Registered-scene guard | [RegisteredSceneSafetyPolicy.cs](<../Ported Game/Assets/Scripts/RegisteredSceneSafetyPolicy.cs>) | 1 (predicate) / 2 (hooks) | `TestRegisteredSceneSafetyPolicy` [TitleScreen.cs:8310](<../Ported Game/Assets/Scripts/TitleScreen.cs#L8310>) | It keys on VM global `0xFEC10`. CG/voice/message hooks must be re-bound to the canonical text and sound owners. |
| Shell and Appendix presentation guards | [CollectionShellPresentationPolicy.cs](<../Ported Game/Assets/Scripts/CollectionShellPresentationPolicy.cs>) (`MustBlacken(script, Sys4LayerRecord)`), [AppendixPresentationPolicy.cs](<../Ported Game/Assets/Scripts/AppendixPresentationPolicy.cs>) (`Sys4RenderState`) | 2 — **blocking** | User-confirmed shell/Cancel, BGM and Appendix checks ([EushullyRoomCollection.md](EushullyRoomCollection.md)); `Test-HosokuAppendixStructure.ps1`; `TestEushullyRoomOverview` [TitleScreen.cs:6548](<../Ported Game/Assets/Scripts/TitleScreen.cs#L6548>) | Both guards are bound to **legacy layer types**. Canonical presentation has no `Sys4LayerRecord`. Under the quarantine, a canonical Gallery/Replay/Appendix entry is **not permitted** until protected sources are excluded *before VFS resolution* in the canonical loader (`Sys4PreparedCachedImageLoader`) and destination records are blackened. |

### Save / load and persistence

| Component | Files | Class | Evidence / tests | Notes |
|---|---|---|---|---|
| Workspace saves v1–v4, protected QUICKSAVE/backup (format1) | [WorkspaceSaveService.cs](<../Ported Game/Assets/Scripts/WorkspaceSaveService.cs>) (`FormatVersion=4`) | 3 for C3 acceptance; keep as regressions | Route4Journal, savev3/v4 ([CombatCheckpointConfiguration.md](CombatCheckpointConfiguration.md)) | Ineligible for native-timing acceptance ([NativePresentationSaveMigration.md](NativePresentationSaveMigration.md)). Never migrate or synthesize timestamps. |
| v5 recorded native policy + host clock journal | `WorkspaceSaveService` (`NativeFormatVersion=5`), [WorkspaceNativePresentationPolicy.cs](<../Ported Game/Assets/Scripts/WorkspaceNativePresentationPolicy.cs>), `WorkspaceHostClockJournal` | 2 | NativeSession204Acceptance.json; `HostClockJournalTests.cs`, `MovieJournalTests.cs` | Extend this rather than creating a new format. Gate 4 still needs every producer/source/device/allocation owner versioned. |
| Native S4SD | `Tools/Probes/NativeSaveProbe`, `Test-NativeSave*.ps1` | 4 | [SaveFormat.md](SaveFormat.md) | Parked until PP3B. |

### Cross-cutting tooling

| Component | Class | Notes |
|---|---|---|
| Gameplay budget tooling: `Compare-C3GameplayBudgets.ps1`, `Test-C3GameplayBudgetGate.ps1`, `Compare-C3BattlePresentation.py`, `RunWorkspacePerformanceProbe`/`RunWorkspaceLiveFrameProbe` ([TitleScreen.cs:1881](<../Ported Game/Assets/Scripts/TitleScreen.cs#L1881>), [3649](<../Ported Game/Assets/Scripts/TitleScreen.cs#L3649>)) | 2 | These are the gate-6 harnesses. They currently assume the legacy checkpoint and compositor. |
| In-player suite `RunAutomatedTest` ([TitleScreen.cs:3858-6548](<../Ported Game/Assets/Scripts/TitleScreen.cs#L3858>)) and the `Test*` methods (to line 12364) | 1 as legacy regressions | Many tests check VM semantics shared by both paths. Presentation tests check the legacy owners only. |
| `TableClickDriver.cs` (authored-state input driver) | 1 | It already follows the legacy tutorial input choices (cells 22/23, BUNKI row 0; [CanonicalFieldInteraction.md](CanonicalFieldInteraction.md)). |

### Uncertain / unverified (class 4 summary)

- **Canonical frame budget:** unmeasured (progress matrix: "Representative active frame budget unknown"). The legacy 16.67 ms profiles (Player125/Build179) apply only to the legacy compositor and do not transfer.
- **Device ownership:** Unity device vs native D3D9 raster device, and frame scheduling (VM pass per Unity frame vs native pump). These are open in ProductionActivationInventory.
- **Audible native audio, and BGM/voice restoration:** not proven on any production path.
- **Canonical BTL:** the canonical route has not reached 0x236/23F, BTANINIT, rewards or SC4500. The SELBOMB tag-12 stop and the type3 queue (557C30 seam) are open.
- **Canonical ROOM/CONFIG/Load Data:** no canonical entry exists. TITLE items other than New Game have not been driven.
- **Darkshade topics:** the 31 New Darkshade topics remain uninvestigated ([DarkshadeReconciliation.md](DarkshadeReconciliation.md)).
- **Window/menu/fullscreen:** not implemented on either path ([WindowMenuAndPortOptions.md](WindowMenuAndPortOptions.md)).

## 3. Duplication risks

1. **Dual semantics inside one VM.** Legacy owners are always constructed ([Sys4Vm.cs:666-696](<../Ported Game/Assets/Scripts/Sys4Vm.cs#L666>)), and attached native seams override them only for specific opcodes, e.g. 0x21/22/24/25/28 ([Sys4Vm.cs:1565-1571](<../Ported Game/Assets/Scripts/Sys4Vm.cs#L1565>)), 0x1F4/1F5 ([1608](<../Ported Game/Assets/Scripts/Sys4Vm.cs#L1608>)) and field animation ageing ([968-976](<../Ported Game/Assets/Scripts/Sys4Vm.cs#L968>)). Any opcode without an override can silently mutate legacy presentation state on the canonical route, and saves can serialize both owners.
2. **Two of each stack:** audio output, input/gamepad, text/font, clock, bootstrap and gain arithmetic.
3. **Collection guards** are expressed in legacy layer IDs only.
4. **Builder drift:** the canonical owner chain lives in a probe file. Copying it, along with its probe-only `Check`/trace/foreign-VM logic, into runtime code would create a second, unreviewed builder.

## 4. Missing connections

- `TitleScreen` never sets `GameSession.NativePresentationFactory`, so the v5 policy is not reachable from the UI.
- `AttachRecordedNativePresentation`, `Sys4NativeAdvText`, `Sys4PreparedTargetRaster` and the native sound chain have no production caller.
- Production still uses the six fixture seams from ProductionActivationInventory: range host, input, BGM, clock, constructor random and the movie helper exe.
- No canonical path into ROOM/CONFIG/Load Data exists, and no canonical-record form of the quarantine guards exists.

## 5. Prioritized recommendations

1. **Production builder (gate 3).** Lift the owner chain from `NativeJoinedRawBinding` into one runtime builder with injected seams, and install it as `GameSession.NativePresentationFactory`. Keep the legacy path as an explicit regression profile, and leave probe assertions in the probe.
2. **Single-owner audit test before activation.** With native owners attached, assert that legacy `RenderState`/`FieldRenderState`/`TextState` stay untouched and are not serialized. This detects risk 1 without a refactor.
3. **Re-bind the quarantine guards before any canonical Room entry.** Exclude protected sources in the canonical image loader before VFS resolution, blacken canonical destination records, and re-hook `RegisteredSceneSafetyPolicy` to the native text and sound owners. Port the existing catalog/predicate tests rather than writing new ones.
4. **Combat continuation: reuse, don't rebuild.** Use the legacy Route/Build179 sequence as the structural oracle for the canonical first battle, reuse the movie runtime and journal unchanged, and compare numbers only under matched RNG/state.
5. **Decide the audible-audio owner.** Choose between the native ring and `Sys4AudioPresenter`, then collapse the gain arithmetic onto `Sys4NativeSoundGain` and re-run the ConfigurationAudioParity contract against it.
6. **Keep the accepted controller behavior.** Route `LegacyGamepadDevice` detection through the native joystick/input owners, and keep `TestLegacyGamepadDetection` and the physical checks as regressions.
7. **Performance (gate 6 and the ≤2 s load).** Retarget the legacy budget harnesses at the canonical in-player route, and evaluate `VfsMediaCache` for canonical cold preparation.
8. **Persistence.** Extend v5 for gate 4. Keep v1–v4 and QUICKSAVE/backup untouched as legacy regressions.

## Method and limits

The audit used static source inventory (type/method/consumer greps across `Ported Game/Assets/Scripts`, `Assets/Editor` and `Tools/Probes/CombatBoundaryProbe`), current Plan/CombatRequirements/feature documents, and artifact directory listings. The only executed check was a SHA-256 of the shipping assembly. No protected content was opened. Class assignments are engineering judgements over cited evidence, not native verification. Line numbers refer to the dirty working tree on 2026-10-12.
