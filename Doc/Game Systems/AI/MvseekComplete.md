# Complete context31 MVSEEK traversal

Verified logical453F: 217 numeric instructions, SHA-256 `82732289f54e34771addd2eb2b182b5c980e3dab1ba0a1ec5c1dccc6d5cd8281`. SYSTEM4 word515 preloads `(6,0,453F,0,31)`. [Audit](audit_mvseek_full.py), [movement-01 result](movement-01/result.json): 672 raw/FIFO-model cases, complete comparison of three729-cell output grids, copied2809-cell local map, queue contents and queue operation order. Native zero/copy/address/arithmetic/bit/queue contracts reuse earlier pinned investigations, including [empty dequeue](../Opcodes/QueueEmptyValue.md), [ATSEEK's SAR proof](AtseekDistanceField.md) and [edge relaxation](../Combat/Terrain/MovementRelaxation.md). This is numeric research, not original gameplay execution.

## Preparation

Mode `G2A2D97==0` assigns actor coordinates to `G2A2D95/G2A2D96`, seeds steps with wrapped actor stat8+1 and resource with wrapped current resource2+1. Any nonzero mode preserves the supplied origin and seeds both with9999.

Copy the full53×53 `G4FDE5` map into a local frame. Only mode2 scans active participants1..49 and zeros their doubled-coordinate endpoints when their category bit is absent from `G5340A`. Separately, actor capability1 nonzero scans entries1..49, zeroing endpoints whose `G2A2D63` bit1 is set and `G1404AA==31`; coordinates come from `G140446/G140478`. Global map contents remain unchanged. These table entries have numeric predicates; naming their object type is unresolved.

Clear step `G51AFD`, remaining-resource `G52388` and incoming-cell-cost `G52661`, each729 cells. Validate origin before seeding or resetting queue0. Invalid origin leaves all grids zero, preserves the prior queue, and still resets mode to0. Valid origin seeds step/resource, leaves its cost atzero, resets queue0 and enqueues packed `(x<<16)+y`.

## Cell validity and cost

Land ID is the copied endpoint at `(2*y)*53+2*x`. Cost is1 when bitwise OR of actor capabilities1/3 is nonzero; otherwise `G2A35B1[landID]`. Multiply cost by3 with signed32 wrap when `G537F8==0`, actor category==1 and `G4FDD7>G4FDD2`.

Reject a non-origin cell if cost is nonzero and wrapped incoming resource−cost<=0. Costzero bypasses this resource rejection. Origin also bypasses it. Then require nonzero class `G2A3561[landID]`.

Class3 requires the stage bit at `G1EC65[stage*100+y]`, unless actor category==1 and capability4 is nonzero. Other classes: if first required-capability index `G2A35D9[id*2]` is nonzero, at least one of the two indexed actor capabilities must be nonzero. The second index can be0 and is still read. This differs from [FIELD terrain-mask](FieldCellMasks/TerrainMask.md)'s equality-to1 predicate. It must not be normalized to the display-mask rule.

## FIFO traversal and publication

Dequeue a cell and reread its current step/resource. Only when **both are signed greater than1** scan directions1..4 `(0,1),(-1,0),(0,-1),(1,0)`. Capability3==0 requires the intervening copied map edge to be **nonzero**; negative edges pass. Any nonzero capability3 bypasses this check. Validate the target as above.

The exact wrapped acceptance rule is:

`s32((oldTargetResource << 16) + oldTargetSteps) <= s32(int(newResource < 16) + sourceSteps - 1)`

where `newResource=s32(sourceResource-cost)`. This is the recovered expression, including the boolean on the right; it is not a conventional packed resource comparison. On acceptance publish target steps=`sourceSteps-1`, target resource=`newResource`, target cost=`cost`. **Publication precedes enqueue eligibility.** Enqueue only when mode>0 or signed `(G508DE[target] & G5340A)>0`. Thus an accepted cell can be visible in output but never propagate further. Negative mode uses9999 seeds but does not enable unconditional enqueuing.

Queue exhaustion's native empty value is the incoming context address; status gates decoding so that value is unused here. On all exits set mode0. No RNG is drawn by this script.

## Confidence, counterexamples and reproduction

Fixtures use bounded explicit3×3 maps and cover modes0/1/2/−1, participant/object removal, negative/zero/positive edges, capability3 value2, class3 stage exceptions, two-index capability requirements, tripled cost, zero cost, resource gates and non-enqueued publications. Authored map sizes, invalid coordinates and cyclic/overflow queues are unknown. Full source coverage is not whole-input coverage or native execution.

Run `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_mvseek_full.py" movement-02`, using a new directory. Under ordinary positive resource values, the visited target's packed left side usually prevents replacement; FIFO first discovery can matter even with differing terrain costs. No optimal-path guarantee is established. [SETROUTE](SetrouteBacktracking.md) has stricter signed-positive edges and capability3==1, creating real numeric counterexamples to assuming the producer and backtracker share identical passability.
