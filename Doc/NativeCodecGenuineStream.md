# Genuine encoded decoder stream467

## Boundary and result

`NativeGenuineStream467GranuleBuild` and `NativeGenuineStream467BaselineCompared` prove **eight fixture/profile streams, 336 decoded book constructions, 540 audio packets, 1056 floor memo preflights, 84224 emitted frames and 47747064 compared bytes per run**, twice on the same identified x86 binary. Four immutable synthetic384 Ogg files run under nearest24/53, math0/policy0/conversion1. These are explicit profiles, not a recovered live audio-thread choice.

Native465 info/comment/identification/setup dispatch consumes all three encoded headers. Native464 shared initialization constructs MDCT, windows, decoded books, floor1/residue looks, PCM and backend owners. Native467 block initialization binds that actual DSP. Each stream retains its block and scratch arena across every packet: native packet reader, floor/residue/mapping inverse, MDCT/window, synthesis, overlap, PCM publication/read, then actual block/DSP/setup/comment cleanup. No public-created graph, prototype block or prepared double buffer is transplanted into native execution. Public Ogg demux is fixture preparation only; independent public parsing provides safety bounds without supplying native owners.

Whole interleaved float PCM matches independently initialized public1.0 byte for byte, and matches the separately pinned historical423 output. Stereo16384 frames: 24-bit hash `A3902E56B7DF7AF5C58698760E1E272D4C2262FD0759ED77DCC33A8DA9FF83C6`, 53-bit `B03EBF01333BA42950C05C78ADA455B46C3E7340551E81E466BCB29582B33C78`. Mono4672 frames: both profiles `258EE2ACF7DA25ECE5597B7FA0D73E694F71D4B46C82784052E298A34D8F93F9`.

## Native block lifetime

Raw PE/Capstone versus frozen Ghidra/public census: **70 instructions, eight direct calls, five internal branches** for native5474A0 init and5475D0 clear. Decode init clears112 bytes, binds vd, and allocates no encoding state. Clear requires a nonnull block, calls native547560 ripcord, frees localstore/internal if present, clears112 bytes and returns0. Encoding-only writer/calloc callbacks trap; its native -9999 seed is relocated to a hash-pinned private read-only snapshot and remains unexecuted.

Native floor memo allocation uses native5474F0. Persistent allocator journals retain allocation/reallocation/free order, widths, logical identities and exact lifetime, with canaries. Physical release is deferred by the fixture journal; native logical retirement is checked independently. Increasing retained journal capacity from128 to4096 changes fixture bookkeeping only; request, payload and native arena-chain bounds remain unchanged. Every scratch allocation is logically dead after actual block clear. Caller DSP root survives populated cleanup; all native children retire once in proven order.

## Comparison scope and safety

Current full normalized112-byte block, reader state, arena counters, PCM array/channel address provenance, complete current synthesized channels, full normalized112-byte DSP and2048-sample overlap buffers are compared. Arena event order, capacity/lifetime and retained-chain topology are compared. Inaccessible retired payload and untyped historical scratch bytes are excluded, including stale pointer slots whose typed lifetime ended; no pointer-pattern normalization is used. This does not claim all historical heap bytes equal.

PCM return-pointer malloc contents remain unknown until positive native publication. Before that, only their allocation identity is used; undefined public bytes are never read. After publication, actual relative channel offsets are compared. Pending PCM rejects second overlap and excess consumption with−131 and no native DSP mutation. Complete metadata/granule sequence and emitted counts use an independent integer model. Safety preflight uses a separate actual-native-initialized arena with real floor memos and clears it without transplanting state.

## Retained failure

First `NativeGenuineStream467Compared` reached stream end and failed an erroneous universal emitted-count equals final-granule assertion. Failed main, bridge, preparer, binary, process and logs are retained; failure registry `d75e4682f3615913cde0cb49`. This reintroduced an assertion already rejected in423, and is an oracle regression, not a newly discovered native behavior. Silence first anchors granule4096 at EOF without trimming earlier untracked padding, emitting4672 frames. Corrected assertion independently checks actual final native/public granule against packet metadata while the emitted count model remains separate. Strengthened runner checks all eight PCM hashes and total84224 frames against frozen423. Native output and shipping goldens were not changed.

## Limits and next work

Publication initially rejected a stale source pin from the pre-correction423 build before writing any manifest/report. Failure registry `fcc0c1ea72e7998684144a2e`, rejection retained. Reviewed publication uses the accepted final423 build identity and verifies its transitive owned source pins; neither stale source identity nor historical run freshness is assumed.

Tier1 block lifecycle and Tier2 encoded headers/shared graph→persistent synthesis/overlap/PCM→retirement are proved for these fixtures. Native page/sync/resource ownership, live decoder flags/FPU context, final integer conversion and physical audio integration remain separate. Floor0, malformed arbitrary packets/setup, encoding, allocator failure and fullbooks reuse are excluded. Original files, protected saves and Shipping179 remain unchanged. No managed or Unity source changed; production factory stays off. **C3 OPEN; C4 gated.**

Next: compose genuine initialization with actual native integer decode/resource protocol, then an owned portable decoder and canonical audio owner. Live Unity, save/replay/timing/performance and native user comparison remain binding.
