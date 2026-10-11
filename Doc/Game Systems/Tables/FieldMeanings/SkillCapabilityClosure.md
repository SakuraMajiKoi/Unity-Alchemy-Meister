# CALCREVISE skill ranges and capability closure

Verified numerical block `3D4..5C9` (stop exclusive):73 instructions,3,840 synthetic states, full global memory and ordered FIFO/write equality against an independent graph model. [Audit](audit_skill_closure.py), [result and samples](skill-closure-01/result.json). Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/Tables/FieldMeanings/audit_skill_closure.py" skill-closure-02`, choosing an unused directory. No original process or game runtime runs.

CALCREVISE343D effective VFS and immutable Readable bytes agree at SHA256 `e8ddee4b02ee021ab4d69813dd3aacc239a7472509b5b892511bbc9b2067f662`. Readable Docs runtime/database indexes supply field leads. The audit checks fresh native arithmetic/index/branch evidence and pins the earlier FIFO/empty-value proofs. Native132/133/134 addresses are41F820/41F910/42A4C0; queue0 reset replaces prior contents. Native134 writes status0 and an opaque context-address value when empty; that value is supplied explicitly in the model and never consumed after the status0 branch. Fresh child-local zero initialization is the native03 loader contract; this block's local group-winner array depends on it. The owned projector assumes this already-established initialization, not arbitrary entry scratch. Existing OpenMaid call-script tests mention CALCREVISE but do not establish these fields; its semantic names remain hypotheses.

| Global integer base | Index | Verified role |
|---|---|---|
|2A9B89|scalar|participant p|
|546A2|p*11+slot|eleven direct skill IDs|
|548C8|p*1000+skill|capability flag; clear only first300 cells|
|637A6 /637D8|p|minimum / maximum range accumulators at block entry|
|3A1C80|skill|type; first seven slots widen range only for5..8|
|3A3BC0 /3A3FA8|skill|encoded range values, decoded by signed wrapped minus1 here|
|3A1898|skill|nonzero exclusion-group selector|
|3A2450|skill|signed priority, strictly greater replaces group winner|
|3A2838|skill*5+link slot|five ordered linked skill IDs|

At3E4 clear capability IDs0..299, preserving300..999 and any neighboring memory. At3E9 reset FIFO0. Visit direct slots0..10 ascending. Zero skill is skipped. A nonzero skill in slot0..6 with type5..8 can lower minimum to `wrap(minEncoded−1)` and raise maximum to `wrap(maxEncoded−1)`. There is no zero-encoded equipment fallback in this block: encoded0 yields−1; INT_MIN yields INT_MAX. Every nonzero direct skill is enqueued regardless of type, slot or existing capability flag. Duplicates are preserved.

Dequeue in FIFO order. For group0, enable the capability immediately. For a nonzero group, read its prior winner from fresh local integers at `12+group`, initially0. Reject the skill unless its signed priority is strictly greater than the priority of that prior skill. Thus the first grouped skill compares against **skill0's priority**, whose authored initialization remains a separate dependency. Equal priority keeps the earlier winner and does not expand the rejected skill's links. On acceptance, clear only the prior winner's capability, store the new winner and enable the new skill.

Then inspect five links ascending. Both `link>0` and the capability value at that link are evaluated; the capability read occurs even for zero or negative links. Enqueue a positive link only when its current flag equals0. There is no pending-entry deduplication and no dequeue-time flag check for ungrouped skills. An already queued duplicate may therefore enable and expand the same ungrouped skill again. A nonzero retained capability beyond299 suppresses linked admission, while a directly seeded skill bypasses that admission test.

Group replacement does not retract capabilities granted by the previous winner's links. Synthetic group1 skills1→3 and2→4 leave both3 and4 active after2 replaces1. Linked skills do not widen range: only the earlier direct-slot scan does. A skill rejected by grouping may still have widened range during that scan.

Verified fixtures cover empty queues, duplicates, competing groups, strict ties, negative/extreme priorities, mutual/self links, nonpositive links, IDs301, stale banks, reversed seed order, type boundaries4/5/8/9 and encoded-range boundaries. Maximum observed execution1,020 instructions; this is a bounded numerical test, not native performance. Strong inference: on a finite valid graph with immutable tables, each group's accepted priority increases strictly, so replacement events are finite; after the last replacement, link flags become monotone. This suggests termination but is not a proof of valid index bounds, allocations, queue failures or table mutation during execution.

Unknown: field labels, allocation bounds, group0/skill0 initialization, complete authored links/defaults, runtime table mutations, aliasing for malformed group indices, and full CALCARM/equipment→closure→status composition. The preceding range initialization at39E uses stored equipment slot0, a separate dependency. The following [status modifier and clamp block](RevisionFields.md) remains independently verified.

No audit failure occurred. Two shell searches failed before evidence inspection: a nonnumeric Select-Object count and an invalid Windows rg filename glob. Corrected bounded numeric searches supplied the evidence; neither failure changes the equations.
