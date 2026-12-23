# Development and test workflow (C3)

Persistent policy for iterating quickly on the canonical route without weakening native fidelity, regression coverage or acceptance. It adds no acceptance gate and waives none: [workspace instructions](../.github/workspace.instructions.md), [WorkflowHygiene](WorkflowHygiene.md) (tier selection, failure registry), [TestingIsolation](TestingIsolation.md) and the milestone plan stay authoritative.

## 1. Three kinds of run

| Kind | What | Typical cost | Proves |
|---|---|---|---|
| **Fast development test** | Synthetic probe modes (`dotnet <probe.dll> <root> <out> --native-concat193`, `--layer-config`, `--append-inventory`, …), `python Tools/Automation/Test-PortConfig.py`, `python Tools/Automation/Test-WorkflowHygiene.py` | seconds | Only the isolated contract they check. Never native parity, never route integration. |
| **Development integration run** | Canonical development FIELD initialization or reuse of the same running prepared session; fresh reference only for a named dependency | Measure preparation and controllable-ready time separately | Only the tested state/profile/change, not fresh-start/native-timing acceptance. |
| **User test** | Verified normal Unity development build, canonical FIELD fast-start, local input, continued gameplay until user exit | Measure launch to fully rendered controllable state | Actual user interaction in the stated profile; no timed/frozen diagnostic substitution. |
| **Canonical acceptance** | The milestone's `Tools/Automation/Test-Native*.ps1` (two fresh repeats, deterministic-file equality, protected-file hashes, worker/codec identity), the selected earlier-milestone regressions on the same binary, Unity Tier 2 where required, then the milestone's `Publish-*.py` | 2 × route time plus regressions | Scoped milestone evidence. Still not native parity or user acceptance. |

Use the cheapest kind that can falsify the change. The2026-10-19canonical FIELD decision supersedes legacy-checkpoint restoration for routine integration: use focused tests and reuse the running canonical gameplay session. Fresh reference routes require a concrete startup dependency or formal acceptance boundary; historical measured costs below do not justify replaying the opening for every change.

## 2. Canonical FIELD fast-start for routine gameplay tests

User decision 2026-10-19 supersedes the legacy selected-checkpoint restoration requirement. That file remains immutable historical evidence; stop expanding compatibility bridges and old graphics/resource reconstruction. Preserve completed tests, findings and failures.

Use the verified canonical fresh-start-to-FIELD route as the authority for a minimal deterministic development-only FIELD initialization profile. Keep the actual canonical VM, authored side effects and normal GameSession/presentation/Sound ownership. Prefer a small authored recipe or prepared in-memory session. When required initialization must execute, omit only proven nonessential opening presentation, waits and automated input delays; never seed guessed gameplay globals or jump into a script halfway through.

Compare script/scenario/context, gameplay globals, party/inventory/flags/time/RNG, input readiness and graphics/resource/audio prerequisites against the verified reference route. Record non-equivalent or deliberately development-only presentation/timing. Reuse focused evidence and the minimum fresh-start reference comparison; routine subsequent menu tests must not replay the opening.

User tests require a normal persistent Unity development player, canonical GameSession/shared presentation/Sound, real local mouse/keyboard input and manual exit. It must reach FIELD without opening playback. Diagnostic input drivers, pass limits and automatic shutdown are agent tooling and must detach before user control. Keep saves/loading disabled and preserve existing saves and the shipping build.

The development profile does not satisfy authentic startup/native timing/C3 acceptance. All existing safety, quarantine, ownership, source/build provenance, immutable evidence, failure retention and performance gates remain intact. Prepare complete Party entry/child-resource closure, verify character/item interactions and safe return, then follow the documented menu order. See [CanonicalFieldFastStart642](CanonicalFieldFastStart642.md).

## 3. Canonical fresh-start acceptance (separate from routine iteration)

Where the formal milestone requires fresh-start acceptance:
- authentic fresh-start end-to-end execution from New Game, twice;
- deterministic outputs that are byte-identical between the repeats. The live host-clock journal size is compared separately and recorded, never hidden.

Earlier-milestone regressions run on the same binary. Failures are retained in the milestone directory (`FAILED.txt` plus the run) and listed in the manifest's `retainedFailures`.

## 4. Regression selection

- Start from `python Tools/Automation/Workflow-Hygiene.py select --input <change.json>` (tiers 1–3). Runtime and native dependencies are unmapped there, so they select tier 3 conservatively.
- **Route acceptance rule.** At an applicable formal acceptance boundary, a change to the route probe or runtime code on that route needs:
  - the newest milestone acceptance;
  - the previous route milestones whose recorded deterministic outputs the change could alter, on the same binary. The current chain is 527 turns → 526 keyboard approach → 523 drag route.
- If a pinned expectation changes, diff field by field, and record the cause next to the pin in the test script (as done for the 523 text counts). Never update it blindly.
- **Synthetic-only change** (a new synthetic mode or a contract check outside the route): run its own fast test plus any acceptance script that runs that mode.
- **Unity/player gates.** Input dispatch, composition, audio, timing and frame lifecycle still need the Unity or player proofs named in the instructions. A headless pass never covers them.

## 5. Test infrastructure rules

- **Build once, test that binary.** `Run-ProbeRoute.py`:
  - builds Debug;
  - refuses to run after a failed build (no stale binary);
  - records the probe DLL SHA-256 and mtime;
  - flags `probeChangedDuringRun` if the DLL is replaced mid-run, which invalidates that run.
  - Do not rebuild the probe while a route run is in flight. Edit source freely, but build only after the run finishes.
- **Fresh output directory per run.** The runner refuses an existing one; evidence is never overwritten. Each run writes `<out>/run.json` plus full `stdout.log` and `stderr.log`, and appends one line to `Tools/Artifacts/Workflow/route-runs.jsonl` (mode, note, build seconds/exit/errors, probe identity, wall seconds, exit, preparation timing split, stop record). Failed and stale runs stay in the ledger.
- **No overlap.** Run at most one route run or acceptance script at a time. They share the CPU, which skews their timing records, and the owned movie helper process. Synthetic modes can run alongside only when they use separate output roots and no shared writable state.
- **Repeat limit.** The same unchanged failing run is repeated at most twice. Check the [failure registry](WorkflowFailures.json) first.
- **Save/load milestones: write a plan, do not copy a numbered script.** `Tools/Automation/Run-SaveMilestone.py` replaces new copies of `Build-Save<N>.py`, `Test-*<N>.py`, `Verify-*<N>.py` and `Ledger-*<N>.py`. Copy `Tools/Automation/Plans/Save945G.example.json` (headless) or `Save945Player.example.json` (Unity build, player, regression script) to `Tools/Automation/Plans/Save<id><run>.json`, edit it, then run:
  - `python -I -B -X utf8 Tools/Automation/Run-SaveMilestone.py <plan.json> --dry-run`: resolves pins and checks that the selected driver emits every expected marker; launches and writes nothing;
  - the same command without `--dry-run`: runs once into fresh folders, writes a stage-ledger row for every build and player run, and registers failures and frame costs.

  - **Player launch: only through this runner.** It starts every player, also one called by a reviewed script, on its own Windows desktop with `Tools/Automation/Player-Desktop.py`, and watches the user's foreground from before the start until after the exit. No desktop means no start (`FAIL_DESKTOP`). A player that owns the user's foreground is ended at once (`FAIL_FOREGROUND`). The watch samples; it cannot see a change shorter than the recorded maximum gap. `SW_HIDE` alone is not enough: player 106D owned the foreground in 190 of 431 samples, and its window may have been visible for a short time, because the Unity engine shows and activates its own window during start (about 1.3 s in a private-desktop control run). Earlier hidden runs are unmeasured, not clean. Do not start a numbered player script directly; it would still use the user's desktop.
  - **Test raster library.** Plain Direct3D 9 cannot create a device on a separate desktop (`Tools/Artifacts/Save946/UnityG`, `DesktopProbe`). Every plan with players therefore needs `unity.testRaster`: the Direct3D 9Ex library of `Tools/Automation/Build-TestRasterEx9.py`. The runner copies the build folder, replaces only that library, checks all hashes and the library's own report, and labels every result `test raster library, private desktop`. Without the field it refuses before any launch. The define `KAMIDORI_TEST_RASTER_EX9` is off by default; never copy the test library into `Ported Game/`.
  - Keep run names short: the player cannot open copied files with 260 or more characters in their path, and the runner refuses such a plan. First accepted run: `Tools/Artifacts/Save946/UnityJ` (slot 106; Title and Town frames byte-identical to 106D).
  - **What such a run proves:** the C# port, its scripts, state, sound setup and rendered bytes work with the Ex library on a private desktop. **What it does not prove:** the shipped raster library in a player, frame times, upload or presentation pacing, window focus, or physical input. Its frames are never timing evidence.
  - **Open gate:** the shipped raster library still needs its own player proof on the normal desktop, either with the user's agreement or in the user test. No run with the test library closes it.
  - **Pending stages:** list a required stage that cannot run yet under `pending`; the milestone then ends `INCOMPLETE`, never `PASS`. The next combined load regressions start from `Tools/Automation/Plans/NextCombinedLoadRegressions.template.json`.

  The runner stops at the first failure and never retries; a corrected plan needs new `run` and player names. The marker check does not replace checking the real player output. Existing numbered scripts and artifacts are evidence: do not edit, move or delete them. Reviewed player scripts may be called from a plan (`script`), which story routes require.

## 6. Efficiency measurement

Test wall time, build time and repeat counts come from the ledger (`route-runs.jsonl`) and the per-run `native-scenario506-preparation-timing.json` split:
- `panelPlannerMs`: string-source planning;
- `panelPacketsMs`: glyph packets;
- `panelProfilesMs`: profile string preparation.

These are setup-time costs. Gameplay frame timing (the 33 ms gate, with every frame over the 16.67 ms target ledgered in FrameBudgetLedger.md) stays separate, in the `*-frame-budget.json` files, and is never traded against test speed.

Measured on `native-field-turns527` (same route and inputs, one machine):

| Run | Change | Wall | Planner | Profiles | Text total |
|---|---|---|---|---|---|
| NativeBattle528Explore2 | baseline | 500 s | 181.1 s | 101.9 s | 284.5 s |
| NativeBattle528Explore3 | planner scans indexed (same visiting order) | 342 s | 17.3 s | 103.8 s | 122.8 s |
| NativeBattle528Explore7 | plus: profiles share one immutable Shift-JIS encoding per string | 303 s (the route also runs further into BTL) | 15.7 s | 62.6 s | 79.8 s |

Startup text preparation went from 285 s to 80 s overall. An incremental probe build takes 10–15 s.

Explore7 also carried route changes for battle progress, so its deterministic files differ from Explore3. The differences were checked field by field:
- `panelText` (string set, hash, signature, packet and profile counts) is identical;
- every other difference is end state: trace tails, the stop record, the on-demand allocation count and the skipped post-route synthetic block.

A development route run is now about 5 min end to end. Of that, about 80 s is text preparation and most of the rest is the canonical opening and the route itself.

## 7. Speedups must preserve semantics

A development-speed change (indexing, caching, sharing immutable data) is accepted only after a route run on the new binary has deterministic artifacts byte-identical to the previous run of the same route.

The only files allowed to differ are those that record live wall clock:
- `*-frame-budget.json`, `native-opening360-modal.json` and `native-opening361-op.json` (their `frameMaxMs`);
- `native-opening360-movie-journal.bin`;
- `native-title364-menu.json` (`fadeSamples` and `idle`);
- `native-scenario506-preparation-timing.json`.

Explore3 against Explore2 met this, including an identical `field-turns527.json` and `native-gamestart523-select.json`. If a speedup changes any other byte, it is a behavior change: revert it or investigate.

Since the first battle (528), the route also carries live movie timing: BTL's movie-poll loop (label 0x3CAF to 0xF498) runs a varying number of times. Use `python Tools/Automation/Compare-RouteRun.py <reference-dir> <candidate-dir>` for every refactor or speedup check. It reads files only and writes nothing. It accepts a difference only when it is:
- a wall-clock file;
- a classified live-timing path;
- a count change of the BTL runs starting at 0xEE58, with every other trace run compared slice by slice, and `traceCount`, the `gsTrace` length and `afterLoad.instructions` all moving by that same delta;
- a stop-sequence difference whose entries all lie in BTL's battle-movie wait region (0xEE58..0xF498). That region holds the 0xD3/0xD4/0xD5 timed-branch wait (0xD5@0xF288) and the movie-poll loop, and a pass can end anywhere in it. The rule was first limited to the loop's two stops; `NativeMovieStack529Explore1` showed passes also ending at 0xF288, and the widened rule was revalidated on the 528 repeats and on the 527-vs-528 negative control.

Anything else is reported as not equivalent. The tool was validated on the two `NativeBattle528Acceptance2` repeats (equivalent) and on 527 against 528 (rejected). Changing what the probe asserts (for example, moving an assertion into runtime code) changes `native-opening356-resume.json`'s `checks` count; explain that difference explicitly in the evidence.

## 8. Risk-based, dependency-aware test execution (user decision 2026-10-15)

Test cost must follow risk. This section waives no acceptance gate; it decides which runs are needed to falsify a change, and when.

**Before launching an expensive run (Unity profile, route acceptance, chain), write down:**
- the exact changed components (files and the behavior inside them);
- the invariants they can affect;
- the accepted evidence that exists for those invariants (pinned run directory, binary and source identity);
- why that evidence cannot be reused. Reuse is valid only while source, binary, environment and transitive dependency identities are unchanged, or when an approved policy permits it.
- **Reachability.** Does the run's route execute the changed code at all? Use route traces, opcode call-site inventories (`Tools/Artifacts/OpcodeCensus/effective-call-sites.csv`) and per-profile stop lists. A run whose route cannot reach the change is not rerun for it.

**During development**
- Debug a localized issue with a focused fixture, selected-state resume or an opt-in diagnostic on that resumed run. A fresh-start development route requires a concrete startup dependency; never replay the opening merely to reach an already saved gameplay boundary.
- Add diagnostics before rerunning. Every rerun of an expensive route must carry new instrumentation or a code change (repeat limit, section 5).
- Run the broad regression chain only at the milestone acceptance boundary, once, on a frozen build, and do independent work meanwhile. Do not edit its tested dependencies while it runs. Never run two identical runs (same inputs, same binary).

**At the acceptance boundary**
- Run the plan with `python Tools/Automation/Run-TestStages.py <plan.json> <fresh dir>`. The runner:
  - refuses any stage without a `reason` (the invariant it can falsify) and `reaches` (evidence that its route executes the changed code);
  - keeps each stage's full log;
  - appends wall time per stage to `Tools/Artifacts/Workflow/test-stages.jsonl`.
- Mandatory gates stay mandatory whatever their cost: Unity/player proof for frame lifecycle, timing and audio, two fresh repeats for route acceptance, and the 33 ms gate.

### 8.1 Audit: milestone 539 chain

| Stage | Wall time | Needed? |
|---|---|---|
| Probe build + `native-startup-title364` + equivalence vs 538 | 3.0 min | Yes: build and smoke of the shared runtime |
| `Test-NativeBattle528.ps1` (2 repeats) + equivalence vs 538 | 8.6 min | Yes: BTL, BUNKIMOVE and ADDEXP execute `0xD5`, so the timed-branch host-pass change is reached |
| `Test-NativeFieldKeys526.ps1` | 7.0 min | No: no `0xD5` script on its route; the probe never calls the PCM byte retention |
| `Test-NativeSelect523.ps1` | 5.5 min | No (same) |
| `Test-NativeTitleSound497.ps1` | 0.4 min | No (same) |
| Unity Tier 2 queue host | 1.2 min | No: queue/raster host unchanged |
| Unity op, title, gamestart, field profiles | 12.2 min | Redundant here: strict prefixes of the battle profile, and no profile-specific end check was touched |
| Unity battle profile (timing) | 10.6 min | Yes: reaches every change |

- Measured total: 48.5 min, against the "2–3 h" estimate. The smallest evidence-preserving set was about 22 min: build/smoke, battle528 with its equivalence check, and the Unity battle timing run.
- The dominant 539 cost was elsewhere: six full Unity battle-profile capture runs (539A–F) used to debug one BTL-local stall. Under this policy the stall would have been diagnosed from one instrumented run (per-pass trace and movie timing were added only in 539D and 539C), followed by one verification run.

### 8.2 Recommended gate revisions (proposed, not applied)

1. **Unity profile prefixes.** The op, title, gamestart and field profiles are prefixes of the battle profile. When the battle profile runs on the same build, run a shorter profile only if a change touches its profile-specific end checks (for example the TITLE idle passes, the GAMESTART idle loop or the 64 FIELD passes).
2. **Earlier probe route milestones (497/523/526).** Select them by reachability of the changed code, not always. They stay mandatory for changes to code their routes execute.
3. **Unity Tier 2 queue host.** Run it when queue, raster or frame-host code changes.
4. **Battle528 two repeats.** Keep them: they are the determinism proof.
