# FIELD resource tick: base, capability, status and clamping

Verified numerical windows from effective FIELD4547, SHA-256 `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4`. [audit_phase_resources.py](audit_phase_resources.py) reuses the pinned [scope source census](../AI/ScopeStateOrigins.md), decodes all8,563 indexed tuples, checks the referenced integer array and fresh native64 evidence, then compares three separate raw windows against independent equations. [phase-resources-01](phase-resources-01/result.json) passes124 fixtures. Reproduce with a fresh `phase-resources-NN` argument; no original process or runtime code is executed.

All additions are signed32 wrapped; divisions truncate toward zero. Numerical resource indices0/1/2 are retained without new displayed-stat claims. Participant p is localL2F86.

## Base and capability terms:951C..9605

Opcode64 at951C copies three explicitly referenced integers `(0,0,1)` from length wordCFC4 into local delta vector L534B..L534D. If participant flag8 is set, clear it and keep that base. Otherwise increase resource2 delta by1, giving `(0,0,2)` before other terms. This is not a universal resource2 regeneration rate: the flag branch, later objects/status effects and final clamps matter.

For each nonzero capability below, add `max(1, trunc(maximum/10))` to its resource delta:

| Resource | Capability G548C8[p*1000+id] | Maximum G54062[p*14+column] |
|---:|---:|---:|
|0|35|10|
|1|24|11|
|2|25|12|

Fixtures cover the two flag8 paths, all eight capability combinations, negative and sub-ten maxima, positive values and signed extrema. The ordered tests are raw, including capability nonzero rather than equality1.

## Object/terrain terms: static evidence only

The intervening9615..9708 loop scans map objects1..49 with flag1 set and primary coordinates equal to the participant. It invokes local helper8A2D with object type, then requires G2A2DDD==0. For each resource j, read G2A4002[objectType*3+j]. Add that value if it is nonnegative **or** object's stage owner G43655[stage*50+objectID] differs from participant category G60CAE[p]. Negative same-category effects are skipped; nonnegative terms apply independently of ownership. Multiple overlapping objects accumulate in ascending ID order with wrap.

This branch equation is directly reviewed raw evidence, not part of the124 executed fixtures. Helper8A2D eligibility, authored object types/effects and complete terrain lifecycle remain unknown. Do not assume an object is healing/poison terrain from its signs or genre conventions. The existing [status tick](Modifiers/Lifecycle/FIELD-status-tick-contract.md) retains its own narrower numerical proof and boundaries.

## Status terms:9738..9797

For each nonzero status intensity D=G60D44[p*30+s], the caller adds one term per resource j from `G3B28CA[s*15 + wrap(3*(D-1)+j)]` to the local delta vector. Thus the width15 status row contains five three-resource level groups for ordinary D1..5. The audit verifies separate one-slot executions for s5/17 and levels1..5, positive/negative and overflowing contributions. It does not assume bounds checking for negative or oversized intensities.

The caller then handles status countdown G61320[p*30+s]; positive countdowns decrement, and incoming1 invokes ADDILL343C with value−5. That previously recovered [expiry contract](Modifiers/Lifecycle/FIELD-status-tick-contract.md) remains separate. ADDILL/CALCREVISE can change maxima or later status cells before final resource publication; this audit does not mock them into a complete phase simulation.

## Publication:980D..98C8

For each j=0..2, first write `v=wrap(current[p,j]+delta[j])`. If v>=maximum[p,j], write maximum and skip the minimum check. Otherwise if v<minimum[j], write minimum. The authored minimum array from INIT2 is `(1,0,0)`.

The ordering matters for malformed/inverted bounds: maximum takes priority. With resource0 maximum0 and updated v>=0, the result stays0 even though minimum[0] is1. A generic host clamp that silently reorders bounds would change this behavior. Fixtures cover normal/zero/negative maxima, extrema and wrapped resource additions, comparing every global cell.

These windows have no direct opcode60. Object eligibility and expiry children can add opaque effects; full phase/helper invocation cadence and global CRT interleaving are not proved. FIELD helper94A8 scans active participant IDs1..49 and is called at5378 before the enemy policy gate, but this static caller order is not a complete turn trace. Native/user gameplay acceptance is outside this investigation.
