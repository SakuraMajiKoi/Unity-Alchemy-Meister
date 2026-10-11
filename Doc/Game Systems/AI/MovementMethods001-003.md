# MVRTN movement methods 1–3

Verified scope: complete numeric bodies of RTN_M001/002/003, selected by [MVRTN's ordered policy](MvrtnRulePolicy.md). The [audit](audit_m001_m003.py) and [methods-01 result](methods-01/result.json) cover 108 instructions and 398 fixtures. External movement preparation and context30 routing are identity mocks; this proves method control flow, not successful native movement.

| Method / logical ID | Effective SHA-256 | Archive offset | Instructions |
|---|---|---|---|
| M001 / 44BC | e376757dd21949bddfd13baadc9c1b354bbe326fba1a4db403e076f06ca6a24f | 4F66935F | 5 |
| M002 / 44BD | 0c85dcfbb8d7dab8328aa240818a292a41386af126bb1dec72d1fe491518c061 | 4F669427 | 46 |
| M003 / 44BE | 2d69e0d8143e01f3dcf937fee4c41edd1bb1c0b02a06fe003b03a4902439b564 | 4F6698CF | 57 |

Indexed Readable BIN bodies are matched to effective VFS before interpretation. All arithmetic wraps signed32; local frames start at native encoded zero, as established by [native initialization evidence](../Tables/FieldMeanings/SetenTemplateGrowth.md). Sorting reuses the pinned [native stable signed sort](../Opcodes/SortRankingContract.md), rather than executing x86 during these fixtures. Native opcode60 behavior remains subject to [route RNG evidence](../RNG/Routes/Order/Refill-and-Exchange-Order.md).

## Exact contracts

M001 increments `G62004[participant*50 + G14D09D]` and sets `G4289=1`. It selects no coordinate and draws no RNG. Calling it “wait” would require evidence from subsequent owners.

M002 calls context31 MVSEEK, then SETMVWORK. It enumerates interior coordinates in increasing y, then increasing x, inclusive `1..G4288` and `1..G4287`. Every nonzero `G51DD6[y*27+x]`, including a negative value, becomes a candidate and consumes one opcode60 bound100 draw. Its sort key is that roll; the secondary key remains fresh zero. Stable ascending sorting therefore tries low rolls first, preserving row-major order on ties. Zero candidates bypass sorting and destination writes.

M003 first requires bit0 of `G52C16[0]`; otherwise it returns without helper calls or draws. After the same two preparation calls, it scans participants1..49 ascending. A candidate requires active bit0, a category absent from `G5340A`, and nonzero work-grid value at its coordinates. Each qualifying participant consumes one bound100 draw. Overlapping coordinates are separate candidates. Its key is:

`s32(-s32(s32(workValue << 16) + roll))`

Secondary keys remain zero. Stable ascending sort keeps participant order on equal wrapped keys. For ordinary positive values without overflow this favors larger work scores and larger rolls; this description is invalid across signed overflow and NEG's INT_MIN edge. The wrapped expression is the contract.

Both ranked methods publish packed candidate x/y into `G2A2DE0/G2A2DE1`, call context30, then inspect `G520AF[currentY*27+currentX]`. A nonzero result, including negative, increments the current rule's usage count and sets `G4289=1`, ending retries. Otherwise the next candidate is tried. If all fail, the last destination remains published and the method does not increment usage or assign success. Routing can modify destination globals; the identity mock does not prove the requested and returned coordinates are equal.

M002 has four 625-cell local arrays; M003 has four 50-cell arrays. Neither audit establishes authored dimension limits or behavior after local-array overlap. Fixtures stay within capacities. No guard should be invented from an assumed 25×25 map.

## Reproduction and remaining boundaries

Run `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_m001_m003.py" methods-02` from the workspace, using a new result-directory name. The retained result includes effective identities, explicit inputs, draws, sorted indices and attempted coordinates. Tests cover ties, duplicate cells, empty lists, acceptance/failure, negative and overflowing keys, and wrapped usage counts. They compare a raw numeric projection with an independent equation model; they do not run the game or validate live CRT/service interactions.

The shared [work filter](MovementWorkFilter.md) is independently recovered. Complete MVSEEK traversal and context30 SETROUTE remain dependencies. Method1's destination semantics, authored dimensions, the remaining method family, usage-count reset cadence, and whole-route RNG order are unknown.
