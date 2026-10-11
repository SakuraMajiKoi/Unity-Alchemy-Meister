# Context30 SETROUTE backtracking

Verified effective resource453E is loose patched SETROUTE, 2476 bytes, SHA-256 `a5489d2ade61bead00871855e62a8cbb928a17a877e5f11c78b33e9bd0c10139`. Its Readable counterpart is ENG_Patched, 88 instructions. The archived 2300-byte/82-instruction body is not the effective behavior oracle. SYSTEM4 word510 has preload tuple `(6,0,453E,0,30)`. [Audit source](audit_setroute.py) and [route-01 result](route-01/result.json) retain the VFS identities and 6,480 raw/independent-model fixtures.

## State and selection

SETROUTE clears all729 `G520AF` route cells and seeds the requested destination with its `G51AFD` step value. Actor coordinates come from `G538C2`'s `G60CE0/G60D12` entries. It does not modify destination globals `G2A2DE0/G2A2DE1`, actor coordinates, step grid, remaining-resource grid or compatibility mask. No opcode60 or external/context call occurs in this body.

Until the selected point reaches the actor, scan directions1..4 in the authored order `(0,1),(-1,0),(0,-1),(1,0)`. Each iteration freezes the current point, initializes best remaining resource to zero, and evaluates all four neighbors from that same point. A predecessor qualifies only when:

1. Its intervening doubled-coordinate width53 edge value is signed positive **or** actor capability3 equals1.
2. Its `G51AFD` value equals wrapped `currentStep+1`.
3. Its `G52388` remaining resource is signed greater than the current best.
4. Signed `(G508DE[neighbor] & G5340A) > 0`, **or** the neighbor is exactly the actor's origin.

On qualification, replace the selected neighbor and best resource. Strict comparison makes equal-resource ties retain the first direction. Zero and negative resources never beat the initial zero. The origin bypasses the compatibility test, but not the edge, step or positive-resource gates. Capability3 value2 does not bypass a blocked edge.

After all directions, if no neighbor was selected, clear the **entire** route field and finish. Otherwise write `route[predecessor]=s32(route[current]+1)` and repeat. A valid step sequence can cross INT_MAX→INT_MIN because equality and increments wrap. The tests retain such cases; arbitrary cyclic/corrupt grids are not proved terminating.

At completion, if the actor-origin route cell is nonzero, publish:

`G5293A = s32(G52388[origin] - G52388[requestedDestination])`

Otherwise publish zero. This scalar is a remaining-resource difference; naming it SP cost requires the resource owner to be established. Destination equal to origin leaves the initial seed in place; if its step is zero, the origin is still zero. Negative route values remain nonzero and are accepted by [M002/M003](MovementMethods001-003.md)'s subsequent check.

## Proof limits and reproduction

Run `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_setroute.py" route-02`, with a new output directory. Inputs vary destination, step bases including0/negative/INT_MIN, positive/nonpositive resources, positive/zero/negative edges, capability3 values0/1/2, masks, and direction-sensitive resource values. Every global is compared, including all729 route outputs and unchanged destinations. The independent model records selected direction histories; the raw projection records global writes. Native signed/wrapped arithmetic, conditional branches, row addressing and zero fill reuse pinned opcode contracts; fixtures do not execute original machine code. OpenMaid's memory-collection source is recorded as comparison evidence only.

The complete MVSEEK producer still needs recovery to establish authored valid gradients and resource domains. M002/M003's routing identity mock remains retained and explicitly limited; this separate full-body audit closes SETROUTE's destination-mutation question but does not retroactively turn their old fixtures into composed executions. Whole-route timing, shared native RNG and remaining movement methods remain open.
