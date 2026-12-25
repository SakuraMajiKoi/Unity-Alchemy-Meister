# Native ADV text owner (Progress503)

Scope: canonical managed VM owner `Sys4NativeAdvText` (`Ported Game/Assets/Scripts/Sys4NativeAdvText.cs`) for the immediate (message speed 0) show-text path used by `GSMES.BIN`, running on the same VM, font session, record registry, layout and raster owners as canonical startup. Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeText503Acceptance.json`.

## Recovered contracts

| Opcode | Native | Contract in port |
|---|---|---|
| `0x7F(dst)` | `0x00426750` destination helper | writes current message speed (`+0x14E98`) to the integer destination |
| `0x1B5(v)` | writes `+0x14E98` | sets message speed; config write recorded (`message.MessageSpeed`) |
| `0x8B(v)` | `0x0041D390` | writes VM `+0x14E9C`. The text engine is embedded at VM `+0x14938` (`LEA ECX,[ESI+0x14938]` call sites), so this is text `+0x564`, the line-spacing addend read by 456490/459670/45B0A0 (corrected in 504; 503 had split it into a separate field) |
| `0x6E(slot,text)` | `45C1F0`→`45B710`/`460250`/`450AC0` | draw into the selected ADV layout. The immediate path builds per-glyph vector entries and reveal SetDraw records, rebuilds the same font node, and retains the line rectangle |
| `0x6F(slot)` | `45B0A0` | end the line in the selected ADV layout (`LineEndCount`) |

Slot zero resolves to the current ADV layout at text-manager `+0x4CC`. [ADV layout operand reference](Sys4ScriptFormat.md#adv-text-layout-slots-0x06e-0x06f-0x071-0x072)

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
  - 15 timed `0x6E` lines reveal one record per pass, equal to their byte lengths. The empty literal at `0x3F54` uses slot zero and draws nothing.
  - Background FD41B = 113 is reached. **Frontier:** `0x196` display-furigana @0x3F68 (`0041D3C0`, secondary-font ruby) fails closed.

Fail-closed: ReadTextSkip, AdvanceMesOnWheel, voice 7209C, auto mode 59390, 9D738 ≠ 1, region key/click/hover callbacks, right-click/wheel/backlog input, concurrent 00411A40 manager bits during a wait, 0x40000000 not armed by native `0x72`, a root script without a 57FF0 word (read mark), and the 46EBA0 read query.

## Progress507: native 0x196 display-furigana (ruby) and wait fall-through bits

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeRuby507Acceptance.json`. Research exports: `NativeRuby507Op196` (0041D3C0), `NativeRuby507Draw` (004590D0), `NativeRuby507Plain` (0045EB30), `NativeRuby507Funcs` (0044EFE0, 0045E4E0, 00450AC0, 0045C1F0, 0045B710, 00454E90, 00457A10, 00453800), `NativeRuby507Tail` (45B710 tail call), `NativeRuby507Fields` (355C8/31478/355DC/355E8/B61C scan), `Reviewer507-Tail-00412320-b` (00411A40 tail).

- **`0x196` (`0041D3C0`):** progress 7. Operand 3 (reading) is copied into a 1024-byte stack buffer (at most 1023 bytes, NUL-terminated). Then, like the `0x6E` handler but without its ReadTextSkip/7207C head:
  - if 14E98 = 0 or the skip bit 0x08000000 is set: 71F2C = 4198D0(1), then `45C1F0(4198D0(1), text(2), reading, 5939C)` (immediate);
  - otherwise `45B710(slot, text, reading, 5939C)`; when it returns nonzero, A5198 `|= 0x20000000`, 71F2C = slot and `44C8C0(14E98)` start the timed reveal.

  Operand 1 is the layout slot (4198D0), not a mode.
- **`45B710` reading tail (@0045C16A):** after the base glyphs, 454E90 and 35598 = 0, a non-NULL reading sets the pen (last) record's flag to 1 and calls `4590D0(slot, reading, flags, closeRecord.right − start.x, &rec[start].x)`. Mid-line wraps (57C = 1) take the same call at 0045BC1A; wrapping is still fail-closed in the port.
- **`4590D0` ruby renderer (D3D):**
  - Setup: 31478 = 1, font 448 (the secondary LOGFONT 50C) selected, layout+C8 = −50C and layout+CC = 355DC.
  - Spacing: cx = GetTextExtentPoint32A(reading) on font 448 and bc = width − cx. If bc < 1: b0 = −(bc/2) and bc = 0. Otherwise bc = bc / ((strlen + 3) >> 1), unsigned.
  - Placement: the pen record becomes the first ruby glyph at (start.x − b0 + bc, start.y + 50C). There is no +1 under D3D; the +1 applies only when 9D738 ≠ 1 and 355E8 = 0.
  - Per character (printable 20..7E and A0..DF kept; other single bytes become 0x20; lead bytes form DBCS pairs):
    1. measure the extent;
    2. right = x + cx, bottom = y + cy;
    3. select font 355C8 and GetTextMetricsA;
    4. call `45EB30` → `45E4E0(slot+0x14, ftol(x·355E0 + 0.5), trunc(y·355E4) [−56C when 355E8 = 0 and 55C = 3], 510, tmAscent, ch)`;
    5. reselect 448 when B61C = 0;
    6. `457A10` history (flags|4, size −50C, effect 0) unless 0x80000000;
    7. `454E90` retained (flags|4, which writes only C8/CC);
    8. push {1, right + (single ? bc/2 : bc), y, 0, 0}.
  - Teardown: the last record's x and y are restored, its flag is cleared, the original font is reselected and 31478 = 0.
- **`45E4E0` blank:** 47BA80 geometry (zero size returns) and the 47E580 lock (failure returns silently). A 0x20 only measures (BlankExtentMode = 1 → 404DA0) into its local pen, then unlocks (47E600); it draws no pixels.
- **Fields:**
  - 355DC = 0, written by 58C10 @00458ECC; its other writers, 0x2BE (00423320) and 4596F0, are not modelled.
  - 355E8 = `RubyShiftMode`, which is **1 in this game** (corrected 25 December 2026). Constructor 588D0 @00458A70 clears it; startup 00415A20 @00415C12-00415C1D then stores `message:RubyShiftMode` at engine+49F20, and the font object starts at engine+14938. SYS4INI `RUBYSHIFTMODE=1` reaches that key through 00473780 @00474695-004746BA; the engine default is 0.
    - Rejected claim: "355E8 = 0; the constructor is its only writer". That scan looked only for the offset 355E8 and missed the address relative to the engine object.
    - All 11 readers were read with the value 1 (4506BF, 450CBF, 45600B, 456256, 456C7B, 456D2A, 45773E, 45925B, 4593F5, 45A284, 45A453): each skips a shift, and none has code of its own for that case. So the shifts by 56C described here for 355E8 = 0 never happen in this game.
    - The change is in patch `Tools/Artifacts/Web966/web-ruby.patch`; state and limits: [EngineNotesWebsite966](EngineNotesWebsite966.md).
  - 355C8 is 44EFE0's scaled copy of 50C (lfHeight = 355D4, lfWidth = 355D0).
- **`450AC0` reveal:** the loop continues while the revealed record's flag is 1, so a line's ruby records reveal in one pass after its base glyphs. A flagged record skips the 55C bottom (+56C) adjustment. When 355E8 = 0 and 55C = 3, its top and bottom are reduced by 56C and its y by 56C/355E4.
- **`00411A40` fall-through bits:** 00412048 (0x4000 voice restoration) and 004120B1 (0x200 BGM fade) fall through to 004127D1 in the same pass (EAX reloaded at 00412445). The canonical wait therefore admits them; they are serviced by the pass-prologue `PollNativeBgm`. Every other bit stays exclusive. Independent Haiku review (static), checked by the primary.
- **Authentic route:**
  - The 0xC2 BGM fade bit 0x200 is set at the 0x72 wait @0x4250 and serviced.
  - Twenty SC0000 waits; read marks 1, 3, …, 39.
  - Two `0x196` sites (0x3F68, 0x4B44), each a one-byte base with a one-byte blank reading: cx = 4 and cy = 8 on font 448 (−8/−4 MS Gothic), so bc = (11 − 4)/2 = 3 and the ruby record sits at (sx + 3, sy − 8). This matches an independent probe-side GDI oracle (own DC/font; GetTextExtentPoint32A = GetTextExtentExPointA).
  - The timed reveal takes base-length + 1 passes.
  - **Frontier:** `0x6E` @0x4CF8 with double-byte text fails closed in the 45B710 preflight before mutation (`InvalidOperand`, no longer an escaping exception).

Fail-closed: nonblank ruby glyphs (45E4E0 GGO on 355C8), DBCS readings, multi-character reading string extents, empty readings with a nonempty base, B61C ≠ 0, a changed secondary LOGFONT, 44F180 (548 = 0), 45E4E0 ruby pixels and a GDI device.

## Progress508: double-byte ADV glyphs (font 44C) and SC0000 target occurrences

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeDbcs508Acceptance.json`. Research: `Reviewer508-*` exports (independent Haiku review of the 44C writers, 00452320/00452080, 0045C560 and the 00460250 DBCS branches; spot-checked by the primary), `NativeFont282GlyphKeysEvidence/function-00460250.txt`, and `NativeRuby507Funcs/function-0045b710.txt` @0045BD41..0045BE86.

- **`45B710` double-byte unit:** a lead byte (≥ 0x80 outside A0..DF) pairs with the next byte (code = lead<<8 | trail, nb = 2).
  - Instead of the 51B70 calibration, it calls `SelectObject(454, 44C)` (@0045BD94), so GetTextMetricsA reads font 44C.
  - The y offset uses the same 313F0/31430/355E4 terms with 44C's tmAscent.
  - Advance is (short)313E8/(3 − nb) = (short)313E8 (23 at the reached size-22 node; single-byte uses 313E8/2 = 11).
  - The SelectObject(43C) + 52320 per-glyph rebuild only runs for nb = 1.
- **Font 44C:** `00452320` deletes and recreates it on every rebuild (@004526C2) as a copy of 4D0 with lfHeight = H and lfWidth = W. H and W are the scaled/aspect-calibrated values, also stored at 35590/3558C (`00452080`/`00451340` for 313D0 ≠ 0). This is exactly the port's 52320 layout record 3. Other 44C writers: constructor 588D0 (0), destructor 4545A0 and unrelated classes.
- **`460250` with code ≥ 0x100:** no 51B70 and no reselect. `GetGlyphOutlineA` runs on the DC's current font, which is 44C in the ADV path, so double-byte packets are prepared cold from record 3, uncalibrated. 0x8140 takes a separate blank path (fail-closed). The decorated cache key is unchanged (character word).
- **`0045C560` (313D0 = 1, catalog index ≥ 0, entry pitch bit 0 clear, 35598 ≠ 0):**
  - Codes < 0x100 return −1. Otherwise it returns the first of two 0x80-byte tables containing the raw {lead, trail} bytes (00556970 substring search), or −1.
  - Table 0 (age.exe VA 57D1A0 → T+31484) lists closing punctuation 8176/8178/816A/816E/816C/8172/8174/817A/8170/8141..8144. Table 1 (VA 57D184 → T+31504) lists opening brackets 8175/8177/8169/816D/816B/8171/8173/8179/816F.
  - Result −1 centres in 313D4/2.0 for double-byte codes (00460997) or 313D4/4.0 for single-byte codes (00460983). Result 0 keeps x (00460A44). Result 1 uses 313D8 (004609AB), which is unrecovered and fails closed.
- **SC0000 target occurrences:** 18 authored literal `0x1F8(1|2, 1024, 576, 2)` re-creations each consume one fresh cold-prepared occurrence; the variable-slot kind-1 site at 0x85574 is unprepared.
- **Authentic route:**
  - SC0000 is the English translation, so only one double-byte unit is reached (in `0x6E` @0x4CF8). The independent per-record oracle checks 313E8 vs 313E8/2 advances, the record chain and line bottoms across all 45 timed `0x6E` lines.
  - Twenty-three `0x72` waits; the last mark stays queued until the next `0x71`.
  - Target1 re-creation `0x1F8` @0x4EB4.
  - **Frontier:** canonical `0x28` transition @0x51B0, which fails closed.
- **Fail-closed:** openers under centring (313D8), 0x8140, truncated lead bytes, trail-0 keys, aspect 0/2, the 548 = 0 producer and the GDI device. ADV draw `NotSupportedException`s in 0x6E/0x6F/0x196 now stop as `InvalidOperand` (Progress507).

## Progress512: 45B710 auto line-feed wrap and physical re-creation of fresh occurrences

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeWrap512Acceptance.json`. Research: `NativeRuby507Funcs/function-0045b710.txt` @0045B9A4..0045BCA7 and `NativeWrap512Funcs` (004163D0, 004647D0, 00459640), re-read by the primary.

- **Wrap trigger:** before each unit, `4647D0(pen.x + (short)313E8/(3−nb), pen.y + (short)313EA)` (aspect 1) returns the overflow bits:
  - Bit 1 with 57C (AutoLineFeed) = 1 wraps, unless the unit is 8141/8142/8176 (、。」), which keep drawing past the edge.
  - Bit 2 without bit 1 is the 407AB0 error (fail-closed).
- **Wrap sequence (0045BA18..0045BCA7):**
  1. The line so far (start pointer up to the current unit) is copied.
  2. While flags ≥ 0, 459640 logs history with rect start/rec[n−2].right,bottom; then 454E90 retains it with the same arguments as the tail.
  3. A non-NULL reading takes a proportional split into 4590D0. This stays fail-closed: a wrap with ruby is refused in the preflight.
  4. `4163D0(313D4)` performs the 0x75 same-size setter: 313D4/4D0/18E54 writes, the 452080 calibration (aspect ≠ 0) and the 52320 rebuild. The port requires a prepared self edge in the preflight.
  5. `45B0A0(slot, flags)` moves the pen to L.1C and down size+564, with history flags|8.
  6. The line restarts at the new pen, and the current unit is then drawn there.

  The tail history/retained entries use the last line's start and text. A wrap can occur before the first unit when the pen is already at the edge.
- **Fresh occurrences (0x1F8/004862B0 re-creation):** when a created slot is retired, the occurrence is physically re-created through the new native `sys4_target_recreate_created_render_target`, then returned to its recipe pool. Kind-0 sources use `prepare_created_source` instead.
  - The re-create releases the old texture, then `CreateTexture`s a driver-fresh texture of the same size and format, as 0047D980 does.
  - Content is unspecified (new ContentVersion). A still-selected target is refused.
  - Previous texture bytes are never deliberately reused. Raster DLL `TargetRaster512`. The Unity Occurrences322 fixture asserts the re-creation path; the earlier no-reuse exhaustion expectation is superseded, with failure e628baa38a5a27472218ac03 retained.
- **Authentic route:**
  - One wrap @0x6184.
  - 19 physical re-creations across repeated background-helper loads.
  - Seven ruby lines; the empty 0x196 @0x6590 draws nothing.
  - 50 waits; background FD41B = 125.
  - **Frontier:** `0x1FE` set-entity-axis-angle @0x855C, not routed on the canonical owners.

## Progress513: SC0000 completion and FIELD.BIN entry

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeEntity513Acceptance.json`.

- **Rotation preparation:** the startup route's record registry now prepares the 0x1FE/0x21F rotation commands cold (`PrepareRotationCommands`, NativeRotationMath223). SC0000's entity setup (0x219/0x217/0x1FF/0x1FE) runs on the canonical raw-record owners.
- **SC0000 completion:** 229 timed lines, 142 native 0x72 waits (all marks drained, the last one by a later 0x71) and seven ruby lines. Control returns to SYSTEM4, whose global-0 mode dispatch calls FIELD.BIN (17735) with a literal call-script at 0x1C08. RNG is unchanged up to that call; 102 authored 0x60 draws follow it.
- **Cold script closure:** literal call-script targets, plus authored call tables.
  - A table is recognised by a 0x61/0x12C index-int-pointer whose register feeds an opcode-3 call within three instructions. Literal 0x55 writes of .BIN resource ids into [base, base+4096) join the closure, iterated to a fixpoint. Examples: CALCCC 3D4260 and FIELD 3D4180.
  - 178 scripts are parsed. Script 870 contains opcode 0x24F, which the parser does not yet decode, so it stays unprepared (fail-closed if reached).
  - The seed is only the reached SYSTEM4 0x1C08 site; other SYSTEM4 mode targets, including collection paths, are not seeded.
- **Frontier:** SETMAPTEX.BIN (17553) `0x1F9` @0x58 loads a map texture whose id comes from global 0x140414 (slot 62, key local 7). The FIELD map-texture vocabulary is not cold-prepared, so it fails closed. The probe's continuation budget was raised to 80000 passes.

## Progress514: FIELD map vocabulary to the DRAWCH frontier

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeMap514Acceptance.json`.

The cold image and created-slot vocabulary comes only from authored literal writes in the prepared script closure. Each consumer's load site is checked against effective bytes: SETMAPTEX against ENG_Patched SHA 5C9175DC…; READICON and DRAWMINIMAP against ALF_ORIGINAL identities, because no patched listing exists. All imagery is opaque (dimensions/hashes only).

| Consumer | Image or slot source | Prepared vocabulary |
|---|---|---|
| SETMAPTEX.BIN (17553) | Global 0x140414/0x140415 → slots 62/63 | All literal 0x55 writes (STINIT family) |
| SETMAPTEX.BIN | Literals 13360/17566 → slots 64/65 | The two literals |
| SETMAPTEX.BIN | Layer loop over 0x140432 entries 1..19 → slots 82+i; a negative entry selects alternate 0x2A3629[i] | Literal writes to the entries and the alternates; extent ends at the next indexed base, 0x2A363E |
| SETMAPTEX.BIN, `0x249` divided | 0x2A363E[0x1404AA[k]], slot counter from 102 | Literal OBINIT writes; extent ends at the next indexed base, 0x2A36A2 |
| READICON.BIN (17496) | 0x2D3018/0x2B10BC, stride 17, column FD42D → slot FD437 | Column-6 literal writes (EBINIT/ITINIT). Every prepared caller (SETMAPTEX, DRAWCHP) authors FD42D = 6; key −1; reload skipped when 0x216 reports the same resource. |
| DRAWMINIMAP.BIN (17523) | Creates kind-0 slots 66/67/68 at (32+10·W)×(32+10·H) from globals 0x4287/0x4288 | Every literal W write is immediately followed by its literal H write (MPINIT): 76 sizes × 3 slots of fresh occurrences |

- **Prepared totals:** 258 images, 36 of them divided; 61.9M pixels. Setup cost is about 1.4 s and is recorded separately as non-deterministic setup time.
- **Append namespaces:** ids with a nonzero high byte (`$1$`/`$2$`/`$3$` scripts) are not in the closure and stay unprepared.
- **Copier:** the canonical startup owner now attaches its private writer as the `0x207` copier (DRAWMINIMAP copies from slot 64).
- **Route:** FIELD runs SETMAPTEX → READICON → DRAWMAP → DRAWOBJ → DRAWMINIMAP, with both exits executed. RNG shows 102 authored draws; text and ADV state are unchanged from 513.
- **Frontier:** DRAWCH.BIN (17493) `0x1F9`@0x188 loads a unit sprite from 0x538C4[unit][7] (stride 15) into slot 142+unit with key 0xFF00. Column 7 is filled by SETCH/SETEN row copies from master tables, not by literals, so it fails closed until that dataflow is recovered.
- **Correction:** the first final run (NativeMap514Final) reused a stale probe binary; its repeat difference is recorded as failure 8b14a116761e89f52193f705. NativeMap514Final2 ran on the rebuilt binary. An `--advance` rerun into the already used Advance514 directory refused its existing save evidence (failure 63de27d72dd93f7d7433a98d, harness misuse); the gate passed in the fresh Advance514b directory.

## Progress515: unit sprites, canonical font closure and portraits to the DRAWCHP direct-text frontier

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeSprite515Acceptance.json`.

**Unit sprites (DRAWCH.BIN 17493).** The sprite id is 0x538C4[0x2A9B89][7] (stride 15), loaded into slot 142+unit with literal key 0xFF00 (packed 0xFF00FF00).
- 0x538C4 rows are filled only by:
  - SETCH: element copy from 0x2D3018[0x642C9[..]] or 0x2B10BC[0x2A9B8B] (stride 17, same column);
  - SETEN: a 15-cell `0x1B0` block between 0x2B10BC and 0x538C4 rows.
- No literal write targets 0x538C4.
- The `0x1B0` operand order is still unresolved: the docs say source first, and the native handler hasn't been checked. Either reading leaves column 7 sourced only from master column 7.
- Vocabulary: the literal column-7 writes of 0x2D3018/0x2B10BC (ITINIT/EBINIT), 208 base-namespace ids.
- Identities checked against ALF_ORIGINAL: DRAWCH 0130F35A…, SETCH 830B36B0…, SETEN 95D63C44….
- The dataflow came from a read-only subagent trace and was re-verified by the primary agent (literal counts 316/49/21/6 and 23/3).

**Portraits (DRAWCHP.BIN 13362).** `0x249`@0x418 loads divided 0x538C4[0x428B][local1] into slot 69 with key −1.
- local1 ∈ {0,1,2} comes from literal moves @0x284/0x2DC/0x2FC, selected by HP ratio.
- Vocabulary: master columns 0..2 (129 divided images). DRAWCHP is checked against its ENG_Patched identity BFFFA178….

**Literal creations.** Every all-literal kind-0 `0x1F8` recipe in the prepared closure without a pool gets one fresh occurrence: 38 recipes, including DRAWCHP slot 71 at 1024×576.
- `Sys4PreparedNativeSurfaceCreation.HasOccurrenceRecipe` is a pure query, so existing pools and recycle counts are unchanged.

**Canonical font closure.** `Sys4PreparedNativeFontGraph.PrepareCanonicalTransition` runs the same verified rebuild as `PrepareTransition`. When the result is byte-identical to an existing node, the edge targets that node. Compared content:
- raw layout (356 bytes) and GDI metrics (444 bytes);
- both family histories;
- size, weight, aspect, catalog index and pitch;
- record knownness.

This generalizes the existing self-edge proof.
- **Operations closed over**, from the reached ADV sized nodes:
  - literal `0x75` sizes in the prepared closure {8,12,14,16,18,20,22,24,26,28,32};
  - `0x2BD` weights {0,700};
  - authored `0x2DB` aspects (none in the effective closure);
  - catalog-present configured faces for `0x1A5` (one);
  - plain kind-0 colour/`0x78` rebuilds.
- **Result:** 3192 nodes after 41,492 byte-identical merges. Setup cost is about 12 s, recorded as non-deterministic setup time.
- **Exclusions:** SELFONT.BIN@0x2E68 (the config font chooser) selects an enumerated local face string. It cannot be cold-prepared. In the FIELD development player, 664 prepares it at selection time ([CanonicalFontSelection664](CanonicalFontSelection664.md)); elsewhere it fails closed if reached.
- **Gating:** DRAWCHP gates its font block on `306C != 8` and then writes `306C = 8` (@0xE4/0x154). The run takes that path, so the stop-state 306C is 8.

**Font return to ADV.** After DRAWCHP's face selection at size 16, the scaled record's lfWidth (layout byte 64) and two GDI metric words differ from the pre-FIELD ADV node. That difference is real native state, not a deduplication artefact. A later size change keeps it; a `0x1A5` face selection at size 22 rewrites it.
- The synthetic prelude returns through `0x2BD(1)`, `0x75(22)`, `0x1A5(global 0x279)`, `0x75(22)` to the prepared ADV node 12. The existing ADV synthetics then run unchanged.
- The SC0000 line oracle now captures font size and reference advance per line instead of reading end state.

**Rejected change.** A `0x75` pre-mutation guard (`CanSetSize`) contradicted the established Editor contract: an unprepared size keeps native store-then-rebuild order and leaves a terminal, unaccepted epoch. Unity failure 9316169bb87afa832a37365b; the guard was reverted.

**Frontier:** DRAWCHP.BIN `0x204`@0x784 draws the unit name (global-string table 0x2E9F[0x53BB2[unit]]) into slot 71. The canonical startup route has no prepared direct-text owner attached yet.
- That owner needs per-node/effect text profiles, format-5 glyph packets for the authored name/class string vocabulary (tables 0x2E9F, 0x4228, 0x5998, plus literals), and `0x205` numeric extents.

## Progress516: FIELD unit-panel direct text and FIELD completion to the next-scenario frontier

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeText516Acceptance.json`.

**Direct-text owner (DRAWCHP 0x204/0x205).** The canonical font session is now attached as the VM's prepared text producer.
- **String vocabulary:** every literal `0x192` set-string into the authored panel tables, plus DRAWCHP's literal `0x204` operands. Opaque in evidence: count and SHA-256 only.
  - Tables: 0x2E9F (indexed by 0x53BB2), 0x4228 (0x53C48) and 0x5998 (0x546A2).
  - Extents end at the next string-bank base: 0x3287, 0x49F8 and 0x5D80.
  - A read-only inventory found no non-literal writers into these tables; the primary agent checked the bases and extents against the index.
- **Numeric glyphs:** the `0x205` alphabet is the formatter's complete output set (Sys4NativeNumericText): half-width `0..9 - + #` or their full-width forms.
- **Packets:** format 5, one per raw/catalog/reference signature and character.
- **Profiles:** one per prepared font node at a DRAWCHP `0x75` size {14,16,20}, effect 1 (DRAWCHP's `0x78(1)`).
- **Totals:** 1641 strings, 99 characters, 12 signatures, 1188 packets and 870 profiles, sealed before the run. Setup cost is recorded as non-deterministic setup time.

**Kind-1/2 literal creations.** All-literal `0x1F8` recipes of kind 1/2 (e.g. DRAWCHP slot 70 at 64×256, kind 1) follow the SC0000 helper target recipe: opening-profile opaque capability, selected native target and sprite selected-destination setup. That adds 4 target recipes (42 literal recipes in total).

**Sprite capacity.** The canonical host's CPU quad preallocation rises from 16 to 4096. This is not a native constant:
- D3DX sprite batches grow, and the native submit chunks at 4096 quads.
- So any capacity at least the per-Begin quad count is equivalent.
- Exceeding 4096 fails closed.

**FIELD completion.** FIELD runs DRAWCHP (direct text, then `0x20D/0x20E/0x222/0x2DA/0x23B`) and ENTERMAP, executes its exit, and returns to SYSTEM4.
- DRAWCHP's `306C = 8` sends the next ADV loop pass through set-font/`0x197`: the secondary rebuild count is 2 after FIELD, 1 at the FIELD call.
- The SC0000-era end-state checks now snapshot at the SYSTEM4 0x1C08 FIELD call: secondary rebuild count, transition mode 8 and RNG.

**Frontier.** SYSTEM4 0xBC8 sets 0x4F6 = 0x1372DD[0xFEC10]; 0x13E0 then calls scenario 11543, which the cold closure doesn't hold.
- The opaque registered-scene catalog (46 scenes) is read at the stop, and 11543 is not registered.
- SCINIT authors 4158 literal writes into the event-to-scenario table, 246 distinct scenario scripts in all.
- Holding them requires a scenario-loading preparation strategy: parse plus per-scenario text glyphs at the authored call boundary. It must keep registered scenes behind the established guard and never prepare their text.

**Unity.** UnityQueueHost515Frame4 passed on the current runtime sources (no runtime change since) after the batch harness set the Editor's desired import-worker count to 0 for the owned run (user setting restored).
- An import worker still started in that run, so the isolation's causal effect is unproven. Earlier stalls: failures 65e67edb1c605915a3e489bf and ee8bc022dab421a798e6464a.

**Quarantine note.** The string-table inventory subagent disclosed that its first passes parsed opcode bytes of quarantined listings (CGMODE/HMODE/ROOM/SETROOM) and briefly copied CGINIT listing bytes to scratch before deleting them. Nothing from them was printed or summarised, and its final results exclude those scripts. This is recorded as a protocol deviation.


## Progress517: scenario-load boundary, SC2000 and the controllable FIELD wait

Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeScenario517Acceptance.json`. Static inventory: `Tools/Artifacts/CombatC3Animated/ScenarioInventory517/scenario-event-inventory.json` (later inventory runs `517b`..`517e` add AIM/FIELD operand dumps and the 0x27B..0x280 corpus references).

**Scenario-load boundary.** SYSTEM4 0x13E0 `call-script global4F6` reaches the loader 0040E6B0, which parses the callee synchronously at the call. The port prepares the scheduled scenario at that same call, before the VM continues:
- **Eligibility:** a literal SCINIT event-table entry (0x55 writes into 0x1372DD..0x3D4180: 4158 writes, 246 scenarios) that is not a registered scene. The opaque catalog (46 scenes) is read at the call. Registered scenes are never parsed for text, prepared or shown; anything else fails closed as before.
- **Parse and closure:** the scenario plus its literal call-script targets and authored call tables, to a fixpoint (parse-only).
- **ADV text:** 0x6E/0x196 glyph packets at the reached ADV nodes, the live font node at the boundary, and every node the sealed canonical graph reaches from them under the scenario's own literal 0x75 sizes, 0x2BD weights and (if authored) 0x1A5 faces.
- **String banks:** a 0x6E drawing through a pointer bound by 0x61/0x12C into a type-5 bank gets every literal 0x192 assignment into that bank, up to the next indexed type-5 base. SC2000 draws 0x322 + [306D]·5 + [306F]: 0x322..0x16AA, 308 literal writes, no non-literal writers.
- **Pictures:** the authored routine (0x1F9 global FD41B, slot FD437, key local0 = −1) is checked at each site; literal FD41B ids are prepared unless the cache already holds that key/mode variant.
- **Direct text:** the scenario's literal 0x192 assignments to globals or banks drawn by cold 0x204 consumers join the direct-text vocabulary. Example: SC2000 assigns the AIM objective strings 0x27B..0x280.

**Runtime contracts added.**
- `Sys4NativeAdvText.ReopenAtLoadBoundary()`: only a sealed owner with idle sources may reopen, and the caller reseals before the VM continues. Packets and ruby extents are append-only: existing ids, records and extents are unchanged. Glyph packets are a port artifact (native GDI rasterizes on demand), so no native semantics change.
- `Sys4PreparedCachedImageLoader.HasVariant` is a pure query.
- Opaque diagnostics: the unprepared ADV draw unit (node and byte width), `Sys4PreparedNativeDirectText.LastDrawFailure` codes and `HasCurrentTextProfile`.
- Synthetics: one reopen per sealed owner; a second reopen and post-reseal preparation both refuse; no packet change; `HasVariant` is pure.

**Direct-text vocabulary for all cold consumers.** The DRAWCHP-only rule now covers every 0x204 consumer in the cold closure (26 scripts, AIM.BIN among them). Each drawn string operand is resolved through its reaching assignments (0x192 is plain assignment):
- a literal;
- a global's literal assignments, including assignments made through bank-bound string pointers (FIELD@0x18D8 copies 0x249F[stage·6+k] into 0x27B+k);
- a pointer bank;
- a local string's assignments within the same script.

The union over-approximates. Unresolved sources stay recorded and fail closed at draw time (AIM: 0 unresolved). Totals: 5091 strings, 267 characters, 12282 packets, 6412 profiles.

**Route.** After SC2000 (11543, ENG_Patched SHA-256 311F838D…) runs to its exit, SYSTEM4 runs CHECKCONTRACT and FIELD rebuilds the map (MPINIT, STINIT, SETOBJ, the minimap, SETSTAGEFLAG, DRAWCHP, RENDERMAP/SETROOM/CALCOCC/DRAWMAP/DRAWOBJ). FIELD then calls AIM.BIN. AIM's objective panel draws, and AIM polls (0xCD, 0xA0, 0xC8(1)) its 50 ms 0xCC callback, which reads 0x108 buttons.
- **Dismissal:** an in-player `Sys4InputSnapshot` press is applied at the first poll. The release is applied only after the callback's latch instruction (0x135@0x538) has executed, so the wait is never auto-skipped.
- **After AIM:** AIM exits, and FIELD activates the retained contexts MVSEEK (31) then ATSEEK (29) and SETROUTE (30). It reaches the controllable FIELD cooperative wait `0xC8@0x5284`, the same endpoint as the legacy 2026-08-28 evidence, now from a canonical fresh start.

**Evidence scoping.** SC0000/first-FIELD assertions read an ADV counter snapshot taken read-only at the load boundary (the 516 stop state). Their list evidence is trimmed to the boundary. The full post-boundary evidence is reported separately (`advEnd`, `afterLoad`, `ownerRuns`).

**Open.**
- The 0x251 renderer-command records (AIM panel motion; native 00422FF0/486B90) are stored but not consumed by the canonical raster.
- 0x2DA follows the same pattern on the canonical route.
- 27 event-table scenarios do not parse: opcodes 0x24F/0x250/0x234/0x227/0x027/0x22E. Native contracts were requested from the research workstream: `claude-request-d5ef49b0a4664ffc989797d98c398b6e`, `-d03d16852f2b45c696977bfd57b42dc1`, `-95cbc4af5c0e44fc82d3e56f329809bf`, `-25c40a3f529d4a0abdf8d43e1c90ef12`, `-5740cb95e83c403a9daa3c9d68da69f4`, `-c5b07ac330fa4b7fa7cb0f12e1bda0ac`.
- Boundary preparation is synchronous at the call: SC2000 takes about 0.9 s, recorded as loading cost, not gameplay frames.
- Scenario image memory is never released.
- FIELD presentation is not compared to native, and there is no GameSession/Unity production integration.
- First battle not reached.

## Save 967A candidate addendum: empty and double-byte ruby edge cases

Candidate only; no workspace application, Unity build, player, original-game run, new native collection, or acceptance. The patch is `Tools/Artifacts/Save967Lines/lines-1.patch` (SHA-256 `076bd2ce483f61b6b60590854eaca635d51deace889a40295f83b680f5395015`) against base version 9 (`Save966Chain/composed-base.json`, SHA-256 `07c42826a34acd3b03bdb25901bfb34bd5df6b5d7dc5e27a55051fd41f237cc3`).

The recorded candidate repairs are:

| Effective location | Former refusal | Candidate behavior evidenced |
|---|---|---|
| `SC0150@A764` | double-byte reading | Retains the double-byte reading through ruby measurement and log record generation. The staged log picture matches its message picture with 0 differing pixels. |
| `SC0500@2E868` | empty reading | Treats an empty reading like no reading, including picture, pen records, history count and retained count. |
| `SP0704@52E0` | empty reading on a line that wraps in save 66's box | Applies the same empty-reading equivalence through the wrapped path. The relevant staged draw checks cover wrapping; the script's own box was not verified. |

The author’s recorded `log-ruby966 draw:66` result is 30 cases over 20 authentic lines, with zero message refusals (three before the patch). It checks empty-reading equivalence with and without wrap, log record widths against the existing listing, and three staged log/message pixel comparisons including `SC0150@A764`. `log-ruby966 play:0:1` is also recorded as PASS. The separate `Save967Review/run-967A` candidate run reports six headless stages PASS; its `play61` and `text5` diagnostics are documented in the frame ledger as isolated intervals, not player frames. See `Tools/Artifacts/Save967Lines/state.txt`, `Tools/Artifacts/Save967Review/review.md`, and `Tools/Artifacts/Save967Status/run-967A-headless-evidence.json`.

The native basis here is only the existing export notes referenced in `Save967Lines/state.txt`: `NativeRuby507Draw` `004590D0`; `NativeRuby507Funcs` `0045B710` and `0045E4E0`; and the existing `00456490` attempt. No additional native investigation was performed. Still refused: nonempty ruby on a wrapped line and a truncated double-byte reading. The three scripts in their own boxes, scene-specific wrapping, Unity/player presentation, original-game comparison and user acceptance remain unverified.

## Save 967A integration — SC0150, SC0500, SP0704

The reviewed `lines-1.patch` is integrated in v10. Focused 967A player routes PASS on the private desktop/test raster, with SavedStoryA reaching the slot-66 message log through wheel input; this does not verify each script's own box, scene-specific wrapping, native parity, shipped raster, or user acceptance. Six selected headless stages also pass. Evidence and limits: `Tools/Artifacts/Save967Lines/state.txt`, `Tools/Artifacts/Save967Review/review.md`, `Tools/Artifacts/Save967/Player/execution.json`, and `Tools/Artifacts/Save967Status/run-967A-headless-evidence.json`.

The patch behavior remains limited to the cases recorded below: `SC0150@A764` retains the double-byte reading through ruby measurement/log record generation; `SC0500@2E868` treats empty reading like no reading; `SP0704@52E0` carries that empty-reading equivalence through its wrapped path. The earlier 30-case / 20-line authored log checks and three staged pixel comparisons remain the specific evidence. Still unverified/refused: nonempty ruby on wrapped lines, truncated DBCS readings, these scripts' own boxes, player pixel parity, native comparison, and broader acceptance. No native research was added.

## Progress658 (Claude): current window, window origin and vertical overflow

Static evidence only (read-only capstone disassembly of `age.exe` SHA-256 `977923a7…`, no execution): `Tools/Artifacts/CombatC3Animated/ClaudeAdvOverflow658Static/` (`disasm*.txt`, script `disasm_report.py`). Dispatch table base VM `+0x9F700` (registration at 004149E4; cross-checked `0x8B`→41D390 at slot `+0x9F92C`).

- **`0x80(v)` = handler 0041CE30:** context progress 3, operand 1 via 4198D0, stored at VM `+0x14E04` = text `+0x4CC`, the current ADV layout used when a text opcode passes slot 0. Layout reinitialization (458E6D) writes 1. The port previously stored the value as `NativeInterfaceMode` only and kept `CurrentSlot` constant 1; `NativeInterfaceMode` now reads/writes `Sys4NativeAdvLayouts.CurrentSlot` once the canonical owner is attached. FELLOW authors `0x80 7` at entry (byte 0x144) and `0x80 1` in its exit block (0x10E4C); CONFIG authors `0x80 7`.
- **`0x198(slot,x,y)` = handler 0041D560:** context progress 7, operands read 3,2,1, then text 44F6B0: `layout[slot or current]` (null-checked) `+0xC=x`, `+0x10=y`, the window origin. It is not an input pointer surface; the legacy `InputState` record is kept only as proof metadata. FELLOW `0x198(7,323,480)` places window 7 (SYSTEM4 `0x70 7`: 420×105, `0x79` pen 10,11) on the Party description bar.
- **Vertical overflow (4647D0 bit2 without bit1), 45B9DC→45C013:** `StringCchPrintfA(text+8, 0x400, 57D254 "警告：文字がウインドウ内に収まりません\r\n[%s]\r\n", fullText)` then `[text+4]->4766D0`: optional hook `[+0x410]` when `[+0x420]` (constructed 0), else 431C00 `WriteFile` on the logger handle (constructed `INVALID_HANDLE_VALUE`). No dialog was found. The unit loop then breaks: this and later units are not drawn; the normal tail (3147C reselect, 459640/454E90 with text from the current line start to the string end, ruby, 35598=0, return 1) runs. Port: preflight records the break point (packet/bracket checks now apply only to drawn units) and draws up to it; the engine log write is not reproduced (`VerticalOverflowBreaks` host counter only).
- **Not modelled / unknown:** context progress writes of `0x80`/`0x198`; hook installers outside the logger's own methods; the 1024-byte `text+8` scratch message contents.

Verification: Unity FieldDevelopment 658F authored Party action diagnostic `PARTY_READY` (skill restore, second Status and FIELD return); the skill/item/clothing descriptions render in the description bar and the earlier stray text in window 1 is gone (frames inspected once: `party-skill-restored` `43be7e47…`, `field-return` `faaea8f5…`, `party-clothing-refusal-message` `f0a91fa8…`). The 506 synthetic preflight fixtures could not run: the legacy 523 route fails earlier at its FIELD drag driver with `advOverflowBreaks=0` (failure `7a43a56399d20dcceab3c209`, unrelated drift). No native pixel parity claim.
