# Canonical FIELD Save / Load — listing only (goals 6 and 7) — 663

**Scope.** FIELD menu goals 6 (Save screen) and 7 (Load screen) from [CanonicalFieldMenus623](CanonicalFieldMenus623.md). Both open the same authored screen (SAVE 17529) and differ only in `G[FD40F]`. This covers the read-only listing workflow in the development fast-start profile. Saving, loading, deleting, moving and copying stay disabled. Native pixel/timing, C3 and PP3 are out of scope.

Research: [SaveScreenListing-Claude-2026-10-20](<Game Systems/SaveScreenListing-Claude-2026-10-20.md>).

## Source contract (effective ENG_Patched patch bytes)

**FIELD entry**
- Focus 13: SE13381, `G[4290]=2`, `G[FD40F]=0` (0xA37C), call SAVE (0xA390), then `G[4290]=1`.
- Focus 14: SE13381, `G[FD40F]=1` (0xA420), call SAVE (0xA434).

**SAVE screen**
- **Hit table** (one 0x12E, at 0xCB8): 36 entries.

  | Entries | Meaning |
  |---|---|
  | 0–9 | slot rows |
  | 10–30 | page tabs (21 pages of 10; tab 30 "Auto-Saves" holds 200–209) |
  | 31–34 | Save/Load, Delete, Move, Copy |
  | 35 | Close |

  Rectangles are `L[6F+4i]`, X origins `L[0B+i]`, Y origins `L[3D+i]`, insets `L[7..10]`. Setup (0x2F0..0x830) writes only each rectangle's `+1/+3` cells. The `+0/+2` cells and the insets are authored unwritten-zero.
- **Listing:** 0x1A0 at 0x2C6C, 0x3D5C and 0x517C. Each page refresh queries ten slots; the status goes to `L[272+i]`.
- **Save, load and slot operations:**
  - 0x1A1 load (0x2D28)
  - 0x19E commit writer (0x33F0)
  - 0x1AE (0x34C0)
  - 0x1AB slot clear (0x41D0)
  - 0x1AC slot copy/move (0x3DE4, 0x4B38)
  - 0x1AF thumbnail (0x6C5C)
  - 0x032 frame capture (0x2F14)
  - nine call-scripts: MES, SBUNKI, CALCARR, DRAWSTUDIOCMD, DRAWSTUDIOLV
  - commit calls at 0x27C8 (Save) and 0x27E0 (Load)
- **Images:** 17721 at 0x58B8 (setup). 17479 (0x2DCC) and a dynamic `G[FEC76]` load (0x312C) are both on the Save commit path.

## Native 0x1A0 (trusted Ghidra, attempt `be380b3a304a4df687aa3a23bffebeb5`, profile `ClaudeSaveListing663R2`)

`00428900` sets progress 0x13, gets the root from `0040B680`, formats `"%s\SAVE%2.2d.DAT"` and opens it read-only (`GENERIC_READ`, share 0, `OPEN_EXISTING`).

| Outcome | Status (operand 1) | Other outputs |
|---|---|---|
| File missing | 1 | untouched |
| Header reader `004310C0` ≠ 1 | 2 | untouched |
| Success | 0 | year, month, day, hour, minute, second (SYSTEMTIME words, skipping day of week); play seconds |

`004310C0` reads a 0x124-byte `S4SD`/`S3SD` header. The root helper creates a missing directory chain with `CreateDirectoryA`; that is the only mutating step on the listing path.

## Implementation

- **`Sys4NativeSaveListing` (read-only 0x1A0 owner):**
  - Root: the workspace save root `Ported Game/Saves/`.
  - A missing file (or a directory of that name) returns status 1.
  - An existing file fails closed, because `004310C0` is not implemented. The development root holds no `SAVEnn.DAT`.
  - A missing root is refused and never created.
- **`Sys4Vm` 0x1A0:** progress 0x13, reads the slot operand and writes only the status operand.
- **`Sys4CanonicalSaveListingGuard`:** the source contract above, plus the pre-effect predicate. Any forbidden operation inside SAVE stops before it runs.
- **`Sys4CanonicalDevelopmentInput` (live input guard)** replaces the old FIELD Save/Load refusal. Inside SAVE:
  - A confirm passes only when the pointer's authored hit and the script's selection `L[14A]` are both a page tab, Close or nothing.
  - Right click, cancel and neutral actions pass.
  - Keyboard/joystick selection actions are dropped.
  - Missing geometry denies the gesture.
- **`Sys4CanonicalSaveImages`:** prepares 17721 after the Config images.

## Verification

- **Headless `--save663` (18 checks):**
  - identities; source contract; forbidden set (8 sites + 9 calls + 2 commits);
  - image plan;
  - listing on a scratch root: 210 missing → 1, nothing created, directory → 1, file → refused, missing root refused;
  - admission table; authored-zero cells.
- **Unchanged and passing:** `--party-actions654` and `--party-smoke652`, including 22 development input guard checks.
- **Unity build `ClaudeFieldDevelopment663H`, run `ClaudeSave663H`: PARTY_READY.** One run covers Party, Mission, Info and Config, then Save and Load, then the controls.
  - **Save and Load, each:**
    - open with every row listing status 1;
    - page tab → page 1, 10 more listing queries;
    - row click denied (denial counter +1, page and mode unchanged, no forbidden operation);
    - original tab → page 0;
    - right click → FIELD.
  - **RNG:** unchanged in both rounds.
  - **Global changes:**
    - Save round: 164. 124 are newly written zeros in SAVE's per-slot display arrays (`G[5..]`, `D7..`, `1A9..`, `27B..`, `34D..`, `41F..`) and `G[4F1..4F4]`; 40 are slot-label string globals.
    - Load round: only `G[FD40F]` 0→1.
  - These are the authored effects of SAVE's own page refresh, not save data.
- **`Compare-ClaudeField663.py ClaudeSave663H`:** FIELD readiness matches the reference exactly.
- **Frames inspected:** `save-open` ("Save Data", empty slots 000–009) and `load-row-denied` ("Load Data", page 1, row 010 hover-highlighted, nothing applied).

## User confirmation

2026-10-20: the user confirmed the Save and Load screens on 663H: listing, page tabs, denied slot and button clicks, and close. They also confirmed the Background Music volume-while-off fix.

## Failures preserved

| ID | Registry entry | Cause |
|---|---|---|
| 663D | `6a8467b064522630e33c5c2b` | Legacy namespace compile error |
| 663E | `043af9877d070def6e27d254` | Image 17721 unprepared |
| 663F | `af9ab1cf24e9a80a51d4ef3f` | 0x12E operand order wrong in the driver and guard |
| 663G | `700367a8ca797240b8312824` | Authored-zero rectangle cells required to be written |

In 663F and 663G the production guard failed safe: it denied the gestures rather than letting them through.

## Remaining

- **Listing existing native saves:** needs `004310C0` and the S4SD header (PP3).
- **Thumbnails:** stay quarantined and blocked.
- **Keyboard/joystick navigation** inside SAVE is disabled in this profile.
- **Slots 200–209:** listed but not named (quick/auto/backup meaning unproven).
- **Not covered:** native pixels/timing and C3.

## Delegation

One bounded read-only `native-reviewer` inventory (model `claude-haiku-5-5`, as reported) covered SAVE.BIN. The primary verified every save-opcode site and the FIELD offsets against the listing. Its 0x12E table description ("4 values in 0x6F") was incomplete and was corrected from the setup code. The primary owned the native research (trusted Ghidra export), all runtime changes, the builds and the runs.
