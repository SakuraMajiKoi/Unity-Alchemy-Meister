# M013 cell-mask goals and M015 distance-limited object goals

Verified effective archives: M013 ID44C8,123 instructions,SHA-256 `b3c278290a6f739190fc19ccfc0edd4234f8a2338452bc17ac107f821a2f6c73`; M015 ID44CA,116 instructions,SHA-256 `74d44f740d849f02e59d31646b5a1bc8349a420748be48594d9d9e9b9905f35d`. Source/index/frontier pins, effective VFS and all composed helper prerequisites are retained. [M013](audit_m013.py) / [method13-01](method13-01/result.json) passes576 complete numerical fixtures; [M015](audit_m015.py) / [method15-01](method15-01/result.json) passes2,880. Reproduce with fresh `method13-NN` or `method15-NN` arguments. No failed invocations or native/runtime execution. All globals, helper order, sorts, draws and attempts are compared to independent equations; helpers use complete verified numeric bodies.

## M013: deterministic cell goal, randomized approach

Rule argument G16573E[row*50+entry] selects a mask. Nonzero value is a bit index, applied to fresh zero local storage; zero selects mask15 then clears actor category bit. A nonzero argument does **not** clear actor category. Fixture selector31 preserves signed bit31. Native invalid-bit errors and categories outside0..3 are not exercised.

At actor coordinate, if G508DE[cell]&mask is nonzero, return immediately. Otherwise run actor-origin MVSEEK mode1, then SETMVWORK. Scan interior row-major cells with positive work and nonzero G508DE[cell]&mask. Their first-sort key is `wrap(-(work<<16))`; the low-word local roll is fresh0, and **this stage has no opcode60**. Stable ascending sort selects the first cell, retaining row-major ties. G508DE bit provenance is separately recovered in [cell masks](FieldCellMasks/CellSelection.md); no genre-based flee/approach label is assigned to this predicate.

Use selected cell as mode1 goal, require actor gradient nonzero, SETMVWORK, then mode0 actor movement. Positive work/actor-step intersections now consume bound100 each, row-major, with signed wrapped negated `(work<<16)+roll` keys. All draws precede all SETROUTE attempts. First successful route increments usage with wrap and publishes result1. Thus there are two separate sorts, only the second randomized; first-destination selection is deterministic.

Fixtures cover default/specific/bit31 masks, actor categories0..3, no/one/tied/actor-overlapping cell masks, three map variants and usage overflow. Complete policy/RNG joins, invalid cells/indices and authored rule labels remain open.

## M015: object gate followed by inclusive gradient difference

Object eligibility and fifty-slot stable sort match the separately verified [M008](MovementMethod008.md): flag bit1, type1..4, stage owner differs from actor category, keys negative actor gradient at primary coordinates, no positive-gradient target gate, all50 slots sorted. No object-choice draw; unused slot0 remains possible when admitted gradients are zero.

After sorting and reading the selected primary coordinates, calculate `distance=wrap(actorGradientAtActor-actorGradientAtGoal)` from the initial actor-origin mode1 search. Continue only if distance<=rule argument G16573E[row*50+entry]. This is an inclusive signed gradient difference, not an independently computed geometric distance. The method does not try the next sorted object if this selected one fails the threshold. Unreachable zero gradients and unused slot0 still participate in this arithmetic before later goal validation.

Passing paths use ordinary mode1 goal→SETMVWORK→mode0 actor intersection ranking with one bound100 per admitted row-major cell, stable wrapped signed keys and SETROUTE attempts. First successful route sets result1, **without** incrementing usage. Fixtures extend M008's720 cases with thresholds−1/0/2/9999, verifying selected-goal rejection and fallback behavior. Authentic object labels, maximum-distance interpretation under all map conditions, rank overflow and full FIELD/native CRT interleaving remain unresolved.
