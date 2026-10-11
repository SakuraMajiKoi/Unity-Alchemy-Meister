# Policy and movement methods share one draw cursor

[audit_policy_movement_stream.py](audit_policy_movement_stream.py) joins all112 numeric MVRTN instructions to full M001/M002/M003 bodies and numerical MVSEEK, SETMVWORK and SETROUTE. [policy-stream-02](policy-stream-02/result.json) passes5400 fixtures, including60 with a policy draw after an earlier method draw. All global state, exact ordered draws, method invocations, route attempts and service counts agree with an independently composed policy/method equation model. Helpers reuse previously verified independent models; this is not a second independent derivation of every helper.

Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_policy_movement_stream.py" policy-stream-NN`, fresh suffix. [Current four-source VFS check](policy-sources-01/result.json), using [identity collector](audit_policy_effective_sources.py), verifies MVRTN4482 and M001..00344BC..44BE against their recorded hashes without extraction. Each raw decoder checks the corresponding immutable Readable BIN hash; retained helper proofs/source identities are pinned in the result. Native signed arithmetic, fresh local frames, stable sort and RNG operand contracts are reused.

One scripted cursor serves policy and method opcode60 calls. It is never reset on child entry. Eligible entries draw before the strict probability test; rejected probabilities keep that consumed draw. Invoked methods then consume all candidate draws before sorting/routes. When a method returns result0, the next policy entry continues at the resulting cursor position, after caller clock/service processing. Success stops the policy list; its final fallback result1 remains distinct from successful method usage increments.

A decisive fixture has method sequence3,2,1, threshold50, eligibility bit1, retained target coefficient5 and movement variant3. Variant3 has blocked edges and capability3=2: MVSEEK accepts the nonzero capability, while SETROUTE requires exactly1 to cross those edges. The trace is:

| Order | Owner | Bound | Scripted result | Consequence |
|---|---|---|---|---|
|0|Entry0 policy|100|0|Invoke M003|
|1|Entry0 M003|100|99|Rank target(3,2); route fails|
|2|Entry1 policy|100|10|Invoke M002 because10<50|
|3 onward|Entry1 M002|100|5,99,0,50,1,10,10,5,99|Rank all nine candidates before routes; eventually actor-coordinate route succeeds|

Separately resetting each method stream, or advancing policy independently, would give the second policy roll99 in this fixture and reject M002. The exact result sequence is synthetic; the **consumer order** is the verified contract. No native seed/uniformity claim follows.

Fixtures vary terminating/unmapped/repeated method sequences, movement/occupancy/blocked-edge variants, action eligibility, coefficients, probability thresholds0/50/100, stream offsets, required flags, usage caps and INT_MAX usage wrapping. CALCSCOPE3447 and ATSEEK context29 remain explicit mocks; services20C are opaque and clock steps are synthetic51. They cannot prove route-wide native CRT interleaving, action methods, authored reachability, callbacks, growth, combat or buffer refill cadence. Native graphics/services/threads can add draws outside this modeled scope.

The earlier [3240-case run](policy-stream-01/result.json) remains retained with its [source snapshot](policy-stream-01/audit_snapshot.py). It passed but had **no** later-policy-after-method-draw fixture. Variant3/13 expansion and an explicit nonzero continuation-coverage assertion produced02. Neither attempt failed; the first run's narrower coverage is preserved rather than promoted.
