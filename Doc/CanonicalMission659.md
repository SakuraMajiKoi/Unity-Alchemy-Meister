# Canonical FIELD Mission (goal 2) — 659

Scope: FIELD menu goal 2 from [CanonicalFieldMenus623](CanonicalFieldMenus623.md). Development fast-start profile only; not native pixel/timing, C3 or save/load acceptance.

## Source contract (effective bytes)

Effective FIELD `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4` and AIM `1dfb864d256432a1abea5fd4033fb48b15a4da8abefff985ba7598725ec00ef2` (`patch/AIM.BIN`; base `AIM.BIN` 19bafdc0… is shadowed) equal the `Doc/Readable_BIN_Files/ENG_Patched/patch` copies.

FIELD menu dispatch (byte offsets; `jcc cond,-1,next` falls through on match):

| Focus `L[2F57]` | Compare | Effect | Call |
|---|---|---|---|
| 10 Party | 0x9FE8 | SE13381, 0xB5(1), roster select | FELLOW 17527 at 0xA0E4 |
| 11 Mission | 0xA218 | SE13381, 0xB5(1) | AIM 17524 at 0xA270, then label 0x1752, jmp 0x3329 |
| 12 Info | 0xA294 | SE13381, 0xB5(1) | INFO 17528 at 0xA2EC |
| 13 Save | 0xA310 | G[4290]=2, G[FD40F]=0 | SAVE 17529 at 0xA390 (development guard refuses 0xA348) |
| 14 Load | 0xA3C8 | G[FD40F]=1 | SAVE 17529 at 0xA434 (development guard refuses 0xA400) |
| 15 Config | 0xA458 | SE13381, 0xB5(1) | CONFIG 17530 at 0xA4B0 |

AIM (the same resource FIELD calls at startup word 0x1396):

- `G[534D5]` selects the first-show fade path (23 layer fades, surface 14 capture). Startup AIM clears it at 0x1C38. Menu re-entry therefore takes the direct path: setup 0x828 draws surface 42 (title, victory/defeat condition rows, character panel) and exit 0x1C4C/0x1C60 releases texture 42.
- Input: callback label 0xF6 (mouse callback 50) runs 0x108 button sample (0x444), then `0x20C` publication at **0x420**, then the main loop `get-input`/`sleep1` at 0x3FC.
- Close: left press latches local5 bit0 and its release sets local7 (0x80C); right press latches bit1 and its release sets local7 (0x7F4). Joystick callbacks 4/7 close only when local8 is clear (button 10 clears it). Position is irrelevant.
- No gameplay global is written on the re-entry path (`G[534D5]` is written only on the first-show path; `G[306C]` only when font setup has not yet run).
- FIELD hit-testing happens at loop entry (0x51F8) and otherwise only in its cursor-move handler (0x5664). A click with an unmoved cursor uses the focus set at loop entry.

## Verification

- Headless `CombatBoundaryProbe --mission659`: 21 checks PASS, covering effective/Readable identities, all six FIELD menu compare/call pairs, the driver `ValidateSource` contracts, two authored close writes, a single first-show clear and fail-closed swapped identities. Artifact `Tools/Artifacts/CombatC3Animated/ClaudeMission659Source/mission659.json`.
- Unity build `ClaudeFieldDevelopment659C` (assembly `e54a6cfa7a1d7097c1bdcdfe87bc1e462fcf927e6c6f00eccf6538f9fed6c5e6`), run `ClaudeMission659C` with `--canonical-diagnostic-quiet --canonical-field-development --canonical-field-party-actions --canonical-field-mission`: **PARTY_READY**.
  - The Party event sequence is byte-identical to 658F, and the Party FIELD return frame `faaea8f5…` is identical.
  - Mission round 0: live focus-11 rectangle at (610,29) → hit-test entry 11 → exact FIELD 0xA270 call → AIM published (`mission-0.png` `14453203…`) → left release → FIELD 0x5284 with a new FIELD publication (`mission-0-field-return.png` `22605a79…`). globalsChanged=0, RNG unchanged.
  - Round 1: (611,29) → AIM published (`95106cd0…`) → right release → FIELD (`e193bb9b…`). globalsChanged=0, RNG unchanged.
  - Round-0 frames are identical to 659B. Round-1 pixel differences are FIELD's own animated elements; the panel is identical by inspection.
  - FIELD readiness globals `5e58eac5…` and RNG `3451496863/1102/10/97` match the 652 reference (`reference-comparison.json`, pixelsEqual=false as before).
- Inspection: the objective panel is drawn over the dimmed FIELD with the title, the victory row, three defeat rows and the character panel. The return frame is clean FIELD with Mission hover.

## Failures preserved

- 659A `c88892c0006e3174bcf46e9d`: driver contract read byte 0x424 (`ret`) instead of 0x420. Resolved; the contracts now live in `ValidateSource` with headless coverage.
- 659B `27bac44348a750f58c6efcd0`: the round-1 click waited for a hit-test that an unmoved cursor never triggers. Resolved by a one-pixel move that is still verified as entry 11.

## Open

- Keyboard/joystick close (callbacks 4/7, local8 gate) is not exercised; only mouse is.
- First-show fade path is covered only by the startup route, not by the menu.
- Objective content for later maps (`G[1DCC5]` row flags, `G[4A6D]`/`G[14C4E4]`/`G[321E]` bit 0x40 control rows, `G[4E55]`, Santoeril/Evaluation/Bonus Points rows) is reachable only on later maps. The first map shows the authored subset.
- User confirmed Mission open/left-close/right-close with real input on 659C (2026-10-19).
- Native pixels/timing remain open. C3 stays OPEN.
