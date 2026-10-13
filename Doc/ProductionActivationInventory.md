# Production activation inventory (C3 gate 3 design input)

This inventory is design input, not acceptance. It records how the probe's canonical startup (`Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs`, `TestAdvStartup`, at the 522 source state) wires the runtime owners that GameSession/Unity must eventually host.

The method is a read-only inventory delegated to a `claude-haiku-5-5` subagent (2026-10-12). Its line references were spot-checked by the primary agent: advText@645, presentation attach@160/209, creator@181 and graph.Seal@561 all match.

## Owner chain (runtime wiring, in construction order)

1. **VFS, SYSTEM4 and VM** (L127–150): `LegacyGameVfs`, `Sys4ScriptParser`, `Sys4Vm` (input bank shadow, root script) and `InitializeNativeInitialRootRun`.
2. **Manager and record graph** (L151–155):
   - `Sys4NativeGraphicsWaitState`, then `Sys4NativeRecordRegistry` (rotation commands), then `Surfaces` (fresh ownership/descriptors);
   - `Sys4NativeConfiguredViewState` and `Sys4PreparedConfiguredViewHost`;
   - `Sys4NativeRangeRenderPass`, `Sys4NativeSurfaceTransitionQueue` and `Sys4PreparedGraphicsWaitHost`.
3. **Presentation attach** (L160 or L209 on resume): `vm.AttachRecordedNativePresentation` with clock journal binding, input, BGM, wait, queue and range.
4. **Device and targets** (L161–205):
   - window/device parameters, then `Sys4PreparedTargetRaster` (backbuffer, projection);
   - `Sys4PreparedSpriteRasterHost`, `Sys4PreparedNativeRenderTargets`, `Sys4PreparedRecordRasterHost`;
   - `Sys4PreparedNativeSurfaceWriter` (writer/copier) and `Sys4PreparedNativeSurfaceCreation`;
   - device profile, `Sys4NativeTargetBootstrap`, `Sys4PreparedNativeScratchBootstrap`;
   - `Sys4PreparedType0QueueHost` and `Sys4NativeType0QueueWorker`, then `Sys4PreparedRangeRenderHost`, the opening `Sys4NativeRangeRenderPass` and `Sys4NativeTargetTransition`.
5. **Cold resources:**
   - layout/canvas occurrences (L213–218);
   - `Sys4PreparedCachedImageLoader` and `Sys4PreparedNativeImagePreparation`, then startup/LOGO/TITLE/GAMESTART/SC0000/FIELD images (L232–484);
   - `Sys4NativeAdvLayouts` and the display background (L311–319).
6. **Scripts:** the cached external resolver, preloads and the INIT2/TITLE/FIELD closure (call tables, local call tables), plus the scenario-load boundary resolver (L325–387).
7. **Fonts and text:**
   - bootstrap/layout/catalog/catalog commands, then rebuild, node and graph (transitions, canonical closure, `Seal`) (L490–561);
   - `Sys4PreparedNativeDirectTextState` and `Sys4PreparedNativeFontSession`, with direct-text profiles (`SealTextProfiles`) and the boundary extension (L566–637);
   - `Sys4NativeAdvText` with packets, scenario-load preparation and ellipses, then `Seal` (L645–745).
8. **Movies** (L758–764): `Sys4PreparedBattleMovieRuntime`, native graphics wait/pictures, async source preparation and `WorkspaceMovieJournal`.

## Fixture-shaped pieces attached to the same VM

These are the concrete production gaps:

| Piece | Probe form | Production counterpart needed |
|---|---|---|
| Range host (L30–49 `RangeHost`) | throws on unexpected draw/present | real Unity/presentation range host |
| Input (L17–21 stub; `Sys4NativeDeviceInput` only with flag) | zero masks / queued messages | live `Sys4InputSnapshot` from Unity input, recorded for replay |
| BGM (L22–29 stub) | inert | native Sound/BGM owner with audible output |
| Clock (`WorkspaceHostClockJournal`, synthetic `ownedClock`, L158) | synthetic 16 ms steps, probe sleep delegate | recorded live host clock (journal), lazy-start/manager clocks from real frames |
| Constructor random (`Sys4NativeConstructorRandom.Prepare(1000u)`, L332) | synthetic cold clock fixture | authentic constructor seed source |
| Movie helper (`movie_graph_probe.exe`, L757) | probe helper executable | production movie decode/runtime owner |

Probe-only material — JSON identity/frontier writes, `Check`/`Syn` assertions, the foreign-VM rejection (L747), and the `BeforeInstruction` trace (L749–753) — must not move into runtime code.

## Implications for the builder

- The runtime chain is expressible as one builder with explicit injected seams: clock, input, BGM/sound, presentation range host, movie runtime and constructor seed. The probe is then one client (synthetic seams), and GameSession is another (live seams).
- The cold-preparation steps are deterministic functions of VFS bytes plus the authored closure. They are candidates for a shared preparation stage with recorded setup cost. Measured setup: fonts ≈12 s and images ≈1.4–2.6 s per family in the probe; this must meet the "≤2 s initial load" post-C3 priority.
- The gating flags exist for milestone bisection. Production uses the full chain (all flags true).
- Open questions before implementation:
  - ownership of the Unity device versus the native D3D9 raster device;
  - frame scheduling (VM pass per Unity frame versus the native message pump);
  - versioned persistence of every owner (gate 4).
