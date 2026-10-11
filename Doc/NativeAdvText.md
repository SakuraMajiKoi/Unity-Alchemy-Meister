# Native ADV text owner (Progress503)

Scope: canonical managed VM owner `Sys4NativeAdvText` (`Ported Game/Assets/Scripts/Sys4NativeAdvText.cs`) for the immediate (message speed 0) show-text path used by `GSMES.BIN`, running on the same VM, font session, record registry, layout and raster owners as canonical startup. Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeText503Acceptance.json`.

## Recovered contracts

| Opcode | Native | Contract in port |
|---|---|---|
| `0x7F(dst)` | `0x00426750` destination helper | writes current message speed (`+0x14E98`) to the integer destination |
| `0x1B5(v)` | writes `+0x14E98` | sets message speed; config write recorded (`message.MessageSpeed`) |
| `0x8B(v)` | `0x0041D390` | writes VM `+0x14E9C`. The text engine is embedded at VM `+0x14938` (`LEA ECX,[ESI+0x14938]` call sites), so this is text `+0x564`, the line-spacing addend read by 456490/459670/45B0A0 (corrected in 504; 503 had split it into a separate field) |
| `0x6E(mode,text)` | `45C1F0`→`45B710`/`460250`/`450AC0` | immediate path: per-glyph vector entry, reveal SetDraw record and same-node self rebuild; retained line rect |
| `0x6F(mode)` | `45B0A0` | closes the line (`LineEndCount`) |

Immediate-path facts proven on the authentic GSMES call (`Begin the game with the current settings.`, 41 glyphs):

- Font node: the bold size‑22 MS Gothic aspect‑1 node prepared for GAMESTART (`gsSizedNodes`), effect 3, colours FFFFFF / edge 545454, layout pair (1,1).
- Glyph vector: start (63,28), advance 11, bottom 28+22+1 = 51; 41 glyph entries `[0, 63+11k, 28, 63+11(k+1), 51]` plus terminal `[0, 63+451, 28, 0, 0]`.
- Retained line rect (63,28,514,51), flags 0x80000000; 41 reveal SetDraw records; 41 same-node rebuilds; window offset (96,437).
- `564` field = 6 at the call; history count 0 (tooltip text is not logged).

## Edge radius (global FD49A)

`CHECKCONFIG` authors `FD49A` only as literal 1 (with `FD498 = 0x545454`, `FD499 = 3`) or 0; unwritten globals read 0. Both authored radii {0,1} are prepared as ellipse offset sets; radius 0 yields one offset (infinite step, matching the native loop shape). An unprepared radius fails closed (`Native ADV ellipse remains unprepared`).

## Script preparation closure

Call-script resources are closed by fixpoint: literal `0x3` calls from 17738 plus every prepared script's `0x55 global[0x3D4260..0x3D427F] = literal` writes (INIT2 writes 3D4260 = 17699 CCINIT; APPEND AUTORUNs write 3D4261–3D4263). CALCCC's dynamic call-script reads that table.

## Authentic route reached

GAMESTART hover (734,401) → GSMES `0x7F, 0x1B5(0), 0x6E, 0x6F@8AC, 0x1B5(local0)@1014` → press/release Start → `0x24(1,80)@67AC` mode‑3 white fade (source target1, interval 5, step 1; 79 frames within ±1 of an independent blend; completion presents exact white) → image 17839 slot 42 (`0x1F9@6864`) → `0x21C` graphics waits → UNITECH (290) / CCINIT → target1 re-create `0x1F8@6AE0` and capture → GAMESTART exit `@6BB8` → SYSTEM4 (ALF_ORIGINAL/DATA1, label_47E) `0x75(22)@0x125C`, which fails closed: `Native selected font rebuild remains unprepared`.

## Fail-closed (not implemented)

Timed reveal (speed ≠ 0), ReadTextSkip, wrapping, DBCS text, aspect 0/2, `548 == 0`, line layout beyond a single line, a draw on a stale font epoch (`Native ADV text requires current prepared aspect1 font node.`), PrepareText after Seal, and a second attach. The synthetic suite (`native-adv-text503-synthetic.json`, 14 checks) asserts no mutation on each refusal.

## Known gaps

- A failing native font command mutates TextState before the refusal (native write order); acceptable only because the failure is terminal.
- `ShowImmediate` sets `Native35598 = 1` before Draw and does not reset it on a throw (terminal).

## Progress504: SYSTEM4 ADV loop to SC0000

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeFont504Acceptance.json`.

- **58C10 scalars:** the canonical font bootstrap now applies 564 = 6 and 355D8 = 8 (with secondary `50C/510` = −8/−4 and paired rotated `18E90/18E94`) from `Sys4PreparedNativeFontBootstrap`, replacing the probe-only 564 seed. Startup SYSTEM4 `0x9BC` `0x8B(10)` then makes 564 = 10 before GSMES (`EndLine` advances size + 10).
- **0x197 (0041D500 → 44EFE0):** writes 355D8, `50C/18E90` = −size, `510/18E94` = −trunc(size/2), then rebuilds the secondary and rotated-secondary fonts, refreshing TEXTMETRIC `+0x490` and the scaled `355CC` = `[510]`, `355D4` = h = trunc(355D8·355E4 + 0.5) (constant 0x574620 = 0.5, `_ftol` 557C30) and `355D0` = trunc(h/2) when B61C = 0. The guard `[+0x528]` is the secondary face's first byte.
  - An exhaustive field scan (`NativeSecondary504Fields`) finds only 58C10, 0041D500 and 4596F0 writing these text fields, always pairing `50C/18E90` and `510/18E94`.
  - The port's 52320 layout record 2 is 52320's own reference font, not `50C`, so the session holds the 58C10 secondary record explicitly (`PrepareSecondaryRecord`).
  - A byte-identical write (all 635 readable call sites pass 8) runs a proven self rebuild with derived −4/4/8. A changed size fails closed: secondary GDI/TEXTMETRIC is unprepared.
  - 0x196 fails closed under native ADV ownership.
- **SYSTEM4 label_47E:** `0x75(22)@0x125C` uses a proven kind‑1 size self edge on the reached bold size‑22 node (byte-identical raw profile/GDI), and `0x76/0x77` use colour self rebuilds. `306C == 2` (written at startup 0x9E8) skips set-font, `0x2BD`, `0x197`, `0x8B`, `0x78` and `0x1A4`. Then call 0xBAC, `0x1FB/0x203`, `0x19C`, `0x1A7/0x1A8`, `0x1F5` and `call-script global[4F6]`.
- **Scenario entry:** SYSTEM4 0xC14 writes `global[4F6] = 109` = `SC0000.BIN` (SYS4INI index). The cold script closure now joins SYSTEM4's literal writes to globals that SYSTEM4 uses as call-script operands. TITLE's alternate 4F6 writes, including the collection paths, stay unprepared and fail closed.
  - The 64-script SC0000 literal closure is decoded with native catalog arity and matched against every identical-SHA Readable listing (`Audit-NativeScenarioClosure504.py`, 304,749 checks).
  - This adds parser framing for 0x32, 0x19E, 0x1A0, 0x1A1, 0x1AB, 0x1AC, 0x1AE, 0x1AF, 0x1BD, 0x1C8, 0x1D1, 0x1D4 and 0x233. Framing grants no semantics.
- **Frontier:** SC0000 sets `FD435 = 1`, `FD41B = 110` (image resource) and calls its background routine. `0x1F9 global[FD41B], global[FD437]=5, −1 @0x84074` fails closed: `Reached image source is not prepared.` SC0000 writes 125 distinct literal background IDs to FD41B, so scenario image preparation needs a policy (cold vocabulary versus reach-time native synchronous load) before the dialogue path, which also requires the timed reveal (speed 5).

## Progress505: SC0000 scenario images and timed text reveal

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeScenario505Acceptance.json`.

- **Scenario images:** SC0000 draws its pictures through one routine, `0x1F9 global[FD41B], global[FD437], local0` at 0x84074 and 0x853F0, with authored `local0 = 0 − 1`. It writes 125 distinct literal image IDs to FD41B. They are prepared cold on the canonical source/loader owners: 57.7 Mpx in about 2 s of setup time, outside gameplay frames. The images are opaque scenario imagery: dimensions and source hashes only, never viewed. Native loads synchronously at 0x1F9; cold preparation is a port policy that keeps loading out of gameplay frames.
- **Glyph packets:** single-byte packets for every SC0000 `0x6E` literal (1474 shows) are prepared at the reached bold size-22 nodes, giving 120 packets. Lines that contain double-byte characters (1586 node×literal refusals) stay fail-closed at draw time.
- **Timed `0x6E` (`0041C410` @`0x0041C4DA`):** when 14E98 ≠ 0 and A5198 bit 0x08000000 is clear, the handler:
  1. reads 5939C, the text (418FF0) and the slot (4198D0);
  2. calls 45B710 alone (it sets 35598 itself after preflight);
  3. on a nonzero return, re-reads the slot into 71F2C and sets A5198 `|= 0x20000000`;
  4. calls `0x0044C8C0(14E98)` on the 6390C timer: `+8 = 1`, `+14 = timeGetTime`, `+18 = max(speed, 1)` (`Sys4NativeDeadlineTimer.Start`).

  Bit 0x20000000 is in the 0xB0800021 routing mask, so the next instruction waits.
- **Per-pass driver `0x004070A0`** (`0x00411A40` @`0x004127BE`, after the 0x40 and 0x08000000 branches). It starts with A519C = 0 and the held mask from 466200. Then:

  | Condition | Effect |
  |---|---|
  | Held bit 0x40 and 71F1C = 0 | Clear 0x20000000, set the skip bit 0x08000000, reveal all |
  | Held bit 0x40 and 71F1C ≠ 0 | Timer step |
  | 59394 ≠ 0 | Reveal all |
  | Otherwise | A519C = 0 and the consuming edge mask from 4661C0 (below) |

  In the otherwise case:
  - edge 0x10 → clear 0x20000000, 59394 = 1, A519C = 0, reveal all;
  - otherwise 71F1C = 0, then the timer step.

  **Timer step** (9D738 == 1, D3D): `0x0044C9C0` returns −1 until `elapsed > nextTick·speed`, then one 450AC0 reveal. When the line completes, 0x20000000 is cleared.
  - **Measured on the authentic route:** at the 16 ms manager clock the 5 ms period is due on every pass, so passes equal literal byte lengths (63 and 18).
  - **Clock:** the 44C9C0 query uses the recorded clock's existing deadline-query purpose (`WaitCompletion`), so the journal format is unchanged.
  - **Resolved constants** (read-only from `age.exe`): imports `Sleep` (5740B8) and `timeGetTime` (5743F0); keys `message:AdvanceMesOnWheel` (575418) and `set:WheelKeyDown` (575404). Registry 00471270 registers AdvanceMesOnWheel = 0 and WheelKeyDown = 1, so the wheel branch is skipped at first run.
- **Frontier:** SC0000 `0x72(0)` @0x3518 (`0041C780`: caret 452730/63A04, wait bit 0x80000000, caret timer 0x40000000/63928, auto timer 63784 under 59390, voice 7209C, clears 59394) fails closed.

Fail-closed: 9D738 ≠ 1 (the `Sleep(14E98)` per-pass path), AdvanceMesOnWheel = 1, a preceding 00411A40 manager bit (0x48100040, or the 0x2000 movie path) while revealing, and ReadTextSkip.

## Progress506: native 0x72 wait-for-input, caret and read-text database

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeWait506Acceptance.json`. Research exports: `NativeWait506Funcs` (00411A40, 00411390, 00452730, 0044C8F0), `NativeWait506Fields`, `NativeReadText506*`.

- **`0x72` (`0041C780`):** progress 3. The held mask (466200) is read into a local, and 13DC adds 0x40. With ReadTextSkip = 0, a nonzero 7207C is cleared. If 7207C = 0 and the local has no 0x40, the skip bit 0x08000000 is cleared (voice 7209C ≠ 0 fails closed). If the skip bit is clear:
  1. 4661C0 into A519C, then A519C = 0;
  2. slot = 4198D0(1), written to 71F2C;
  3. `452730(slot, −1, &63A04)`;
  4. A5198 `|= 0x80000000`;
  5. if 0x40000000 is clear: set it, 63A00 = 0, and `0x0044C8F0` restarts timer 63928 (NextTick = 1, origin = timeGetTime).

  Then 59394 = 0. Under the skip bit, the block is marked read (46E410 → 46E6D0). Auto mode (59390 ≠ 0, timer 63784) fails closed.
- **Wait-indicator timer 63928:** 40C2B0 sets its period to 500 via 44C930; `0x2BC` overrides it (authentic: 64). It is now `Sys4NativeAdvLayouts.WaitIndicatorTimer`.
- **`00452730` (D3D path, 9D738 = 1):**
  - slot 0 selects engine+4CC; it requires layout+58 ≠ 0;
  - position = layout(0C,10) + layout(50,54), plus the last glyph's (x, y) when 14EA8 = 1;
  - frame −1 writes layout+5C to the out pointer and still draws cell −1;
  - frame −2 erases record layout+64 (484370);
  - otherwise it calls `4855E0(layout+64, layout+3C, cell rect, (float)x, (float)y, 0)`. The cell is w = 48 − 40 and h = 4C − 44, offset by `f % layout+60` and `f / layout+60` (C semantics), and drawn only if both x edges ≥ 0.
- **Per pass (`00411A40`):**
  - @00412230: if 0x40000000 is set and 44C950 on 63928 is due, call `452730(71F2C, 63A00, 0)`, then 63A00 = (63A00 + 1) % 63A04; this falls through.
  - Bit 0x80000000 (after the 0x08 … 0x20000000 branches) runs `00411390` then `Sleep(2)`, using the same real short-sleep host as authored C8 short sleeps.
- **`00411390`:**
  - A519C = 4661C0.
  - If C6D4 (region tracking, VM+5238+749C) is set, a 403D20 key match runs a region callback (fails closed).
  - Edge 0x50 advances:
    1. clear 0x80000000;
    2. if 0x40000000 is set: erase the caret unless 0x100000, then clear the bit;
    3. mark read unless click, C6D4 and live hit C6E8 lies in [0, 5640) (region click, fails closed);
    4. 0x40 sets the skip bit and A519C = 0;
    5. clear 0x10.
  - Idle passes with C6D4 poll 403E20 hover; a nonzero target fails closed.
  - Right-click, wheel/backlog and auto branches fail closed.
- **Read-text database (VM+49F24, 46F690):**
  - The queue at +458 holds 12-byte {script, index, count} entries: head 460, count 464, capacity 468 = 0x100, growth 0x100, high 470, search cursor 474.
  - 46E410 is a circular search from cursor % count that keeps the cursor on a hit.
  - 46E530 enqueue: when capacity ≤ count + 2, it compacts if head ≥ 1 (count and 470 minus head, clamped at 0) and otherwise grows.
  - 46FB90 drains at `0x71` (@0041C6B4).
  - 46F750 checks 0 ≤ index < count. Flags are keyed `.%8.8x` by script word: a new script gets int[count] zeros, and an array with length ≤ index is reallocated to count, copying old data.
  - The script word 57FF0 = loaded script id. Table 57FF8/57FF4 = footer table 1, which lists the word offsets of all 0x71 instructions (`Sys4Script.BlockTable`).
- **Authentic route:**
  - SC0000 registers 11 mouse regions and begins tracking (0x94), so C6D4 is live at its waits. The cursor is on no region (C6E8 = −1), so the clicks mark.
  - Eight `0x72` waits are serviced by in-player `WM_LBUTTONDOWN/UP`: the first after 40 passes (10 caret frames at 64 ms, cell 9 = (270,0)-(300,30) at (359,491)), the rest after 2.
  - Read marks equal the footer-table ranks of the active `0x71` (1, 3, …, 15). They are drained by the next `0x71` into script 109's flags.
  - 15 timed `0x6E` lines reveal one record per pass, equal to their byte lengths. The empty `0x6E` at 0x3F54 draws nothing.
  - Background FD41B = 113 is reached. **Frontier:** `0x196` display-furigana @0x3F68 (`0041D3C0`, secondary-font ruby) fails closed.

Fail-closed: ReadTextSkip, AdvanceMesOnWheel, voice 7209C, auto mode 59390, 9D738 ≠ 1, region key/click/hover callbacks, right-click/wheel/backlog input, concurrent 00411A40 manager bits during a wait, 0x40000000 not armed by native `0x72`, a root script without a 57FF0 word (read mark), and the 46EBA0 read query.

