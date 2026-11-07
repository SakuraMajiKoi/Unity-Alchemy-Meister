# Native scalar field transfers and absolute value

[Native proof](scalar-transfer-01/result.json): **PASS3,552 prepared cases,32 complete opcode-specific native straight-line contracts**. [Reproducer](audit_scalar_transfer_families.py) freshly decodes each original handler through RET, checks its helper calls and executes the actual integer reader4198D0/writer426750 paths against independent per-opcode state equations. It uses the unchanged pinned integer interpreter with explicitly added NEG/SBB flag support. No original process, runtime tests or production integration runs.

All handlers write current-frame marker3 before operand/helper evaluation, except07B/191 which write5. Setter inputs are integer-read operand1; getter results go through integer destination operand1. Raw native fields are **not encoded logical variables** merely because their inputs/outputs use encoded script storage. Field purposes/lifecycle names remain unknown here; addresses and operations are precise native mappings.

| Opcode | Exact field operation |
|---|---|
|074|SetVM+14E98 from integer1|
|07B|Read1, writeVM+71F30+4*frame; read2, writeVM+71FD0+4*frame|
|07F|GetVM+14E98 into integer destination1|
|080|SetVM+14E04 from integer1|
|08B|SetVM+14E9C from integer1|
|0B0|SetVM+A51A4 from integer1|
|0B1|SetVM+A51A8 from integer1|
|0C0|GetVM+A5038 into destination1|
|0CB|GetVM+639F8 into destination1|
|103|SetVM+71D34 from integer1; then zeroVM+71D3C+4*frame|
|105|SetVM+71D38 from integer1|
|106|GetVM+898 into destination1|
|10D|ReadVM+1C34; **zero that field before calling the destination writer**; publish previous value into1|
|10F|SetVM+71F24 from integer1|
|130|GetVM+5927C into destination1|
|142|SetVM+A51C4 from integer1|
|148|GetVM+593A8 into destination1|
|149|SetVM+593A8 from integer1|
|191|Read integer2; write32-bit absolute value into integer1; INT_MIN remains80000000|
|19A|GetVM+59388 into destination1|
|1B1|SetVM+14EA8 from integer1|
|1B6|GetVM+59390 as normalized0/1 into destination1|
|1B7|SetVM+59390 to normalized `integer1 !=0`|
|1CC|GetVM+7207C into destination1|
|1CF|SetVM+72098 from integer1|
|201|GetVM+9D738 into destination1|
|21B|SetVM+9D73C to normalized `integer1 !=0`|
|238|Read integer1; zeroVM+55E04; then setVM+55E08 to input|
|247|GetVM+9D73C as normalized0/1 into destination1|
|248|Set **process-global native address5B552C**, from integer1|
|24E|SetVM+55E0C from integer1|
|2CB|SetVM+4BD4 from integer1|

07B performs its first write before reading operand2;103 and238 preserve the listed extra-write order.10D's clearing occurs before the encoded destination write, so callback/error/alias behavior cannot be replaced with a later clear.191 uses CDQ/XOR/SUB with32-bit wrapping; it does not saturate or raise a dedicated overflow error for INT_MIN. Normalization via NEG/SBB/NEG yields0 for0 and1 for every tested nonzero sign/extreme value.

Cases cover input/raw field0,1,−1,INT_MAX,INT_MIN,12345678; setter reader tags0/3/6/9/12, getter writer tags3/6/9/12, frames0/7 and codec keys0/89ABCDEF.191 uses those reader forms with a global integer destination. Exact full prepared memory, ordered domain writes, helper operand order/progress, FS linkage, stack balance and nonvolatile registers match independent equations. No operand conversions/allocations are mocked on the executed paths.

The proof retains source hashes, complete native windows, prepared state cases and the catalog/native/OpenMaid metadata from the pinned inventory. Catalog names and OpenMaid claims supply comparison leads only; they do not name opaque native fields or establish completion. [Fresh site collection](scalar-transfer-sites-01/result.json) independently matches effective VFS hashes and records only numeric sites in the12 selected normal system scripts, retaining every sample absence. No protected scene text or game string contents are read.

**Verified:** complete opcode-specific field/order/normalization/ABS contracts under those scalar/prepared-address preconditions. **Strong inference:** matched setter/getter field pairs expose shared scalar state. **Unknown/deferred:** gameplay field purposes, current-frame lifecycle, alias/reentrancy, floating/string/vector/error dependencies, native invalid-address disposition, authored uses outside selected numeric samples, dispatcher and actual local implementation. This batch has no failed native projection run. Separate conditional-family failures are preserved below and do not promote their opcodes.

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_scalar_transfer_families.py" <new-run>` and `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_scalar_transfer_sites.py" <new-run>`.

## Conditional-family failures deferred at the user's request

[conditional-state-01](conditional-state-01/failure.txt) fails an independent memory equation at19C. The [original source snapshot](conditional-state-01/source.snapshot.py) remains unchanged; this failure is not repaired or promoted. The [collection attempt](conditional-state-pass-01/failure.txt) excludes19C and attempts to retain independent outcomes for the remaining families, but fails at result publication with `NameError: accepted_ops is not defined`. Its source and generated collector/interpreter are retained. No successful result is published for that attempt, and **none of those15 conditional-family opcodes is promoted on that basis**. Failures, expectations and unresolved semantics are reserved for the later pass; no retry until green or shared failure-metadata edit occurs.
