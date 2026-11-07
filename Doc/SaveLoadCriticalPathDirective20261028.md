# Kamidori Save/Load — Critical-Path Completion Directive

Continue the canonical Kamidori save/load implementation, but change the development strategy from exhaustive native-contract investigation to **working, safe, end-to-end save/load completion**.

The project already has several hundred genuine saved games, extensive native research, a validated save-file parser, numerous reconstructed runtime owners and a versioned checklist. We have invested enough effort in preliminary investigation to begin integrating these components.

**Your primary objective is now to make real saves load successfully and resume gameplay, then complete functional saving.**

Do not continue indefinitely mapping every adjacent native helper, uncommon error path or hypothetical ownership dependency.

## 1. Establish the shortest verified load path

Select a small, representative initial set from the existing 331 numbered saves, using their known metadata to cover different gameplay situations, including FIELD, Workshop, story progression and other relevant states where available.

Do not assume their coverage from slot numbers alone.

For each selected save:

1. Parse and validate its existing stored data.
2. Construct the necessary canonical VM and runtime owners.
3. Restore the saved gameplay and execution state.
4. Execute the required native-equivalent load callbacks.
5. Resume actual gameplay.
6. Verify that the resulting state is coherent and that ordinary player actions work.

Begin with the least complex valid save, establish one successful end-to-end load, and expand incrementally to more demanding states.

Do not require every save and every theoretical restoration state to pass before demonstrating the first working load.

## 2. Distinguish real blockers from adjacent research

Classify outstanding checklist requirements:

- **P0 — Direct blocker:** Proven necessary to execute the successful load path or prevent unsafe/corrupt state restoration.
- **P1 — Acceptance requirement:** Necessary to establish correctness of an implemented load path.
- **P2 — Conditional dependency:** Relevant only under a demonstrated condition or particular save state.
- **P3 — Adjacent native research:** Interesting behavior without evidence that it blocks ordinary successful loading.

Focus implementation on P0, followed by the P1 checks applicable to the current integration milestone.

Do not promote P2/P3 tasks into mandatory prerequisites merely because another native helper, indirect call, error branch or ownership relationship has been discovered.

An actual failing save, concrete execution trace, source-established dependency or demonstrated safety risk can justify promotion.

Preserve every deferred requirement in the existing checklist. Deferral does not constitute verification, removal or acceptance.

## 3. Integrate existing verified work before investigating more

Before opening another Ghidra investigation or native-helper collection:

- Search the complete existing research and export inventory, including the expanded historical index.
- Check whether the necessary contract has already been established.
- Check whether the corresponding canonical runtime implementation already exists.
- Identify the specific integration step currently prevented by the missing information.

If sufficient evidence exists to implement and test the next step, implement it.

Do not repeatedly investigate related native functions without attempting integration.

Use Luna subagents for bounded read-only research, contract comparisons and independent reviews where economical. Keep primary implementation ownership clear.

## 4. Use the existing saves as an empirical coverage corpus

Build a save-load regression harness that:

- Enumerates the existing save corpus without modifying the originals.
- Groups saves by actual format, content, source-entry requirements and gameplay state.
- Selects representative cases automatically.
- Reports the first concrete reason each save fails admission, restoration or continuation.
- Retains reproducible inputs, source identities, failures and diagnostics.
- Reuses successfully reconstructed runtime components where safe.

As soon as one save can resume, expand testing across the corpus.

Do not mistake successful parsing, structural validation or component-level restoration for successful gameplay continuation.

At the same time, do not let an obscure failure in one save prevent testing other valid saves.

## 5. Prefer practical restoration over speculative completeness

Focus on the successful native load path and its required observable effects.

Implement the necessary effective audio configuration, playback state, fade behavior, clock state, source entry, input readiness and owner reconstruction for the saves being exercised.

Preserve required native behavior and established state invariants.

Do not attempt to reproduce every native error message, formatter implementation, COM registration failure, private scratch-buffer behavior or historical resource lifetime unless it is demonstrably relevant to the selected load path, required acceptance or a concrete safety issue.

Where appropriate, use existing canonical runtime abstractions to reproduce the required behavior rather than duplicating incidental native implementation details.

Do not fabricate missing state, silently substitute defaults for required saved values, bypass protected-content guards or execute partially restored sessions.

Keep load activation gated until the selected restoration path's necessary safety conditions pass. This instruction changes research priority, not safety requirements.

## 6. Establish actual integration milestones

Work toward these observable results, in order:

**L1 — Restored session construction**

A genuine save produces a coherent canonical session with its required state and owners. No gameplay continuation is claimed yet.

**L2 — First successful gameplay continuation**

One genuine save resumes into its intended mode. At least one ordinary gameplay interaction works, with no unsupported opcode, invalid owner or unrecoverable runtime failure.

**L3 — Representative save coverage**

Multiple genuine saves from distinct gameplay states resume successfully, including relevant audio, graphics, input and story behavior.

**L4 — Broad save-corpus validation**

Automate admission, restoration and bounded continuation checks across as much of the existing corpus as is supported. Categorize failures rather than letting one case halt everything.

**L5 — Functional saving**

Create new saves through the canonical game and verify that the produced state can be loaded again after process restart. Never overwrite original saves.

**L6 — Player acceptance**

Verify ordinary Save/Load UI behavior, state persistence, gameplay continuation and clean retirement through the actual Unity player.

Treat each milestone as independently useful evidence. Do not wait until L6 to demonstrate L1 or L2.

## 7. Keep the Hydra checklist, but change its emphasis

Continue maintaining the existing versioned requirement checklist.

For each development session, report:

- Requirements completed.
- Requirements newly discovered.
- Requirements still outstanding.
- P0 blockers remaining.
- Current L1–L6 milestone.
- The exact attempted integration boundary.
- The first concrete failure preventing further progress.
- Whether the known critical path shrank.

Keep new discoveries visible, but distinguish them from blockers.

A newly discovered dependency does not automatically invalidate progress toward the current milestone.

Do not use synthetic check counts or newly documented native functions as the primary measure of feature completion.

## 8. Avoid expensive and unnecessary repetition

Use focused fixtures for individual defects and short real-save continuation tests for integration.

Avoid repeating full startup or battle routes unless the changed dependency or formal acceptance scope requires them.

Prefer frozen source identities, reproducible test runs and retained failure evidence.

Continue productive implementation while independent reviews execute. Do not stop ordinary work merely because a reviewer or subagent is unavailable.

## 9. Preserve existing project constraints

Retain all established original-file protections, protected-content quarantine, authorized native tooling restrictions, ownership rules and immutable evidence requirements.

Never modify existing original save files.

Do not weaken established native-fidelity or C3 acceptance gates or claim they have passed when they have not.

Where stricter acceptance requires additional research after functional loading works, preserve that work as an explicit later requirement rather than silently discarding it.

## 10. Continue autonomously

Record this critical-path strategy durably in the workspace instructions, reconcile any conflicting priority language, and immediately resume implementation.

Do not stop after writing a plan, expanding the checklist, collecting native evidence or completing another isolated component test.

**The next meaningful deliverable is a genuine saved game reconstructed into a canonical session, followed by verified gameplay continuation as soon as its actual safety dependencies permit.**

The objective is to finish the save/load system, not to finish reverse-engineering every function it might conceivably call.