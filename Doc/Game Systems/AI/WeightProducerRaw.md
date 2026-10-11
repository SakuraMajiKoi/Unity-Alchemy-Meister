# BTRTN: typed participant roles and weight production

This specification supersedes the BTRTN equation model in [SelectorAndWeightProducerFrontier](Ranking/SelectorAndWeightProducerFrontier.md) and its retained JSON. Primary review found two falsified assumptions: global operands `G538C2/G538C3` were treated as the literal row numbers342210/342211, and the first-participant branch was assumed to execute a default-weight assignment that it actually jumps over. The prior scan remains useful for raw anchors and alias candidates; its four weight projections do not establish the corrected producer semantics.

Effective BTRTN `0x3448` is3,264 bytes, SHA-256 `A2E47F3C6A41EE8C4ED2363BB4D8DA8B5311F99AFA72531BB69119D3A7DA3E4D`, matching the Readable archive candidate. The independent interpreter decodes raw typed operands and executes all41 instructions of words `0x40..0x13D`, stopping before family dispatch. It preserves signed32 wrap, pointer addresses and branch order; unspecified fixture memory fails instead of receiving a guessed zero.

Let actor `p=G2A9B89`, first participant `a=G538C2` and second participant `b=G538C3`. These are **values of three globals**, not literal IDs implied by the globals' addresses. The producer first zero-fills1,000 weights `G52C3A[0..999]` (word0x40). Then:

- If `p==a`, it sets local5 to `b` and jumps directly to0x7F. Both the flag22 lookup and the default100 assignment are skipped.
- Otherwise, it sets local5 to `a`, reads `G548C8[a*1000+22]`, and writes100 to `G52C50` if nonzero, otherwise `G52C4F`. These cells are entries22/21 of the freshly cleared weight bank.
- Using the selected local5 row, nonzero `G548C8[row*1000+29]` sets local2 to1; otherwise local2 receives `G52C27`.

The scan is `i=0..local2-1`, ascending. For each `i`, opcode0x13F tests bit `i` of `G52C16[G3B2BAC]`; a zero bit skips the candidate. The [native bit contract](../Opcodes/CheckBitContract.md) establishes index0..31, normalization and evaluation order. No policy for invalid bits or selector counts is invented.

For an enabled bit, candidate `id=G52C20[i]`. If `G3A5330[id] != 0`, column `c=wrap32(G3A5330[id]-1)`; otherwise `c=G2DEB98[G53C48[p*3+0]]`. The producer obtains coefficient index `k=G53D42[row*8+c]`, then writes `G52C3A[id]=G3B2A8C[k]`. Negative/zero weights remain signed and are later rejected by B001/B005's positive-weight eligibility gates. A repeated candidate ID can receive later writes; no deduplication occurs in this region. The coefficient table's initialized values and authored semantic name remain unknown.

The subsequent family call uses the address of local slot10 plus local2. Slots11..15 hold IDs0x44B6..0x44BA, so indices1..5 select B001..B005. CALCSCOPE's bounded list/count path can leave `G52C27` as6/7; branch reachability to out-of-table slots16/17 remains unknown. A producer fixture with count7 proves only scan behavior, not a valid or reachable family call. The caller's earlier nonzero status-slot6 bypass and the later routine branches are outside this projection.

Caller corrections follow from typed source operands as well: FIELD writes `G2A9B89=G538C2` or `G538C3`, not342210/342211; the selection script has analogous global-value operands. The preserved frontier's literal “numeric modes” cannot be used as actor IDs or faction evidence. Exact complete enemy-turn owner remains unresolved.

Reproduce: `python -B "Doc/Game Systems/AI/audit_weight_producer.py" NEW_RUN_NAME`. [producer-02/result.json](producer-02/result.json) retains96 raw/equation cases covering both participant roles, flag22/29 combinations, counts1/4/7, disabled/enabled masks and present/fallback column selection. Exact output writes and selected row/index are compared independently. [producer-01/result.json](producer-01/result.json) preserves the earlier same96-case result before the additional native zero-fill artifact pin. No native/game/managed runtime is executed.

Native0x6C evidence is pinned to handler0x427B10 with address-before-count evaluation and encoded-zero fill; [NativeOpcodeEvidence](../../NativeOpcodeEvidence.md#opcode-0x6c-integer-block-zero-fill) records the initializer establishing encoded zero. Arithmetic/lookup handlers and fresh0x13F evidence support the bounded interpreter. The selected Readable indexes/effective identities and OpenMaid comparison are recorded in the preceding frontier; no external names or game-guide rules are imported.
