# FIELD joins movement and range fields into cell-selection flags

Verified numeric behavior: FIELD's preparation region calls CALCSCOPE for the first paired participant at3691. When `(G428A & 0xF00)==0` and `(G53C16[G538C2] & 0x50001)==1`, words3AC3..3AE6 mark its coordinate with bit0 in the local cell grid, then call retained context31 (MVSEEK) at3AEB and context29 (ATSEEK) at3AEE. Earlier participant/record loops sit between CALCSCOPE and these context calls; no atomic adjacency or unchanged callee state is implied. This is a verified earlier producer sequence for the later [paired BTRTN caller](../FieldBattleRoutineCallOrder.md).

Effective FIELD `0x4547`:214,932-byte patch, SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`,8,563 indexed instructions. The Readable index and effective VFS are checked before numeric decoding. Offsets below are body words, file byte=`0x3C+4*word`. The local cell bank is `L40CD[y*27+x]`; it is distinct from global occupancy, terrain and movement grids.

The independent raw interpreter covers the complete one-cell region3B2B..3DB6, starting with supplied loop coordinates and previous mask. Let `f` be the local mask, `step=G51AFD[y*27+x]` from MVSEEK and `d=G5293D[y*27+x]` from ATSEEK. It sets the following bits; existing bits are retained:

| Output bit | Exact gate |
|---|---|
|1| `step>0`, `(f & 0x70000)!=0x30000`, and either `(f & 0x70100)!=0x70100` or the candidate test below succeeds |
|2| `d>0`, bit8 present, `G52C16[d]>0`, and `(f & 0x70000)==0x70000` |
|3| `d>0`, bit8 present, `G52C28[d]>0`, and `(f & 0xF0000)==0xB0000` |
|6| `d>0`, bit8 present, bit12 of G428A set, `G534D6[d]>0`, and bitG534E8 of that bank cell set |

All comparisons against0 are **signed**, including the masks' positive gates. A bank mask with bit31 set can fail this gate despite other set bits. No friendly/enemy/heal/action display label is asserted for outputs2/3/6 until the downstream operation owners are established. They are separate distance-dependent eligibility masks. [CALCSCOPE](../ScopeRadiusOrigin.md) publishes the range bounds and initial candidate0 bit; full later bank/count producers remain partially unresolved.

The restricted bit1 arm requires `G52C16[0]>0` and scans candidate ordinal `i=0..G52C27-1` ascending. A clear bit`i` in that mask skips the candidate. Its ID is `G52C20[i]`. A zero `G3B0AC8[id*2+0]` succeeds immediately. Otherwise scan participant action entries `j=0..6` in `G546A2[G538C2*11+j]`; success requires an entry equal to the candidate ID **and** bit`j` set in `G2A3237[y*27+x]`. The bit index is the participant's entry ordinal, not the action ID. On success, bit1 is set and the candidate loop is forced to its exit. The first qualifying candidate wins this permission test; it does not publish a chosen combat action here. A present action with a bit for another entry fails. Unreachable/out-of-range candidate ordinals are not assigned guessed bit-query behavior.

Reproduce: `python -B "Doc/Game Systems/AI/FieldCellMasks/audit_cell_masks.py" NEW_RUN_NAME`. [masks-02/result.json](masks-02/result.json) retains92 decoded instructions and926 raw/equation fixtures, exact candidate visits and cell writes. Fixtures cover positive/zero movement and distance, relevant high/low flags, negative mask values, auxiliary mode/masks, skipped candidate ordinals, exact/mismatched participant-entry bits, and later candidates succeeding after earlier failure. The audit asserts the preceding CALCSCOPE/context call tuples and seven preparation-gate tuples from the same raw FIELD source. Global state is compared unchanged; supplied local inputs and table values are synthetic, not native snapshots. No external contexts/callees are executed by this one-cell projection. [masks-01/result.json](masks-01/result.json) preserves the earlier run before those additional static gate assertions.

Native pointer, signed comparison, bit and branch contracts reuse preceding pinned audits. [TerrainMask](TerrainMask.md) adds fresh opcode136 verification. Readable indexes, effective VFS and OpenMaid's previously recorded lifecycle/bit-map comparison are consulted; OpenMaid labels are not treated as Kamidori action/category meanings. This work changes only owned research files and has no native/game/player execution or protected-content access.

Unknown: complete participants/record mask publication, subsequent per-participant clearing of bits1/2, final cell-menu/action dispatch, canonical turn/AI ownership, and full native route RNG order. The selected region has no opcode60 or external call, but that does not establish an RNG-free entire FIELD route.
