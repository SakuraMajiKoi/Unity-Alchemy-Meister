# Native floor1 memo and application

## Boundary414–415

Audit414 identifies the complete floor1 inverse1 body at00555CA0..00555E58 and00555E60..00555F38, and inverse2 at00555F40..0055609B: **337 instructions, 1,006 bytes, eleven direct calls, five indexed LUT operands**. The gap between inverse1 fragments remains trapped. Whole original executable and each span are hashed before private RX publication. Original executable entry, imports, setup constructors and original CRT are never executed.

Dependencies reuse pinned isolated packet404, book407, arena413 and floor401 contracts. Direct calls redirect to private packet read/ilog, mapped book entry, arena allocation and floor point/line. The null-memo memset redirects to an owned callback validating exact output pointer, zero value and half-block byte count. Five inverse2 LUT operands redirect to floor401's private read-only256-float file snapshot. This establishes file bytes, not original live initialization.

Native graph reads block.vd64 → DSP.vi4 → info.codec_setup28 → setup.fullbooks2848; book stride44. Blocksizes are the owned fixture's256/2048. Floor look offsets are sorted0, forward260, reverse520, high780, low1032, posts1284, n1288, quant_q1292 and vi1296. Public sizeof/offsetof accessors verify these rather than synthesizing a native allocation size.

Inverse1 reads presence, allocates posts*4 when present, reads two endpoints, decodes partition cascades/subbooks and unwraps predictions using preceding bracketing neighbors. Presence failure or failed book decode returns null; allocated memo and advanced packet cursor remain observable. **Endpoint reads are not checked for EOF.** A nonnull memo therefore does not establish safe application. Inverse2 clears the selected half-block on null memo; otherwise it walks sorted unflagged posts, applies lines and multiplies the remaining tail through the LUT. It does not clip malformed coordinates or heights.

## Owned setup and guards

Four existing owned384 Ogg files exercise stereo signal and silence, encoded under24/53 precision. Signal files both hash3CFE38E2EB5E69628E0C2A1F1771E077428EAF56999454E6F63EF474B4F55917 (17,695 bytes); silence files both hash28A6523A1800BDB716BB75BA5E064B86F0E684DF90234F46A2A1789A7121412A (3,961 bytes). Identity is checked against the retained384 reports and exact files. Each is decoded for this boundary under explicit24/53, nearest, MXCSR1F80 with full caller FXSAVE restoration.

Pinned public Vorbis1.0 header/decode initialization produces setup/books/looks. Those bytes are copied into guarded immutable owners, with pointer fields redirected to guarded copies. Original public owners remain alive until all comparisons finish. This is **public-owned initialization**, not native setup recovery. Standalone public block.c retains ordinary lifecycle ownership; separately extracted, renamed allocator/ripcord definitions use the controlled arena callbacks. Floor1 is included once through its wrapper; standalone floor1.c is excluded. Public codebook is likewise included once through its existing wrapper.

Before native entry, validate partitions0..31, classes0..15, dimensions1..8, subbits0..3, posts2..65 exactly2+sum dimensions, multiplier1..4, quantization/LUT extent, distinct sorted positions0..1024, permutation/reverse maps, preceding neighbors and strict coordinate bracketing. Selected books must be nonempty. Expanded book wrapper bounds are used_entries1..4096, entries≤8192, firsttable width5..8 and code lengths1..32, with full sorted codeword/index/direct-hint/fallback-interval validation. These are explicit415 wrapper bounds;407's seven-book fixture matrix alone did not establish real packet coverage.

Ogg parsing and packet prefixes use public-owned code: packet type, mode, window flags, channel submap and floor ID. The full-storage floor cursor supplies the next channel's start. Truncated variants independently reuse that start, with declared storage0/1/2/3/7; they never seed later channels. Physical input owns512 bytes of zero padding and boundary guards. Declared storage may include owned padding when the packet is shorter than a variant; those cases are labelled fixture behavior, not additional authored packet bytes. Posts≤65 and partitions≤31 bound floor bit operations independently of old404's small scalar wrapper. All buffers/configuration/book tables remain byte-identical after calls.

Separate native/public arena owners compare complete normalized guarded block state, memo return offset/identity, allocation callbacks/order/lifetime and all payload bytes. Memo extents are checked before reading. Application requires null memo or valid endpoints/unflagged heights within quant_q, products0..255 and every post within selected half-block. Complete1024-float output plus canaries and return values compare; unchanged memo/block state is checked again.

## Results and limits

`NativeFloorInverse415EndpointCompared` passes twice: **6,368 inverse1 cases; 6,352 inverse2 applications; 29,490,112 compared bytes per repeat**. This includes540 audio packet visits across the eight fixture/precision combinations and6,336 packet-derived channel/storage cases. Present memos1,308; absent5,060. Counts describe fixture visits, not distinct encoded files or gameplay systems.

Thirty-two separately labelled two-endpoint format cases prove unchecked endpoint EOF. The explicit synthetic configuration has no partitions, multiplier1 and endpoint128. Presence byte1 with declared storage1/2 returns nonnull memo containing endpoint−1; independent bit/EOF expectations confirm those values. **Sixteen unsafe applications are rejected without changing the memo or cursor.** Storage0 returns absent; storage3 supplies valid zero endpoints. These synthetic cases do not replace actual packet/setup coverage.

Retained initial static414 failure concerned fragment-body matching, before execution. Initial415 build failedC1075 because the public-function extractor skipped an opening brace already included in its ripcord marker and returned only the nested while body. Failed generator/oracle/log/generated definition are retained. Corrected scanner and recovered exact public WORD_ALIGN preprocessor definition compile in fresh directories; no stale binary ran. Initial packet-only passing evidence remains historical and does not substitute for the final endpoint-edge build.

Tier1 proves bounded floor state/memo/application/EOF edges. Tier2 crosses packet, mapped-book, arena, point/line and setup graph interfaces; both native and public owners are checked. The corrected build receives the full applicable isolated matrix twice with exact source/build/toolchain/dependency pins. Source-only independent review found no concrete unsafe access for pinned fixtures; review agreement is not execution evidence. No managed/Unity/runtime source or shipping binary changed.

Native setup construction, residue, whole native PCM, live codec initialization, physical audio, versioned persistence, Unity integration, gameplay frame budget and C3 acceptance remain open. Readable/OpenMaid's earlier Ogg inventory/routing findings are reused only within their recorded scope in NativeCodecCodebookEntry; they provide no new floor semantic proof. Production factory stays off.

Reproduce through Audit-NativeFloorInverse414.py, Build-NativeFloorInverse415.ps1 and Test-NativeFloorInverse415.ps1 into fresh artifact directories. Each oracle process is hidden, error-dialog suppressed and bounded to60 seconds. Protected saves/reference sources remain unchanged.

## Next dependency

Recover residue inverse and class/cascade ownership using the same owned packet/setup provenance and verified book/vector/arena leaves. Then recover original setup contracts and whole-codec PCM before canonical audio/runtime integration.
