# MVRTN result channels and remaining-method frontier

[frontier-01](frontier-01/result.json) pins20 additional effective method bodies,2,389 indexed numeric instructions, exact branch closure and static draw/call/sort/result-write sites. [Inventory audit](audit_method_frontier.py) reads only indexed instructions and verifies each effective VFS hash. This is control metadata, not20 decoded behavior specifications. Methods61/71 use ENG_Patched bodies83/144 instructions; archived84/125-instruction bodies cannot establish their effective behavior.

[dispatch-02](dispatch-02/result.json), [dispatch audit](audit_result_dispatch.py): FIELD words53A8..53FA,17 instructions,21 fixtures. Every helper is an opaque identity mock, so action execution remains outside this proof.

| Incoming G4289 | FIELD helper | Independently pinned publishers |
|---|---|---|
| 4 | 5DC5 | Effective M071 literal result4 |
| 3 | 5894 | Effective M061 literal result3 |
| 2 | 579C | M051..054 literal result2 |
| Any other nonzero value | 54E2 if G5293A nonzero; otherwise55D9 | Movement family publishes1; arbitrary negative/other values take this fallback too |
| 0 | No action helper | All paths join post-action handling at53FB |

Thus MVRTN selects multiple action channels, not only movement. The caller tests exact4, then3, then2, then any nonzero. No result enum or displayed action label is inferred solely from these numerical channels. The [retry gate](ActionRetryGate.md) starts at the common53FB boundary; downstream helpers can affect that gate's inputs and remain unknown.

Verified static RNG shape: M006/007/016/019 each contain a variable-count destination draw followed by a bound100 ranking site. M051/052/054 contain two variable-count selection sites; M053/061/071 each contain one. M005/008..015/018 have bound100 sites. Static site counts do not establish dynamic reachability, candidate counts, caps or invalid-bound behavior. The complete M051/M053 proofs are documented separately.

Retained earlier strong inferences: M052 appeared to maintain a minimum current-resource0 target list, starting sentinel9999; M054 appeared to add rule-argument category/property filters. [Complete M052/M054 audits](ActionMethods052-054.md) now verify both bounded bodies. Other movement gates and method61/71 candidates remain unknown. No “uniform” choice is asserted: native rand moduloN can have modulo bias.

Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_method_frontier.py" frontier-02` and `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_result_dispatch.py" dispatch-03`, choosing new directories. [dispatch-01 failure](dispatch-01/failure.txt) retains the initial wrong logical ID3434; FIELD is4547, established by the index and prior pinned FIELD audits. The correction changes probe identity only, with no runtime effect.
