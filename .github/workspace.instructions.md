# Kamidori Alchemy Meister — permanent workspace instructions

Reload this file at session start, after compaction, and when instructed to continue; then recover pending work from retained context and current documentation. When an agent will become unavailable (usage limit or user notice), follow the agent availability and handoff procedure below; when work halts because of the usage policy, prepare the session hand-off described in "Usage-aware development"; otherwise do not generate session-handoff notes. Keep this file focused on permanent policy and acceptance gates.
Changing status belongs in [ProjectProgress](../Doc/ProjectProgress.md), its [metadata](../Doc/ProjectProgress.metadata.json), and [Plan](../Doc/Plan.md); do not append development journals here.
Historical details and superseded claims remain in [the archived instructions](../Doc/History/WorkspaceInstructions-2026-10-08.md), existing documentation and test artifacts. Historical “current/latest” labels do not establish present acceptance.

## How these rules are organised

- This file holds the rules that apply to every task. Detailed rules for particular work are in `Doc/Policy/`, moved there word for word (user decision 2026-12-25). They are equally binding: **read the named file before you begin that kind of work**, and name it in the brief of a subagent that does such work.
- Where a short statement here and the full text there differ, the full text governs, except that a later dated user decision always wins.

| Before this work | Read |
|---|---|
| Native code, opcodes, BIN listings, Darkshade, OpenMaid, Ghidra, research MCP | [NativeResearch](../Doc/Policy/NativeResearch.md) |
| Planning tests, Unity builds or players, menu input tests, persistence of clocks; delegating a test run; reporting test results | [Testing](../Doc/Policy/Testing.md) |
| Spawning a subagent, taking over from or handing over to another agent, low allowance, writing a hand-off | [AgentsAndUsage](../Doc/Policy/AgentsAndUsage.md) |
| Choosing or closing a milestone, save/load, FIELD menus and fast start, checkpoints, combat and C3 | [Milestones](../Doc/Policy/Milestones.md) |
| Updating progress reports, metadata, checklists or session metrics | [ProgressReporting](../Doc/Policy/ProgressReporting.md) |

## Communication and context (user decision 2026-12-25; all agents and delegated tasks)

- To the user: only final results, answers, necessary questions, blockers and material risks, including unresolved failures and unchecked scope. No progress narration, preambles, acknowledgments, recaps or repeated facts; routine operations run silently. Expand only on request or where correctness needs it. Plain language stays: short, not cryptic.
- Between agents, in briefs, state notes and hand-offs: dense structured facts for an LLM reader (identifiers, paths, `file:line`, hashes, minimal diffs). Keep constraints, evidence, uncertainty, dependencies and actionable findings; omit narrative, source material and tool results the reader can open. Standard terms, no lossy abbreviations.
- Context: targeted searches and bounded reads; filter output at the source; no repeated reads; delegate context-heavy independent investigations when beneficial. Store durable knowledge once and reference it.
- Brevity never reduces reasoning, verification, evidence or implementation quality. Failure diagnostics stay complete ("Delegated test execution and failure delivery"); user tests always come with measured start, load and save times.
- Ask only when ambiguity materially affects correctness or authorization is required.

## Mission and permanent native-fidelity contract

- Build a clean-room Unity/C# runtime for the complete game, from pre-title startup through every ending: scripts, state, maps, combat, crafting, progression, saves, audio, UI and mod APIs.
- Support legal user-supplied original data. A viewer, title replica, compatibility wrapper or disconnected scene collection is not completion.
- The original Kamidori engine is the behavior oracle. Preserve native byte/state/pixel/timing equivalence, input ordering, audio, persistence and all observable edge cases.
- Never guess behavior, defaults or constants. Every ID, coordinate, duration, threshold, string, color, gain and path needs a named meaning and authored/native/format/recorded provenance.
- Screenshots validate output; they do not prove hidden constants or authorize hard-coded imitation. Ask early for exact original steps and screenshot/video/audio evidence when behavior is missing or costly to recover; record user decisions.
- Inventory the complete native dispatch and effective script corpus. Every opcode needs purpose, operand/evaluation contract, manager/state effects, implementation, synthetic test and authentic call-site proof.
- Never implement an unknown opcode as a no-op, skip it because the current route does not call it, or call it irrelevant. Ledger `unassessed` means unknown.
- Correctness precedes optimization. Change cost only while preserving timing/order, VM state, RNG, input, pixels, audio and saves/replay. Mod/remaster/QoL behavior stays opt-in behind vanilla parity.
- Gameplay frame budget (user decision 2026-10-14): every representative complete active rendering/composition frame, including immediate action publication, **must stay below 33 ms** (hard gate). The 60 FPS target of **16.67 ms** stays the goal: every active frame above 16.67 ms is systematically recorded in the [frame budget ledger](../Doc/FrameBudgetLedger.md) with where it happens (phase/frame/instruction), measured values and evidence, likely cause and likely solution. A ledgered frame is not a failure; an unledgered one is. No repeatable avoidable visible stalls.
- Isolated setup/loading/diagnostic cost is not itself a gameplay failure; isolated fast fixtures do not close gameplay performance. Retain failed samples and state their scope.
- Complete every originally immediate calculation/presentation change before the next displayed frame. Never expose partial forecasts/controls/state due to instruction budgets, helper calls, preparation or host scheduling.
- `StepLimit` is an execution budget, not a frame or authored wait. Preserve explicit waits, animation/fade/audio pacing and deterministic replay; do not age animation per budget continuation.
- Prove complete first-frame publication with an in-player driver plus game-owned framebuffer/log. A reported timing mismatch requires user timing confirmation after correction.

## Non-negotiable acceptance and safety rules

### Reference files, saves and clean-room boundaries

- `Original Translated Game/` is immutable: no modification, rename, deletion, extraction into it, patching, reformatting or bulk processing. Inspection is read-only; execution must be demonstrably non-mutating.
- User grants read-only research/runtime access to all original game files, including necessary parsing/decoding. Older MVB010-only permission and per-file prompts are superseded; do not inspect unrelated content.
- User decision 2026-12-26: reading anything in the workspace, user session logs included, needs no permission. This widens no write or run permission; the limits for AppData and the backed-up `- Copy` sibling below stay.
- This permission does not authorize original processes that can modify installed/AppData saves, or waive content quarantine and isolated-process restrictions.
- `Ported Game/Original Game/` is replaceable, read-only, ignored runtime input. Never patch, reorganize or use it for generated outputs.
- `Original Save Games/` is immutable native-format evidence. Inspect/copy bytes only; never overwrite, migrate in place, use it as a writable save root or write tests into it.
- `Ported Game/Saves/` is the only writable runtime save root. Never write `%LOCALAPPDATA%` or the installed Eushully save location. User decision2026-10-25 authorizes read-only inventory/copy/parsing of `%LOCALAPPDATA%/Eushully/神採りアルケミーマイスター/SYS4REG.INI` and its `SAVE/` files for original-save compatibility. Use an immutable workspace snapshot for tests; never access the backed-up `- Copy` sibling or expand this permission to unrelated AppData. Reference fixtures may be inspected/copied as above, never used as runtime save roots.
- Never commit/redistribute Eushully assets, scripts, archives, translated data or executable code. Never copy reference files into tracked folders or paste proprietary decompilation into shipping source.
- Generated dumps/experiments belong outside reference folders. Retain research notes, traces, licenses/notices and pinned external repo commits.
- Preserve the dirty tree and concurrent work. No reset, checkout, unrelated overwrite or destructive command without explicit authorization.
- Document and test every intentional divergence behind an explicit compatibility/profile setting.

### Scene content (protection disabled, user decision 2026-12-24)

- The former protected-content quarantine is withdrawn, for users and agents. Room, Gallery, Replay, Appendix and registered scenes run like every other script, in sessions from the Title and in loaded ones: no scene refusal, no refusal by script name (including SC5300), no blackened pictures, no suppressed voice or text, no opaque-ID substitution, no exclusion before the VFS or a cache. This supersedes every quarantine, protected-content and guarded-playback rule elsewhere in this file, `CLAUDE.md`, agent definitions, briefs and documents.
- Technical refusals stay: a missing owner, unproved state, unknown opcode or missing resource still fails closed. A scene guard is removed only together with the owner that the scene needs.
- The optional scene safety filter remains a player setting, **default off**, and works as documented when a player enables it. Automated runs no longer pass `--registered-scene-safety`.
- Agents verify explicit scenes by script id, control flow, state, sizes, timing, hashes and pixel comparison results. Opening, describing or quoting explicit pictures, text or voices is not needed for this and is not done; an accidental glimpse is no incident and needs no stop or report.
- Unchanged: original files stay immutable, and original or decoded assets are never committed, published or shared. Earlier evidence made under a guard keeps its recorded scope. Former predicates: [EushullyRoomCollection](../Doc/EushullyRoomCollection.md).

### Destructive commands (user decision 2026-12-25)

- No agent or subagent runs a destructive command without the user's explicit authorization for that command and target: discarding git changes or history (for example `git reset --hard`, `git clean -fdx`), recursive or bulk deletion, copies that delete, disk or backup destruction. This holds in scratch copies too. While the guard is active, the user runs an authorized command by hand.
- Enforcement: `Tools/Automation/Guard-AgentCommands.py` checks every shell command of Claude and its subagents before it runs, and blocks when it fails itself. Only the user changes the guard or `.claude/settings.json`. After a block: stop, report it, no rephrasing, wrapper or other tool. Text that only mentions such a command belongs in a file written with the file-edit tools. Test: `Tools/Automation/Test-AgentGuard.py`; blocked attempts: `Tools/Artifacts/Workflow/guard-log.tsv`.
- Limits: the guard reads text only and is no sandbox; it cannot see inside compiled programs. It does not cover Codex; there the rule applies without it.
- Before an agent changes anything in a scratch copy, `Tools/Automation/Check-ScratchCopy.py <folder>` must report ISOLATED. No `git worktree`. Address the folder with `git -C <folder>` or `cd <folder> && ...`, never `cd <folder>; ...`: if that `cd` fails, the next command runs in the project.
- To reach an earlier state, make a new folder; old scratch folders stay until the user removes them.
- The user's uncommitted changes are always preserved. Before patches are applied to the workspace, record `git status` and keep a copy of each changed file that the patch touches in the milestone folder.
- Independent backups lie where agents cannot write; only the user operates them.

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

- Unity/C# owns simulation, presentation, input, persistence, UI and mod APIs. Keep raw readers, normalized models and Unity presentation separate.
- Use small pure C# services for formulas, combat, pathing, drops, crafting, flags and save serialization; Unity components orchestrate.
- Use one priority VFS for every asset class and stable logical IDs, never hard-coded absolute paths or direct archive reads bypassing overrides.
- Proven precedence: `Mods/<id>` → `Remaster/<id>` → `Original Game/patch/<id>` → `Original Game/<id>` → legacy archive entry. No `*.aroduc` tier: native `age.exe`/`agerc.dll` never open those files (user decision 2026-10-21, [VfsAndPrologue](../Doc/VfsAndPrologue.md)).
- Log deterministic RNG seed/stream/caller/result. Named before/after event hooks cover scenes, maps, spawns, flags, rewards, combat, crafting and saves.
- Legacy script support must expose editable DSL/JSON/schema or documented hooks; opaque bytecode alone is not a mod interface.
- Recover native UI skins/resources through VFS: textbox, nameplate, buttons, objective panel and fonts. Prove archive identity, crop/destination, scaling/tile/alpha/color/state variants; generic Unity rectangles cannot be accepted as visual parity.
- Keep native initialization and presentation ownership authentic: no guessed zero/default state, undefined bytes/pixels treated as initialized, screenshot-derived heap values or legacy state transplantation.
- Execute required startup initializers in authored order; documented legacy bootstrap requires INIT/INIT2 before GAMESTART. Recover canonical startup rather than skipping initialization or seeding guessed tables.
- Preserve native backbuffer until explicit clear and assemble transitions atomically; resource release/load must not expose white or partial presentation. Keep script-owned speaker/resource/audio identity distinct from host title/config owners.
- Documentation authority (user decision 2026-10-19): follow the trust hierarchy and search scope in [DocumentationAuthority](../Doc/DocumentationAuthority.md). Darkshade and OpenMaid are starting points to go deeper, never acceptance; verify their claims even when detailed. Rank picks the starting point; only native evidence resolves conflicts, retaining the rejected claim. Darkshade (same `age.exe`) outranks OpenMaid (Himegari/SYS4422); community wiki/workbook are coverage prompts only.
- Start with inventory and evidence: source/hash/offsets, expected versus actual, confidence, assumptions, unknowns and reproduction command in `Doc/`. Validate at least two samples where practical.
- Load by question, not directory: start with these instructions/current progress and the relevant plan boundary, then retrieve only the dependency's source/evidence. Do not replay whole graphics/font/audio journals for an unrelated contract; expand retrieval when a dependency or conflicting evidence requires it.
- Use copies/in-memory readers for parsing, unpacking and fuzzing; never test writers against originals. Recover the needed native contracts with Ghidra first; IDA/Hex-Rays are optional.
- Layout: `Ported Game/` Unity source; `Tools/` reproducible probes/toolchains; `Doc/` evidence/specs/plans; `KamiModTools/` reference-only unless instructed otherwise. Reference/save boundaries above govern their folders. **The workspace root stays clean (user decision 2026-12-25):** no pictures, traces, logs, patches or test output there. Every tool and test writes to `Tools/Artifacts/` or its isolated folder. The root holds exactly one start file for the user, that of the current build; a replaced one moves to `Archive/Old start files/` in the same step. Check the root before a milestone is reported.
- **Native research in short** (full rules: [NativeResearch](../Doc/Policy/NativeResearch.md)): search the existing pinned exports first, interior addresses included; match BIN SHA-256 to the effective VFS before using offsets. OpenMaid and Darkshade claims are hypotheses until verified. Always exclude `Doc/Darkshade/.AI/TEMP/**` and `docs/Wiki/**`, never read a Darkshade file of 1 MB or more, and never search all of `Doc/`. Frida and other Darkshade tools need permission for each run; Ghidra runs only in its trusted mode; never execute the original game.
- **Exchange with the other agent:** at start and resume, answer requests addressed to you in the [research exchange](../Doc/AgentCoordination/README.md); never change, stage or revert the other agent's records.

## Code, testing and evidence requirements

### Contract and verification rules

- Preserve integer widths, signedness, overflow, rounding, single/FPU precision, RNG call count and path tie-breaking as compatibility contracts.
- Add automated tests before/with every decoded format or ported mechanic. Prefer byte-exact fixtures/golden traces for parsing, formulas, state, flags, RNG, spawning, branches and saves.
- Before parity claims, run recorded golden-master tests and disclose divergences. Never blindly update goldens to match new output.
- Read `Ported Game/ProjectSettings/ProjectVersion.txt` before Unity automation and use that exact editor, not an older bundled one. Keep package locks and commands reproducible; see [Toolchain](../Doc/Toolchain.md).
- WSL is unavailable (user decision2026-11-07). Use the verified Windows-native toolchain and paths; do not invoke WSL or rely on its Linux filesystems, services or tool installations. Preserve every existing execution, isolation and verification gate when adapting a workflow.
- Choose the cheapest proof that can falsify the contract. Headless checks are mandatory for logic/VM/parsing/state/pathfinding/formulas/resource accounting/save round-trips/trace identity; they cannot prove rendered parity.
- Actual Unity/player proof is mandatory for input dispatch, frame lifecycle, composition, animation, cursor hit-testing, audio, transitions and runtime integration. Retain game-owned frames plus matching `Player.log` alongside headless proofs.
- Manual check **must** follow a reported mismatch and any subjective visual/audio/readability/timing or physical/OS boundary; also at entry to a major gameplay system before deep implementation.
- **Broad tests need the user's explicit permission (user decision 2026-12-23).** A broad or full regression chain (Tier 3, whole suites, comparisons over many saves or menus) runs only after the user has agreed to that run, with a stated justification. The normal justification is a release candidate meant for players. Development builds, even complete ones, are not for players and do not qualify by themselves. This supersedes the Tier 3 triggers below and every "full regression" trigger elsewhere in the project documents. Between such runs, use only short, focused tests that can falsify the actual change; before starting them, review by reading which tests those are, their recorded duration, and what stays unchecked. Report the unchecked part as unchecked; the final acceptance gates stay open until the broad run has passed.
- The same unchanged failure may run at most twice; further runs require code/test change or decisive log/state inspection. Check the [failure registry](../Doc/WorkflowFailures.json) first; retain original/reproduction evidence, classify occurrence/family/regression separately, and record proven cause only with evidence. Similar symptoms or later passes do not establish common cause, harmlessness or resolution.
- Scope every result by source/build identity, capability/profile, workload and provenance. Static extraction, synthetic clocks, cold prepared producers, replayed buffers and isolated GPU passes do not establish live native behavior/integration/acceptance.
- Retain failures, invalidated/stale runs and corrected oracle assumptions. A later unrelated pass cannot hide a regression or establish its cause.
- Save/load must verify reconstructed outcome before replacing the active session; host/title save/load clicks must not leak into VM confirmation. Preserve legacy readers/fixtures and reject incomplete native-policy adoption before output writes.
- **Test selection and builds in short** (full rules: [Testing](../Doc/Policy/Testing.md)): before an expensive run, record the changed parts, the reusable evidence and why the run reaches the change. Run the build preflight, demand a fresh success marker, fresh binaries and unchanged source hashes, and never offer a stale build. Test input passes through the same guards as a player's input.

## Delegated test execution and failure delivery

Binding in full for every delegated test run: [Testing](../Doc/Policy/Testing.md). In short:

- The tester changes no source, tests, goldens, references or saves and does not retry until green. Writes go only to isolated roots; Unity, player, GPU, audio and performance runs are never parallel.
- Success is reported as counts, identity and paths. **Every failure is delivered complete and word for word**, never as a summary. The primary checks run identity and coverage and owns acceptance.

## Agent availability and handoff (user decision 2026-10-15)

Full procedure: [AgentsAndUsage](../Doc/Policy/AgentsAndUsage.md). In short: the departing agent publishes one hand-off note and one exchange request; the remaining agent continues the whole project under all gates, closes open requests first and never edits, reverts or repins the other agent's records.

## Delegation (user decision 2026-10-16, revised 2026-12-21)

### Rules for every delegated task

Full rules: [AgentsAndUsage](../Doc/Policy/AgentsAndUsage.md). In short:

- Delegate independent work when it saves effort or context. Every brief starts from fresh context and names question, completion criterion, stop condition, pinned evidence, output, ownership, applicable restrictions and forbidden actions; read-only unless edits are delegated.
- One owner per mutable component. Findings are provisional until the primary has checked them; agreement between agents is no native proof.

### Claude: model choice and orchestration (user decision 2026-12-21)

- Claude subagents may use the same model as the primary agent and inherit it by default. A cheaper model, such as Haiku, is a choice for simple bounded work, never a requirement. This supersedes the 2026-10-22 model restriction for Claude; the Codex rules below do not bind Claude.
- When the user asks for orchestration, the primary delegates all task work, including implementation and changes to shared runtime code, with exactly one owner per file set. It runs independent tasks in parallel, with at most 4 subagents at once; the economic-justification test and the primary-side work above do not apply in this mode. The primary keeps decisions, integration order, final interpretation of ambiguous native evidence, review of results, acceptance and the decision to publish a milestone. It may assign the independent check of a result to a different subagent.

### Codex only: GPT-6 Luna delegation and model verification (user decision 2026-10-22)

- Codex subagents use only `gpt-6-luna` at Medium reasoning or lower, set explicitly at each spawn and verified afterwards; if that cannot be verified, do not spawn. Codex reads the full rules in [AgentsAndUsage](../Doc/Policy/AgentsAndUsage.md) before every session with subagents.

## Usage-aware development (user decision 2026-12-22)

- `python -I Tools/Automation/Usage-Status.py` reports each client's allowance windows from supported local sources. Run it at session start, before substantial delegation, after major milestones and before expensive integration or Unity work. It makes no model call. Never read credentials or private account interfaces for this.
- Effective remaining allowance = the smaller of the five-hour remaining percentage and the weekly remaining converted into full five-hour windows (× 100%); the tool prints it for Claude. The weekly percentage alone never reduces work.
- All active subagents share the allowance. Apply the levels to the effective remaining allowance. They are working defaults; adjust them when recorded measurements justify it:

| Effective remaining | Development |
|---|---|
| Above 50% | Full parallel work within the concurrency limit |
| 25-50% | At most two subagents; bounded tasks |
| 10-25% | No new implementation; one task at a time to collect, review, integrate or verify existing work |
| Below 10% | Save work, record state and stop starting tasks |
| Unknown or stale | At most two subagents on bounded tasks with saved increments; never treat it as unlimited. A figure that the user gives, with its time, counts as a measurement |

- A low allowance reduces scope and concurrency only. It never waives or shortens a fidelity, safety, testing, review or acceptance gate; unfinished checks are reported as unfinished.
- Save increments of every task under `Tools/Artifacts/`. At about 15% write `Tools/Artifacts/Workflow/handoff-<YYYYMMDD-HHMM>.md` with a start prompt; before halting, stop own agents and processes and leave the source compiling. Contents and details: [AgentsAndUsage](../Doc/Policy/AgentsAndUsage.md).

## Deterministic progress reporting and verification matrix

- [ProjectProgress](../Doc/ProjectProgress.md) and its [metadata](../Doc/ProjectProgress.metadata.json) govern reported status. Generate with `python Tools/Automation/Update-ProjectProgress.py`, verify with `--check`, one writer at a time.
- Never promote a stage automatically, invent totals or hide a failure: extraction is not implementation, an isolated pass is not integration, and integration is not accepted gameplay. Save/load work also keeps [SaveLoadChecklist](../Doc/SaveLoadChecklist.md). Full rules: [ProgressReporting](../Doc/Policy/ProgressReporting.md).

## Current milestone policy and authoritative document links

Full rules, gates and document links: [Milestones](../Doc/Policy/Milestones.md). In short:

- **C3 remains OPEN; C4 cannot start before C3 acceptance.** Low-level reconstruction and historical compact/animated route proofs do not close integration or end-to-end behavior.
- **Save/load** follows the [critical-path directive](../Doc/SaveLoadCriticalPathDirective20261028.md), stages L1 to L6: genuine original saves load into the single canonical session and ordinary play goes on, then saving. A candidate is verified before it replaces the session. Shipping Save/Load stays limited to screens and listing; unproved layouts are refused.
- **Loading time:** no path slower than the original's own presentation, values in [LoadingTimeTargets](../Doc/LoadingTimeTargets.md). Measure from the click to complete, controllable pictures. Agent playtesting starts only when this is met.
- **Order:** Extra Stories, Eushully Room, Enhance/Clothing, Save/Load, completeness check, agent interface, playtesting; FIELD menus one at a time. One authoritative canonical state; reuse verified legacy services through it.
- **C3** closes only with its six gates, among them every active frame below 33 ms and the user's comparison with the original. Never invent native timestamps for old saves.

## Session continuation and stopping rules

- Future authorized C3 sessions continue autonomously through evidence-backed integration and agent verification until the concrete corrected build requires mandatory user acceptance. Optional checks are not confirmation gates.
- Honor explicit task scope and user stopping instructions. Documentation-only tasks stop after their audit/verification; do not resume C3, alter runtime/gates or coordinate with/take over another session's implementation.
- Final handoffs report the **Agent test** actually run, result and scope; never call unverified code/logs/invisible internals user-testable.
- Include only a **current User test**, marked **must** or **optional**, runnable on the verified build available now, with plain-language launch/action/expected result. Internal-only work may offer an existing visible regression and must state its scope.
- Future native acceptance checks stay in the plan, not current user requests. Never ask users to test unfinished fixes or unproduced/unverified builds.
- End with one **Next actionable step**: concrete agent work sized to one milestone, advancing the full game; if blocked, state the blocker and smallest unblock action. An explicit current-task stop takes precedence over autonomous continuation.
