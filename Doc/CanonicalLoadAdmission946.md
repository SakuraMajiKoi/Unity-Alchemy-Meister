# Canonical load admission by saved facts (946)

Development-only. A manual or guarded Title startup may load one original non-story save named with `--canonical-original-slot=<0..209>`, without a per-file hash pin. Shipping Save/Load, all save writing and the pinned story, second-load and user profiles are unchanged.

## Rule

A save is admitted only when all of these hold (`Sys4CanonicalLoadAdmission946.cs`):

- Two saved frames, cutoff 1, root script SYSTEM4; no registered scene in either frame.
- Saved mode is Map, Town, Field or Workshop, and the saved source is that mode's own script.
- Saved day is 0 to 30.
- The save lists no saved image reloads.
- CALLBACK_LOAD, SYSTEM4 and the mode's script have their pinned effective SHA-256 values.
- DAT and INI bytes at load time equal those inspected at setup.

The slot number only selects which listing row may be pressed. It implies no mode, source or day.

## Refused

Story saves, registered scenes, other modes, saved image reloads, changed inputs or scripts, a second original-save profile, and every shipping load or save.

## Story refusal

An admitted session has no text, voice or picture guard, so no story script may run in it (`Sys4CanonicalStoryRefusal946.cs`).

- It wraps the VM's external script resolver before any saved or callback instruction runs. The two restore-phase calls that bypass the resolver ask the same refusal first.
- It refuses 282 IDs: every literal in the SCINIT event table, plus every literal written to the global that SYSTEM4 calls at 0x13E0. It also refuses whatever that one call requests, so a saved or computed value cannot name an unlisted script.
- The refusal precedes the prepared script cache, the scenario loader and the VFS. The session stops with `Slot946 refuses story script <id>`.
- Installation fails if SYSTEM4 no longer has exactly one such call, or if the table lacks SYSTEM4's own scenario.
- `CANONICAL_LOAD946_STORY_REFUSAL ... guarded=True` is logged only after the live refusal was checked on the candidate, before it replaces the session. `INSPECTED` and `ADMITTED` claim no guard.
- Pinned and user profiles do not carry the refusal.

**Effect on play:** a story event ends the session with that named stop. This includes Town destinations: in slot 103 the first destination row selects event row 1349, script 10642. Day changes, Map, Field and Workshop actions without an event continue.

## Append map sheets

SETMAPTEX (17553, SHA-256 `5c9175dc4513cde0cf5b19cb0fae0a56efcb588cc60e81a8b75ec0d5584f92a8`) tests global 0x321E with mask 0x20 at 0x778. If set, it loads 0x0300047C into slot 282 (0x7CC) and 0x0300047D into slot 283 (0x804), undivided, key -1. The map planner did not prepare them, so saves with that option stopped with `UnadmittedGraphics`.

`Sys4CanonicalMapImages` now checks these exact operands and prepares both sheets whenever append 3 is mounted, regardless of the current option value. Without the mount they are reported as unprepared, as for other append pictures.

## Limits

- Saved sound-effect, music and furniture IDs are not checked. No proved list of ordinary sound-effect IDs exists.
- Four scripts that present content are not in the refused set: 7277, 11888 and 11982 have no literal caller, and 1116 is called only by refused scripts.
- The evidence is headless: private sessions and first outcomes. Unity, Title adoption, native comparison, the 2 s limit, frame budgets and continued gameplay are not covered.

## Evidence

Plan `Tools/Automation/Plans/Save946A.json`, run `Tools/Artifacts/Save946/HeadlessA/execution.json` (2026-12-21): 19 of 19 stages passed on one frozen probe build in 1025 s; no pinned file changed.

| Stage | Result |
|---|---|
| Admission | 220 checks, 123 exact refusals; 150 InputsA saves admitted (Field 24, Map 42, Town 83, Workshop 1) |
| Story refusal | Every one of the 282 IDs refused before a counting resolver. In restored slot 103 an ordinary destination click reached the refusal three times: the save's own event, an already prepared story script, and an unlisted script placed in the table cell. No script, message or voice instruction ran |
| Ordinary play | Town day, Map to Town, Field minimap and Workshop return, with no refusal met |
| Map sheets | 14 changed operands refused; missing append mount reported; both sheets add about 1 ms of headless preparation (slots 74 and 19) |
| Modes | 12 of 12 saves chosen by saved facts, including slot 106 |
| Field batch | 24 of 24 admitted Field saves, about 17 s each. Slots 74 and 145 stopped with `UnadmittedGraphics` before the map-sheet change and now pass |
| Regressions | Caller, boundary, corpus, preparation, pinned Field, Map, Workshop, guarded story, 944 and 945 capture, two New Game preparations |

The two batches ran 32 different saves to a first outcome. Most of the other admitted saves passed admission only.

Unity-only sources: Roslyn type-check against the 945A player's assemblies, 0 errors (`Tools/Artifacts/Save946/UnityTypeCheckA`). This is not a Unity build.
