# Claude Code adapter

@.github/workspace.instructions.md

The imported file is the single authoritative, model-independent engineering policy. This adapter adds only Claude Code model mapping; it adds no policy, status, handoff or journal. Changing status stays in `Doc/ProjectProgress.md`, its metadata and `Doc/Plan.md`.

- Primary agent: `claude-opus-5-5`.
- Where the policy prescribes conditional `gpt-6-luna` delegation, use `claude-haiku-5-5` through the project agent `native-reviewer` (`.claude/agents/native-reviewer.md`) under the same conditions, scope, ownership, independence, evidence and verification rules. Delegation remains conditional, never automatic.
- Subagents start without primary context: every brief restates the applicable restrictions (immutable `Original Translated Game/`, `Original Save Games/`, `Ported Game/Original Game/`, `Doc/Readable_BIN_Files/`; protected-content quarantine; safe non-mutating native execution; no desktop focus/input/capture), pinned evidence paths/hashes, expected output and forbidden edits.
- Recheck model selection each session: the subagent reports its actual model ID. If Haiku 5.5 is unavailable, record the limitation; never silently substitute another model.
- `.claude/settings.json` deny rules guard reference/save folders only for Claude's file-edit tools; shell commands remain governed by the policy above.

## Subagent utilization

During autonomous development, actively seek opportunities for parallel, bounded subagent work.

Before beginning each substantial investigation or implementation milestone, identify independent subtasks that can be delegated without conflicting file ownership or compromising native-fidelity requirements.

Prefer Haiku subagents for:
- Read-only repository searches and codebase inventories.
- Locating native functions, callers, writers and field references.
- Summarizing existing evidence and identifying documentation gaps.
- Independent inspection of opcode and resource dependencies.
- Reviewing completed changes for overlooked edge cases.
- Preparing concise findings for the primary agent to verify.

Retain Opus ownership of:
- Architecture and implementation decisions.
- Changes to shared runtime code.
- Integration and acceptance tests.
- Final interpretation of ambiguous native evidence.
- Publication of verified milestones.

When independent tasks exist, delegate them early and continue other productive work while they execute. Do not wait unnecessarily for subagents before proceeding on unrelated work.

Do not delegate work that requires the same files, shared mutable tools, protected resources or tightly coupled state.

Subagent findings are provisional until independently checked against the required evidence. Preserve all existing safety and verification requirements.

Do not create artificial subtasks merely to increase subagent utilization. If a milestone genuinely cannot benefit from delegation, continue directly.

The goal is greater verified engineering throughput per allowance, not a higher subagent-call count.
