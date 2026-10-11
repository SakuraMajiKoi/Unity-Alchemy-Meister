# Terrain and map-bit inputs to FIELD's local cell mask

Verified: FIELD words344C..3686 derive terrain-related local flags before CALCSCOPE/MVSEEK/ATSEEK and the [cell-selection calculation](CellSelection.md). This gives numeric meanings to several mask inputs without inventing terrain names. The global land tables are independently linked in [LandMovementFields](../../Combat/Terrain/LandMovementFields.md).

Effective FIELD identity is the214,932-byte patch, SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`, matching the Readable candidate. Let `id=G4FDE5[(2*y)*53+2*x]`, `class=G2A3561[id]`, `p=G538C2`, and `allowed` be bit`x` of `G1EC65[G378B*100+y]`. The local cell bank uses width27; the terrain-ID grid uses width53 and doubled coordinates.

Class0 returns before all remaining flags. For any nonzero class:

| Bit | Verified publisher |
|---|---|
|16| always set: endpoint land classification is nonzero |
|8| set when the current cell's stage-map bit is1 |
|9| when own map bit is0 and class is1/2, set if any of four adjacent endpoints has nonzero classification and map bit1 |
|10| set when bit1 of `G508DE[y*27+x]` is1 |
|21| class/capability rule below |

The bit9 scan uses the authored direction order1..4 and returns after the first qualifying adjacent endpoint. It does **not** read the intervening edge here, unlike ATSEEK traversal. An adjacent nonzero classification without its stage bit, or a stage bit on a class0 endpoint, is insufficient. Own map bit1 sets bit8 and bypasses this scan. These flags are retained separately; this block does not turn adjacency into bit8.

For class3, bit21 is set exactly when own map bit is0 and either participant category `G60CAE[p]!=1` or participant capability `G548C8[p*1000+4]==0`. Capability value2 therefore protects category1 in this arm, just as value1 does; other categories do not receive that exception. Human class/capability names remain unknown.

For other nonzero classes, read `G2A35D9[id*2+0]`. Zero skips the bit21 rule. A nonzero first entry sets bit21, then scans both entries0/1 as indices into `G548C8[p*1000+index]`. The first value **equal to1** clears bit21 and forces loop exit. Value2 does not clear it. Thus the two-entry table is a list of capability indices with an entry0 gate, not a pair of boolean capabilities. The second entry is still queried when its index is0 if the first entry was nonzero; no sentinel convention is assumed for that second entry.

Reproduce: `python -B "Doc/Game Systems/AI/FieldCellMasks/audit_terrain_mask.py" NEW_RUN_NAME`. [terrain-02/result.json](terrain-02/result.json) retains81 raw instructions and4,800 independently calculated fixtures. Cases vary class0..4 (class4 is a sensitivity input), own map bit, category0/1, capability values0/1/2, requirement entry0, four neighbor scenarios and cell tag bit1. Preexisting signed-high and bit6 flags are supplied and preserved; global inputs are compared unchanged. Coordinates3/4, IDs and table values are test inputs, not authored defaults. [terrain-01/result.json](terrain-01/result.json) preserves the prior run before explicit dispatch identity was added.

The audit independently verifies native opcode136 against the pinned dispatch CSV and executable: handler42A5D0 reads bit operand2 first, rejects unsigned indices above31 before reading operand1, then applies `value & ~(1<<bit)` and writes operand1. Twelve fresh PE sites cover its read/shift/NOT/AND/write and error-helper branch through42A63F. Native error ABI and arbitrary invalid-pointer effects remain outside this projection. Existing opcode135/13F contracts and integer/pointer semantics are reused by identity.

Readable indexes and effective VFS establish the numeric source. OpenMaid's bit-map uses historical handler labels from another revision; its bit-clear formula is corroboration, while the fresh Kamidori dispatch/address is authoritative. No string/CG/voice content, original process, runtime source, tests or shared planning/progress files are touched.

Unknown: authored human terrain labels, activation/initialization of capability flags, full stage-map/tag producers, malformed coordinates/indices and which downstream actions consume bits9/10/21. These inputs help explain selection masks; they do not by themselves establish movement passability or enemy targeting.
