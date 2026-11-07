# Development startup time — 667

User request (2026-10-20): cut startup time to accelerate testing, then fix game over.

The user's native reference, from start to a loaded FIELD in under about 10 s:
1. The window appears in under 1 s.
2. Clicking the opening card skips from the logo to the OP movie after about 3 s.
3. The skipped movie leads to a near-instant title screen.
4. Load opens the load screen in under 1 s.
5. Loading a save takes about 1 s, regardless of content.

Step 5 is measured only; Unity save states are temporary until native saves exist.

## Measured port timeline (Unity, Debug Field Map player)

| Milestone | 665D/666J | 667A (handoff first) | **667D** |
|---|---|---|---|
| Setup complete (before LOGO) | 67 s | 66.8 s | **32.3 s** |
| LOGO → OP → TITLE | ~3 s | 3.1 s | 2.6 s |
| TITLE → debug FIELD ready (step-5 analogue: authored debug start, stage-start event, AIM) | ~6 s | 6.2 s | 6.2 s |
| FIELD effect movies prepared before handoff | +54 s | moved after handoff | after handoff |
| **Control handed to the user** | **125 s** | **76 s** | **41.2 s** |

Native steps 1–4 have no setup phase: the logo appears at once. In the port, all cold preparation (fonts, text, images, music, movies) precedes LOGO, so the remaining gap is setup, not the route. The step-5 analogue in the port is the authored debug start (about 6 s), not a save load.

Setup stages in 667D (Unity; each mark is the stage's start):

| Stage | Time |
|---|---|
| Timing, cold resources | 0.8 s |
| Script closure | 2.3 s |
| Map images | 6.8 s |
| Party images | 2.4 s |
| Info, config and save images | 1.1 s |
| Fonts and text | 8.7 s |
| ADV text and session | 2.5 s |
| Opening movies | 5.8 s |
| Sound | 0 s (now overlapped) |

## Changes (all output-identical)

**FIELD effect movies**
- Preparation continues after handoff.
- A load that arrives first waits once for that source (bounded at 15 s; development profile and FIELD plan sources only; logged as `CANONICAL_FIELD_MOVIE_FIRST_USE_WAIT`).
- Native has no such wait. This is a recorded development difference, of the same kind as the user-approved font pause.

**Direct-text planner** (`Sys4CanonicalDirectText`)
- Indexed bank, assignment and pointer ranges replace the linear scans.
- Each bank's literal strings are decoded once.
- Operand collections are distinct and order-preserving.
- 0x193 concatenation outcomes are memoized per (site, active-concatenation set), with every side effect replayed. This covers the ordered direct-bank list and the unresolved and concatenation counts.
- Planner time:

  | Run | Before | After |
  |---|---|---|
  | Headless | 11.9 s | 1.4 s |
  | Unity | about 27 s | about 3 s (estimated) |

**Loop music** (`Sys4CanonicalLoopMusicPreparation`)
- All tracks are requested in one batch, in the same order: 12.4 s → 5.8 s.
- They start as soon as the closure exists, so they overlap text preparation. The join is now instant.

**Setup timeline**
- `CANONICAL_SETUP_STAGE` and `CANONICAL_ROUTE_MILESTONE` log lines.
- Headless `--setup667` mode: stage timeline plus a digest of the direct-text planner's outputs.

## Verification

- **Headless `--setup667`:** the digest (13,238 strings, 332 characters, consumers, direct globals, 54,283 ordered direct banks, packets and profiles) is identical to the unoptimized baseline after every step (runs `baseline-A` … `final-O` under `Tools/Artifacts/Setup667/`).
- **Unity 667D:**
  - `ClaudeDebugMap667D`: handoff at 41.2 s.
  - `ClaudeDebugMapInput667D`: drag, hover, enemy turn and SELACT through battle entry pass.
  - `ClaudeField667D` (ordinary route: Party, Mission, Info, Config, Save/Load, controls): PASS, and `Compare-ClaudeField664` reports FIELD state equal to the reference.
- **Measured negative result (reverted):** parallel decode-ahead for map and Party images made those stages slower (map 3.5 s → 8.9 s headless). No source change was kept.

## Launchers

- `Play Canonical FIELD Development.cmd` → `Launch-CanonicalFieldDevelopment667.py`
- `Play Debug Field Map.cmd` → `Launch-DebugFieldMap667.py`

Both are pinned to build `ClaudeFieldDevelopment667G` (667D plus the game-over restart) and its passing diagnostics: `ClaudeField667G`, `ClaudeDebugMap667G` (handoff at about 41 s) and `ClaudeDebugMapInput667G`.

## Remaining levers

- **Map images (6.8 s) and fonts/text (8.7 s):** these are under Unity Mono; the same stages headless take 3.5 s and 5.8 s.
- **Opening movies (5.8 s):** slowed by overlap with music decoding.
- **Bigger step:** a persistent derived-data cache, which needs a decision on where development caches may be written.
