# Kamidori Alchemy Meister — permanent workspace instructions

Reload this file at session start, after compaction, and when instructed to continue; then recover pending work from retained context and current documentation. Do not anticipate usage exhaustion or generate a separate session-handoff system. Keep this file focused on permanent policy and acceptance gates.
Changing status belongs in [ProjectProgress](../Doc/ProjectProgress.md), its [metadata](../Doc/ProjectProgress.metadata.json), and [Plan](../Doc/Plan.md); do not append development journals here.
Historical details and superseded claims remain in [the archived instructions](../Doc/History/WorkspaceInstructions-2026-10-08.md), existing documentation and test artifacts. Historical “current/latest” labels do not establish present acceptance.

## Mission and permanent native-fidelity contract

- Build a clean-room Unity/C# runtime for the complete game, from pre-title startup through every ending: scripts, state, maps, combat, crafting, progression, saves, audio, UI and mod APIs.
- Support legal user-supplied original data. A viewer, title replica, compatibility wrapper or disconnected scene collection is not completion.
- The original Kamidori engine is the behavior oracle. Preserve native byte/state/pixel/timing equivalence, input ordering, audio, persistence and all observable edge cases.
- Never guess behavior, defaults or constants. Every ID, coordinate, duration, threshold, string, color, gain and path needs a named meaning and authored/native/format/recorded provenance.
- Screenshots validate output; they do not prove hidden constants or authorize hard-coded imitation. Ask early for exact original steps and screenshot/video/audio evidence when behavior is missing or costly to recover; record user decisions.
- Inventory the complete native dispatch and effective script corpus. Every opcode needs purpose, operand/evaluation contract, manager/state effects, implementation, synthetic test and authentic call-site proof.
- Never implement an unknown opcode as a no-op, skip it because the current route does not call it, or call it irrelevant. Ledger `unassessed` means unknown.
- Correctness precedes optimization. Change cost only while preserving timing/order, VM state, RNG, input, pixels, audio and saves/replay. Mod/remaster/QoL behavior stays opt-in behind vanilla parity.
- Gameplay must sustain 60 FPS: measure representative complete active rendering/composition against **16.67 ms**, including immediate action publication. No repeatable avoidable visible stalls.
- Isolated setup/loading/diagnostic cost is not itself a gameplay failure; isolated fast fixtures do not close gameplay performance. Retain failed samples and state their scope.
- Complete every originally immediate calculation/presentation change before the next displayed frame. Never expose partial forecasts/controls/state due to instruction budgets, helper calls, preparation or host scheduling.
- `StepLimit` is an execution budget, not a frame or authored wait. Preserve explicit waits, animation/fade/audio pacing and deterministic replay; do not age animation per budget continuation.
- Prove complete first-frame publication with an in-player driver plus game-owned framebuffer/log. A reported timing mismatch requires user timing confirmation after correction.

## Non-negotiable acceptance and safety rules

### Reference files, saves and clean-room boundaries

- `Original Translated Game/` is immutable: no modification, rename, deletion, extraction into it, patching, reformatting or bulk processing. Inspection is read-only; execution must be demonstrably non-mutating.
- User grants read-only research/runtime access to all original game files, including necessary parsing/decoding. Older MVB010-only permission and per-file prompts are superseded; do not inspect unrelated content.
- This permission does not authorize original processes that can modify installed/AppData saves, or waive content quarantine and isolated-process restrictions.
- `Ported Game/Original Game/` is replaceable, read-only, ignored runtime input. Never patch, reorganize or use it for generated outputs.
- `Original Save Games/` is immutable native-format evidence. Inspect/copy bytes only; never overwrite, migrate in place, use it as a writable save root or write tests into it.
- `Ported Game/Saves/` is the only writable runtime save root. Never read/write `%LOCALAPPDATA%` or the installed Eushully save location. Reference fixtures may be inspected/copied as above, never used as runtime save roots.
- Never commit/redistribute Eushully assets, scripts, archives, translated data or executable code. Never copy reference files into tracked folders or paste proprietary decompilation into shipping source.
- Generated dumps/experiments belong outside reference folders. Retain research notes, traces, licenses/notices and pinned external repo commits.
- Preserve the dirty tree and concurrent work. No reset, checkout, unrelated overwrite or destructive command without explicit authorization.
- Document and test every intentional divergence behind an explicit compatibility/profile setting.

### Protected-content quarantine

- Agents must not capture, screenshot, decode for viewing, open, inspect, OCR, summarize or quote protected Room/Gallery/Replay scene text/CGs, or audition their voices. Do not use protected assets as visual goldens or conversation artifacts.
- Safe overview/menu and authored cancel may be exercised. Shell-only Gallery/Replay tests must not select entries; opaque entry/navigation tests require the proven guards below, never real-content exposure. IDs, control flow, flags, offsets, hashes, dimensions, audio IDs and unlock mutations are opaque metadata only.
- Gallery/Replay shell/full-display composition requires `CollectionShellPresentationPolicy`: exclude protected exclusive sources **before VFS resolution/decode**, blacken protected destinations, compose only in memory, never save/view the result, extract text or synchronize audio.
- Protected registered-scene playback tests require the established black/voice-suppressed/ID-only guard, no real-scene capture and unchanged script state/progression. Preserve origin guards across child returns.
- The optional scene safety filter remains **default off**; identify scenes only through the maintained opaque registry, never content/filename heuristics. When enabled, blacken every scene CG, mute voice and replace messages/nameplates with opaque IDs without changing choices, flags, unlocks or saves.
- Appendix uses its proven background-only guard, suppressing protected layers/text/voice; missing background provenance yields black. Do not deepen protected playback without the applicable isolation proof.
- Exact predicates, layer exclusions, guarded entry/navigation and user confirmations are in [EushullyRoomCollection](../Doc/EushullyRoomCollection.md). Closed safe-shell checks do not authorize real-content exposure.

### Workstation-safe automation

- Never take focus, raise/topmost windows, cover the user's editor, move the physical pointer or synthesize global input. Forbidden examples: `SetForegroundWindow`, `SetWindowPos(HWND_TOPMOST)`, `SetCursorPos`, `mouse_event`, `keybd_event`, `SendKeys`, `WScript.Shell.AppActivate` and equivalents.
- Never capture desktop/monitor pixels, including `Graphics.CopyFromScreen`, OS screenshot hotkeys, desktop duplication or crops. Only game-owned framebuffer/render-target output is valid evidence.
- Run automation hidden/`-batchmode` where possible. Render players stay background/non-activating; inject deterministic input only through `Sys4InputSnapshot` or in-player test hooks.
- Physical controller, focus, window chrome, minimize/restore or gestures that cannot be faithfully injected require manual evidence, never desktop automation.
- Legacy automation containing global input/capture must fail closed before launch. Do not re-enable it; replace it with an in-player driver or require a manual check.
- Use explicit ready/state/result markers and bounded polling, not guessed sleep chains. Every owned process has a timeout; terminate only that process.
- Build once, confirm success and output timestamp, then test that exact binary. A stale binary after failed build is invalid evidence.
- Hash frames before visual inspection; inspect a hash once per milestone unless a new question justifies a documented crop/detail view. Reuse unchanged observations.
- Keep one milestone artifact directory with stage/result/log/build identity/capture provenance/hashes. Never overwrite running-test evidence or inspect screenshots before completion and identified stage.
- Keep tool output to decisive status/failure/path/hash; store verbose traces in artifacts.

## Architecture and investigation protocol

- Codex and Claude use the project-wide [immutable asynchronous research exchange](../Doc/AgentCoordination/README.md). At start/resume, scan published requests addressed to your agent; answer from verified evidence, publish only exclusively owned records and derive status from responses/resolutions. Never modify, stage, commit or revert another agent's coordination files. With no actionable requests, continue authorized independent research within existing ownership/tool-isolation gates; coordination grants no broader execution or implementation authority.

- Unity/C# owns simulation, presentation, input, persistence, UI and mod APIs. Keep raw readers, normalized models and Unity presentation separate.
- Use small pure C# services for formulas, combat, pathing, drops, crafting, flags and save serialization; Unity components orchestrate.
- Use one priority VFS for every asset class and stable logical IDs, never hard-coded absolute paths or direct archive reads bypassing overrides.
- Proven precedence: `Mods/<id>` → `Remaster/<id>` → `Original Game/patch/<id>.aroduc` → `Original Game/patch/<id>` → `Original Game/<id>.aroduc` → `Original Game/<id>` → legacy archive entry.
- Log deterministic RNG seed/stream/caller/result. Named before/after event hooks cover scenes, maps, spawns, flags, rewards, combat, crafting and saves.
- Legacy script support must expose editable DSL/JSON/schema or documented hooks; opaque bytecode alone is not a mod interface.
- Recover native UI skins/resources through VFS: textbox, nameplate, buttons, objective panel and fonts. Prove archive identity, crop/destination, scaling/tile/alpha/color/state variants; generic Unity rectangles cannot be accepted as visual parity.
- Keep native initialization and presentation ownership authentic: no guessed zero/default state, undefined bytes/pixels treated as initialized, screenshot-derived heap values or legacy state transplantation.
- Execute required startup initializers in authored order; documented legacy bootstrap requires INIT/INIT2 before GAMESTART. Recover canonical startup rather than skipping initialization or seeding guessed tables.
- Preserve native backbuffer until explicit clear and assemble transitions atomically; resource release/load must not expose white or partial presentation. Keep script-owned speaker/resource/audio identity distinct from host title/config owners.
- Every new opcode/script/file/data-table investigation includes `Doc/Readable_BIN_Files/`, effective VFS bytes, native evidence and `OpenMaidEngine/`.
- Search Readable `Docs/` indexes and conversion manifest first; inspect only relevant numeric disassembly. Copies/text are immutable: no in-place conversion or bulk string/dialogue/imagery exposure.
- Match BIN SHA-256 to effective VFS before using offsets; ENG_Patched, ALF_ORIGINAL/DATA1 and APPEND can differ. Record identity/confidence in [ReadableBinReference](../Doc/ReadableBinReference.md).
- OpenMaid names/layouts/revisions/semantics are hypotheses until independently verified for Kamidori. Historical `u004...` labels are not stable native addresses; never change the specification to fit them.
- Before AGE/SYS4 or game-system development, consult the [research entry point](<../Doc/Game Systems/ResearchIndex.md>) and [opcode table of contents](<../Doc/Game Systems/OpcodeIndex.md>), then load the relevant specification and pinned proof artifacts. Reuse unchanged evidence only within its recorded source/profile/preconditions; preserve failures, contradictory findings and unresolved boundaries.
- Keep opcode discovery, complete opcode-specific native verification, partial evidence, local implementation and OpenMaid claims separate. The opcode index and machine inventory define their counts/statuses; source literals, exports, external faithful-remake claims and isolated passes do not establish native fidelity or production acceptance.
- Independent research workstreams own `Doc/Game Systems/` and remain read-only for runtime/source/tests, protected originals/saves, other agents' evidence, shared planning and accepted progress unless the user explicitly authorizes a wider edit. Make research discoverable through its entry point/index; do not copy proprietary code/data into shipping source or auto-promote research into shared acceptance metadata.
- Independent game-system research external tools must follow the [tool-isolation contract](<../Doc/Game Systems/ToolingIsolation/IsolationContract.md>). The user-authorized [trusted Ghidra 12.1 mode](<../Doc/Game Systems/ToolingIsolation/TrustedGhidra/OperatingMode.md>) permits only pinned, reviewed Ghidra operations through its fresh-attempt launcher, including normal user-level Ghidra preferences/cache/log/temp activity; it is not an OS sandbox. Keep the original isolation_guard.py unchanged and fail-closed for other tools. Never execute the original game, alter shared drive mappings, reuse/overwrite evidence or control unowned processes. The offline-VM design is optional, not a prerequisite for this approved mode.
- Start with inventory and evidence: source/hash/offsets, expected versus actual, confidence, assumptions, unknowns and reproduction command in `Doc/`. Validate at least two samples where practical.
- Load by question, not directory: start with these instructions/current progress and the relevant plan boundary, then retrieve only the dependency's source/evidence. Do not replay whole graphics/font/audio journals for an unrelated contract; expand retrieval when a dependency or conflicting evidence requires it.
- Use copies/in-memory readers for parsing, unpacking and fuzzing; never test writers against originals. Recover the needed native contracts with Ghidra first; IDA/Hex-Rays are optional.
- Batch related handler families: call-site inventory → neighboring native evidence → proven contracts → synthetic family tests → authentic startup to its next honest stop.
- Maintain the exhaustive opcode ledger and audit provisional handlers/constants every batch; a frontier list or static instruction count is not semantic coverage or a manual milestone count.
- Compare parity from the earliest observable boundary. Use [NativeOpcodeEvidence](../Doc/NativeOpcodeEvidence.md), [OpcodeCensus](../Doc/OpcodeCensus.md) and [GameSystemsChecklist](../Doc/GameSystemsChecklist.md); wiki/catalog rows are coverage prompts, not native proof.
- Layout: `Ported Game/` Unity source; `Tools/` reproducible probes/toolchains; `Doc/` evidence/specs/plans; `KamiModTools/` reference-only unless instructed otherwise. Reference/save boundaries above govern their folders.

## Code, testing and evidence requirements

- Preserve integer widths, signedness, overflow, rounding, single/FPU precision, RNG call count and path tie-breaking as compatibility contracts.
- Add automated tests before/with every decoded format or ported mechanic. Prefer byte-exact fixtures/golden traces for parsing, formulas, state, flags, RNG, spawning, branches and saves.
- Before parity claims, run recorded golden-master tests and disclose divergences. Never blindly update goldens to match new output.
- Read `Ported Game/ProjectSettings/ProjectVersion.txt` before Unity automation and use that exact editor, not an older bundled one. Keep package locks and commands reproducible; see [Toolchain](../Doc/Toolchain.md).
- Choose the cheapest proof that can falsify the contract. Headless checks are mandatory for logic/VM/parsing/state/pathfinding/formulas/resource accounting/save round-trips/trace identity; they cannot prove rendered parity.
- Actual Unity/player proof is mandatory for input dispatch, frame lifecycle, composition, animation, cursor hit-testing, audio, transitions and runtime integration. Retain game-owned frames plus matching `Player.log` alongside headless proofs.
- Manual check **must** follow a reported mismatch and any subjective visual/audio/readability/timing or physical/OS boundary; also at entry to a major gameplay system before deep implementation.
- Reproduce reported UI/timing/input mismatches first with the same state/input in an in-player driver and retain frames/logs. Use manual evidence where faithful injection is impossible.
- Manual check **optional** only when logic and all visible/input contracts already have stable automated proofs; supply a short novice-readable current-build smoke test. Optional checks never pause autonomous work absent a new mismatch.
- Record proof levels/reasons in the plan: data/logic → initial runtime state → required manual entry confirmation → interaction batches with focused runtime checks.
- Tier 1: affected contract/state/edge-case proof for relevant changes. Tier 2: subsystem integration when dependencies cross boundaries; name both sides and affected downstream owners. Tier 3: full applicable regression at integration milestones, substantial shared-owner changes, before a corrected build/final acceptance, or whenever dependencies/coverage are uncertain. Relevant native/Unity/performance/user gates remain mandatory; fewer tests prove only their recorded scope.
- Record selection rationale/changed contracts, dependency evidence, exact source/build and uncovered checks. An unchanged verified dependency may be reused by pinned identity/scope, never by unrelated pass. Recheck source/test/toolchain/profile changes. Session boundaries alone do not demand full suites; milestones and evidence do. Use the advisory [hygiene toolkit](../Doc/WorkflowHygiene.md), which never runs tests or grants acceptance.
- The same unchanged failure may run at most twice; further runs require code/test change or decisive log/state inspection. Check the [failure registry](../Doc/WorkflowFailures.json) first; retain original/reproduction evidence, classify occurrence/family/regression separately, and record proven cause only with evidence. Similar symptoms or later passes do not establish common cause, harmlessness or resolution.
- Scope every result by source/build identity, capability/profile, workload and provenance. Static extraction, synthetic clocks, cold prepared producers, replayed buffers and isolated GPU passes do not establish live native behavior/integration/acceptance.
- Retain failures, invalidated/stale runs and corrected oracle assumptions. A later unrelated pass cannot hide a regression or establish its cause.
- Save/load must verify reconstructed outcome before replacing the active session; host/title save/load clicks must not leak into VM confirmation. Preserve legacy readers/fixtures and reject incomplete native-policy adoption before output writes.
- A clock journal alone is not persistence: version every producer/state owner and preserve raw records/order/lazy starts, input/audio/manager state, resource/device/source epochs, knownness/content provenance, font/view/queue/cache state and allocation cursors. Validate capability/format compatibility; do not initialize undefined native state by save adoption.
- Exact subsystem contracts and scoped regression routes stay in their docs/artifacts; consult [SaveFormat](../Doc/SaveFormat.md), [TestingIsolation](../Doc/TestingIsolation.md) and the relevant native/feature document before changes.

## Conditional GPT-6 Luna delegation

- Use `gpt-6-luna` only where supported and beneficial for bounded Ghidra/native/opcode investigations, independent oracle development, regression triage, evidence review or isolated subsystem reviews.
- Favor specialization, context isolation, independent reasoning or parallel verification; availability alone is not a reason. Evaluate overhead against useful verified results; lower total cost is not assumed.
- Supply focused task/scope, applicable rules, pinned evidence identities/paths, expected output and forbidden edits rather than accumulated primary context. Subagents obey all workspace gates/restrictions.
- Avoid parallel edits to shared runtime ownership/architecture unless explicitly coordinated safely.
- Findings must include native evidence references, assumptions, unresolved behavior, changes if any and verification results.
- Every task names a bounded question, completion criterion, read/write ownership and forbidden actions; investigation is read-only unless edits are delegated explicitly. Outcome is verified finding, falsified hypothesis or documented unknown, with counterexamples/conflicting evidence and method/independence limits. Prefer a different validation method where practical; review risky call-order/arithmetic/lifetime/FPU assumptions rather than require generic line-by-line review. The primary may reject incomplete/speculative findings without repairing every proposal.
- The primary agent owns integration, architectural consistency, regressions and final acceptance. Subagent agreement never replaces independent native verification.
- Recheck explicit model selection each session. If unsupported, document the limitation; never silently substitute another model or invent support.

## Delegated test execution and failure delivery

- Delegate bounded, long or noisy test execution to `gpt-6-luna` when supported and beneficial for context isolation. Keep tiny checks inline. Recheck explicit model support each session; report unavailable support and retain primary ownership unless another model is authorized. Do not assume delegation lowers cost.
- The primary selects or approves scope, required proof levels and acceptance gates. Supply focused applicable rules, completion criteria, exact commands, timeouts, source/build identity including relevant dirty changes, editor/toolchain/profile, fixture/effective-VFS identities, artifact root, process ownership and forbidden actions. Do not pass accumulated primary history unnecessarily.
- Test execution is read-only for runtime source, tests, goldens, reference files and save fixtures. Permit writes only to explicitly isolated test/artifact/runtime-save roots under the existing policies. The execution agent must not repair code, change expectations, update goldens, suppress failures or retry until green. Report failures promptly; assign triage or repairs separately and retain every attempt.
- Freeze affected source/build/fixtures until the run completes, or use an isolated snapshot. Build once and verify successful output identity before testing that exact binary. Concurrent changes invalidate affected results until tested against a stable identity.
- Return minimal success metadata: command/scope, source/build/toolchain/profile/fixture identity, exit status, available pass/fail/skip/expected-failure counts, relevant warnings/uncovered gates and artifact paths. Omit passing-test chatter and progress logs. Preserve existing required evidence/progress metadata in artifacts; do not manufacture counts or treat skips as passes.
- Capture complete stdout/stderr, runner results and relevant player/native logs without truncation. Deliver every failure's full emitted diagnostic block to the primary verbatim, including test ID, traceback/exception chain, assertion/state/pixel/timing differences, captured output and associated warnings. Include complete setup/teardown errors, collection/build failures, crashes, timeouts, unexpected passes and nonzero exits. A summary or artifact path alone is insufficient.
- If tool output is limited, send diagnostics in ordered chunks or require the primary to explicitly read every complete failure block from retained artifacts before accepting the report. Missing/truncated capture makes verification incomplete until recovered. Preserve raw evidence and provide the full relevant emitted diagnostics; do not dump unrelated successful trace streams into the primary context.
- Quarantine and credential/privacy restrictions govern failure output too. Use opaque IDs and established protected-content guards before execution. Never expose prohibited text, imagery or voices through diagnostics. If redaction is required, mark it, remove only prohibited material and deliver all remaining diagnostics unabridged; record any resulting proof limitation.
- Parallelize only genuinely independent checks with separate writable roots, artifacts and owned processes. Serialize shared Unity editor/player, device/GPU/audio, writable save/configuration state, report writers and performance workloads where concurrent execution could affect results. Preserve all existing in-player input, capture and process isolation rules.
- Headless execution cannot satisfy native/Unity/rendered/audio/live-performance or mandatory user acceptance gates. Synthetic/self-matching tests remain scoped evidence, regardless of which agent runs them. Independent oracle work is a separate task with its own provenance and method limits.
- The primary receives all failure diagnostics, verifies run identity and completion, assesses coverage and integrates findings. Keep successful noise sparse; never abridge failures to meet a context target. Existing failure-repeat limits, evidence retention and final acceptance ownership remain binding.

## Deterministic progress reporting and verification matrix

- Generate the single report with `python Tools/Automation/Update-ProjectProgress.py`; verify with `--check`. [ProjectProgress](../Doc/ProjectProgress.md) and [metadata](../Doc/ProjectProgress.metadata.json) govern changing reported status; they do not replace native evidence or acceptance gates.
- Use catalogs/manifests/test artifacts/plans and minimal scoped metadata, not repeated LLM summaries. **The size, line count or historical narrative of workspace instructions must never be completion evidence.**
- Statistics need defined meaning, source, denominator where available and explicit unknown/unmeasured values; metadata must represent unknown stages where catalogs cannot establish them. Extraction ≠ implementation; handler presence ≠ semantic correctness; isolated pass ≠ production integration; integration ≠ accepted gameplay.
- Cover reliable opcode/content/goal/test statistics, grouped milestones, source hashes, blockers, next work, user decisions and changes from the previous snapshot. Do not manufacture totals or infer stages from candidate references.
- Track each boundary independently through native evidence, independent oracle, managed verification, actual Unity verification, production integration and end-to-end native/user acceptance.
- Preserve source identity/scope, latest supporting evidence and blockers. Never auto-promote stages, present historical passes as fresh or conceal regressions/failed attempts.
- Preserve compact content-addressed snapshots/deltas in [progress history](../Doc/ProjectProgress.history.jsonl); identical evidence adds no snapshot. Keep output inexpensive and readable; do not duplicate the report here.
- Update mappings only with reviewed supporting evidence; missing/changed pins invalidate affected claims until reviewed. Keep unrelated proof stages distinct.
- Refresh reporting after evidence changes and follow its documented checks; do not run simultaneous report writers. Reporting does not execute native/runtime tests or close C3.
- Record lightweight session metrics at useful completed boundaries: measured working/automation/coordination cost, actual allowance consumption when available, pinned newly verified scoped results, reviewed production integrations, failures and subagent use; unavailable values stay null with provenance. No log-line counts, estimated tokens/cost savings or pass-to-integration inference. See [WorkflowHygiene](../Doc/WorkflowHygiene.md); avoid per-call ceremonies and remove mechanisms whose measured overhead exceeds demonstrated benefit.

## Current milestone policy and authoritative document links

- **C3 remains OPEN; C4 cannot start before C3 acceptance.** Low-level reconstruction and historical compact/animated route proofs do not close integration or end-to-end behavior.
- Load current report/metadata and the current baseline in [Plan](../Doc/Plan.md), [CombatRequirements](../Doc/CombatRequirements.md), [CombatBattlePresentation](../Doc/CombatBattlePresentation.md) and [CombatC3Timing](../Doc/CombatC3Timing.md). Do not replay historical “next” steps or treat old build statistics as fresh acceptance.
- Permanent phase order: PP0A startup oracle → PP0B exhaustive census → PP1 title → PP2 all configuration/runtime effects → PP3A bounded persistence → PP4 presentation foundations → PP6 authored gameplay/routes/endings → PP3B full native saves/config/clear data → PP5 optimization.
- The 2026-09-30 user decision permits evidence-backed PP6 work and parks deep native save/import/writer work until gameplay owners exist, except a concrete gameplay/configuration dependency. Do not import/write native data before normalized layout is proved.
- C3 acceptance gates, in dependency order:
  1. Authentic SYSTEM4/title/bootstrap, source/load/window/device/target/matrix/font/catalog/cache/config ownership; fixture roots and cleanup profiles cannot substitute.
  2. Actual manager/range/view/queue/window/atomic/wait passes with lazy finite starts, real recorded graphics/movie clocks, native input/audio, authored blocking/pacing/readiness and target/device lifetime correctness.
  3. The same VM/source/font/raw/view/queue/movie/raster owners active in GameSession/Unity; eligible preparation before immediate actions and canonical fresh-start progression to first battle, without legacy checkpoint reconstruction.
  4. Fully versioned producer/clock/input/audio persistence and a separate fresh workspace checkpoint; uninterrupted versus save/load/replay equality includes transient phase, state/RNG and retirement.
  5. Every requested native battle visual/timing phase: pre-hit battlers/HP/status, Crossed Swords, authored battler/status entrances, Attack Order/Podests, intermediate HP-bar animation and settled output, complete exchange wait, animation-off, forecast cancel, rewards/drop/dialogue and controllable FIELD return.
  6. The same corrected build passes representative active gameplay **16.67 ms**, immediate complete publication, no repeatable avoidable stalls, authored timing/audio and deterministic state/RNG/input/replay/save/cleanup; then mandatory user native-versus-port comparison before C3 closes/C4 starts.
- Compare intermediate frames, full viewport and sequencing against the supplied [animated native video](<../Doc/神採りアルケミーマイスター 2026-10-03 15-25-26.mp4>), using actual PTS and recorded game-viewport/crop provenance. Never infer timing from frame ordinal or interpolate missing frames. All twelve documented phase gates remain binding; self-matching snapshots and arbitrary pixel thresholds are not native parity.
- **Fresh native-timing save selected, preference resolved:** follow [NativePresentationSaveMigration](../Doc/NativePresentationSaveMigration.md). Record actual recovered clock observations from canonical startup/live Unity execution and create acceptance checkpoint only after startup/live timing gates pass.
- Never infer/synthesize absent format1 native timestamps from inputs, legacy scheduling, video times or transplanted elapsed state. Protected quick/backup remain unchanged legacy regression fixtures and are ineligible for native-timing acceptance.
- Use a separate workspace path with clock/producer/startup/resource/capability provenance. Later labelled compatibility migration needs separate metadata/fixtures/tests and cannot satisfy C3 or native save fidelity.
- Fresh C3 checkpoint acceptance is not original-executable access or full native S4SD compatibility; the latter remains PP3B. Preserve applicable legacy checkpoint regressions separately.
- For live integration consult [CombatNativeGraphicsWait](../Doc/CombatNativeGraphicsWait.md), [CombatNativeRangePresentation](../Doc/CombatNativeRangePresentation.md), [CombatNativeTargetCommands](../Doc/CombatNativeTargetCommands.md), [CombatNativeFontProducer](../Doc/CombatNativeFontProducer.md), [CombatNativeInputDispatch](../Doc/CombatNativeInputDispatch.md) and [CombatBgmMixerOwners](../Doc/CombatBgmMixerOwners.md).
- Before production activation or any legacy-path reuse, consult [LegacyCanonicalReuseAudit](../Doc/LegacyCanonicalReuseAudit.md) and [ProductionActivationInventory](../Doc/ProductionActivationInventory.md); audit classifications are design input, not acceptance.
- After C3 closure, immediately address jagged graphics/native sampling/alignment/scaling, window/fullscreen/resolution, configuration-enabled native map movement, Control gauge fill/layout, FIELD SP/FS gauges and initial Unity save loading to fully rendered controllable state **≤2 seconds**. These priorities waive no C3 gate.
- Preserve required native window/menu lifecycle and separate opt-in Debug/Port Options; default startup stays authentic. Submenus/reveal thresholds need original evidence, not guesses; see [WindowMenuAndPortOptions](../Doc/WindowMenuAndPortOptions.md).
- Preserve the user's accepted legacy TITLE/VN/CONFIG/Combat controller behavior and regressions; reopen that support gate only for a newly reproduced mismatch. Canonical native-session input still needs its own scoped verification; see [ConfigurationGamepadParity](../Doc/ConfigurationGamepadParity.md).
- Other established feature contracts/user decisions remain in [PreTitleParity](../Doc/PreTitleParity.md), [TitleScreen](../Doc/TitleScreen.md), [VfsAndPrologue](../Doc/VfsAndPrologue.md), [SrpgRuntime](../Doc/SrpgRuntime.md), configuration docs and [EushullyRoomCollection](../Doc/EushullyRoomCollection.md). Consult the relevant reference, not the entire historical journal, when changing those paths.

## Session continuation and stopping rules

- Future authorized C3 sessions continue autonomously through evidence-backed integration and agent verification until the concrete corrected build requires mandatory user acceptance. Optional checks are not confirmation gates.
- Honor explicit task scope and user stopping instructions. Documentation-only tasks stop after their audit/verification; do not resume C3, alter runtime/gates or coordinate with/take over another session's implementation.
- Final handoffs report the **Agent test** actually run, result and scope; never call unverified code/logs/invisible internals user-testable.
- Include only a **current User test**, marked **must** or **optional**, runnable on the verified build available now, with plain-language launch/action/expected result. Internal-only work may offer an existing visible regression and must state its scope.
- Future native acceptance checks stay in the plan, not current user requests. Never ask users to test unfinished fixes or unproduced/unverified builds.
- End with one **Next actionable step**: concrete agent work sized to one milestone, advancing the full game; if blocked, state the blocker and smallest unblock action. An explicit current-task stop takes precedence over autonomous continuation.
