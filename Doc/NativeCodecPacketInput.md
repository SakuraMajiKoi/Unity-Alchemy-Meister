# Native packet integer input

## Selected contracts402–404

Audit403 covers four complete pure fragments: look0056E930..0056E9D2, advance0056E9E0..0056EA05, read0056EA10..0056EACF and unsigned bit-width00552A60..00552A6B. Total170 instructions/405 bytes; no calls or external branches. Two indexed mask operands relocate into a private read-only132-byte snapshot. All33 uint32 file mask values match pinned public Ogg1.0 and the independent `(1<<width)-1` definition.

The packet state is the x86 public20-byte layout: endbyte0, endbit4, buffer8, ptr12, storage16. Look/read/advance take C stack state and width; bit-width takes unsigned value in ECX and returns EAX. Look does not advance. Read advances on EOF failure too. Advance ignores storage. For nonnegative inputs, consumed byte delta is **floor((endbit+bits)/8)** and the remaining bit offset is `(endbit+bits)&7`.

Allowed read/look/advance widths are0..32; endbit0..7; endbyte/storage are bounded nonnegative. Original width validation and malformed caller semantics outside that domain remain unproved. Maximum direct load is ptr[4]. A zero-bit exact-end read can still touch ptr[0], so the fixture deliberately provides owned padding rather than passing an inaccessible empty pointer. Wrapper safety covers endbyte≤128 within192 owned bytes; the exercised matrix reaches endbyte65. Those scopes are distinct.

No original dispatch/global/allocator/OS/game process executes. Whole-file/span/mask identities are checked before private RX code runs. Original writable masks are represented by exact file snapshots; live native values are unknown. The code allocation contains only audited spans separated by local traps. Input and20-byte state are guarded; caller control word and direction flag remain unchanged. The selected routines contain no floating instructions.

`NativePacket404Compared` passes **278784 packet operations and65584 bit-width cases twice**, **42265924 compared bytes per repeat**. The matrix covers all widths0..32, every bit alignment, eight storage sizes including zero, eleven cursor positions including declared EOF/overrun, and four deterministic input patterns. Bit-width covers all65536 low values and high-bit boundaries through bit31.

Every packet return and complete guarded state matches public Ogg1.0; per-bit calculation and separately calculated cursor progression provide an additional independent oracle. Input and guard bytes remain unchanged. Advance has no native return-value contract; only its state is compared. Exact build/source/public/auxiliary/protected identities pass. Earlier build404 was never executed; a fresh build includes the independent reference checks. No failed runtime attempt occurred in this boundary.

Tier1 applies to these isolated pure integer contracts and exact dependency identities. Tier2 covers native/public state ABI and guarded byte ownership within the oracle. No managed owner, Assets or shipping binary changed; managed/Unity/gameplay gates remain uncovered. This does not establish full packet framing, codebook/floor/residue/synthesis/PCM, live initialization, physical audio, persistence or C3 acceptance.

## Next dependency

Codebook packed-entry00550FF0 consumes look/advance, uses bit reversal00549520, first-table fast paths and sorted-codeword bisection. Original-entry wrapper00551120 then maps through dec_index. Native codebook stride44 and field offsets require complete owned-array bounds and sparse/EOF fixtures before execution. Vector-add00551150/005513E0 and block allocator005474F0 remain separately unassessed; stack growth/security/allocation paths cannot be inherited from these pure integer passes.

Readable inventory's Ogg header classification and OpenMaid's Godot buffer decoder remain framing/routing references only, as recorded in `NativeCodecFloorSynthesis.md`. Public codecs are pinned BSD sources, never substituted for original native proof by version labels alone.

Reproduce with fresh artifact directories using `Audit-NativePacket403.py`, `Build-NativePacket404.ps1` and `Test-NativePacket404.ps1`. Both owned hidden runs are bounded60seconds with error-dialog suppression and fault termination.
