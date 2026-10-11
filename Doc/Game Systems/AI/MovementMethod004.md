# M004 point-directed movement and arrival counts

Verified all106 instructions of RTN_M004/44BF, effective SHA-256 `97994477d0439d4c68c09636edf125c8ff55c45ad2551d0cc7ac2c4bdcb478a0`. [method4-01](method4-01/result.json) and [audit](audit_m004.py) compare432 composed raw/model fixtures, including complete numeric [MVSEEK](MvseekComplete.md), [SETMVWORK](MovementWorkFilter.md) and [effective SETROUTE](SetrouteBacktracking.md). Fresh locals, stable sorting and wrapped signed operations reuse pinned native contracts. Rolls are scripted; no game or runtime executes.

Rule argument `G16573E[rule*50+entry]` selects a point-table index. Its primary coordinates are `G140446/G140478[index]`. If the actor is already there, increment `G62004[actor*50+entry]`. Then set `G4289=1` only if the **incremented signed count is strictly below** rule cap `G1A27CE[rule*50+entry]`; otherwise return without assigning success. The same arrival path is used for alternate coordinates `G14050E/G140540[index]` when point flags `G2A2D63[index]&2` equal2 and point type `G1404AA[index]==6`.

These internal count semantics differ from [MVRTN's entry eligibility](MvrtnRulePolicy.md): the caller checks a positive cap against the incoming count; M004's arrival check compares its incremented count even when cap<=0. Wrapped increment can make an INT_MAX count become negative and pass the signed comparison. No cap behavior should be invented from a generic action-count model.

Away from either qualifying arrival point:

1. Publish primary point as origin and mode1; call context31 MVSEEK, creating a goal-directed9999-seeded gradient.
2. If the actor's resulting step cell is zero, return immediately.
3. Call SETMVWORK, retaining the filtered goal gradient in `G51DD6`.
4. Call context31 again. The first call reset mode0, so this recomputes `G51AFD` from the actor's normal step/resource limits. It does not refresh the retained work grid.
5. Enumerate interior cells row-major, requiring **both** retained work and fresh actor-step values signed positive. Each candidate draws bound100 and receives key `s32(-s32((work<<16)+roll))`, secondary fresh zero.
6. Stable ascending sort, then attempt context30 routes. First nonzero destination route cell sets `G4289=1`. Ordinary route success **does not increment usage** in this method; arrival is its count owner. All failures retain the last attempted destination and current count.

M004's candidate gate uses signed positive values, unlike M002/M003's nonzero gates. Its ranking uses the retained goal gradient, not the newly computed actor-step value. No inferred target name or displayed object type is required to specify this behavior.

Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_m004.py" method4-02`, using a new directory. Fixtures cover primary/alternate arrival, point type0/6, count overflow, caps0/1/2, inaccessible goal, helper call order, movement-edge capability mismatch and filtered cells. Invalid point indices, authored dimensions, out-of-capacity local arrays, actual rule-table initialization and live native RNG remain unknown. M004 retains625-cell candidate arrays; bounded fixtures do not establish safety for larger authored extents.
