# Claude Code adapter

@.github/workspace.instructions.md

The imported file is the single authoritative, model-independent engineering policy. This adapter adds only Claude Code specifics; it adds no policy, status, handoff or journal. Changing status stays in `Doc/ProjectProgress.md`, its metadata and `Doc/Plan.md`.

- Primary agent: the session's model. Subagents inherit it by default (user decision 2026-12-21). A cheaper model, such as Haiku, may be chosen at spawn for simple bounded work and is never required. Model choice and orchestration rules: workspace policy, section "Delegation"; its Codex subsection does not bind Claude.
- Agent availability and handoff follow the workspace policy section of that name. When Codex is unavailable, Claude's own native research may use the `native-reviewer` agent; findings stay provisional until Claude verifies them.
- The project agent `native-reviewer` (`.claude/agents/native-reviewer.md`) serves bounded read-only investigation and review. Delegate edits, builds and tests to a general-purpose agent with named write ownership.
- Subagents start without primary context: every brief restates the applicable restrictions (immutable `Original Translated Game/`, `Original Save Games/`, `Ported Game/Original Game/`, `Doc/Readable_BIN_Files/`; protected-content quarantine; safe non-mutating native execution; no desktop focus/input/capture), pinned evidence paths/hashes, expected output and forbidden edits.
- Usage (policy section "Usage-aware development"): the small Claude Code add-on in `Tools/ClaudeUsageSnapshot/` writes Claude's five-hour and weekly percentages for `Usage-Status.py`; verified in the VS Code panel on 2026-12-22 against `/usage`. A terminal session also supplies them through the status line. New sessions load it through `CLAUDE_CODE_PLUGIN_DIRS` in the user's personal Claude settings (user decision 2026-12-22; it does nothing in other projects). If the figures still show as unknown, load the `plugin-authoring` skill and copy `Tools/ClaudeUsageSnapshot/` unchanged into the session folder it names. Until the figures appear, apply the "Unknown" row; if that does not work, tell the user. The token totals cover this session and its subagents only and are not a percentage.
- Each subagent reports its actual model ID; record a mismatch with the requested model.
- `.claude/settings.json` deny rules guard reference/save folders only for Claude's file-edit tools; shell commands remain governed by the policy above.
- Documentation search (policy: `Doc/DocumentationAuthority.md`): `Doc/Darkshade/` is git-ignored, so Grep/Glob/`rg` skip it unless explicitly targeted. When targeting it, never pass `.AI/TEMP` or `docs/Wiki` and exclude them in globs (`!Doc/Darkshade/.AI/TEMP/**`, `!Doc/Darkshade/docs/Wiki/**`); never Read a Darkshade file ≥1 MB; for repo-wide searches prefer scoped paths over the whole tree (a whole-tree grep exceeded 120 s on 2026-10-19). Subagent briefs touching Darkshade restate these exclusions, the trust tier of the source and the no-execution rule.

## Compact Instructions

Dense, factual, LLM-oriented summary; semantic accuracy before compression.

- Preserve: user intent, explicit requirements and decisions; active constraints; implementation state; modified files and relevant symbols; verification results, unresolved failures; pending tasks, blockers, dependencies; running agents and processes; non-obvious findings with their evidence.
- Discard: filler, progress narration, superseded plans, redundant explanations, raw tool output whose findings are preserved, reconstructible details without decision value.

## Subagent utilization

- Before each substantial investigation or implementation milestone, look for independent subtasks that can run in parallel without conflicting file ownership or compromising native-fidelity requirements. Delegate them early and do not wait for them before unrelated work.
- Good candidates: repository searches and inventories; locating native functions, callers, writers and field references; summarizing evidence and documentation gaps; inspecting opcode and resource dependencies; implementation with its own file set; reviewing completed changes for overlooked edge cases.
- Never give parallel subagents work that requires the same files, shared mutable tools, protected resources or tightly coupled state; give it to one owner at a time.
- The goal is greater verified engineering throughput per allowance, not a higher subagent-call count.
