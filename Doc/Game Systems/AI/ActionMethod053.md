# M053 maximum score across target/action pairs

Verified RTN_M053/44D1,111 instructions, effective SHA-256 `25104d380fb41dccf031894b4ea5fedace89e7b729f4a76606d6177e52a293b5`. [Audit](audit_m053.py), [method53-01](method53-01/result.json):1,296 full-body raw/independent-model fixtures. No external/helper calls occur. Signed truncating division and wrapped32-bit arithmetic reuse pinned native contracts; the one variable-bound draw uses explicit nonnegative123 modulo count, not live CRT.

The precheck is identical to [M051](ActionMethod051.md): some nonzero distance mask at1<=d<G5293C must exist. Scan active targets1..49, requiring capability39==0, category absent from compatibility mask, positive ATSEEK distance and signed-positive mask at that distance. **This body has no target-distance<=G5293C comparison.** The maximum is a precheck input, not an independently enforced target bound here. Authored upstream masks may impose their own bounds, which must be recovered rather than silently inserted.

Target capability29 nonzero restricts action enumeration to ordinal0; otherwise use G52C27. Each ordinal requires its distance-mask bit and a positive action coefficient. For action type `G3A1C80[id]==6`, use actor stat/vector column4 and target defense5; otherwise use columns2/3. Let coefficient be the shared G3B2A8C lookup. Compute:

`score = s32(trunc(s32(s32(actorStat[a] + G3ACC48[id*10+a]) * coefficient) / 100) - targetStat[b])`

Maintain best score initially0. Discard strictly smaller scores; a strictly larger score clears the retained list; an equal score appends. Thus zero-score pairs can succeed, while an all-negative set produces no candidates. There is no minimum1 clamp, unlike BTRTN's [B005](Ranking/BattleRoutineFamily.md). All retained maximum-score **pairs** are packed as `(target<<16)+actionID`; target order then action ordinal governs their list order. Duplicate action IDs/targets are not deduplicated.

Draw once with bound equal to the final pair count, including count1. Decode target using arithmetic shift16 and action using low16 bits; publish G538C3 and G60C4A[actor], increment usage and set result2. No candidates draw nothing and preserve those globals. Out-of-range action IDs can affect packed decoding; fixtures use bounded authored-like IDs and do not establish general validity.

Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_m053.py" method53-02`, using a new directory. Fixtures cover zero/negative scores, ties across targets/actions, type6 columns, beyond-precheck-radius candidates, cap29, coefficient rejection and overflow in attack/vector/multiplication. Target inactivity/category/capability39 gates are directly present in the complete raw body; this fixture set does not independently vary every gate. M052/M054, authored table initialization and full shared-stream caller order remain unresolved.
