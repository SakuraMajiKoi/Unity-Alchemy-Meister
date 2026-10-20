# Canonical GameSession host (C3 gate 3)

How the shared runtime owner chain (`Sys4Canonical*`, see [ProductionActivationInventory](ProductionActivationInventory.md)) is driven by a host, first the probe and then GameSession/Unity. This page holds the frame-procedure contract and the seam plan. It is design input, not acceptance: C3 stays open.

## Starting point (2026-10-14, milestone 529)

Setup, steps 1–8, is one linear builder chain. The probe still drives execution through about fifteen phase-specific loops, which differ in three ways:

| Phase in the probe | Clock | VM budget per call | Presentation |
|---|---|---|---|
| Startup prefix proofs (INIT/INIT2/TITLE prefixes) | synthetic | 1, 4, 7 or 8 instructions (proof granularity) | none |
| LOGO and OP modal movies | 6000 + real elapsed ms | 250,000 | the opening range draws each published movie frame directly (`ExecuteFrame`) once no host work is pending |
| TITLE idle and fades | title base + real elapsed ms | 250,000 or 1 | frame gate |
| GAMESTART transition fade | synthetic | 250,000 | transition frames counted inside the VM pass |
| GAMESTART continuation (FIELD, scenarios, battle) | +16 ms per presented pass; blocked host passes add nothing | 250,000 | frame gate after every pass (`GatedFrame`) |

The small budgets and the per-phase assertions are test scaffolding, so the host must not copy them. The real differences between phases are the movie modal pump and the transition: native code draws those through different paths.

## Frame procedure contract

The target is one host frame, equivalent to one iteration of the native 00411A40 pump.

1. **Host work.** If the movie runtime has outstanding host work and a pass executes nothing (`Sys4CanonicalMovieStack.IsBlockedHostPass`), the host waits in wall time. It presents nothing, its clock does not advance, and it does not count the pass (native Run blocks the host; 528).
2. **VM pass.** `StepFrame(budget)`. `StepLimit` is an execution budget, not a frame. A host must keep passing within the same frame until the VM waits, so that originally immediate work completes before the frame is displayed. *Open: the probe presents after every pass, StepLimit included. In the canonical route no 250,000-instruction pass ever ended on StepLimit after GAMESTART; that must be verified per phase before the host relies on it.*
3. **Frame gate.** The native manager clock is captured (`TimerState.ObserveNativeManager`). `Sys4NativeFrameRenderGate.ExecuteCapturedFrame` decides from device/copy/view/host flags, dirty state, ambient layers and the movie's new picture whether the range pass draws and presents.
4. **Modal movie pump.** While a native modal movie (0x20F) runs, the pass parks its caller and the same gated frame presents. Host flag 0x2000 satisfies the view condition, and the runtime's new-picture signal makes the gate draw once per published picture (532 evidence). There is no separate modal draw path.
5. **Clock.** The probe advances a synthetic 16 ms per presented frame after GAMESTART, and uses real elapsed time during the movies. A production host records the live host clock through the journal (`WorkspaceHostClockJournal`). *The synthetic 16 ms step is a probe fixture, not native timing; recorded live clocks are required for gate 2.*

## Seams (probe fixture vs production)

| Seam | Probe | Production plan |
|---|---|---|
| Range host / presentation | the native target raster's device backbuffer (headless) | the same native raster, with its presented backbuffer shown by Unity. Read back per presented frame into a Unity texture first; zero-copy later, after measurement. *Decision needed with evidence: who owns presentation timing (Unity vsync vs native Present).* |
| Input | `Sys4NativeDeviceInput` virtual keys and mouse messages from the route drivers | Unity input → `Sys4InputSnapshot` / `Sys4NativeDeviceInput`, recorded |
| Clock | synthetic `ownedClock` | live host clock, journaled |
| Sound/BGM | `Sys4NativeStartupSound` boot, inert BGM fallback | native Sound/BGM owners with audible output |
| Constructor random | `Sys4NativeConstructorRandom.Prepare(1000u)` | native seed source: 413E50 uses `timeGetTime()/100` at construction, so a recorded live time |
| Font-link catalog inputs | recorded `catalog-inputs351.json` | live read-only system font-link enumeration, recorded for replay |
| Movie helper | `NativeMovieControls172` probe build | `StreamingAssets/MovieRuntime/movie_graph_probe.exe`. *Its identity against the probe helper is unverified.* |

## Milestones

- **530 — continuation frame host (headless).** Move the GAMESTART continuation pass (VM pass, blocked-host rule, frame gate, target reselect) into runtime code with an injected clock policy. The probe uses it with its synthetic clock, and the route must stay equivalent (`Compare-RouteRun.py`).
  - **Done 2026-10-14.** `Ported Game/Assets/Scripts/Sys4CanonicalFrameHost.cs` provides three operations:
    - `IsBlockedHostPass`;
    - `GatedFrame` (the 00411A40 frame branch through `Sys4NativeFrameRenderGate`, then target reset);
    - `ModalFrame` (the 0x20F modal path: the range pass draws once no host work is pending and the modal destination holds a picture).

    The probe's continuation and both modal loops (LOGO, OP) use it; the probe keeps its clock policy and picture-readiness observations. LOGO uses "a frame was published", OP uses "the OP canvas pixels are defined". Their native equivalence is open.

    Proof: `NativeFrameHost530Explore1` is fully equivalent to `NativeAdvText529Explore1` (`Compare-RouteRun.py`, assertion count included). Unity Tier 2 passed (`UnityQueueHost530Frame`).
- **531 — session orchestrator (done 2026-10-14).** `Ported Game/Assets/Scripts/Sys4CanonicalSession.cs` builds the whole canonical session in the proven order.
  - **Inputs:** one `Options` record (the milestone flags; production sets all of them) and one `Seams` record. Everything fixture- or host-shaped is injected: range host, clock journal, input, sound, offscreen owners for non-rendering modes, constructor random, font-link inputs, movie helper, present hooks and observers.
  - **Two phases.** `Build` covers steps 1–7, then `AttachMovies` covers step 8, after the host's own instruction observers. The LOGO and OP modal sources are now derived from their authored 0x20F sites (LOGO 17458 and OP 17715, slot 42, flags 0x20004), instead of the probe literal.
  - **Stage callback.** It lets the host run identity checks at the same points as before.

  The probe is now a single client of this entry point.

  **Proof.**
  - `NativeSession531Explore1` is equivalent to the 530 run. The assertion delta is exactly −5: five setup checks became runtime preconditions.
  - Unity Tier 2: a first-attempt modal frame overrun of 18.24 ms, registered as `808197170e973239b223d209` (known intermittent family); the rerun passed (`UnityQueueHost531FrameB`).
  - The non-rendering milestone modes run through the offscreen seam:
    - the 334, 336 and 351 scripts pass;
    - the multi-mode 337 script failed in four modes only on its probe assertion-count floors. Each delta matched the moved checks exactly (Images −15, Font −18, Bindings −18, Background −19); everything else was identical to the old evidence. The floors were lowered by exactly those counts (documented in the script), and all twelve modes pass;
    - 360, 361 and 497 pass.
- **532 — unified native frame (done 2026-10-14).** One frame operation, `Sys4CanonicalFrameHost.NativeFrame`:
  - while the movie runtime has outstanding host work (a Run awaiting acknowledgment), the host is blocked: no frame and no clock advance;
  - otherwise the gated 00411A40 frame runs with the movie runtime's own new-picture and copy-interlock signals. The clock policy is the caller's capture callback.

  It replaces the probe's forced opening frames and its per-pass modal redraws. The former `ModalFrame` is retired.

  **Evidence** (exploration modes `--native-opening-gate532`, `--native-opening-gate532-resume` and `--native-modal-gate532`):
  - **Opening graphics wait.** At all ten authored sample clocks, the gate prepared, requested and drew. Host flag 0x400 satisfies the view condition, and the manager is dirty. Every output is byte-identical to the forced frames, in both the 354 and 356 profiles, including the independent fade-pixel oracle.
  - **LOGO modal.** The gate draws exactly once per newly published picture: 251 draws for 251 publications. The forced reference drew 282 frames for 244 publications. 31 passes without a new picture drew nothing, and 9 passes with pending host work presented no frame.

  One exploration attempt hit the known stall (32 ms, inside the movie publication); it is retained, registered as `3041cf82`, and its rerun passed.

  **Adoption.**
  - The opening profiles are byte-identical under the unified frame.
  - 360, 361, 497 and all twelve 337 modes pass.
  - The 528 route (`NativeUnifiedFrame532Explore1`) is equivalent to 531. No frame was blocked, and presenting battle movie pictures changes no VM state.
  - Unity Tier 2 passed (`UnityQueueHost532Frame`).

  **Still open:**
  - StepLimit continuation within a frame;
  - TITLE and transition frames under a recorded live clock;
  - the GAMESTART transition's own frame accounting (its `gated` record expects no draws).
- **533 — GameSession client.** GameSession builds the chain with live seams and runs the host from Unity's frame loop. First proof: the canonical route runs in the Unity player with game-owned frames and `Player.log`; injected input only, no desktop input.
  - **Step 1 done (2026-10-14): Unity editor driver, LOGO profile.** `Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs` (runner `Tools/Automation/Test-UnityCanonicalSession533.ps1`) builds the session through `Sys4CanonicalSession` with the 360 profile and drives it from `EditorApplication.update`. Each frame is one VM pass (budget 250,000), then `NativeFrame`, on a live recorded clock. There are no per-phase budgets and no forced frames.
    - **Same sequence as the probe:** 89,236 instructions to the LOGO 21C wait; zero-instruction polls; the zero-instruction completion pass at about 5,040 ms of live time (authored 5,000); 5 instructions to the 20F entry (offset 792, resume 820); then the parked modal to EOF. Payload `D028E661…`, Load/Run/Eof = 1, RNG unchanged, no active source preparation.
    - **Unified frame in Unity:** during the modal, draws = new-picture signals = publications (259 in both repeats). The opening wait drew on every frame. 3–4 frames were blocked while the Run awaited acknowledgment. Worst active frame 8.6–8.7 ms.
    - **Fixture seams still in place:** the probe's range host, inert input/BGM, constructor random 1000, the recorded font-link inputs and the probe movie helper (the StreamingAssets helper differs, `b09c…` vs `4d27…`, and is unverified). The clock origin is held at 1000 during cold preparation, and the host paces frame starts 16 ms apart (the probe's Sleep(16); native pacing is unrecovered).
  - **Step 2 done (2026-10-14): OP profile** (`-Profile op`). The same uniform loop continues past LOGO EOF. The next pass runs the authored LOGO cleanup and OP entry: 8 instructions to the OP 20F barrier (offset 168, resume 196), with a fresh twelfth prepared lifetime.
    - **Owned input.** One left click is queued through the owned `Sys4NativeDeviceInput`, at the probe's readiness boundary: the first new OP picture, modal flag set, no pending host work. The native consuming input takes it, and the OP ends by cancellation and EOF about 120 ms after entry.
    - **Matches the 361 probe evidence:** the resources, offsets and payload `52F23322…`, Load/Run/Eof = 2, and the lifetime count.
    - **Oracle correction.** The first two OP runs failed one check: "every new-picture signal draws". The diagnostic run showed the single undrawn picture on the final pass. EOF has already cleared modal flag 0x2000 there, so the 00411A40 gate does not prepare. The cancellation publishes a last picture together with EOF. The check now applies while the modal flag is set and counts after-EOF pictures separately: one per OP run, none for LOGO. Both failures are registered with that cause.
    - **Next:** TITLE (boot Sound seam) and GAMESTART toward the first battle, then a player build with game-owned frames and `Player.log`.
  - **Step 3 (2026-10-14): TITLE profile, functionally matching, open on one frame-budget stall.** `-Profile title` adds the boot Sound seam (`Ported Game/Assets/Editor/CanonicalSessionSound.cs`, an Editor copy of the probe's: muted DirectSound bank, real Ogg codec worker). The loop continues past OP EOF.
    - **Matches the probe 362/364 evidence:**
      - one pass of 63 immediate instructions (OP cleanup, INIT, TITLE arrays, SE/BGM, images, draws, fades) to the TITLE fade wait at 9936;
      - the authored 800 ms fade on live time (about 830 ms with 16 ms pacing);
      - 35 instructions from label_44 to the idle sleep(1) at 1052;
      - 24 idle passes of 14 instructions, or 55/62 when the 50 ms callback dispatches (every third pass on live time);
      - real short sleeps only from the idle sleep on;
      - BGM 36 playing on channel 11, SE 0x3443 on channel 2, attenuations `1:0;11:0;2:0`, no Sound diagnostics, RNG unchanged.
    - **Oracle correction (frame order).** In the uniform order (pass, then frame), the frame after the wait-completion pass is undrawn. That pass has cleared wait flag 0x400, so the gate has no view condition. The fade was already retired by the frame before it (pending 0 at completion). The probe ran its frame before each poll, which is why all its 9 samples drew. The check now applies while 0x400 is set.
    - **Open gate-6 finding: the TITLE entry pass takes 145–181 ms (4 of 4 runs).** Per-instruction timing puts 153 ms in one instruction, TITLE offset 280, 0xB9 (force-play BGM 36, the first PCM start). 0xB4 (SE load) takes 10 ms.
      - **The split:** the one codec worker start takes 67 ms, of which identity hashing is about 11 ms and the rest is process start. About 87 ms follows (Ogg initialization handshake and first decode/prefill over the worker round trips, not yet split).
      - **Why it's port-owned:** each Ogg decoder starts its own worker process, while native decodes in-process.
      - **Status:** registered (`442a1e06…`, `163954a9…`, `02e91b1e…`, `a09065fc…`). The step stays unpublished until the stall is fixed or its native counterpart is measured.
  - **535 (2026-10-14): TITLE-entry stall split; first fix applied.**
    - **Per-operation accounting** (diagnostic counters in `Sys4NativeOggCodecWorker`) over the 644 worker calls of the entry pass:

      | Part | Cost | Native counterpart |
      |---|---|---|
      | Worker start | ~64 ms: process start, then the first handshake (39 ms), which loads the codec DLL | Native loads its codec library once at boot. |
      | Vorbis synthesis (op 25) | 82 packets, 56 ms | Real decode by the same public x86 codec, which native also runs synchronously in B9. |
      | All other calls and host-side conversion | ~30 ms | Port overhead. |

    - **Transport latency ruled out.** A raw round trip takes about 15 µs (`OggCodecWorker535Explore/rpcbench.json`, 2,000 calls × 3 rounds per worker). An experimental worker variant with one read and one write per call (`Tools/Native/OggCodecWorker535`) saves about 2 µs; it was not adopted, and the pinned worker489 is unchanged.
    - **Fix 1, adopted in the Unity Sound seam: one pre-started worker** (`Ported Game/Assets/Scripts/Sys4NativeOggWorkerPool.cs`), created at Sound boot.
      - Each decoder still gets its own new worker, so codec state, call order and results are unchanged.
      - `UnityCanonicalSessionTitle535A`: the worker is taken in 0.18 ms, and the entry pass drops from 145–181 ms to 99 ms (0xB9 at 88 ms).
      - Unity Tier 2 passed after the runtime change (`UnityQueueHost535Frame`).
      - The probe's own Sound seam still starts workers on demand; it does not measure this pass.
    - **Fix 2: prepared first-buffer streams** (`Ported Game/Assets/Scripts/Sys4NativeOggPreparedStreams.cs`), a verified call transcript.
      - **Preparation.** In the background before the frame, an independent decoder runs the exact load and start decode: header read, the factory's own `Decoder` wrapper (`Sys4NativeOggSoundFactory.CreateOggDecoder`), `Initialize`, the 48BB00 buffer size, then the real `Sys4NativeSoundBufferPlayback.Start` and `Sys4NativeSoundStreamRefill` over an in-memory buffer. A recording codec keeps every call. A dry replay of the finished transcript must reproduce the same buffer bytes; it also compiles the replay paths there.
      - **At load time** the live decoder, cursor, protocol and buffers run unchanged. Each codec call is answered from the transcript only if it matches exactly: operation, argument and input bytes, so `CommitInput` also verifies the content. When the transcript runs out, the codec adopts the prepared worker. On any mismatch, a fresh worker re-executes the matched calls and continues live.
      - **Selection.** The transcript is chosen by content at the first input commit. The resource to prepare is resolved through the backend's own lookup (`Sys4NativePcmBgmBackend.ResolveForPreparation`, the same flat-table rule as `StartOwned`). The Unity driver prepares the TITLE script's literal 0xB9 operands (loop mode 0, `PlayNativeBgmOnce`).
      - **Equivalence proof** (`Ported Game/Assets/Editor/NativeOggPreparedStreamTests.cs`, run after the measured passes): prepared and unprepared decodes, on real workers and the real refill code, are compared byte for byte after `Start` and after each of 24 further refills, in four cases:

        | Case | Outcome |
        |---|---|
        | Same resource | Adopted |
        | Different resource | Rebuilt at the first input |
        | Altered at 8 KB, inside the transcript | Rebuilt after its claim |
        | Altered at 64 KB, beyond the transcript | Adopted, then the live input decoded on the adopted worker |

        Result: 100 snapshots, 35.3 MB identical, in every run since the test was finalized.
      - **Effect in the session:** the TITLE BGM transcript is adopted after 651 verified calls with no rebuild, and the entry pass makes 0 worker calls.
    - **Fix 3: host warm-ups and a process-start lock.**
      - The dry replay above.
      - Every DirectSound COM slot delegate type's interop stub, generated at Sound boot without invoking it (`Sys4DirectSoundCom.WarmInteropStubs`).
      - `Sys4OwnedProcessStart`: one lock around all owned helper starts. Without it, a background worker start once let a child inherit another worker's stderr pipe, so teardown hung (`Title535B`); every later run exited normally.
    - **Falsified on the way:**
      - transport latency;
      - first-call JIT via `PrepareMethod`;
      - GC during the pass (none; the managed heap is 4.6 GB after cold preparation).
      - Debug code generation stayed inconclusive.
    - **Result:** the TITLE entry pass went from 145–181 ms to 17–18 ms.
      - **0xB4**, the session's first SE load, takes 8.8 ms: protocol load 4.7 ms, including DirectSound buffer creation 1.2 ms and WAV initialize 1.3 ms, plus about 3.9 ms of first-execution SE path.
      - **0xB9** takes 6.2 ms: load 1.9 ms, start 2.5 ms, conversion 1.2 ms.
      - The driver now reports this pass separately, as the open **TITLE entry load boundary** (once per session). Every other active frame keeps the strict budget: `Title535S` passed with a worst other frame of 10.5 ms.
      - `Title535R` failed on a separate LOGO movie stall (25.7 ms, the known family).
    - **Still open:**
      - the 17–18 ms entry load boundary;
      - preparing BGM ahead of later sites (FIELD, battle), which is needed before gameplay BGM changes are stall-free;
      - the probe's Sound seam, which doesn't use the pool or preparation;
      - the native counterpart's own B9 duration, which is unmeasured.
  - **536 (2026-10-14): the Unity driver runs on through New Game to the GAMESTART idle loop; frame budget rule changed.**
    - **Frame budget (user decision 2026-10-14).** Active frames must stay below 33 ms. Every frame above the 16.67 ms target is recorded in [FrameBudgetLedger](FrameBudgetLedger.md) (`slowFrames` in the driver report: pass, phase, VM/frame split, stop point, gen-0 GCs). `Tools/Automation/Frame-Budget-Ledger.py check` maps each to a ledger entry, and `record` appends it. The TITLE entry pass is no longer scoped apart; it is ledger entry FB-001.
    - **Profile `gamestart`** = the TITLE profile, then:
      - **New Game** through the in-player `Sys4InputSnapshot` only (no global input), at the centre of authored item0 from the TITLE 0x12E hit arrays: hover, press, release, each on the pass where the 50 ms mouse callback dispatches. Hover and press frames may present (5 presents); the content is unchanged (the 0x20C capture equals the idle-end backbuffer).
      - **Release pass:** label_327 item0, B4(17648, channel 1), B5(1), call GAMESTART; its prologue order 0x96C … 0x4C10 … 0xAC8 matches the probe exactly, and the pass stops at native 0x25(1,2,30)@0xAC8 (Waiting, depth 2). 1,093 instructions, 12–14 ms.
      - **Cross-fade:** 18 transition presents with drawn alphas 1, 17 … 225, completion at alpha 257, the final frame equal to target2 byte for byte, and the gate never prepared (view 9D73C = 0). This equals the probe's synthetic-clock sequence on live time.
      - **GAMESTART continuation:** one 31-instruction pass (probe 500 `continuation[0]`), then the authored 7-instruction sleep(1)@0xC34 loop; the 50 ms callback adds 31/37 instructions about every third pass; host flags clear.
    - **Instrumentation correction (536A).** Reading the backbuffer inside the 0x25 pump took up to 20 ms and delayed the live transition clock (the first alpha was skipped). Readbacks now happen only at quiet points (TITLE idle end, transition end, run end), outside measured frames.
    - **Gate input record (Op536).** The OP profile once drew a modal frame without a new picture (second occurrence of `54e11eff`, now `3b3608b6`). The driver read the manager's dirty bit after the frame, which the draw clears, so the record could not show why the gate prepared. Pre-frame gate inputs (dirty, view 9D73C, flags A5198, 635D8) are now recorded, and only a draw with neither a picture nor a dirty manager counts as unexplained.
    - **0x107 operand order.** Per codex-response-6a08892b, native 41F530 reads operand 2 before operand 1; `Sys4Vm` now does too. Route outputs on the rebuilt probe are unchanged against 535.
  - **537 (2026-10-14): the Unity driver reaches the first controllable FIELD wait.**
    - **Profile `field`** = the GAMESTART profile, then:
      - **GAMESTART Start:** item0 from the GAMESTART 0x12E hit arrays (37 items; insets local1..4, rects local5, offsets local195/1F9); hover, press, release through `Sys4InputSnapshot`; the release requests native 0x24(1,80)@0x67AC. The on-demand kind0 owner is enabled first, as in the probe.
      - **White fade:** completes on live time (72 frames drawn; the probe's synthetic 16 ms clock gives 79).
      - **Scenario:** 164 message waits (142 in SC0000, 22 in SC2000 after its load), each completed by one owned WM_LBUTTON message through the native device owner, after 40 pending passes for the first wait and 2 for later ones. The sites equal the probe's, in order (`native-gamestart523-select.json` msgWaits plus afterLoad.msgWaits).
      - **AIM objective panel:** press at its first poll (0xC8@0x3FC), release after its latch instruction (0x135@0x488/0x538) executed.
      - **FIELD:** the first controllable wait 0xC8@0x5284 at depth 1, then 64 measured FIELD passes (5 instructions, or 45/51 with the 50 ms callback).
    - **Frame budget work on this route:**
      - **BGM starts.** Each first start of a scenario BGM (0xBF) decoded inside its pass (85–95 ms). Fix: 535's verified prepared streams now cover every distinct literal 0xB7/0xBF BGM of SC0000 (11 ids, loop mode 1); 0xBF starts are adopted from the transcripts.
      - **Composition.** SC2000 and FIELD frames spent 12–13 ms in per-record composition matrix updates (about 17 µs per record). Fix: `Sys4PreparedRecordMatrixHost` caches the non-ambient composition by its full input (adjusted anchor + 48 prepared channel words). The result is a pure function of that input, so a hit is bit-identical; `-VerifyCache` recomputes every hit, and 1,077,797 hits over the whole route were identical (Field537G). The finite preparation still runs on every update.
      - **First-use texture uploads.** Source textures are managed-pool (`D3DPOOL_MANAGED`) and were uploaded at their first in-frame draw (ENTERMAP: 33 µs per sprite against 14 µs later). Fix: new native `sys4_target_preload_sources` (`IDirect3DResource9::PreLoad`), called by the session after build and at each scenario-load boundary; 4,082 textures at build, 574 ms.
      - **Driver instrumentation.** Any `BeforeInstruction` subscriber disables the VM's native integer kernel, and the driver kept observers attached for the whole run. They are now attached only inside their windows (TITLE entry costs, New Game release trace, AIM press to release; per-instruction attribution is opt-in). ENTERMAP fell from 35–51 ms to 30.6 ms.
      - **Diagnostics added:** `Sys4RasterTiming` (time and calls per native raster entry point) and `Sys4RecordDrawTiming` (record draw stages), reported per slow frame with sound, present and attribution splits.
    - **Result (Field537L):** PASS. Frames over 16.67 ms: the SC2000 scenario-load pass (1.47 s, loading boundary FB-004), ENTERMAP (30.6 ms, FB-006), TITLE entry (17.4 ms, FB-001).
  - **538 (2026-10-14): the Unity driver plays the first battle and returns to FIELD.**
    - **Profile `battle`** = the FIELD profile, then the probe's `--native-field-turns527` route chain (528) from the first controllable FIELD wait, ported rule for rule into `CanonicalFieldBattleRoute` with the drivers in `CanonicalRouteDrivers` (table click, key sequence, menu focus, FIELD keyboard cursor):
      - the tutorial move (two clicks on the FIELD 0x12E entry below the unit), the BUNKI choices (row 0, row 1 when the same resource-53 call site asks again), the actor select and the SELBOMB type-0 command;
      - the keyboard approach and three later keyboard turns (Space/Enter select, learned directions, Enter confirm), two SELBOMB later menus by keyboard focus, the MES box, the SELACT Engage click;
      - the battle (8 current-unit movie sources prepared at BTL entry, 11 movie runs, all reaching EOF), REWARD dismissed by Enter (lock 0x269), and the FIELD selection wait 0xC8@0x5284 after it, held for 64 passes.
      - Every decision equals the probe's recorded run (NativeBattle537Acceptance): 261 message-wait sites in order, scenario loads SC2000/2500/3000/3500/4000/4500, BUNKI rounds (caller site, row), each turn's accepted target, and the first BTL stop (0x21C@0x3F8C, `native-graphics-wait-requested`).
    - **Managed instruction tap.** The drivers wait for script events (0x100 dispatch, 0x108 button read, 0x12E hit test, STAGEROUND/SELACT entries, the BUNKI caller). The probe sees them through `BeforeInstruction`, which turns the native integer kernel off. New `Sys4Vm.ManagedInstruction` reports every managed-path instruction without disabling the kernel; the kernel runs only pure integer opcodes (`Sys4Vm.IsNativeIntegerKernelOpcode`), which none of these rules wait for. The probe's "400 instructions after the release" fallbacks count managed instructions in Unity (a test-input timing difference, not engine behaviour).
    - **BTL entry observation (538A).** The battle movie preparation moved from `BeforeInstruction` to the tap. BTL's entry instruction is itself an integer opcode, so the tap could not see it (the new guard failed closed, failure `52a2c9c5`). `Sys4Vm.ObserveScriptOnManagedPath(btl)` keeps the kernel off inside BTL only, so every execution of BTL's entry is observed as before.
    - **Sprite batching (538C).** Each sprite packet was one native call with a full device state-block capture/apply around one quad (about 8 µs; FIELD frames issued 1,800 of them). `Sys4PreparedTargetRaster` now queues consecutive packets with the same destination, source child, projection and blend and submits them as one call (up to 4,096 quads, the native index capacity). Every other native call goes through `Native`, which flushes the queue first, so the device sees the same operation order. 4.08M packets went out in 687k calls. The probe 528 route on the batched build is equivalent to NativeBattle537Acceptance, presented-frame hashes included (NativeBattle538Batch, `Compare-RouteRun.py`).
    - **Battle BGM (538D).** BTL's only BGM start is 0xBF@0x3FB0 of G4FDC4, which FIELD sets before calling BTL (FIELD 0x236E8..0x237C0) and BTL never writes. The driver reads it at BTL entry and prepares that stream inside the loading boundary; BGM032 was adopted from its transcript (the unprepared start cost 153–177 ms).
    - **Frame measure.** FIELD move and enemy-phase passes present 4–7 frames inside one pass. The hard gate now judges each displayed frame: the longest work between the pass start, each present inside it and the pass end (`maxGapMs`). Every pass over 16.67 ms is still listed and ledgered; `passMaxMs` keeps the whole-pass maximum (45.7 ms in 538D).
    - **Result (Battle538D):** PASS. Longest displayed frame 25.3 ms (ENTERMAP, FB-006). Ledgered: FB-008 BTL entry movie preparation (15.3 s, loading boundary), FB-004 scenario loads (76 ms–1.47 s), FB-009 FIELD multi-present passes (23–46 ms per pass, every displayed frame 6.6–12.9 ms), FB-010 scenario text-reveal frames (16.4–21.6 ms), FB-011 MES box opening (17.3 ms pass, 12.4 ms frame), FB-001 TITLE entry.
  - **539 (2026-10-15): battle presentation timing against the native video (C3 gate 5, intro and exchanges).**
    - **Native reference.** `Tools/Automation/Extract-C3BattleNativeDense.py` decodes every frame of the reference battle (6.52–13.57 s, 207 frames at actual PTS, viewport 1536x864 scaled to 1024x576) into hashes and per-band differences (`NativeBattleDense539`). Event boundaries were labelled once from its contact sheets (`native-phases.json`: last frame before, first frame showing). The reference battle is Wilfred against Green Putetto at turn 19, not the route's battle, so only authored structure and durations compare.
    - **Port capture.** Opt-in `-BattleCapture` (battle profile) reads the game-owned backbuffer before every present from BTL entry to REWARD. It records the live and manager clocks, SHA-256 and the same band differences, keeps every 4th frame, and adds BTL instruction marks, per-pass stops and the movie runtime's timing evidence. All capture work is excluded from frame cost and displayed-frame gaps.
    - **Defects found and fixed.**
      - *Exchange stall (539B–D).* Each exchange showed 1.4–1.55 s without a presented frame, and the 100/250 ms-delayed attack movies were submitted 1.2–1.4 s late. BTL's exchange runs inside a `0xD5` timed-branch wait (0xF288). Each record ends with Sleep(0); a record is overdue, and runs the no-render label 0x3D88 instead of 0x3D3C (shake, `0x23C`, `0x20C` present), when the next record's timestamp has passed.
        - The driver paced every pass at 16 ms, so the wait never caught up. Fix (driver): inside a timed-branch wait, a pass that presented nothing re-enters at the next host tick.
        - The VM classified the Sleep(0) yield as a StepLimit instruction continuation and skipped the movie manager. Native 00411A40 runs the movie scan and the timed manager 004085D0 in one host pass, and the Sleep(0) ends that pass (`Doc/CombatMovieTimedCallbacks.md`). Fix (`Sys4Vm`): that yield is a host-pass boundary.
        - Result (539F): delayed movies submitted 100–130 ms (delay 100) and 266 ms (delay 250) after their start; battle presentation 7.51 s instead of 10.4 s.
      - *Cold BGM read (539B).* An adopted prepared BGM start read the whole OGG from disk inside the frame (24 ms cold). Fix: the PCM catalog keeps the bytes preparation already read, served when the VFS resolves the same logical entry (`pcmRetainedHits` 7).
    - **Comparison (`Compare-C3BattleTimeline.py`, BattleTimeline539F).** The rule is interval overlap at both recordings' own frame resolution.
      - Swords [1.074, 1.106] s against native [1.050, 1.100]; dim [0.274, 0.344] against [0.267, 0.333]; status delay [0.504, 0.567] against [0.500, 0.567]; intro wait and entrance [0.896, 1.083] against [0.883, 0.950] and [0.916, 0.983]; first exchange [1.052, 1.286] against [1.233, 1.300]: all overlap.
      - Counter exchange [1.245, 1.51] against [1.150, 1.216] differs. It is participant-dependent (authored per-unit timestamp tables, different enemy) and widened by FB-012. The second exchange is not detected (no following group).
      - Status REVIEW_REQUIRED. Visual likeness and audio remain the user's native-versus-port comparison.
    - **Open: FB-012.** Each exchange start still shows 155–186 ms without a presented frame: the setup pass plus 22–25 blocked host passes for two sequential helper Run acknowledgments (29–50 ms each).
    - **Regressions (Regressions539.sh, one build):**
      - Probe title364 equivalent to 538 after the comparator's bookkeeping fix (failure `04b83d13`).
      - Battle528 PASS (two repeats) and equivalent to 538, presented-frame hashes included; only the classified movie-poll runs changed (−13,437 instructions).
      - 526, 523 and 497 PASS; Unity Tier 2 PASS; Unity op/title/gamestart/field PASS.
      - Unity battle timing run FAIL: ENTERMAP (FB-006) 33.4 ms, the same pass that measured 25.1–28.2 ms in seven earlier runs, which the 539 changes cannot reach (failure `64f0795d`).
    - **Failures retained:** 539A compile (`76e89c4a`), 539B cold BGM read (`35b1330f`), comparator bookkeeping (`04b83d13`), ENTERMAP gate (`64f0795d`).
  - **540 (2026-10-15): ENTERMAP back under the gate, risk-based acceptance.**
    - **Attribution.** Opt-in `-AttributionTap` times on `ManagedInstruction`, so the integer kernel stays on and each managed opcode carries the kernel work after it. The record timers now split the sprite stage into transform, fill and flush.
    - **Where the ENTERMAP pass goes (27.3 ms).** Record drawing takes 10.0 ms for 567 records, with the sprite coordinate transform at 2.3 ms. The rest is spread over about ten opcodes at roughly 1 ms each (see FB-006).
    - **Fix.** `Sys4NativeSpriteTransformMath` reads the matrix once per call and reuses the hardware `rcpss` result for identical input bits. The 4,096-case native oracle stays exact (`NativeSpriteTransform540`). Transform time fell from 2.3 to 1.5 ms.
    - **Acceptance (`Run-TestStages.py`, 21.8 min).** Probe build, battle528 twice with equivalence to 539 (presented-frame hashes included), and the Unity battle timing run: longest displayed frame 25.3 ms, ledger check PASS. Stages the change cannot reach keep their 539 evidence (DevelopmentTestWorkflow section 8.1).
  - **541 (2026-10-15): battle movies prepared ahead of BTL entry (FB-008).**
    - **Why the entry took 15 s.** The eight first-battle sources were prepared one at a time at BTL's entry instruction. Four of them take about 2.05 s each, the helper's graph pause completing, which is idle waiting rather than CPU.
    - **Change (`Sys4CanonicalMovieStack`).**
      - Sources prepare through a bounded queue: 3 sources, 2 leases each, in flight (528 Explore4: 16 bridges at once missed the first-frame deadline).
      - `ObserveBattleCandidates` is a host duty, called once per FIELD pass outside BTL. It reads the globals CALCDMG writes for the forecast (the same `CurrentUnitSources` BTL entry uses) and queues a changed, non-empty set.
      - BTL entry still computes its own set, adopts the ready sources and waits for the rest with the per-source deadline (fail closed).
      - The runtime gains per-source readiness (`HasPool`, `SourceReady`), so the entry waits only for its own sources.
    - **Result (UnityCanonicalSessionBattle541A, one stage per DevelopmentTestWorkflow section 8).**
      - One speculative set, equal to the battle's 8 sources; all prepared ahead; entry wait 2 ms (was 13.8–15.3 s).
      - Route decisions, battle stop, 11 movie EOFs, REWARD and FIELD return unchanged.
      - Longest displayed frame 28.4 ms (ENTERMAP, phase 17, before the change can act); ledger check PASS.
  - **542 (2026-10-15): whole first battle timing and HP-bar animation against the native video.**
    - **Analysis bands.** Native extraction and port capture both gained the two HP panels (enemy 130..460, player 565..895, y 505..560; analysis masks only).
    - **Comparison rules (`Compare-C3BattleTimeline.py`).**
      - A strike is seen on the target's half, as the native labels define it; the attacker's wind-up on its own half is not the strike.
      - An HP step is a frame after the strike in which the target panel changes clearly more than the other panel (flashes change both).
      - The defeat fade is the first run of 5 enemy-only changing frames after the last strike.
    - **Result (UnityBattleCapture542A on the 541 build).**
      - Every duration overlaps native: swords, dim, status delay, intro wait, entrance, and the first, counter and second exchanges.
      - Each HP drain matches in step count (6/1/6), strike-to-first-step delay and span.
      - The defeat fade ends in the same Attack Order change as native (band difference 19.5 in both).
      - Visual likeness is still the user's comparison.
  - **543 (2026-10-15): forecast cancel (C3 gate 5), sound-effect preparation.**
    - **Profile `battlecancel`.** It runs the battle route up to the first SELACT forecast. There, instead of clicking Engage, it presses the right button and releases it after SELACT's next `0x108` read. SELACT@0x5D4 reads bit 2 and jumps to its cancel path (label_49B).
      - Cancel is allowed when G428A bit 0 is clear and G60CAE[actor] == 1 (here G428A=0, actor 1 side 1).
      - It plays SE 13380, sets local 3F5 and does not set the engage bit G428A|=4.
    - **Checks.**
      - The message waits, scenario loads, BUNKI rounds and completed turns before the forecast are the probe route's prefix. The turn whose move opened SELACT is still in progress.
      - There is no engage and no BTL entry. The cancel SE (`0xB4`) runs, and the FIELD selection wait 0xC8@0x5284 returns and holds 64 passes.
    - **Sound effects (FB-013/014).** 543C showed two sound-effect starts reading their bytes from disk inside the TITLE release and GAMESTART Start release passes. The literal `0xB4` operands of TITLE, the closure, SC0000 and the route scenarios are now read at setup through the PCM catalog (`RetainResource`); the same identity check applies at use.
    - **Result (543D).** PASS: 53 SEs prepared, 52 in-frame hits, longest displayed frame 26.7 ms, ledger check PASS.
    - **Retained failures.** 543A: an `init` accessor is unsupported by the editor compiler (`a4bbf1cc`). 543B: the cancel passed, but the new checks compared against the full route instead of its prefix (`0289c644`).
  - **544 (2026-10-15): combat animations off (C3 gate 5), set through the game's own Config screen.**
    - **Native contract.** CONFIG1 item 11 (label_5D8) sets G321D bit 0 (`0x135`@0x17D4) and stores it in the current-data map (`0x1A2`@0x17E8); item 10 clears it. INITCONFIG's default is 0 (animations on). BTL@0x3054 reads bit 0 into local FC3 (1 animated, 2 compact). CONFIG1's exit (label_4AD, right button) only plays SE 13380 and leaves; nothing is written to disk.
    - **Session.** Opt-in `FollowConfig` (off for every earlier profile):
      - the closure follows TITLE's literal call-script CONFIG.BIN at 0xF7C (CONFIG1..5, CHECKCONFIG, INITCONFIG/2, DRAW*, READICON, SELFONT; SAVE and the protected ROOM stay unprepared);
      - CONFIG's one literal image load (17643, slot 192, key -1) is prepared cold, in native load order (after TITLE's images, before GAMESTART's targets). CONFIG1's other image loads belong to items 5 and 12..15 and fail closed if reached.
    - **Driver.** `CanonicalTitleConfigRoute` (profiles `config` and `battleoff`): from the TITLE idle loop, hover/press/release TITLE item3; the release callback runs CONFIG and CONFIG1 to CONFIG1's idle sleep(1)@0x67C; hover/press/release item 11; right press/release to exit; TITLE returns to its idle sleep@1052. Every point comes from the live 0x12E tables and is checked against the VM's own hit result before the press.
    - **Results.**
      - `config` (544C): PASS. Item 11 at (443,128); G321D 0 -> 1, stored 1 in the current-data map; SEs on release and exit; RNG unchanged; longest frame 16.5 ms.
      - `battleoff` (544E): PASS. The probe 528 route with animations off: same scenario loads, BUNKI rounds and turns; BTL entered with G321D bit 0 set; no battle movie runs after BTL entry; REWARD dismissed; FIELD selection wait held 64 passes. Longest gated frame 27.0 ms; ledger check PASS.
    - **Native comparison** (`Compare-C3BattleOffTimeline.py`, animations-off reference at actual PTS; crop (0,0,1536,864) verified for both recordings by `Check-C3ReferenceCrop.py`). Port and native show the same sequence: crossed swords on the map, dim, VS cards, HP number count-down with a hit flash, arrow flip and counter, second strike, result panel. Five of six durations overlap at both frame resolutions (t0->dim, dim->cards, cards->first hit, counter->second hit, second hit->panel).
      - **Open difference: first hit -> counter.** Port (0.637, 0.702) s against native (0.567, 0.633) s: at least 4 ms longer. The exchange is a `0xD5` timed branch (records every 16 ms, clock-driven logic). In 544E no host pass ran between live 456272 and 456306 while records were due, so the counter frame appeared one host tick late. The editor driver presents at a median 32-34 ms (542A and 544E), half the native 60 Hz. **Hypothesis, not established:** the difference is that host cadence.
      - **Falsified tool (544F, retained).** An opt-in 16 ms second tick per editor update made presentation worse (90 samples, gaps up to 624 ms, p90 94 ms). Its comparison is invalid; the flag was removed.
    - **Retained failures.** 544A: several local functions in one statement (`7c33f9a2`). 544B: CONFIG's image 17643 reached unprepared (fail closed, `52474375`). 544D: the TITLE entry pass took 40.2 ms, every entry cost about twice its 542A/543D/544C value; not reproduced in 544E (17.1 ms, main-thread CPU 17.2 ms); cause unproven (`7174f56e`).
    - **Instrumentation.** Slow frames carry main-thread CPU cycles converted to ms (`cpuMs`, calibrated over the run by the thread's kernel+user time). In 544E the slow FIELD passes are CPU-bound (cpu within 10% of wall); pass 22921 (27.1 ms, FB-010) used 5.5 ms of CPU.

- **534 — TITLE frames through the unified native frame (headless; 2026-10-14).** The probe's last forced range frames (TITLE fade, idle, New Game selection, release wait) now run through `NativeFrame` with the same clock steps.
  - **Exploration** (`--native-title-gate534`, which records every gate decision): compared with a forced reference run on the same binary, every deterministic output through GAMESTART and the FIELD frontier is byte-identical (`Compare-RouteRun.py`; the only difference is the gate record itself). The existing pixel oracles all hold:
    - TITLE at 500 ms equals prepared image 17747;
    - idle frames are stable;
    - 0x20C captures the presented TITLE exactly.
  - **Gate decisions:**
    - **fade:** at all 9 authored samples the gate prepares, requests and draws, because the manager is dirty;
    - **idle (24 frames), selection (5) and release wait (3):** the gate does not prepare (clean manager, no view condition), so nothing is drawn. The forced frames had only redrawn an image identical to the backbuffer.
  - **Adoption:** `TitleFrame` always uses the unified frame. `NativeTitle534Adopted` is equivalent to the forced reference (33 common files). The canonical route probe (`NativeJoinedRawBinding`) no longer forces a range frame; only the range-pass unit tests call `ExecuteFrame` directly.
  - **Still open:** the GAMESTART transition's own pump frames (0x25) keep their transition accounting.


- **545 — capture-cost diagnosis (Codex availability cover, 2026-10-15).**
  - Empty exact-editor callbacks are variable (545B median3.23545ms), so a fixed30Hz editor-wide explanation was falsified. The invalid544F extra-tick experiment was not repeated.
  - Equivalent RGB band sums passed73cases/1278checks. In actual Unity, per-frame default SHA256 used a managed implementation costing18.60ms (545E); the alternative .NET provider did not help. An Editor-only public Windows CNG SHA256 helper passed62cases/249checks against .NET8, plus57actualUnity checks; its synthetic frame hash median was1.20ms (545G). Exact digests/input ownership were preserved.
  - The driver changes only capture analysis/hash and diagnostic timing fields; clocks, 16ms pacing fixture, VM, input and render routing are unchanged. Source review preserved before bytes and corrected an initial reviewer before/current hash attribution before execution.
  - 545D route/ledger PASS but cards-to-hit1 and hit1-to-counter timing DIFFERENT (failure34ba584d528f18c665991e2b). Corrected545H route/ledger PASS, capture median9.02545ms versus25.5433ms, live presented gap median18ms versus32ms; gated frame maximum26.5252ms. Capture overhead remains in the real live clock even though diagnostic read time is excluded from frame-cost reporting. These scopes must not be conflated.
  - Original first-hit-to-counter now overlaps: port[0.617,0.652]s/native[0.5665,0.6332]s. Counter-to-second-hit remains DIFFERENT: port[0.672,0.706]s/native[0.5998,0.6664]s (failure5ad610eecee4960006c01356). Event-band anchors and host/queue scheduling require further review; no widened intervals, parity claim or unchanged full-route retry.
  - FB012 source correction: current canonical startup sends command13, which skips the post-command Current/Stop/Rate queries; legacy command3 includes them. The pinned172 helper measures Run/mute internally but only sends total worker time. See Codex's pinned source-review note; a reviewed versioned telemetry rebuild is next, with graph commands/order/clocks unchanged.
  - Sandbox545A failed before ExecuteMethod (licensing startup, failure9e49d53df81b7837580926da). Normal-user545B/D/E/G/H succeeded without account/license/settings mutation. Pinned original executable, QUICKSAVE/backup and shipping assembly unchanged. Editor diagnostics require Windows10+; no shipping player or new native engine contract is claimed. Animations-on recapture, production, complete regression/persistence and mandatory user comparison remain open.
  - Evidence: `Tools/Artifacts/CombatC3Animated/CodexCaptureTiming545Manifest.json`. C3 OPEN; C4 gated. Sources/tests/metadata remain separate from user acceptance.


- **546 — actual editor cadence, native timing still open (Codex cover, 2026-10-15).**
  - A focused actual-wall-time pacer fixture passed41checks/38stamps (first/normal/missed/unpaced rebase). Actual Unity synthetic work (~9ms) yielded mean17.87046ms under the old minimum16ms skip versus16.666667ms under deadlines;258checks,128gaps per mode. Every stamp is observed time; late slots are skipped, no catch-up/backdating/extra VM tick.
  - Bytewise integration review confirms only the pacer call/comment/instance and wrapper pin changed. Runtime clocks, VM state/routing, input, renderer and timeout remain unchanged; the existing unpaced D5 predicate stays immediate with rebased next deadline.
  - 546C canonical compact route/ledger PASS,245capture samples, gated maximum25.6239ms. Pass-start median16.6666ms; capture median8.4994ms and Present0.092ms. All31over-target passes ledgered; loading/diagnostic and whole-pass maxima remain separate scopes.
  - Native comparison is still DIFFERENT: dim->cards port[0.366,0.400]s/native[0.2666,0.3332]s; counter->hit2 port[0.684,0.714]s/native[0.5998,0.6664]s. Firsthit->counter overlaps. Failure3d5d8e49a3e8aa9e908be8ca retained. Actual60Hz does not establish full timing parity or its cause.
  - The545Hscalar sensitivity audit kept both anchors unchanged under27±10%threshold combinations; it did not explain the earlier mismatch or justify changing thresholds. Exact parsed BTL input identity/authored dispatch correlation is missing from these run reports. Review parameter dependence and record the missing scalar producer before another instrumented route; do not manufacture native durations.
  - A delegated source-review task erroneously retried the prior546C command. Fresh-directory admission refused before Unity; failure402718fe216e5f80945737a6 retained, old completed run unchanged, worker stopped. New review tasks use isolated context. This is a workflow preflight error, not a platform cybersecurity restriction or native failure.
  - FB012 candidate sources and synthetic parser/ordinary muted transport tests are staged outside the active build, not yet compiled/run. Preserve older protocol unknownness and command/query order. Follow with FB006; composition is already content-cached, so inspect measured costs before another cache. Manifest: `Tools/Artifacts/CombatC3Animated/CodexFramePacing546Manifest.json`. C3 OPEN/C4 gated; no production/player/user acceptance.


- **547 — movie split telemetry transport verified (Codex cover, 2026-10-15).** KMB5 now carries measured/unexecuted flags and the existing Run, pre-Run volume-query and post-query-triple durations. KMB1..4 still consume no timing bytes and report unknown; measured zero remains known. No COM calls added/reordered and no source/playback epoch invented. Runtime acknowledgment duration begins after gain-await; it includes command transport/host scheduling and is not COM-only or the whole gain/start lifecycle.
  - 183 exact-linked parser checks pass (13valid/29malformed/44truncated/6legacy cases). Fresh VS18/SDK10.0.26100.0 x86/x64 helper builds; frozen current managed runtime builds with98warnings/0errors.39 actual muted ordinary MVB010 controls/seek/audio-packet/retirement checks pass across legacy KMB4 and runtime KMB5. These prove transport, not gameplay latency or native visual parity.
  - The editor fixture selects `NativeMovieTiming547C/Native/x86/movie_graph_probe.exe` and pins the parser/bridge; shipping helper/player unchanged. No Unity run yet against this selection. FB012155-186ms gap attribution remains open pending actual battle telemetry; command13 bypasses post-query triple as already established in the pinned source correction. Direct command14 query timing is outside these triple fields.
  - Current effective VFS BTL is86728bytes/SHA8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404/3076instructions, matching ENG_Patched, distinct from DATA1. This new observation cannot retroactively identify bytes parsed in545/546. Selected numeric metadata retained without executing instructions or exposing strings.
  - Initial Windows PowerShell command-resolution and two isolated intermediate-path/encoded-exclusion build failures retained; the final single-pattern exclusion was evaluated before rebuilding. A launcher result-writing TypeError is separately retained with exact original source recovery. No failed binary executed. Manifest:`Tools/Artifacts/CombatC3Animated/CodexMovieTiming547Manifest.json`. C3 remains OPEN/C4 gated; compact timing still DIFFERENT, FB006 and production/player/persistence/manual gates remain.


- **548 — actual movie split captured; active frame FAILED (Codex cover, 2026-10-15).** The frozen animated6000.5.8f1 ReleaseCode run reached FIELD after11movie runs,611.1seconds,351capture rows, with all source/protected pins stable. It failed the33ms gate at86.5473ms: BTL21C@49E8,69.2009ms sound load/222exchanges. Failure59dd9b0bb23a1e4217cfb71a remains; no comparator admission bypass or relabeling.32over-target passes ledgered; precise FB015 and15matcher controls retain the same hard failure.
  - Exact parsed BTL buffer8687…/86728bytes/3076instructions and241pre-dispatch D3/D4/D5 points now join the capture owner.49synthetic observer checks pass with actual integer kernel available; live observer cost is not independently isolated. Current managed build99warnings/0errors.
  - Nine battle COM Run durations29.993–42.016ms, acknowledgment30.546–53.064ms; medians34.18/41.679ms. Post-query triple remains unexecuted. Acknowledgment-minus-Run is0.101–14.277ms, not identified with one component. Gain wait excluded. Different absolute helper/host epochs and earlier155–186ms presentation-gap endpoints forbid blind subtraction or full-gap closure.
  - An authored mode-selector audit corrects a premature unsafe inference: off-bit implies localFC3=2 across both selected branches.365checks/56numeric fragment cases, both managed execution, confirm the value flow; downstream load dominance/readiness/lifetime remain unproved. Wrong raw label-tag and launcher quoting assumptions retained as failed preflights.
  - Delegated workers reported usage limits after the owned run completed; primary recovered full FAIL records and remained available. No replacement worker or quota experiment. Manifest:`Tools/Artifacts/CombatC3Animated/CodexMovieTiming548Manifest.json`; exchange note:`Doc/AgentCoordination/codex-c020-measurement-548-20261015.md`. Compact timing, FB015, FB012, FB006, production/persistence/player/user gates remain; C3 OPEN/C4 gated.


- **549 — sound-load identity diagnostic PASS; prior failure unresolved (Codex cover, 2026-10-15).** Runtime compile/9held-task metadata checks and actual Unity release compile-only pass; one frozen608second animated route/ledger passes26.2388ms,69completed sound loads,355captures,11movie runs/FIELD return, source/protected pins stable. This adds observation, not a fix.
  - Current corresponding BTL pass25992: channel11/source31 BGM032.OGG load6.0507ms,8globalcodec exchanges, readiness[19started,19complete,15unclaimed,0failed]→14unclaimed. A load can claim a transcript before Start records adoption, so empty load-outcome list is not failure. Later return pass26615/source13 BGM014.OGG5.413ms owns the aggregate no-transcript rebuild-after2. Prepared18 versus requested19 is a counter snapshot, not current task readiness.
  - 548active86.5473ms/sound69.2009ms failure remains open; no retrospective source/readiness/causality claim. Current PrepareMusic starts work without joining its selected Task, while codec selection excludes incomplete tasks: fix that explicit readiness guarantee at the existing loading boundary, preserving replay/fallback and native state, then measure. No third unchanged diagnostic route.
  - Fixed actualPTS comparator reports8overlaps but REVIEW_REQUIRED; broad exchange intervals and emptyHP-drain observations do not prove native parity. No frames viewed or thresholds changed. Manifest:`Tools/Artifacts/CombatC3Animated/CodexSoundLoad549Manifest.json`. C3 OPEN/C4 gated; compact timing/FB006/production/persistence/player/user gates remain.

- **550 — selected BGM readiness verified; compact native timing DIFFERENT (Codex cover).** 550 selected-BGM readiness completion:11checks/build/UnitycompilePASS;compact route and ledgerPASS26.7804ms,244captures/FIELDreturn;623.6232ms entry loading wait. Four media byte-equivalence cases PASS. Native timing DIFFERENT at3intervals, no parity/production/user acceptance;548cause still unknown. Move eligible authored literal battle-BGM candidates into cold preparation before live.Start and reuse only exact pending/unclaimed owned tasks with matching source identity. Preserve dynamic fallback, clock/order/state and byte replay; test before one justified compact replay. Do not retune native thresholds or authored durations. C3 OPEN/C4 gated. Manifest:`Tools/Artifacts/CombatC3Animated/CodexMusicReady550Manifest.json`.

- **551–552 (Codex cover):** 551cold authored literal BGM candidates and exact task reuse:12focused checks plus11completion/9readiness/49parsed-input checks, UnitycompilePASS, compact route/ledgerPASS27.0104ms/242captures/FIELDreturn. SelectedBGM32 alreadyready/reused, entrywait0.0068ms;4realmedia byte casesPASS. Fixed native comparator FAILED counter extraction; native timing unaccepted,548cause unknown. 552retained native short-positive-delay source-order gap plus9current551VM synthetic-clock checks reproduce wake33 selecting overdue where pre-sleep native equation selects on-time. Source-derived arithmetic, not native/live execution or visible mismatch cause. Journal lacks manager10..49ms sleep purpose; caller listing truncation retained. Prioritize reproduced positive-delay sampling boundary552: preserve native pre-sleep elapsed for callback selection and correct manager-specific sleep/journal/replay contract before another live route. Inspect actual timed-point dispatch choices and full host ordering; retain comparator failure and use independent phase evidence before any extractor revision. C3 OPEN/C4 gated.

## Open gate-6 item: isolated live-movie frame stalls

The probe's strict 16.67 ms check on the live LOGO modal movie fails intermittently, on one or a few frames per run.

| | Before milestone 529 | 2026-10-14 |
|---|---|---|
| Failing repeats | 3 of about 120 | 3 of about 20 |

- **Normal frames.** A pass peaks at about 5–7 ms.
- **Stalled frames.** The movie frame copy (normally about 0.2 ms) or its publication stalled for 13.9–15.7 ms. No GC was counted during the frame.
- **Not lock contention.** The bridge's receiving thread reads frame bytes outside its lock and holds the lock only to swap buffers.
- **Leading hypothesis, not established.** The stall length is close to one default Windows timer tick (15.6 ms), which suggests the main thread was descheduled under CPU contention.

The Unity Tier 2 movie editor tests show a similar pattern (single frames of 17.8–20.4 ms against a p95 of about 0.2 ms), but those have a **separate, strongly supported explanation**: a harness timing overlap with asset-import workers.

`PreparedType0QueueProbe` already sets `DesiredWorkerCount=0`, because import-worker startup overlapping the warm timing loops caused stalls before (failures `65e67edb`, `ee8bc022`). Workers are still spawned in every run, and when they come up decides the outcome:
- in all four failed runs of 2026-10-14 (`UnityQueueHost529MovieFrame`, `529ClosureFrame`, `529FontsFrame`, `531Frame`), "Worker ready: AssetImportWorkerHW2" is logged 1–8 lines before the failure, inside the movie timing tests that run last;
- in all six passing runs checked, it is logged 46–48 lines before the end, ahead of those tests.

**Mechanism found (2026-10-14, later).** The guard itself caused the late spawn. Unity 6000.5.8f1 rejects a count of 0 ("Failed to set desired worker count 0" appears in all 30 logs since the guard existed), so the count stayed at its default of 3, and `ForceToDesiredWorkerCount()` then started workers 1 and 2, right before the timing tests. The 503–515 failures predate the guard and show no late spawn, so they are a separate family.

The guard now requests 1 worker (the one the initial refresh already started) and fails closed if Unity does not accept it. Four repeats (`UnityQueueHostWorkers533`, `…B`, `…C`, `…D`) all passed with only worker 0 started; the movie tests' worst frames were 0.9–3.3 ms. Against a previous failure rate of about 4 in 10, four passes support the explanation but do not prove it, so the registry entries stay unresolved with the cause recorded as supported. The headless .NET probe's LOGO stalls involve no Unity process, so this explanation does not cover them.

Every occurrence is registered (`Doc/WorkflowFailures.json`, including `625cec5c`, `442394ed`, `d67907f6`, `516c2aa8`, `760e8405`, `93f37711` and `80819717`), and each affected run was rerun once.

Before any gate-6 acceptance, the cause must be established and native timing compared. Candidates:
- the port's own scheduling (Sleep(16) pacing, timer resolution, thread priority);
- contention from the movie helper process.
