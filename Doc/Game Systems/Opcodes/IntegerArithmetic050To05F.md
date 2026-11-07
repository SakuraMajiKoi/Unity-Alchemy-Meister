# Integer arithmetic and comparison opcodes050–05F

[Native projection](integer-arithmetic-01/result.json): **PASS7,168 integrated handler cases and176 reader cases**. [Reproducer](audit_integer_arithmetic.py) independently decodes the pinned original age.exe and interprets its numerical x86 instructions against prepared byte memory. It executes the actual reader4198D0 and writer426750 instruction paths, without replacing them with value-returning mocks. No original executable process, game route or runtime test runs.

This verifies all16 complete opcode-specific handlers under the integer operand/storage preconditions below. Dependency conversions and native fault disposition outside those preconditions remain open. Constructor registration and each complete handler window are independently checked. Source hashes, instruction traces, native jump tables, exact prepared cases and numeric authored references are retained in the result.

Let `a = read(operand2)` and `b = read(operand3)`. Every binary handler first writes current-frame marker7, then **reads3, reads2, writes1**. Assignment055 writes marker5, reads2, writes1. Marker location is `VM+58014+120*load32(VM+57FA0)`. It is set before operand evaluation or any possible division fault. No opcode-specific prior-marker test, operand range validation or RNG call occurs.

| Opcode | Complete operation written to operand1 | Native handler |
|---|---|---|
|050|`a+b`, low32 bits|427280|
|051|`a-b`, low32 bits|4272C0|
|052|`a*b`, low32 bits|427300|
|053|Signed quotient, truncation toward zero|427340|
|054|Signed remainder `a-trunc(a/b)*b`|427380|
|055|Copy `a`|4273C0|
|056|Bitwise `a AND b`|4273F0|
|057|Bitwise `a OR b`|427430|
|058|Arithmetic signed right shift `a >> (b AND31)`|427470|
|059|Left shift `a << (b AND31)`, low32 bits|4274C0|
|05A|`a == b`, canonical0/1|427510|
|05B|`a != b`, canonical0/1|427560|
|05C|Signed `a < b`, canonical0/1|4275B0|
|05D|Signed `a <= b`, canonical0/1|427600|
|05E|Signed `a > b`, canonical0/1|427650|
|05F|Signed `a >= b`, canonical0/1|4276A0|

053/054 execute `CDQ; IDIV` without a zero-divisor or overflow guard. Divisor0 and `INT_MIN / -1` reach architectural divide error before the writer is called; destination remains untouched at that boundary and marker7 has already been written. The proof stops at that instruction-level fault. Native Windows/VM exception disposition, recovery and subsequent execution are unknown. Do not implement an invented zero result, saturation or graceful continuation. Remainder follows dividend sign: `-7 %3 = -1`, `7 %-3 =1`, `-7 %-3 = -1`.

## Integer operand and field schema

Operand ordinal `p` is one-based. Reader and writer use value-address `load32(VM+57FB8+120*frame)+8*p`, with the32-bit tag immediately preceding it. The reader records this value-address at native scratch5C8C30; writer records it at5C9074. Neither scratch slot is an authored variable. The writer establishes and restores an FS-linked exception frame and reads the native security cookie5C6750. These are included in the prepared normal-return projection; exception unwinding is not.

| Tag | Read source and exact indirection | Integer write support |
|---|---|---|
|0|Raw immediate32-bit value|Unsupported destination; error path unverified|
|3|`load32(VM+57F20)[index]`, encoded integer|Yes, direct encoded global-bank write|
|6|`load32(VM+57F38)[index]` gives address of encoded integer|Yes, writes through that address; records address5C9070|
|9|`load32(VM+57FD4+120*frame)[index]`, encoded integer|Yes, direct encoded local-bank write|
|12|`load32(VM+57FE0+120*frame)[index]` gives address of encoded integer|Yes, writes through that address; records address5C9070|
|8003|Decode global-bank entry as vector-object pointer; if null return0; compute signed `(end-begin)>>2`; if count0 return0; otherwise decode first element at begin|Array writer allocation/mutation is outside this proof|
|8009|Same vector-head read using encoded local-bank entry|Array writer allocation/mutation is outside this proof|

The vector reader only tests whether the derived count is zero. It does not prove vector validity or require positive count. Malformed/nonaligned/inverted pointers and out-of-range indices are excluded from prepared inputs; no bounds checks are inferred. Tags6/12 have no null check in the verified scalar path. The higher tags are specifically8003/8009, not a general tag-bit mask.

With key `k=load32(VM+593AC)`, integer decode is `ror32(rol32(stored,11) XOR k,25)`. Encode is `rol32(ror32(value,7) XOR k,21)`. All shifts/rotations and storage are32-bit. Encoded logical0 is `rol32(k,21)`, so physical0 generally does not mean logical0. The proof compares destination bytes to an independently stated inverse equation and checks all prepared nonstack memory outside the documented destination/marker/scratch changes. Normal returns preserve EBX/ESI/EDI/EBP, restore FS linkage and balance the stack.

The fresh jump tables also identify reader tag1 immediate-float conversion,2 script-string conversion,4 global float,5 global string,10 local float and11 local string. They are **mapped native branches, not fully verified conversion contracts**. Tags7/8 and unsupported tags enter an error helper5581E4; its disposition remains unknown. Floating reader557C30, string conversion5581C3, writer float conversion/rounding and string/error routes need separate proofs. Writer tags4/7/10 are float routes, and tags5/8/11 are error routes; no float pointer read for tag7 is accepted by this integer reader. Preserve this reader/writer asymmetry.

## Authored evidence, limits and reproduction

The effective INIT2 logical4542 is freshly resolved with the pinned read-only VFS probe and matched to immutable indexed bytes.38 numeric sites cover050/055/056/05C/05E; operand metadata and instruction boundaries are retained. String payloads are skipped and never followed. This establishes authentic syntax/sites for those five IDs, **not live route coverage or authored usage of the other11**. Their registered native handlers and numerical semantics are independently verified; the later [12-script numeric audit](NumericArithmeticSites.md) independently supplies authentic sites for all16, while preserving this INIT2-only result.

7,168 cases cover all16 handlers,14 boundary/signed/shift pairs, eight scalar/vector source and scalar-destination routes, frames0/7 and keys0/89ABCDEF.176 standalone reader cases additionally cover vector null/empty/nonempty, integer extrema and both frames/keys. This is sampled instruction projection, not an exhaustive CPU emulator certification. Destination/source aliasing, arbitrary frame counts, all indices, asynchronous reentrancy and OS error handling are not dynamically covered. Static read3/read2/write1 order constrains valid alias behavior, but does not replace a dedicated composed alias test.

**Verified:** complete straight-line opcode operations/order/markers; actual prepared integer reader/writer paths; storage codec; architectural division-fault boundary. **Strong inference:** field roles from native access paths and matching authored tags. **Unknown:** complete float/string/error/array-writer dependency contracts, malformed-pointer faults, exception handling, dispatcher advance, runtime implementation and route-wide effects outside these paths. No hypothesis is promoted to verified. No failed run in this batch.

Reproduce in a new nonexistent directory: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_integer_arithmetic.py" <new-run>`.
