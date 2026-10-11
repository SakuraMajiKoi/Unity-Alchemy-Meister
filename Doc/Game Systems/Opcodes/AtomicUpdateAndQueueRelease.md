# Native atomic-update nesting and pending script release

Verified original handlers:1F4 at417C30..417C7C and1F5 at417C80..417CCA in pinned age.exe SHA-256 `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`. [Source](audit_atomic_queue_release.py), [atomic-queue-01 result](atomic-queue-01/result.json):37 fresh disassembled instructions,180 bounded native-instruction projections versus independent equations. Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_atomic_queue_release.py" atomic-queue-02`, using a fresh directory.

The audit parses PE imports and independently confirms IAT5743F0 is timeGetTime, then projects the complete handlers' register/memory/branch operations. It reuses the hashed [pending script queue proof](AppendAutorunQueue.md) for the dispatch target40F4D0. Existing native exports and dispatch census agree with these addresses; the Readable numeric ADDILL wrapper provides an authentic call site. OpenMaid atomic naming remains a comparison lead; the equations below come from native code. No executable, VM thread, callback or game process runs.

| VM-relative field | Verified role in these handlers |
|---|---|
|57FA0|active frame index|
|58014+frame*78|progress, set to1 by both handlers|
|635D8|nonzero active atomic-update flag; also gates pending queue consumer|
|635DC|signed nesting counter|
|55DF0|clock field replaced by current time on first begin|
|55DF4|receives previous55DF0 on first begin|
|73D60|nonzero suppresses pending queue dispatch at outer end|

1F4 sets frame progress1. If active635D8 is already nonzero, it increments635DC with32-bit wrap and returns, without reading time. Otherwise it sets635D8=1, calls timeGetTime, copies old55DF0 to55DF4 and publishes returned time to55DF0. **First begin does not reset635DC.** Its initial state must have independent provenance.

1F5 sets frame progress1 and checks635DC with signed comparison. If counter>0, decrement it and return, preserving active flag and clocks. Otherwise, if635D8==0, return. If active is nonzero, clear635D8; gate73D60!=0 then returns, while gate==0 tail-jumps to40F4D0. Clearing the active flag occurs even when that gate prevents dispatch. Both clocks remain unchanged at end.

The earlier queue proof establishes that40F4D0 returns while635D8 is nonzero. When released, it checks pending cursors, advances the read cursor before testing its value, and can load a queued positive child into frame37. These handlers establish queue suppression/release; they do not establish thread mutual exclusion, full queue draining or child completion. No fresh RNG or seed operation occurs directly in either handler; the imported clock and dispatched child remain separate timing/stream dependencies.

Fixtures cover active0/1/−1, nesting−1/0/1/2/INT_MAX, gate0/1 and clock0/INT_MAX/UINT_MAX, testing end alone and begin→end. Overflow is preserved: nesting INT_MAX increment wraps to INT_MIN, and signed end then takes the outer-release arm. This is an explicitly supplied invalid-or-edge state, not evidence that authored execution reaches it. No failed audit run occurred.

## Status and route implications

The five-instruction ADDILL wrapper is1F4→ADDILLSUB→CALCREVISE→1F5→RET. Therefore ordinary return from status application can expose a pending script dispatch after revised state has been computed. An existing outer atomic update instead makes this wrapper a nested begin/end and leaves release to the outer owner. Positive gate73D60 can also defer release.

The [status composition](../Combat/StatusGateAndApplication.md) intentionally excludes these hooks and revision. Its18 uninterrupted supplied-state sequences do not prove native route adjacency between stored-roll reads. Pending children can change numeric state/RNG before another CALCILL; their occurrence and completion must be recovered. This is a concrete route-order unknown, not permission to insert or omit a draw. Full interrupt scheduling, outer atomic owners, actual clock observations, pending script contents and shared CRT thread interleaving remain open.
