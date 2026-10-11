# Native ADV text owner (Progress503)

Scope: canonical managed VM owner `Sys4NativeAdvText` (`Ported Game/Assets/Scripts/Sys4NativeAdvText.cs`) for the immediate (message speed 0) show-text path used by `GSMES.BIN`, running on the same VM, font session, record registry, layout and raster owners as canonical startup. Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeText503Acceptance.json`.

## Recovered contracts

| Opcode | Native | Contract in port |
|---|---|---|
| `0x7F(dst)` | `0x00426750` destination helper | writes current message speed (`+0x14E98`) to the integer destination |
| `0x1B5(v)` | writes `+0x14E98` | sets message speed; config write recorded (`message.MessageSpeed`) |
| `0x8B(v)` | `0x0041D390` | writes `+0x14E9C` (`SetField14E9C`); not written by GAMESTART 0x66B0 (earlier assumption corrected) |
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

- With the font epoch current, preflight refusals (overflow, DBCS, width) are not isolated by synthetics; they are asserted only behind the stale-epoch gate.
- On the failing SYSTEM4 `0x75` rebuild, TextState may be mutated before the refusal; acceptable only because the failure is terminal.
- `ShowImmediate` sets `Native35598 = 1` before Draw and does not reset it on a throw (terminal).
- The instruction writing `+0x14E9C` on the authentic path before GAMESTART is not yet identified.

## Next

SYSTEM4 ADV-loop font/setting owners from `0x125C`: `0x75(22)`, `0x76(FFFFFF)`, `0x77(FD498)`, branch on `306C ≠ 2`, set-font global string 279, `0x2BD(1)`, `0x197(8)`, `0x8B(10)`, `0x78(FD499)`, `0x1A4(FD49A)`, call 0xBAC, `0x19C`, then call-script global 4F6 (prologue scenario).
