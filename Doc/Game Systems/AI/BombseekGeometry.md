# BOMBSEEK templates and area propagation

Verified full276-instruction BOMBSEEK4497,8400 bytes, effective SHA-256 `c242725b169e8b395055b15da4f1782232368d0ba8c94023a05d1817688ec82a`. Source is immutable `Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/BOMBSEEK.BIN`. Indexed body ends at word680. Only the70 explicitly addressed five-integer arrays are parsed after it: these are opcode64 numeric payloads, not decoded messages or strings. Exact OpenMaid method/field searches found no matching evidence.

[Source](audit_bombseek.py), [3,780-case result with all numeric template rows](bombseek-02/result.json). Reproduce from root: `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_bombseek.py" bombseek-03`, choosing a new directory. Full raw projection compares every global, all1,225 local geometry cells and FIFO events to an independent model. Fresh native16-site checks pin63/64 handlers427840..42792F against age.exe SHA `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`; earlier loader normalization and queue/fresh-local contracts are reused. No native gameplay/runtime execution.

## Template placement

Origin `(ox,oy)=G2A2D95/G2A2D96`, actor `(ax,ay)`, shape `G3A4B60[G3A10C7]`. Geometry is a fresh-zero35×35 local grid with coordinate padding5. For shape1/2, copy the5×5 template at local `(ox+3,oy+3)`; start-word offsets7E8/806. Other shapes outside3..5 leave it zero.

For shapes3..5 determine direction with signed wrapped sum/difference comparisons:

| Predicate | Direction | Local template origin |
|---|---|---|
| ox+oy < ax+ay and ox-oy < ax-ay | 2 | ox+1,oy+3 |
| ox+oy < ax+ay and difference comparison false | 3 | ox+3,oy+1 |
| Sum comparison false and ox-oy < ax-ay | 1 | ox+3,oy+5 |
| Both comparisons false | 4 | ox+5,oy+3 |

Template start=`680 + ((shape-3)*4+direction-1)*30`; each row is length5 followed by five signed integers (six words). The result records all14 matrices. Shape1 is a radius2 diamond with origin value0; shape2 has the same footprint with values shifted+1. Directional templates use authored values1..6. Exact displayed shape names remain unknown.

Opcode64 resolves destination first, reads source-offset operand2 **twice**, skips nonpositive length, and copies forward with native storage normalization. Opcode63 binds a pointer directly to the resolved operand2 address. The source offsets here are pure literals; repeated evaluation causes no fixture divergence.

## FIFO publication and gates

Clear all729 G534E9 cells. Assign the origin from the padded template, even when zero, reset queue0 and enqueue origin. Pop FIFO and try directions down,left,up,right. A neighbor is rejected when its53×53 edge-map G4FDE5 value is **zero**, its G534E9 cell is already nonzero, or its template value is <= the current cell's template value. For actor category1, also require the destination's G1EC65[stage*100+y] bitx. Origin seeding does not apply that stage gate.

Otherwise publish the neighbor's **template value** and enqueue it. This is increasing authored-value traversal, not a BFS-distance calculation or Manhattan-radius fill. The body reads current ATSEEK cell+1 into LA, but does not use that local to assign G534E9. Zero origins can remain zero while higher-valued neighbors publish. No revisit can restore an already nonzero area cell.

For action IDs791..796 inclusive, after propagation increment every nonzero area cell inside x=1..width/y=1..height, then force the original actor coordinate to1 even if outside the populated area. Finally G537F6/G537F7 receive the supplied origin. No direct RNG or child script occurs.

## Evidence boundaries and correction

3,780 cases cover shapes0..6, ordinary/special/outside action IDs, two origins, five actor positions including diagonal ties, closed/open/single-edge maps, categories0/1 and absent/full/checkerboard stage masks. Fixtures compare entire geometry/area grids and queue order. The successful special fixture uses791; endpoint796 is supported by exact native script comparisons and the independently tested target-publisher endpoint, not a separate propagation fixture.

[First failure](bombseek-01/failure.txt) retained a handwritten edge-gate inversion: its oracle treated zero edges as open, while the raw body returns when edge==0. Correcting the oracle produces the passing run without changing raw instructions or runtime. Invalid origin coordinates, overflowed placement, pointer bounds and other native failures are not covered.

[SETBOMBTARGET](BombTargetPublication.md) sorts using these template values. Its earlier generic distance terminology is therefore refined: the high16 key component is supplied authored area weight, not necessarily geometric distance. Whole M071/helper composition and FIELD result4 execution remain next dependencies.
