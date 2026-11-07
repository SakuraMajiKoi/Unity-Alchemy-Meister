# C-007 joystick query and transition contracts

The held helper at 0x00465CC0 and transition helper at 0x00465DC0 use separate global buffers and clocks. Their mode argument selects configuration and transition state; both shown poll calls pass **hardware joystick ID zero**. Treating the mode argument as a physical device ID would change behavior.

## Verified evidence and prepared tests

The [R2 result](joystick-input-contracts-r2-codex-470c93fb46b54e25bb09b5c08156b4b2/result.json) records **3,240 distinct prepared cases and ten sequential samples** against separate state equations. It uses 69 and 109 retained numeric instruction rows, the unchanged pinned native executable, prior [primary fields/calls](wait-fa-helpers-r2-codex-0e6150b2bf8a4baaaffe6e385a7e5340/result.json) and [clock sequences](joystick-poll-clock-r2-codex-28dfddc01ce14d0895336e30a37257ba/result.json). New primary checks establish both hardware-ID pushes and buffer size/flag stores. Register and branch operands otherwise retain the historical disassembly provenance; this is not a complete independent instruction decoder.

The [first source/failure](joystick-input-contracts-codex-d349c98d3155403f8e469de70272b76e/failure.txt) is preserved. Its generic ModRM decoder did not support absolute accumulator MOV encodings. R2 adds a local primary A1/A3 decoder; shared CPU/annotator sources remain unchanged. Fixture initialization includes unrelated base-CPU fields and does not establish native defaults.

For embedded input owner I=VM+0x408, let q be the supplied mode:

| Contract | Held query | Transition query |
|---|---|---|
| Configuration block | I+0x490+0x84*q | Same layout |
| Gate | Signed first configuration DWORD >0 | Same condition |
| Published configuration pointer | Global 0x005C9360 | Global 0x005C93A0 |
| Query buffer | Global 0x005C9328 | Global 0x005C9368 |
| Previous poll time | Global 0x005C935C | Global 0x005C939C |
| Loop counter scratch | Global 0x005C9324 | Global 0x005C9364 |
| Previous actions | No state modification | I+0xFE0+4*q |

The configuration pointer is published before the gate. A nonpositive gate returns without polling, processing axes/buttons or resetting loop scratch. A positive gate samples timeGetTime and polls only when unsigned32(now−last)>20ms; elapsed exactly 20ms reuses the prior buffer. Both buffers receive size 52 and flags 255 before a returning poll; the saved sampled time is stamped afterward without a return-status branch. These tests supply valid cached/poll-result buffers, clocks and returning adapters. They make no claim about real device failure contents or initialization.

## Axis and button behavior

Axis thresholds are unsigned DWORDs in a 40-byte per-mode configuration block: X low/high at I+40*q+0xCE8/0xCEC, Y low/high at +0xCF0/0xCF4. Strictly below low emits X bit 8 or Y bit 1; strictly above high emits X bit 2 or Y bit 4. Equality at either threshold is neutral under the tested ordered bounds. The native branches choose the low case first; threshold calibration, ordering and actual values remain unknown.

The held query ORs these direction bits into the supplied output. The transition query emits a direction only if its bit was previously clear, then sets that bit. **Changing directly from one extreme to its opposite does not clear the old direction bit.** Only a neutral axis sample clears that axis's pair. With prepared low→high→low→neutral→low samples, the second low contributes no new direction; low after neutral does.

Signed I+0x40C controls the button loop. For slot j, the configured source button index is read from I+0x494+0x84*q+4*j; the buffer button mask is tested at bit `(sourceIndex & 31)`. A held source maps to output bit `((j+4)&31)`. This reverses the roles of mapping and action slot compared with the keyboard table. Duplicate source mappings can contribute multiple action bits. The transition query sets/emits a clear action bit while held, suppresses repeated held output, and clears that action bit when released. The same previous-action word also holds direction bits; no arbitrary configuration limit or collision policy is inferred.

Prepared cases cover modes 0/1, gate -1/0/1, button count -1/0/3, ordered axis boundaries, source mappings 0/31/32, button masks, prior state, preserved prior output and wrapped elapsed 20/21ms. Synthetic mode one is valid prepared memory, not proof that native configuration admits that mode. No invalid pointers, exceptional arithmetic or actual device calls were exercised. RET8 is present in the retained rows; this model stops at RET and does not prove stack cleanup or full ABI.

## Public API context and unresolved work

[Microsoft JOYINFOEX documentation](https://learn.microsoft.com/en-us/windows/win32/api/joystickapi/ns-joystickapi-joyinfoex), reviewed 2026-10-13, updated 2021-04-02, identifies thirteen DWORD fields: size/flags, axes and button mask among them. This supports the 52-byte buffer and X/Y/button member attribution. The numerical native flags value is recorded as 255 here; no unverified symbolic constant substitution is needed. [joyGetPosEx documentation](https://learn.microsoft.com/en-us/windows/win32/api/joystickapi/nf-joystickapi-joygetposex), same review/update dates, requires size/flags and documents success/error statuses; it does not supply the native buffer contents following failure. Public documentation was read as reference, not executed. These links are external API provenance, not a license or permission to redistribute game code/assets.

The Readable BIN Docs opcode index identifies configuration queries/mapping at 0x106/0x107; their effective bytes and native setters must be matched before deriving limits/defaults from authored data. A scoped OpenMaidEngine text search for joystick/helper identities found no relevant contract; its names cannot substitute for this evidence. Remaining C-007 dependencies include admission and calibration initialization, configuration producers, cache lifetime/concurrency, actual hardware/failure observations, caller flag dispatch and the opaque 0x0048FF60 resource owner. Original/Unity execution, host polling, desktop capture and restricted investigations were not performed. This strengthens a partial request; it does not close opcode or production acceptance.

Reproduce: `C:\Python314\python.exe -I -S -B "Doc/Game Systems/Opcodes/project_joystick_input_contracts_r2.py"`. Every run creates fresh owned evidence.
