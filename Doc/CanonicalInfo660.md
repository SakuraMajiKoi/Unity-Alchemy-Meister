# Canonical FIELD Info (goal 3) — 660

Scope: FIELD menu goal 3 from [CanonicalFieldMenus623](CanonicalFieldMenus623.md). Development fast-start profile only; not native pixel/timing, C3 or save/load acceptance.

## Source contract (effective bytes)

FIELD focus 12 (`eq L[2F57],12` at 0xA294) → SE13381, 0xB5(1) → `call-script INFO 17528` at 0xA2EC → label 0x1752 → 0x3329. Effective sources: INFO `b3cfb2e1…` and INFO1 `bba8bce9…` come from the DATA1 archive. INFO2..8 come from `patch` (INFO2 `3b804d07…`, INFO3 `3b5e1175…`, INFO4 `d80a12d1…`, INFO5 `d710c476…`, INFO6 `da2de17b…`, INFO7 `e840768c…`, INFO8 `2aec5ac3…`). All equal the Readable copies.

- **INFO host.** Calls CHECKCONTRACT 17470 (authored contract-status computation, also called by SYSTEM4/TOWN), sets `G[FD431]=0`, `G[FD432]=-1`, loads 17664 into slot 192 and builds two 0x2DA layouts. It loops: draw eight tab sprites, then dispatch on `G[FD431]` through the named-branch opcodes 0xA1/0xA2×8/0xA3 to INFO1..8 (17656..17663). The loop continues while `G[FD431]>=0`, then 0x1F7(70000,3000), releases slot 192 and exits.
- **Pages** (Mission, Quest, Item, Recipe, Monster, Skill, Character, Lexicon) share one template:
  - Loop `get-input` / `jcc L[3F4]` / `sleep1`. Waits are at 0x768/0x5D0/0xB18/0x894/0x734/0x858/0x768/0x768.
  - Mouse callback 50 runs the 0x108/0x109 samples. It hit-tests (0x12E) only when the cursor moved, then publishes once (0x20C).
  - The hit table uses FELLOW's layout: count `L[0]`, rectangles `L[5+4i]`, origins `L[195+i]`/`L[1F9+i]`. Insets `L[1..4]` are unwritten (ValueOrZero).
  - Entries 0..7 are tabs. A left release on an entry different from `G[FD431]` writes `G[FD431]=G[FD432]=entry` and leaves the page; the host redispatches. Entries 8/9 scroll. List rows are entries 10+ (INFO1 0x68A: index = page×23 + entry − 10).
  - A right release reaches 0x5FA: SE13380, `G[FD431]=-1`, leave. Joystick callbacks 0..10 are registered but not exercised here.
- **Images.** INFO2..7 load computed sources into slots 195..197. INFO1 and INFO8 load none.
- **Descriptions.** Selecting a row calls an authored description script through a table, after literal font state size 16 / weight 0 / face `G-string[27A]` (the same state Party uses):
  - INFO1 `3D1205[3CAC74]` → FAMES 15634
  - INFO3/4 item column `2D2848[2D2846]` → ITMES
  - INFO6 skill column `3B1298[3A10C7]` → SKMES 17046
  - INFO7 `3D2016[3D19D5]` → CIMES 13702
  - INFO8 `3D3C37[3D20DE]` → VIMES 17450

  INFO3 also calls STINIT 17703 through `3D42E0[L3FF]`; STINIT is text-free.

## Implementation

- **`Sys4CanonicalInfoImages`.** Cold image admission for the interactive development profile, run after Party images. It classifies every direct image-load site in INFO and INFO1..8 structurally (lookup producer, slot, key −1). Candidates are the literal IDs authored into the exact ranges those sites read:

  | Range | Writer |
  |---|---|
  | contracts `3B6E92[2000]` | QUINIT |
  | items `2DB4E8[2000]` | ITINIT |
  | `2B10BC[*,17]` column 7 | EBINIT |
  | `13E874[100]` | AMINIT2 (resource 17694 authors the next array from +100) |
  | skills `3A10C8[1000]` | SKINIT |
  | `3D1F4E[200]` | CIINIT (neighbour arrays are 200 apart) |

  A non-literal writer into any range fails closed. Result: 1,154 candidates, all `.AGF`; 289 prepared, 865 reused, about 1.0 s. APPEND-namespace IDs are reported, never mounted cold.
- **`Sys4CanonicalPartyText`.** When INFO is in the closure, it adds the six Info description sites. Each is checked for completeness of dynamic calls per script; INFO2, INFO5 and INFO have none, and INFO3's STINIT calls must be text-free. The prepared shows grow from 4,689 to 6,245, with 0 refused.
- **`Sys4CanonicalDirectText`.** A string pointer bound to a same-script local-string bank (INFO6 0x365C) now follows that script's own definitions in [base, next local-string lookup base), else the closure's 256-cell local-table bound. Info pages report 0 unresolved sources, except INFO2 with 38 (quest banks, unreached on the first map).
- **Diagnostic `CanonicalInfo660`** (`--canonical-field-info`, runner mode `info`, after Party and Mission): FIELD focus 12 → INFO1, then for each page a row selection, then the next tab; after page 8, a right close to FIELD. Publication is accepted only from the awaited page's own 0x20C.

## Verification

- Headless `CombatBoundaryProbe --info660`: 35 checks PASS over the 496-script effective corpus — identities, the image plan and its tables, all candidates `.AGF`, the description-text columns, driver `ValidateSource` and fail-closed cases. `--party-text658` 19 checks still PASS.
- Unity build `ClaudeFieldDevelopment660E` (assembly `4c553ba84fda880465bed157fd30ce3f332c0f9210be94d73b65b6a04764895b`), run `ClaudeInfo660E`: **PARTY_READY**.
  - The Party and Mission sequences are unchanged.
  - All eight pages were published by authored tab clicks.
  - Selections:
    - Mission row → FAMES ran.
    - Unknown Quest card and Item, Recipe and Monster rows → republished without a terminal.
    - Search skill → SKMES ran.
    - Wilfred → CIMES ran, with the full portrait shown.
    - First lexicon term → VIMES ran.
  - The right close returned FIELD (`FD431=-1`). Of the global differences, 1,996 are unwritten→0 current-data restores (`0x1A3`). The 14 value changes are authored page and selection writes: `306C`, `FD431`/`FD432`, selection indexes `2A9B8B`/`2D2846`/`3A10C7`/`3B6E91`/`3CAC74`/`3D19D5`/`3D20DE`, and seen flags `F7873`/`F8428`/`F97B0`/`F9878`. RNG is unchanged.
  - FIELD readiness matches the 652 reference (`reference-comparison.json`).
- Inspection (pages, then selections): descriptions render in the authored panes. The skill icon and character portrait come from the new image plan. The return frame is clean FIELD.

## Failures preserved

- 660A `0af94b3a44ce483919977a37`: stale captures, because the leaving page publishes once more on the tab release. Resolved in the driver.
- 660C `1c6a87991d417ce173e2af23`: terminal on the INFO6 local-string bank source. Resolved in the direct-text planner.

## Open

- Scrolling (entries 8/9), category sub-tabs (Item Wpn/Acc/…, Stats/Loot/…), keyboard/joystick paths and later-progress content are not exercised:
  - INFO2's 38 unresolved quest-text sources
  - known item/recipe/monster rows
  - APPEND IDs
- Whether item knowledge at the first map (all `????` while Wilfred holds Iron Hammer) matches native needs a native comparison.
- User confirmed Info with real input on 660E (2026-10-19), including arrows/sub-tabs with no stop visible.
- Native pixels/timing remain open. C3 stays OPEN.

## Delegation

One bounded read-only `native-reviewer` task (model `claude-haiku-5-5`, as reported) inventoried INFO1..8: loops, callbacks, global writes, text ops and opcode census. The primary independently verified the input/close/tab contract, the wait offsets, the image and description sites and the table extents against the listings and effective bytes. Two later refinements came from runtime evidence, not the review: the `13E874` extent and the local-string bank. The primary owned all runtime changes, builds, runs and interpretation.
