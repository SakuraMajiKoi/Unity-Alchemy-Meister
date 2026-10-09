# Native residue inverse

## Static boundary416

Complete read-only audit identifies shared00553990..00553B6E, type0 wrapper00553B70..00553BC6, type1 wrapper00553E20..00553E76, and type2 fragments005540F0..00554165 /00554170..0055425A: **383 instructions /1,006 bytes**. Nine direct calls, two embedded callback pointers, one indirect call and one absolute cookie operand are enumerated. No original residue instructions have executed at this boundary.

Shared path calls aligned stack allocator0055CA90, block arena005474F0, mapped book00551120 and cookie checker00556EAE. Type0/1 wrappers call the shared path and pass00551150/005513E0 as their vector callback. Only that validated callback may reach indirect call00553B02 at stack argument+24. Type2 calls arena005474F0, mapped book00551120 and interleaved vector00551690. Book407, vector409, strided/stack/cookie411, arena413 and floor1 inverse415 are pinned dependencies; their isolated scope remains binding.

Residue look fields: info0, parts4, stages8, fullbooks12, phrasebook16, partbooks20, partvals24, decodemap28. Info begins with begin0/end4/grouping8/partitions12/groupbook16; secondstages starts20. The native reads have no self-validating layout or bounds. Public-owned setup can supply a bounded oracle fixture but does not prove native setup constructors/live values.

Two distinct quantities must remain separate: local partition count is floor((end−begin)/grouping); **look.partvals** is decodemap's row count, constructed by public code from parts^phrasebook.dim. A decoded original phrasebook entry indexes decodemap without a length check. It must fit that row count, regardless of how few partitions the packet decodes. Each selected row contains phrasebook.dim class indices; each class must fit parts and its stagebook pointer rows.

Before execution, require positive grouping and phrasebook dimension, nonnegative bounded begin/end span, bounded quotient/ceil-word/byte/offset arithmetic, guarded flags/channel pointers, stages0..8, classes<parts≤64, and complete guarded phrasebook/map/stagebook/value graphs. Owned output extents must cover whole-vector overshoot. Type1 finishes a vector even if grouping is not divisible by book dimension; type0 writes dimension*floor(grouping/dimension) and leaves the remainder. Type2 starts/ends through integer division by channels then finishes complete vectors. These are recovered409/411 contracts, not permission to write beyond owned buffers.

Type0/1 compact active channel pointers in place before the shared call. No active channels means return0 without arena/decode work. Type2 does not compact and **allocates its word array before testing whether any channel is nonzero**. Retain that allocation even for an all-silent call. Phrasebook EOF, null map or vector EOF returns0 with prior output/cursor/allocation mutations retained; no rollback or inferred success.

Shared channel stack allocation and strided callback stack arrays require owned committed writable pages, pinned exact allocator/probe/cookie helpers and the same read-only cookie file snapshot. Native live cookie initialization remains unknown. Vector409's switch table already has independent snapshot/rebased target evidence; reuse by exact pin rather than export text alone. All numeric work needs explicit24/53 controls and complete caller restore.

Read-only independent review supplied dependency/edge-case inventory; primary corrected its ambiguity between local partition count and look.partvals. Review agreement does not establish execution. First416 auditor failed at a cookie schema lookup (`snapshot` instead of retained `cookie`); failed source/diagnostic retained, corrected audit passes before execution.

Tier1 static proof only: complete instruction spans, branch closure and call/read/embedded-pointer inventory. Tier2 native/public graph and vector/arena ownership comparisons remain pending. Managed/Unity/production/PCM/audio/persistence/gameplay performance/C3 remain open. Readable/OpenMaid reference scope is unchanged from earlier codec inventory; no new script/opcode semantics claimed.

## Next dependency

Build guarded public-owned residue look/map/stagebook fixtures and compare native inverse state, output, cursor, channel compaction and allocations on owned packet data, including EOF and silent flags. Native setup construction and whole PCM remain separate subsequent gates.
