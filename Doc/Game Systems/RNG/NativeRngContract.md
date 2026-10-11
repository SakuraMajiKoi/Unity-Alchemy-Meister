# Kamidori native RNG contract (bounded audit)

Scope: SYSTEM4 opcode `0x60`, CRT stream, constructor reseed and limits of call-order recovery. This note records existing native RE exports; it does not authorize runtime integration. No original game process or save was used.

## Verified contract: opcode `0x60`

Pinned native image: `Ported Game/Original Game/age.exe`, SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4` (Ghidra x86 LE 32-bit, image base `0x00400000`; identity is the effective read-only executable). Existing exports `Tools/Artifacts/OpcodeBatch/native-060-06C/opcode-060.txt` and `native-field-060/opcode-060.txt` have SHA-256 `5914A2D379B51D8E9D0D39605AC0025D63BF38E7D12B778682F974E55C251A`; both agree byte-for-byte.

At `0x004276F0`, opcode slot `0x9F880`, native order is:

1. Set active script-context progress to `5` (`engine+0x58014 + context*0x78`).
2. Increment phase `engine+0x63A50`; if it exceeds 12, set it to zero. Thus the exposed cycle is 0..12 and the first increment from zero is one.
3. Call CRT helper `0x00558368`; save returned value in `0x005C9088`.
4. Evaluate operand index 2 as signed integer via `0x004198D0`; save as modulus `0x005C9084`.
5. If modulus is zero, write zero to operand index 1 via `0x00426750`, construct/raise script error `0x10005` through `0x00407AB0` / `0x005581E4` (does not return normally).
6. Otherwise signed `IDIV` computes remainder of CRT result by modulus; write remainder to operand index 1 via `0x00426750`.

This establishes a draw before modulus operand evaluation, including on the zero-modulus path. The divisor is signed, and x86 `IDIV` truncates the quotient toward zero; its remainder has the dividend's sign. Since CRT `rand()` returns `0..32767`, the opcode result is nonnegative for either positive or negative nonzero bounds. For example, `7 / -3` produces quotient `-2`, remainder `1`; `-7 / 3` produces quotient `-2`, remainder `-1`. The destination is not written on the normal nonzero path until after division. This corrects the non-Kamidori OpenMaid description, which claims operand evaluation before draw and zero is written before error.

Direct PE extraction also confirms handler `0x004276F0` over 169 bytes, SHA-256 `45701FBC671AF34D0080A91A3BC2EC544CAB9E6CB77BDA24612FE81CB3692D3C`. It matches the existing Ghidra export's call/read/error/write ordering; the native export and PE audit are independent representations of the same pinned executable.

Direct extraction and Capstone disassembly now independently establish the helper body in the pinned PE. At `0x00558368`, the 33-byte body calls `0x0055DB0F` for CRT per-thread data, loads `_holdrand` at `+0x14`, updates the 32-bit value with multiply `0x343FD` plus `0x269EC3`, stores it back, and returns `(state >> 16) & 0x7FFF`. The body SHA-256 is `50965C93A6AE696842CDA2D0B03B3949305334E6C02DEEDCCDAD965769CD00AB`.

## Seed, stream, ordering

The neighboring native setter at `0x00558356` is also directly confirmed from PE bytes: it calls the same thread-data accessor and stores its sole argument at `[threadData+0x14]`. Thus the stream state is per-thread CRT state, not a VM-local or engine-global integer. The 18-byte setter body SHA-256 is `69441B4B63DC0F76EC8BFCC6C3417EEC49459D2E896E4B591EF1BD09B2B472FE`.

The constructor bytes at `0x0041415D` establish the seed sequence. It calls the imported time source at `[0x005743F0]`; unsigned multiply by `0x51EB851F` and shift right 5 computes `timeGetTime()/100`; it calls setter `0x00558356` with this value. It then consumes two `rand()` results as high/low 16-bit halves, retrying if their combined key is zero, and derives the stored encoded-zero key with rotate-left 21. Next it consumes eight high/low result pairs, sums the eight 32-bit pairs with wrapping arithmetic, and calls the setter again with this sum. Consequently startup has a clear final gameplay CRT seed: the eight-pair sum, in the same calling thread's `_holdrand` field. This native order supersedes the earlier caution that the available fragment had not shown the seed call; the exact helper and recipe are byte-pinned here.

Ghidra's existing `Tools/Artifacts/SrpgBoundary/native-rng-helper-558368.txt` lists 66 static direct call references to `0x00558368` in the pinned program. This is an exhaustive static reference list as emitted by that Ghidra database, including constructor setup, opcode `0x60`, resource/engine paths and several other callers. It is not an execution trace; conditional reachability and cross-thread ordering remain route dependent. The constructor's result stream is thread-local. Calls made on another OS thread use that thread's CRT `_holdrand` and do not advance the constructor thread's state.

The constructor byte range `[0x0041415D,0x0041426B)` (270 bytes) hashes to `1196D5D26E136F2A65690FA2A475DF6F3F8EA5621CFE369847A6D5C11940F62C`. The setter call sites and constructor sequence can be reproduced with `audit_pe_rng.py` below. `GameSession` adopting the calculated reseed is current managed behavior and aligns with the recovered native recipe.

- **Verified:** recurrence/output bits, per-thread storage, direct setter, constructor's tick-based seed then codec draws and final eight-pair reseed, plus opcode order.
- **Still not established here:** whether every process/session necessarily reaches this constructor exactly once before scripts, every indirect/data-flow route to the setter, cross-thread schedule, and exact executed `rand()` trace for any route. The 66 direct references bound static direct calls, not dynamic reachability or indirect calls.
- `RandomState = 1` in `Sys4Vm` and direct `SetRandomSeed(1)` use are managed fixture/default paths, not proof of native startup seeding.
- OpenMaidEngine is only a cross-revision lead. Its `opcode-reference.md` records Himegari SYS4422 at `0x00426970`; its wording conflicts with Kamidori SYS4433's actual ordering. OpenMaid commit `9c0d959421a386ea1df7c1fe4158e87fcd56e6ef` does not establish Kamidori behavior.

## Reproduction and provenance

From workspace root in PowerShell:

```powershell
python 'Doc/Game Systems/RNG/audit_pe_rng.py' --verify
python 'Doc/Game Systems/RNG/audit_pe_rng.py' --idiv-check
Get-FileHash -Algorithm SHA256 -LiteralPath 'Ported Game/Original Game/age.exe'
Get-FileHash -Algorithm SHA256 -LiteralPath 'Tools/Artifacts/OpcodeBatch/native-060-06C/opcode-060.txt','Tools/Artifacts/OpcodeBatch/native-field-060/opcode-060.txt'
Get-Content -LiteralPath 'Tools/Artifacts/OpcodeBatch/native-060-06C/opcode-060.txt'
python 'Doc/Game Systems/RNG/audit_pe_rng.py' --va 0x558368 --length 0x21
python 'Doc/Game Systems/RNG/audit_pe_rng.py' --va 0x558356 --length 0x12
python 'Doc/Game Systems/RNG/audit_pe_rng.py' --va 0x41415d --length 0x10e
python 'Doc/Game Systems/RNG/audit_pe_rng.py' --va 0x4276f0 --length 0xa9
Get-Content -LiteralPath 'Tools/Artifacts/SrpgBoundary/native-rng-helper-558368.txt'
```

`--verify` enforces the pinned executable SHA-256 and all four code-range hashes, then checks helper/setter instructions, constructor seed order and all 18 draws (including eight checked 2-draw pairs and seven saved-pair sum operands), and the handler's ordered control/data operations. It prints six PASS summary lines and no machine-byte dump. `--idiv-check` prints five signed quotient/remainder examples. The manual address mode remains available for detailed Capstone output. These are audit checks, not gameplay or runtime tests.

Indexes were consulted first: `Doc/Readable_BIN_Files/Docs/kamidori-script-opcode-analysis.md` reports two operands and 99 occurrences / 50 files; `Doc/Readable_BIN_Files/Docs/kamidori-script-calls.csv` and broader script corpus index are the appropriate sources for future call-site census. `Doc/NativeOpcodeEvidence.md` section “INIT bootstrap and initialized FIELD renderer batch” already records opcode handler, helper address, LCG description, phase, and prior seed-one synthetic check. No converted corpus was edited. Protected Room/Gallery/Replay content was not inspected.

## Confidence ledger

Retained correction: an early draft claimed a negative nonzero modulus could produce a negative result from this nonnegative CRT output. Native signed remainder follows the dividend's sign, so that claim was false. The corrected examples include `7 / -3` with remainder +1 and `32767 / -100` with remainder +67. This does not change the verified signed-IDIV instruction contract.

| Claim | Status | Basis / limit |
|---|---|---|
| Dispatch handler `0x004276F0`, phase cycle, progress, call/read/write order, signed `IDIV`, zero error path | Verified | Two identical Ghidra exports and independently mapped/disassembled pinned PE body (169-byte hash above) |
| Opcode result source is CRT helper at `0x00558368` | Verified | Direct call in native handler export |
| MSVCRT recurrence/output mask, per-thread `_holdrand`, setter | Verified | Direct PE bytes at `0x558368`, `0x558356`, CRT accessor `0x55DB0F`; Capstone output via owned audit script |
| Constructor seed and reseed sequence | Verified | Direct PE bytes at `[0x41415D,0x41426B)`; time/100, setter, nonzero codec key, eight-pair sum reseed |
| Direct helper xref census | Verified within pinned Ghidra database | `native-rng-helper-558368.txt` reports 66 direct call references; dynamic/indirect reachability is outside this census |
| Whole-game executed call order / exact per-route stream | Unknown | Requires route-specific dynamic order and cross-thread scheduling/reachability; static xrefs alone do not prove execution |
| OpenMaidEngine semantics transfer to Kamidori | Rejected | Himegari SYS4422 evidence conflicts with pinned Kamidori export order |
