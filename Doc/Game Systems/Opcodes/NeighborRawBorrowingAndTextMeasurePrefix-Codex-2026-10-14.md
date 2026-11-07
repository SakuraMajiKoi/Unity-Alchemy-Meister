# Raw literal borrowing and the neighbor consumer's text-measurement prefix

Two new prepared contracts strengthen the [0x089 caller finding](Neighbor089PreconsumerContract-Codex-2026-10-14.md), without establishing a cursor-constraint writer or a complete opcode.

`project_opcode089_raw_literal_join.py` passes **384 same-memory caller/reader fixtures** in `opcode089-raw-literal-join-codex-0178b789784741e7962a88a6c143ada1/result.json`. The actual `0x089` caller invokes the actual ordinary tag-2 branch of `418FF0` with selector 4, through an explicit CALL return token and normal RET4 transfer. The raw child shares the parent's byte memory; its decoded literal is neither copied into a new string object nor replaced by a fixed callback pointer. Before `44F490`, the second consumer argument points to **global scratch `5C8420`**, containing the reader's decoded DWORDs and terminator. Progress 9 and reader order 3/2/4/1 remain checked.

The independently authored equation checks all 1048 prepared scratch/metadata bytes, packet/source/switch table and sparse VM guards, entry-stack bytes and final argument permutation. `5C8410` is the first DWORD of this scratch snapshot and remains unchanged; `5C8414` and `5C8418` receive last-source and last-destination DWORD addresses. Synthetic byte families include an embedded NUL before the final DWORD terminator. No game text was inspected, decoded for viewing or rendered. Actual integer readers are still supplied bridges; child stack locals are writable and do not have a complete footprint equation. Real stream/bank/scratch producers, legal extent, invalidation, reentrancy and consumer retention remain unknown.

The separately reviewed `CodexNeighborConsumer44F490` collection, attempt `cf58971f483545659aacae7f4eb98c72`, completed with owned process count zero and unchanged pinned input/tool/research metadata. The strict verifier checks **111 primary sites**: 84 at the consumer and 27 repeated caller control sites. The consumer window has **three unresolved frontier edges and no return**. It is a bounded prefix, not a function end or complete helper. The fixed public imports identify `GetTextExtentPoint32A` and `GetTextMetricsA`; see the [public API provenance note](NeighborTextMeasurementApiProvenance-Codex-2026-10-14.md). This supports a text-measurement lead, not a complete drawing or owner classification.

`project_neighbor_consumer_guarded_preextent.py` separately passes **384 prepared consumer-prefix cases** in `neighbor-consumer-guarded-preextent-codex-0221eb18bc52424b935305fc0472eecf/result.json`. It stops before the first actual API call. The stack arguments are:

| Argument | Verified prepared prefix equation |
|---|---|
| HDC | DWORD from receiver offset `454` |
| String pointer | Second formal argument |
| Count | Offset of the first NUL byte, including zero for empty input |
| SIZE output | Entry ESP minus 96 |

At this boundary ESP equals entry ESP minus 124. The model checks the whole prepared 8208-byte receiver guard, source guard, 64 incoming stack bytes, supplied cookie global and import-cell words. The receiver guard is a **model extent**, not proof of native object size or initialized defaults. Owner/HDC, stack, cookie, input termination and register state are supplied. No API is called; no font, output metrics, BOOL result, DC epoch, rendering, later FPU/general conversion or failure behavior is inferred. The literal join and consumer-prefix suites are separate contracts, not one composed 384-case caller-to-API run.

The first one-case consumer probe failed because the cookie/global input `5C6750` was absent from its prepared memory. Its traceback is retained in `neighbor-consumer-preextent-observation-codex-dcb3a04733d445f484cb69b4ac18a7b6/failure.txt`, SHA-256 `6040febfb46ad0f36005e122e3cafd55262fa5d03f13c15ddca4b966d36a8981`. This is a model setup failure, not native failure or platform rejection. R2 explicitly supplies that global and the two import cells; the separate context-marker observation identifies the HDC read at offset 454. Prior versions and diagnostic artifacts remain immutable.

Source-only reviews: `/root/string_prefix_dispatch_review` checked the shared-memory/raw-pointer equation and 384-case product; `/root/vm_owner_window_profile_review` checked the consumer-prefix equation and separate 384-case product. Neither reviewer executed sources or inspected native exports/results/bytes. The first reviewer initially proposed a missing `5C8410` assertion, then retracted it after checking that `SCRATCH-16` already starts at that address; the complete image equation covers it. This review error did not change the test or published native claims. Root owns fixture execution and primary identity. Both models reuse pinned byte CPUs; independent source review is not independent native decoding.

Reproduce the two scoped checks:

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_opcode089_raw_literal_join.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_neighbor_consumer_guarded_preextent.py'
```

C-018's positive writer and canonical startup value remain unknown. This caller/consumer lead does not justify a guessed flag, default or bypass. `0x08A` still needs its string construction/cleanup, full ABI and helper contracts; retained zero authored calls are not irrelevance. The ordinary consumer prefix reaches existing held general conversion and an unresolved continuation; those dependencies remain open without following parked paths. All restricted operations and outputs, executable provenance, reporting, acquisition, exceptional arithmetic and exhausted investigations remain excluded. Continue other permitted native dependencies. No original game/API/host/FPU/error/protected payload operation, runtime build or acceptance promotion occurred.
