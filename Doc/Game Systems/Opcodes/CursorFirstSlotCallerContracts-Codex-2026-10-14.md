# First-slot caller contracts

The installed first-cell targets `582B08→48D770` and `582B00→48D330` yield35 primary-matched instruction sites:14 main and21 cache, with no local unresolved edges. These are callable slots; their normal helper arguments/order are verified separately from object allocation domain or legal lifetime.

The main slot first passes the incoming receiver to48D430. Bit0 of its one stack argument then gates a call to556960 with the receiver itself as argument. The cache slot first reads its old receiver+4 pointer, installs582B00 at receiver+0, and forwards the old pointer to556960 only when nonzero. It clears receiver+4, then bit0 gates556960 with the receiver itself. Both locally return the receiver and haveRET4. The conditional receiver argument does not establish that every embedded receiver is individually heap-allocated.

[72 R2 caller fixtures](cursor-first-slot-callers-r2-codex-8b00b73b876841bda9b3c9c228c09947/result.json) cover24 main and48 cache cases:two receivers, six flags, two register profiles andnull/nonnull cache pointers. Surrounding guarded bytes, exact callback arguments/order andpre-RET stack/register outcomes match the oracle. [Independent source/oracle review](../ToolingIsolation/Reviews/codex-cursor-first-slot-callers-independent-77b58eb275904783b190ee6966d203f0/result.json) confirms the contract.

An initial reviewer incorrectly treated a memory store of582B00 as a replacement ofESI. The annotator andtwo-receiver fixtures distinguish `[ESI]` fromESI; the corrected review preserves the original mistake without publishing its fixed-base/free claim. The [R1 model failure](cursor-first-slot-callers-codex-842d56c80787481d80acbadf6fd6d628/failure.txt) also remains:its inherited narrow annotator lacked the byteTEST form forargument bit0. R2 admits only that exact primary-matched memory form. Neither correction changes old pinned sources/results.

Helper outcomes andmemory/nonvolatile preservation are supplied bridges withvolatileEAX clobbered. The model executes actual local prologue/body/epilogue throughpre-RET andchecksRET4 statically; its final hardware return-address/argument pop is bridged. Helper/free effects, post-release pointer validity, fullABI andcanonical ownership remain outside this caller-only test.

[35-site identity](cursor-first-slots-exact-export-codex-98591f815e8f4f2986db3e2a3682254a/result.json), [corrected numeric review](../ToolingIsolation/Reviews/codex-cursor-first-slots-contract-independent-2fa65655f3064b96b9c02cae5dad11af/result.json), [initial capacity boundary](CursorInitialCapacityAndFirstGrowth-Codex-2026-10-14.md).

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_cursor_first_slot_callers_r2.py'
```

No original, native, API, allocator, host orUnity execution occurred. No fields, processes orfiles were actually released. Restricted operations andquota-exhausted reviews were not revisited.
