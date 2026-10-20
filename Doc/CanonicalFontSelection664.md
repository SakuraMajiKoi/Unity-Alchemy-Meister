# Canonical FIELD font selection (Config Text-tab font dropdowns) — 664

Scope: the CONFIG2 font dropdowns — row 49 System font (`gs[27A]`) and row 50 Game font (`gs[279]`, the message face) — open SELFONT 17647 in the FIELD development profile. Not native pixel/timing, C3 or PP3 persistence acceptance.

User decisions (2026-10-20, [Plan](Plan.md)):
- A chosen font is prepared at selection time with a measured pause; native switches instantly. On-demand generation during frames was rejected.
- Faithful native font state is kept: list faces are prepared as they appear, and one longer re-preparation follows when the list closes, even on cancel.

## Native behaviour that forces this design

- SELFONT draws the visible window of the installed-font catalog (`L[40A]` scroll offset, `L[40F]` rows). Each name is drawn in its own face: `0x2DD` name → `set-font local-string` @0x2E68 → `draw-string`. The routine then returns to `gs[27A]` @0x2EDC.
- A row click (hit entries 4–13, release) writes `gs[2262]` and exits. CONFIG2 then copies it into `gs[27A]` or `gs[279]` and redraws, with set-font of each face.
- Native 2C080 appends every selected face to the primary and rotated family histories (`Sys4PreparedNativeFontFamilyHistory`: append-only, up to 4094). History is part of each prepared font node. So after the list has shown faces, every later font state is a node the cold startup closure never contained.

## Implementation

- **`Sys4PreparedNativeFontGraph`**
  - `BeginExtension()` reopens a sealed graph to append nodes and edges with the same verified transitions; `Seal()` closes it again.
  - A content-hash index replaces the linear identical-node scan. Ids ascend in each bucket, so the lowest byte-identical node still wins.
  - A memo of layout and GDI preparation keyed by its exact inputs (kind, size, weight, aspect, catalog index and pitch, face, the previous four records, bytes 336–355, reference box). The preparation never reads the history, and the prepared objects are immutable. History variants of one state therefore share one GDI preparation.
- **`Sys4PreparedNativeFontSession`**
  - Growable text-profile table (`BeginProfileExtension`).
  - Development-only `MissingTransition` hook. It runs before a missing prepared transition fails, after the normal validation, and the lookup is retried once.
- **`Sys4CanonicalFonts.CloseOver`:** the startup closure fixpoint, extracted unchanged and reused by extensions with a logged bound. Startup keeps 4096.
- **`Sys4CanonicalDirectText.ExtendNodes`:** the same per-signature packets, metrics, vocabulary (startup panel encoding, then appended strings in order) and profiles for appended nodes.
- **`Sys4CanonicalAdvText.ExtendNodes`:** the prepared CHECKCONFIG ellipses for new effect-3 profiles, plus the Party text plan from the new start nodes. The ADV owner is reopened and resealed as at a script-load boundary.
- **`Sys4CanonicalFontSelection`** (attached in the FIELD development player only):
  - Adds every catalog face name to the direct-text vocabulary at startup.
  - A miss while SELFONT runs prepares that single transition and its direct text.
  - Any other miss closes the full region from the reached node. Faces are the startup faces plus the current `gs[279]`/`gs[27A]`/`gs[2262]` and the requested face. Direct text extends for the new nodes, and Party text for the region's ADV-state nodes in every region face.
  - Each extension is logged as `CANONICAL_FONT_SELECTION_EXTENSION`.

## Measured cost (build 664H, run `ClaudeFont664H`)

| Event | Cost |
|---|---|
| List face (each new face scrolled into view) | 78–144 ms |
| Region after the list closes | **30.7 s**: graph 7.8 s, direct text 9.7 s, Party text about 13 s; 5,852 nodes, 11,704 profiles, 448 Party nodes, 2 faces |
| Startup font closure (side effect of the memo and index) | **1.6 s, was 9.3–9.9 s** |

The region pause comes after the first chooser closes. In this run the second chooser picked a face already in the region and needed no new region.

## Verification

- **Headless:**
  - `--font-selection664` (16 checks, real GDI): extension only from sealed, existing nodes unchanged, history growth, region closure, the miss hook, and profile-table growth.
  - Font and text regressions pass after every change: `--scenario-stages606`, `--party-text658`, `--info660`, `--ruby662`, `--config662`, `--native-font-history319`.
  - `--scenario-preparation612` fails its raw first-LOGO 33 ms gate (72.4 and 63.9 ms). This is the retained unresolved family `c3b0635d55aa1b11e9ff5b0f`; its functional part passes, and the occurrences were added.
- **Unity `ClaudeFieldDevelopment664H` / `ClaudeFont664H`: PARTY_READY.** One run covers Party, Mission, Info, Config, Save/Load and the controls. In Config:
  - row 49 → list (rendered with each name in its face) → pick → `gs[27A]` changed → Default restores;
  - row 50 → list → pick → `gs[279]` changed and the sample message redrawn in the new face → Default restores.
- **Later stages after the font changes:** Save/Load and the map controls, including the turn-2 scenario event text, pass in the new font region.
- `Compare-ClaudeField664.py ClaudeFont664H`: FIELD readiness matches the 652 reference exactly.
- **Frames inspected:**
  - `config-text-font-open`: the dropdown list, each face name in its own face.
  - `config-text-font-select`: System font shown as "MS UI Gothic".
  - `config-text-gamefont-select`: the sample message in MS UI Gothic.

## User confirmation

2026-10-20: the user confirmed both font dropdowns on 664H. **Future optimization goal (user decision):** shorten the region pause after a selection (30.7 s measured) without changing native font or history state.

## Failures preserved

| ID | Registry entry | Cause |
|---|---|---|
| 664A | `12e83b28aa02b255f323fb91` | Driver observer bug; the list routine's return was extended as a region |
| 664B | `06cd0aa942128dc7e46185bb` | Region exceeded the 4096 startup bound |
| 664G | `6961cd4c7fc3454fac950db5` | Party text prepared only for the old message face |

Driver runs 664C and 664E/F were interim. Their findings (66.6 s and 53 s regions, a missing list frame) led to the index and memo changes and the driver wait fix.

## Remaining

- **Pause length:** 30.7 s. Further reductions could come from a smaller direct-text vocabulary per region, or parallel GDI.
- **Persistence:** font choices are not persisted (stored-config writes are in memory, PP3).
- **Coverage:** absent catalog faces stay fail-closed. Keyboard/joystick list navigation is untested.
- **Not covered:** native pixels/timing.
