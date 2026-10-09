# Native codebook vector addition

## Contiguous and interleaved408–409

Static audit408 covers complete contiguous005513E0..005514F5 and interleaved00551690..00551831 adds:282 instructions/696 bytes. Nine direct calls comprise two packed-entry calls, three packet looks, three advances and one reversal. Dependencies reuse pinned407/404 proofs. The dimension1..8 jump table at005514F8 contains eight exact file targets; each resolves inside the audited contiguous span. Its private snapshot is rewritten to owned audited destinations and made read-only. Dimensions above8 use the generic loop.

Both are C stack interfaces. Contiguous arguments are book/output/packet/count. Interleaved adds book/channel pointers/offset/channels/packet/count. Book ABI and scalar tables retain407 guards. The fixtures deliberately supply guarded finite owned value tables and override dimensions; **original value-table construction is unproved**.

Contiguous code checks count after each entire decoded vector, so a nonmultiple count writes `ceil(count/dim)*dim` floats. Interleaved code starts at `floor(offset/channels)` with channel0 and compares against `floor((offset+count)/channels)` after completing each vector. Nonaligned offset does not initialize a matching channel remainder. A small request with equal divided start/end succeeds without consuming input. Both preserve earlier complete-vector writes on subsequent EOF and do not write the failed vector. These are native contracts, not adjusted modern semantics.

Domain: dimension1..16,count0..64,channels1..4,offset0..16; bounded407 scalar tables; packet storage0..64 with192 owned padded bytes. Full-vector overshoot is explicitly provisioned. Contiguous extent is at most75 floats for this domain. Interleaved maximum written index is conservatively below96;128 owned floats per channel suffice. Native code performs no pointer validation; the owned wrapper/fixtures establish the domain. Guarded arrays and complete cursor state are compared after each case.

Fresh `NativeVectors409Compared` passes **13824 contiguous and165888 interleaved cases twice**, **487378944 compared bytes per repeat**. Four books cover uneven/uniform/sparse/12-bit codes; eight dimensions cover switch cases and generic path; two explicit x87 precision profiles24/53 use nearest rounding and MXCSR1F80. Six requested counts include zero and nonmultiples; three patterns, four storage sizes and three alignments include EOF. Interleaving covers four channel counts and offsets0,1,16.

Every return, complete guarded output and guarded packet state matches pinned public Vorbis1.0. An additional independent flattened indexing/scatter implementation agrees on all cases, including partial EOF. It shares the public packed-entry helper: its independence covers vector indexing and write order, not Huffman decoding. Finite values include cancellation, large/small magnitudes and float-rounding boundaries. Inputs, book fields, scalar/value tables and guards remain unchanged; complete FXSAVE caller context is restored. Protected identities pass. No runtime failure occurred.

Initial static408 artifact preceded clarification of the conservative output bound; it was not used for execution. Superseding `NativeVectors408BoundedAudit` supplies the exact executed identity. Build409 uses pinned owned407 code by generated header; it never launches original PE entrypoint/imports/process/startup. Both owned hidden runs have60-second limits and error-dialog suppression.

Tier1 covers isolated vector arithmetic/EOF/index boundaries; Tier2 covers packet/book/value-table ABI and guarded ownership. No runtime/Assets/shared producer changed. No original setup, strided adds, stack helpers, full floor/residue/synthesis, PCM/audio/persistence/Unity/gameplay/C3 acceptance is established. All existing timing/save/RNG/input/audio/rendered gates remain open and unchanged.

Reference scope remains as documented in `NativeCodecCodebookEntry.md`: Readable Ogg inventory and OpenMaid routing cannot establish native vector arithmetic. Reproduce with fresh directories via `Audit-NativeVectors408.py`, `Build-NativeVectors409.ps1` and `Test-NativeVectors409.ps1`.

## Next dependency

Strided add00551150 uses two dynamic stack allocations, a cookie read/check and inline packed decoding. Its caller-visible semantics differ: it collects all entries before output addition; EOF can consume packet input while leaving output untouched. Recover aligned allocation/probe/security ownership before executing this branch. Then recover floor1 memo/application and residue synthesis using real owned packets; whole PCM remains unproved.
