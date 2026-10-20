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

## Decision: cold preparation in the builder (2026-10-14)

Step 5 does more than decode images. Most of it pre-allocates surface-creation occurrences (`PrepareOccurrence32`) in the order the route consumes them: the GAMESTART and SC0000 targets, the background helper slots and the 0x223 re-creations. A re-creation beyond a recipe's prepared count fails closed. Retired occurrences are already recycled into their recipe pool, so repeated re-creation of one recipe works.

**Decision.** The builder hosts this cold preparation as an explicit, named first-battle preparation profile:
- it is derived only from authored bytes;
- the probe's assertions about those bytes become fail-closed exceptions in runtime code;
- the probe keeps only its evidence writes.

This covers C3 gate 3's scope: the same owners in GameSession, eligible preparation before immediate actions, and fresh-start progression to the first battle.

**Not decided here, and not needed for C3.** A general whole-game preparation policy, for example on-demand creation of kind 1/2 targets at the native 0x1F8 (as `EnableOnDemandKind0` already does for kind 0), plus an image planner over the full effective corpus. Each needs its own native evidence (allocation timing, sprite destination setup, 0x223 destinations) and its own stall measurement. Until then, an unplanned site stays fail-closed.

## Builder progress

**Slice 1 (2026-10-13): deterministic core.** `Ported Game/Assets/Scripts/Sys4CanonicalSessionCore.cs` now owns steps 1–2 and the presentation attach of step 3 (`AttachPresentation(clock, input, bgm)`). That covers:
- VM root start, with the optional native initial root run;
- manager and record registry with rotation commands;
- fresh source ownership, with optional fresh descriptors;
- configured view state and host with the identity matrix;
- range pass, surface-transition queue and graphics-wait host.

The range host is injected through a factory; the probe passes its fixture `RangeHost`.

The probe's canonical startup (`TestAdvStartup`) is the first client. The resume attach (opening wait, with the queue-target preparation callback and the opening range) stays a direct call, because it binds different seams.

**Proof.** The 523 route harness ran on the refactored probe into `Tools/Artifacts/CombatC3Animated/NativeSessionCore524Route`: PASS, twice identically. All deterministic outputs are byte-identical to the published 523 evidence (`NativeSelect523Route`). Only `native-title364-menu.json` differs; its fade samples hold wall-clock measurements and already differ between repeats of a single binary.

Unity Tier 2 also passed with the new runtime file (`Tools/Artifacts/CombatC3Animated/UnityQueueHost524Frame`).

**Slice 2 (2026-10-14): device and targets (step 4).** `Ported Game/Assets/Scripts/Sys4CanonicalDeviceStack.cs` builds the rendering stack on top of the core, in the proven order:
- the owned 1024×576 window and device parameters (`QueryParameters`; display selection is never consulted);
- the target raster with the device backbuffer and its selected projection, then the sprite raster host (4096-quad preallocation), record raster host, private surface writer/copier, render targets bound to the backbuffer and surface creation;
- the device profile, created render-target source 70002 and the scratch bootstrap (70036/70037/70038, with selected destinations);
- the type0 queue host and worker, the prepared range host, the range pass and the target transition.

The native Present is owned by the builder. The probe's frame readback and present timing are injected hooks (`PresentHooks`), and the transition reports go to an injected sink. The probe's two device assertions became fail-closed exceptions in the builder. The probe keeps its 32×32 offscreen fixture for non-rendering modes.

**Proof.** A 528 route run on the refactored probe (`Tools/Artifacts/CombatC3Animated/NativeDeviceStack529Explore1`) was compared with the published 528 evidence (`NativeBattle528Acceptance2/repeat-0`) by `Tools/Automation/Compare-RouteRun.py`:
- every deterministic file is identical, and every fixed trace run is identical;
- the route records differ only on the classified live-timing paths (movie-poll runs: −55 instructions);
- `native-opening356-resume.json` differs only in the probe's executed-assertion count (1,193,235 → 1,193,234), because the moved assertions now run as runtime exceptions.

Unity Tier 2 passed with the new file (`UnityQueueHost529Frame`).

`Compare-RouteRun.py` itself was validated on the two 528 repeats (equivalent) and on 527 against 528 (correctly rejected).

**Slice 3 (2026-10-14): movies (step 8).** `Ported Game/Assets/Scripts/Sys4CanonicalMovieStack.cs` owns the movie runtime, in the proven order:
- the prepared runtime (helper executable injected);
- native graphics wait on the VM manager clock;
- canonical pictures through the device stack's private writer;
- bounded opening-source preparation;
- the fresh native recording journal;
- the VM movie runtime and the native modal attach.

It also holds the two 528 host policies GameSession must share:
- `AttachBattleEntryPreparation`: before BTL's entry instruction runs, the BTANINIT current-unit sources are prepared one at a time, with a per-source deadline, and fail closed on a timeout. The probe observes it to write its evidence files.
- `IsBlockedHostPass`: a `movie-host-work` stop with nothing executed presents no frame, does not advance the clock and does not count as a pass.

Retirement is the bounded `RetireAsync`.

**Proof.** The 528 route on the refactored probe (`NativeMovieStack529Explore1`) is equivalent to `NativeBattle528Acceptance2/repeat-0` under `Compare-RouteRun.py`. The only difference is the slice-2 assertion count; the movie-poll runs differ by −395 instructions, which is live timing.

Unity Tier 2:
- the first attempt failed in an existing test (`PreparedNativeMoviePictureTests` "warm304 frame no allocation/preparation/stall", which includes a 16.67 ms frame bound). It is retained in `UnityQueueHost529MovieFrame/FAILED.txt` and registered as failure `516c2aa8a8c0e41b41ea9e38`, cause unknown;
- the single rerun passed (`UnityQueueHost529MovieFrameB`).

**Slice 4 (2026-10-14): cold resources (step 5).** `Ported Game/Assets/Scripts/Sys4CanonicalColdResources.cs` is the first-battle cold preparation profile. It runs in the route's order:
- SYSTEM4 layout occurrences and the shared canvas;
- startup images, with the authored key recipe evaluated by the VM;
- LOGO movie canvases and image, and TITLE images;
- GAMESTART targets and images;
- SC0000 targets, background helper slots and their 0x223 re-creations, then SC0000 picture-routine images;
- ADV layouts and the display background.

`Sys4HostKeyCursor` is the one shared host allocation-key cursor; every probe `key++` now goes through it. Route resources are named profile constants: LOGO 17731, GAMESTART 17738 (the TITLE item 0 target), SC0000 109. The LOGO identity check against the immutable Readable BIN stays in the probe.

**Proof.** The 528 route on the refactored probe (`NativeColdResources529Explore1`) is equivalent under `Compare-RouteRun.py`; the movie-poll runs differ by +122 instructions, which is live timing. The probe's assertion count fell by 39, fully accounted for:
- 1 from slice 2;
- 38 recipe checks now run as runtime preconditions: 9 layout definitions, 2 canvas, 3 key recipe, 3 SYSTEM4 image sites, 1 root-run precondition, 2 movie canvases, 2 LOGO recipes, 1 TITLE precondition, 2 × 2 TITLE image sites, 2 GAMESTART targets, 4 GAMESTART recipes, 2 SC0000 target/helper, 2 SC0000 picture sites and 1 background precondition.

Unity Tier 2 passed (`UnityQueueHost529ColdFrame`).

**Slice 5 (2026-10-14): script closure (step 6).** `Ported Game/Assets/Scripts/Sys4CanonicalScriptClosure.cs` runs in the proven order:
- the cached external resolver;
- the reached root INITCONFIG call, now derived from SYSTEM4's authored call-script at 0x684 rather than a probe literal;
- the authored 0x06 preloads under the script-load guard. The constructor random is an injected seam; the probe passes its synthetic cold-clock fixture;
- the literal SYSTEM4 calls up to the INIT2 call (derived from the call-script at 0x92C), then the INIT2 literal closure;
- LOGO/OP/INIT/TITLE;
- the GAMESTART and FIELD (0x1C08) closure, to a fixpoint over literal calls, global and local call tables and SYSTEM4's dynamic call globals;
- the boundary resolver, which tries prepared scripts, then the injected scenario-load boundary, and otherwise fails closed.

The INIT2 identity check against the immutable Readable BIN stays in the probe.

**Proof.** `NativeScriptClosure529Explore1` is equivalent to the slice-4 run (`NativeColdResources529Explore1`). The assertion count fell by 6, matching exactly the 3 fixed preconditions plus SYSTEM4's 3 preload sites.

Unity Tier 2:
- the first attempt failed in an existing movie test ("Canonical native movie callback: real callback warmed publication/render has no allocation/preparation/stall"). It is retained in `UnityQueueHost529ClosureFrame/FAILED.txt` and registered as failure `760e8405d5862028c92942bb`, cause unknown;
- the single rerun passed (`UnityQueueHost529ClosureFrameB`).

This is the second intermittent movie no-stall failure today, after `516c2aa8`. A shared cause is not established. Neither test references the gate-3 files.

**Still fixture-shaped seams:**
- the constructor random (`Sys4NativeConstructorRandom.Prepare(1000u)`);
- the font-link catalog inputs (`NativeStartup351CatalogInputsFinal/catalog-inputs351.json`), needed by slice 7.

**Slice 6 (2026-10-14): FIELD/BTL image planner.** `Ported Game/Assets/Scripts/Sys4CanonicalMapImages.cs` covers the rest of step 5 over the prepared closure, in the route's order:
- SETMAPTEX map, layer and object textures, plus READICON column 6;
- DRAWMINIMAP size recipes;
- DRAWCHP portraits (columns 0..2, divided);
- DRAWCH unit sprites (column 7, key 0xFF00);
- FIELD slot 142 column 8;
- literal 0x1F8 creations;
- the BTL literal key −1 sites, the battlers (columns 11..14), column 9 (divided) and master column 15.

Image ids come only from literal 0x55 writes in closure scripts, and each load site they feed is checked structurally at runtime. The effective-script identity pins stay probe checks: SETMAPTEX, READICON, DRAWCH/SETCH/SETEN, DRAWMINIMAP and DRAWCHP. The probe rebuilds its evidence objects from typed facts, with identical JSON.

**Proof.** `NativeMapImages529Explore1` is equivalent to the slice-5 run. The assertion count fell by 155, exactly 9 + 146:
- 14 + P checks before (including the 4 lookup checks inside `Res`), against 5 hash checks kept in the probe;
- P = 146 is the number of authored map-width writes (`mov global-int[0x4287]`). The Readable corpus has exactly 146, all in MPINIT.

Unity Tier 2 passed (`UnityQueueHost529MapFrame`).

**Slice 7a (2026-10-14): fonts.** `Ported Game/Assets/Scripts/Sys4CanonicalFonts.cs` runs in the proven order:
- bootstrap and layout;
- the boot catalog, enumerated from injected system font-link inputs (`CatalogInputs`, a host seam; the probe supplies the recorded `catalog-inputs351.json` capture and validates it);
- catalog commands with the faces authored by INITCONFIG/CHECKCONFIG;
- rebuild, the initial node and the canonical graph transitions;
- the FIELD-side font closure to a fixpoint, then seal;
- the text state, the direct-text state and the font session.

The compiled font profile is a runtime precondition, and anything else fails closed: the MS Mincho face, with proportional and antialiased rendering. The probe writes its two catalog evidence binaries from the builder's outputs; both are byte-identical.

**Proof.** `NativeFonts529Explore1` is equivalent to the slice-6 run. The assertion count fell by 3,201, exactly 5 fixed + 4 configured-face assignments (2 in INITCONFIG, 2 in CHECKCONFIG, per the Readable corpus) + 3,192 visited closure nodes (the recorded `fontClosure.nodes`). The run used the binary before a rename-only change (`ConfigResource` → `CheckConfigResource`); the next slice's run covers the renamed build.

Unity Tier 2:
- the first attempt failed: the real-movie modal variant had one frame at 20.37 ms. It is retained in `UnityQueueHost529FontsFrame/FAILED.txt` and registered as `93f37711dba31bdf8d2aece4` (performance-budget);
- the single rerun passed (`UnityQueueHost529FontsFrameB`).

**Movie editor-test outliers (open; gate 6).** Today's three Unity Tier 2 failures were each one isolated frame over 16.67 ms (17.78, 18.33 and 20.37 ms). In each, allocation was 0 and there was no upload, against a p95 of about 0.2 ms; the time was in render or publication, not in the update. Cause not established. They must be explained, or shown not to be repeatable, before any gate-6 performance acceptance.

**Slice 7b (2026-10-14): direct text.** `Ported Game/Assets/Scripts/Sys4CanonicalDirectText.cs` prepares the 0x204/0x205 direct-text vocabulary:
- the DRAWCHP panel tables and literals, plus every other 0x204 consumer's reaching authored assignments: literals, global literals, pointer-bound type-5 banks, local strings and bounded native 0x193 combinations;
- the glyph packets per signature and character, and one profile per (text node, effect), sealed into the font session;
- the append-only script-load boundary extension (`PrepareStrings`).

It fills the caller's `directGlobals`/`directBanks`, which the scenario boundary uses.

**Proof.**
- `NativeDirectText529Explore1` is equivalent to the 7a run, which also covers the 7a rename and the NUL-escape fix described below. The assertion count fell by 10,056: 1 effect check plus the planner's double-byte completeness checks. The runtime counter (`DoubleByteChecks`, printed to stdout) ends at 10,075. The other 20 come from the scenario-load extensions after the counted snapshot; that split is inferred from the snapshot timing, not printed separately.
- The first Unity Tier 2 was a genuine compile failure, kept in `UnityQueueHost529DirectFrame/FAILED.txt`. The file used .NET 5+ APIs that Unity's BCL lacks (`ReferenceEqualityComparer`, `Convert.ToHexString`), which the .NET 8 probe accepts. They were replaced by an identity comparer and BitConverter hex, with the same results. Tier 2 then passed (`UnityQueueHost529DirectFrameB`), and the rebuilt route (`NativeDirectText529Explore2`) is fully equivalent to Explore1, assertion count included.

**Also fixed in this slice.** A script-generated splice had put a literal NUL byte into the probe source (the `NCAT351` string literal). It compiled to the same string, but it broke text tools. It was replaced with the escape, and recently edited files were scanned for control bytes (none).

**Slice 7c (2026-10-14): ADV text and the scenario-load boundary.** `Ported Game/Assets/Scripts/Sys4CanonicalAdvText.cs` sets up:
- fresh block ownership;
- the canonical ADV text owner;
- cold GSMES/SC0000 0x6E and 0x196 packets at the reached bold size-22 nodes;
- the CHECKCONFIG edge-radius ellipses, for the ADV owner and the effect-3 direct-text profiles;
- the seal.

`PrepareScenario` is the SYSTEM4 0x13E0 boundary preparation. It runs only for non-registered SCINIT event scenarios; registered scenes are never parsed for text or prepared (quarantine). It covers:
- the scenario's literal and call-table closure;
- its text at the reachable font nodes and its drawn string banks;
- the direct-text strings it assigns (through slice 7b's extension) and its picture-routine images.

The host hook runs at each prepared load. The GSMES identity check and the numeric SC0000/table diagnostics stay probe evidence. Bank strings return to the probe, which only hashes them.

**Proof.** `NativeAdvText529Explore1` is equivalent to the 7b run. The only assertion change is −1, the CHECKCONFIG edge-radius check; its other moved checks run at scenario loads, after the counted snapshot. Unity Tier 2 passed (`UnityQueueHost529AdvFrame`).

**State of the chain.** Steps 1–8 are now shared runtime builders: core, device stack, cold resources, script closure, map images, fonts, direct text, ADV text and movies. The probe is a client that supplies:
- the seams: range host, clock, input, BGM, constructor random, font-link catalog inputs and the movie helper;
- the route drivers;
- its evidence.

Not yet covered: a GameSession client with live seams (the fixture-shaped pieces table above) and the frame loop's blocked-host-pass rule. **Rule for new runtime files:** use only APIs available in Unity's BCL; the probe compiles against .NET 8 and will not catch this, Unity Tier 2 does.
