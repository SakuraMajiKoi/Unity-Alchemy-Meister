# Native 0x086 cursor-resource caller: verified partial contract

Priority: Claude C-016 (`claude-request-96a724733d784afcb50cdd5832dffc61`), canonical FIELD drag-scroll blocker. Divide-by-zero work stays parked. No restricted investigation is repeated.

Native input SHA-256 `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`. Registration maps **0x086 to 0x0041D1C0**. Historical readable/OpenMaid label `u0041B210` is not this executable's address. The retained 47-instruction caller window is hash-matched to primary bytes; all six direct call targets and selected memory addressing are checked. This does not establish worker semantics.

For active frame F = `[VM+0x57FA0]`, the caller first writes **3** to `[VM+0x58014+0x78*F]`, then reads operand **1** through integer reader `0x004198D0`. It forwards the decoded resource word without narrowing/masking. Reader exceptional paths are excluded.

| Order | Receiver | Helper | Caller-supplied values |
|---|---|---|---|
| 1 | VM | 0x004198D0 | Operand position 1 |
| 2 | VM+0xA0700 | 0x0044EAB0 | `[VM+0x59274]`, decoded resource word, address of one caller-local output word |
| 3 | VM+0xA0700 | 0x0044E650 | Result pointer from 0x0044EAB0 |
| 4 | VM+0xA4748 | 0x0048D710 | Decoded resource word, result from 0x0044E650, local word populated by 0x0044EAB0 |
| 5 | VM+0xA0700 | 0x0044ED50 | Saved **0x0044EAB0 result pointer**, not 0x0044E650 return |
| 6, conditional | VM+0x1C38 | 0x0048C7D0 | No explicit arguments; only when `[VM+0x462C] != 0` |

Normal caller ordering includes acquire/open/worker/release. The caller does not branch on open/worker return values. This does not prove successful loading, ignored errors, normal return from failing helpers or exception cleanup. The sole conditional is the constraint-reset gate.

The caller directly writes only progress, and does not directly write `VM+0x408` or `VM+0x40C`. Worker/helper effects remain unknown. Therefore “presentation only, no VM-visible state beyond progress” is **not established**. No-op implementation or guessed cursor ownership is unjustified.

Existing native notes identify 0x087 at **0x00416B80**, zero operands, progress **1**, configured-cursor helper `0x0048D110`, and the same conditional `0x0048C7D0`. They identify configured handle `VM+0x408`, active mirror `VM+0x40C`, and SetCursor. This supports the pairing question but cannot identify the unknown 0x086 worker's cache/handle writes or lifetime. No global cursor API was executed.

Local OpenMaid `VirtualMachine.Input.cs` names 0x086 “set-cursor-resource” and raw indexed CUR, but forwards to `IInputHost.SetCursorResource`, whose default implementation is empty. Its clear-cursor delegate likewise supplies no native ownership/error proof. Local sources and MIT license are pinned; no external revision is claimed.

Readable manifest/index contains **two distinct ENG_Patched FIELD variants**, ordinary and patch; metadata is recorded without viewing text/assets. Claude's authentic 0xCD44 operand=17475 is requester-supplied evidence, not a fresh effective-VFS identity or cursor-kind proof. Match the effective hash before interpreting offsets. Plain global ordinal resolution through the resource helpers is documented for other opcodes; encoded IDs and cursor loading need their own proof.

Agent tests:

- [Primary audit](cursor086-routes-codex-34589770d5fd48afb89cfe263ef77a4e/result.json): caller-window hash, six direct calls, numeric fields, retained helper direct-call checks, Readable metadata and source pins. Historical decoder never imported/rerun.
- [Prepared caller projection](cursor086-caller-codex-436a07f093ea4492894e61048d13f13a/result.json): **120 cases PASS**, varying frames, constraint flag, decoded IDs and supplied open/worker return values. Verifies arguments/order/progress, conditional reset and direct cursor fields. Helpers, output values and stack cleanup are explicit adapters. No native failure/lifetime/rendering/runtime proof.
- [Fresh seven-window profile](../ToolingIsolation/TrustedGhidra/CodexCursor086Owners/OperatingMode.md): **21 control tests PASS**, pending independent source/control review, not launched. Collects fixed numerical caller/worker/resource/apply/reset windows; no analysis/decompilation/call following/pointed-data reads/API execution.

To finish: review the profile, collect approved windows in a fresh owned attempt and check consumed rows against primary bytes; recover worker resource decoding, host-call/import identities, handle/cache writes, destruction/replacement and missing/load-failure routes; establish effective FIELD/catalog identity using ID-only metadata; derive independent ownership/order fixtures. Claude then implements and validates managed drag-scroll/cursor presentation using game-owned output/input hooks and applicable manual native evidence. Full contract acceptance requires requester review. API/global-input execution is not authorized by this profile.

Unknown: worker 0x0048D710; actual resource kind/mapping for 17475; failure/non-returning behavior; cache/handle ownership; configured-cursor interaction; host constraints and live presentation. Complete opcode remains partial; verification/production counts unchanged.
