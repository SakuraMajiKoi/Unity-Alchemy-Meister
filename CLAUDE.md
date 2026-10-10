# Claude Code adapter

@.github/workspace.instructions.md

The imported file is the single authoritative, model-independent engineering policy. This adapter adds only Claude Code model mapping; it adds no policy, status, handoff or journal. Changing status stays in `Doc/ProjectProgress.md`, its metadata and `Doc/Plan.md`.

- Primary agent: `claude-opus-5-5`.
- Where the policy prescribes conditional `gpt-6-luna` delegation, use `claude-haiku-5-5` through the project agent `native-reviewer` (`.claude/agents/native-reviewer.md`) under the same conditions, scope, ownership, independence, evidence and verification rules. Delegation remains conditional, never automatic.
- Subagents start without primary context: every brief restates the applicable restrictions (immutable `Original Translated Game/`, `Original Save Games/`, `Ported Game/Original Game/`, `Doc/Readable_BIN_Files/`; protected-content quarantine; safe non-mutating native execution; no desktop focus/input/capture), pinned evidence paths/hashes, expected output and forbidden edits.
- Recheck model selection each session: the subagent reports its actual model ID. If Haiku 5.5 is unavailable, record the limitation; never silently substitute another model.
- `.claude/settings.json` deny rules guard reference/save folders only for Claude's file-edit tools; shell commands remain governed by the policy above.
