# Owned-packet residue verification417

Complete native audit416 is retained in NativeCodecResidueInverse. Oracle417 executes only those private hash-verified RX spans, with gaps trapped, direct calls relocated to pinned book407/arena413/vector409/strided411 helpers, embedded type0/1 callback pointers relocated to those same private entries, and the cookie operand redirected to strided411's exact read-only file snapshot. Shared aligned-stack/cookie helpers and the strided callback use the same snapshot; original live cookie initialization is not established.

## Setup and interface ownership

The four owned384 signal/silence files and their encoded24/53 provenance remain unchanged. Public header/decode setup initialization and public floor/residue look construction run under explicit24/53 nearest contexts, MXCSR1F80. Full caller FXSAVE restores each operation. Public lifecycle retains ordinary block.c; public res0.c is included once through an owned wrapper with only its block arena calls redirected. The new wrapper exposes actual sizeof/offsetof and borrowed fields; no native allocation size is invented.

Scalar book guards from415 are reused unchanged. Additional value-table owners copy finite public-owned floats with bounded dimension/product. Guarded copies of book/setup/info/DSP pointers preserve lifetime through each call; original public source owners remain alive. Residue info, look, per-class stage rows, decodemap rows and their pointer arrays are separately guarded and immutable. Every reachable mapped original phrasebook entry must fit **look.partvals**, not the local number of partitions being decoded.

Before native execution, begin/end satisfy0≤begin≤end≤2048, grouping1..64, phrase dimension1..16, parts1..64, stages0..8, decodemap power≤4096, word allocation≤4096 bytes. Selected stagebooks have guarded values and dimension1..16. Each copied stage row has length **highest set bit+1**, using right shifts of the mask; this is not population count. Native stage lookup occurs only for a set mask bit, which must fit that row. Class indices, book IDs and all pointer extents are checked before calls.

Output owners contain2×2080 samples plus canaries. This covers end≤2048 and the native whole-vector overshoot≤15 for supported dimensions. Type2's interleaved offsets through2048 use the audited private entry directly;409's small scalar wrapper limit≤16 is not invoked or silently widened. This417 domain and actual packet comparisons provide additional bounded coverage without claiming all possible Vorbis configurations. Owned committed stack checks cover channel pointer alloca and strided word/entry arrays; channel count0..2 and grouping≤64 keep those allocations within the verified reserve.

## Packet provenance and fixture distinctions

Public Ogg parsing verifies the exact owned file hashes. Mode/block/window/submap prefixes are parsed from owned bytes. Native/public floor1 inverse comparisons establish the post-floor cursor before residue cases. Input owns512 bytes of padding; cursors and full input bytes remain guarded. Per-case declared storage is full/0/1/2/3/7; short variants independently start at the verified cursor. A short packet's declared storage may include owned padding, explicitly fixture behavior.

Each packet's public-authored residue graph is exercised through **all three backends**, channel counts0/1/2 and all corresponding nonzero flag masks. Nonauthored backend/flag/channel combinations are labelled fixtures. They prove inverse interface behavior on this bounded graph; they do not establish mapping dispatch, coupling propagation or whole decoded PCM. Residue output begins at explicitly synthetic zero, not guessed native live state.

Native/public comparisons cover complete normalized guarded block and arena state/payload/callback order, returns, packet cursor, channel-pointer compaction and full output. Independently computed compaction order checks active prefix and retained tail. Silent cases additionally require unchanged cursor/output; type0/1 allocate nothing, while type2 makes its word allocation before silence handling. EOF returns0 and preserves prior mutations, with no repair/rewind/rollback. Flags and all setup/input guards remain unchanged.

## Result

Fresh `NativeResidue417Build` compiles once, then `NativeResidue417Compared` passes twice:

- **22,680 cases each** for type0, type1 and type2;68,040 residue cases per repeat.
- **9,720 silent cases per type**, including zero channels.
- **1,056 floor-prefix comparisons** and540 audio packet visits across four files×two decode profiles.
- **1,191,553,248 compared bytes per repeat**; reports identical, protected sources/saves unchanged.

These are fixture visits and comparison bytes, not distinct game sounds, production throughput or gameplay FPS. Hidden probes have60-second limits and error-dialog suppression. Original process/CRT is not launched. No failed417 build or runtime run occurred. Prior416 schema failure remains retained; prior415 failures remain separate.

Independent source review initially reported two risks based on misreading the source: population count rather than highest-bit row length, and invoking the narrow vector wrapper rather than the relocated raw entry. Primary rejected both against exact source and explicit417 bounds. Such review claims are not execution evidence or proven defects. Native/public runs supply the verification above.

Tier1 covers residue state/output/EOF/silence/compaction edges. Tier2 crosses packet/floor prefix, mapped book, stage/vector, arena, stack and cookie interfaces. The exact corrected source/build and pinned dependencies receive the complete applicable isolated matrix twice. No managed/Unity/Assets/shipping changes; full runtime, physical audio, frame-budget, save/replay and manual C3 gates remain binding.

Native setup construction, mapping/coupling/window/MDCT composition, full native PCM/live initialization, audio lifecycle/persistence and Unity integration remain open. Production factory stays off; C3 remains open and C4 gated. Earlier Readable/OpenMaid codec inventory/routing findings retain their limited scope, not semantic proof.

Reproduce with Build-NativeResidue417.ps1 and Test-NativeResidue417.ps1 in fresh directories. Next: native mapping inverse composition on these same owned graphs and audited leaves, before whole-codec PCM.
