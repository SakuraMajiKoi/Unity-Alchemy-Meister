# CONFIG4 Character parity

Status: CONFIG4 Character functional, visual, exhaustive callback, Default, and live-session persistence gates passed 2026-09-01.

## Script-owned contract proved

- CONFIG1/2/3 Character tab dispatches numeric `0x44E9` to `CONFIG4.BIN`; it waits cooperatively at external depth one.
- CONFIG4 renders the original atlas composition, 14-row viewport, scroll controls, per-character colors, VA names, Test/On/Off controls, highlighting RGB controls, presets, and page Default with zero missing layers.
- Row voice state uses suppression polarity: visible **On** writes `0`; visible **Off** writes `1` in global array `0x2C84+character`.
- Voice Test reads the authored ordinal from `FE824+character`. The first translated voiced main-character row resolves to `0x28EA = YUE0048.OGG`; it is not a host test sample.
- Selected-character colors live in `0x3225+character`. RGB arrows/sliders, five presets, and Default mutate that array through native current-data storage opcode `0x1A2`; first preset is script literal `0x910049`.
- Scroll arrows are hold/repeat controls. They change CONFIG4 viewport offset without taking the normal click-activation branch.

## Proof

- Exact Unity `6000.5.8f1` build/full hidden suite: PASS.
- Hidden replay proves entry, reversible RGB arrows, exact first preset, Default, row selection, authored voice request, suppression Off/On, and downward scrolling.
- Foreground Win32 replay repeats CONFIG3 SFX twice, enters CONFIG4, selects the third row, auditions `YUE0048.OGG`, toggles Off/On, applies a color preset, scrolls, restores Default, and exits.
- Evidence: `Ported Game/TestArtifacts/visible-configuration-character-pass/`.

## Mode-7 preview placement — passed 2026-09-01

Effective `CONFIG4.BIN` creates preview skin layer `0x11170+0x4B0 = 0x11620`, source `(2,930,353,108)`, destination `(649,381)`. CONFIG2 instead uses `base+0x578`; forcing that ID placed Character preview text over a row button. Runtime now chooses anchor by active authored CONFIG script and clips layout-slot-7 glyph output to anchor-layer bounds. Clip copy uses Unity texture buffer's bottom-up row index. Exact build/full suite and real-window replay pass. Entry hash: `72650EF5AF0C6B1AFD83BA76A3BA1D98DFC5369543905D8BDA64D18576B46B1B`; changed-control hash: `B09F7DB10C1DEA7F1F42A18D0E80C88BC8CFC842C0CB227A8654616F8530AE98`. Evidence: `Ported Game/TestArtifacts/visible-configuration-character-preview-fixed/`.

## Shared tab hover — passed 2026-09-01

Original neutral/hover captures prove each tab's complete brown/gold face becomes bright yellow-white and its gear/plate changes. CONFIG's shared callback copies authored base layer `0x11170+0x7D0+tab` to temporary layer `base+0x834`, then applies opcode `0x203(temporary, 1, 0xC0, 0xFFFFFF)`. Unity previously stored native field `+0x30=1` but ignored it during composition, so only transparent gear-side pixels changed. Renderer mode one now performs clamped additive blending; normal mode remains source-over. Exact additive arithmetic test and full Unity suite pass. Foreground automation physically hovers Basic, Text, Audio, Character, and Gamepad and captures all five matching bright-face states. Evidence: `Ported Game/TestArtifacts/visible-configuration-tab-highlights/`.

## Exhaustive callbacks and session persistence — passed 2026-09-01

CONFIG4 owns an 81-entry local hit table consumed by native opcode `0x12E`; it does not register engine mouse-manager regions. Each record at local `5+index*4` supplies enabled/size state, while parallel locals `0x195+index` and `0x1F9+index` supply authored origins. Hidden replay validates every entry's enabled or rejected hover behavior, dispatches every currently enabled non-navigation callback, and retains CONFIG4's cooperative wait. It separately proves RGB arrows/sliders, five presets, row selection, both suppression states, two consecutive authored voice requests, scroll bounds, and full-page Default restoration across every character exposed by the authored roster count.

`GameSession.ReturnToTitle()` captures Character globals. Re-entering CONFIG4 preserves Yuela color `0x910049` and voice suppression `1`; Default remains available afterward. Foreground automation performs the same physical Test/Test, change, exit, reopen path. Before-exit screenshot hash: `077B802904BA2E9CB453AFFE6B3778DCA337E07680D08A2CC9BF1D59FBF690D5`; reopened hash: `FD129D1911ECD19D50C9492DFEEBBDBECAF05BB0E70D879EAB1BC8850C3EE952`. The hashes differ because selected-row/preview state correctly resets on page construction, while visible Yuela swatch and Off state persist. Evidence: `Ported Game/TestArtifacts/visible-configuration-character-exhaustive/`.

## Remaining PP2 boundary

- CONFIG5 Gamepad behavior, bindings, device recognition, Default, and persistence remain open.
