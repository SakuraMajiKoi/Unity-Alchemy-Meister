# FIELD category-group mask and participant cell tags

Verified: FIELD's helper3397..3400 rebuilds the five-category compatibility mask G5340A. A later participant pass3694..3801 ORs bits17/18/19 into the local27-wide cell mask. This establishes the inputs used by [cell-selection flags](CellSelection.md), with faction/action display labels still unresolved.

Effective FIELD:214,932-byte patch, SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`,8,563 indexed instructions. The Readable candidate and pinned VFS agree. All offsets below are body words; no original strings/assets are inspected.

The group helper first writes G5340A=0. For each category `c=0..4`, it sets bit`c` when `c==G4FDCB`, or when `G14042C[c]>0` and `G14042C[c]==G14042C[G4FDCB]`. Strict positivity excludes zero/negative group values from linking different categories. The current category always receives its own bit within this domain. This is the same numerical group relation used by [adjacent support](../../Combat/Terrain/AdjacentSupport.md), but the source here is the current FIELD category G4FDCB rather than the support actor's category. No equivalence between those inputs is assumed.

The later pass visits participant IDs1..49 ascending. Only `(G53C16[i] & 0x40001)==1` qualifies. Bit0 must be present and bit18 absent; unrelated higher bits do not suppress participation. It reads X/Y from G60CE0/G60D12 and modifies `L40CD[y*27+x]`:

| Bit | Meaning supported by this publisher |
|---|---|
|17| a participant passing that flag gate occupies this coordinate |
|18| at least one such participant's category bit is absent from G5340A |
|19| at least one such participant passes the resource/action condition below |

For `(G428A & 0x200)!=0`, bit19 requires participant category1 and either `G4FDCA!=201` or status intensity `G60D44[i*30+27]==0`. It bypasses the resource and secondary-action-list conditions. Action201 plus a nonzero status27 suppresses this tag; category other than1 also fails it.

For bit9 of G428A clear, bit19 instead requires `G545DA[i*3+0] < G54062[i*14+10]` (signed current-resource0 below its cap) **or** at least one entry of `G52C32[0..G52C39-1]` whose category `G3A1C80[action]==8`. The comparison is strict; equality is insufficient. A category8 secondary action makes even a resource-full participant receive bit19 on this arm. The resource/action combination supports a recoverable targeting condition; assigning every category8 action a healing label would exceed this evidence.

Multiple qualifying participants at the same coordinate accumulate tags. There is no winner selection in this pass: one compatible participant and one incompatible participant can together set bit18, and a different participant can supply bit19. This differs from both a point-occupancy ID bank and a first/last-winner scan. Flags are not cleared per participant or per coordinate here.

Reproduce: `python -B "Doc/Game Systems/AI/FieldCellMasks/audit_participant_tags.py" NEW_RUN_NAME`. [participants-01/result.json](participants-01/result.json) retains72 raw instructions,12 group-mask cases and1,730 participant-tag cases with ordered writes. Fixtures cover zero/positive/shared/negative groups; categories0/1/4; active, excluded and unrelated high flags; both mode arms; action200/201; status27; resource equality/deficiency; secondary category0/7/8; compatibility masks and overlapping participants. Mask0 and some supplied combinations are sensitivity fixtures, not established initialized states. Full global state is compared; only the group helper is allowed to change G5340A. Missing memory raises rather than receiving a default.

Native pointer/bit/branch/32-bit contracts reuse preceding pinned audits. Readable indexes and effective VFS are checked. OpenMaid's previously recorded bit/lifecycle comparison is corroboration, not a source of faction names. No native/game/player execution, protected content, runtime/test edit or shared planning/progress change occurs. The selected numeric regions have no opcode60 or external call; this is not a claim about transitive native helper RNG or the complete route.

Unknown: category/group initialization and mutations, the exact mode/action/status names, complete secondary-list producer and coordinate-overlap reachability. The results establish cell tags; they do not independently identify enemy-turn ownership.
