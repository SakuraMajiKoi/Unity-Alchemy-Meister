# FIELD → CALCSCOPE/BTRTN decision-owner frontier

## Result

The FIELD eligibility block previously projected is not followed by an enemy action or target scorer on its direct path. Its matching branches return immediately; the no-match route proceeds to map/presentation calls. A separate FIELD path at words 36128–36185 does invoke BTRTN and CALCSCOPE, but it is not control-flow reachable from the eligibility block. The call sequence and BTRTN's unresolved dynamic call provide a concrete next frontier; current evidence does not identify a candidate action-score comparison or tie rule.

This audit follows those separate numeric call sites to test the hypothesis that they resolve FIELD selection. It does not assign meanings to numeric globals or imports the OpenMaid labels. The operands below are kept numeric except for names present in the Readable file/call indexes.

## Pinned inputs

| Input | Indexed ID / source | Effective source SHA-256 | Readable match |
|---|---|---|---|
| FIELD | `0x4547`, `Ported Game/Original Game/patch/FIELD.BIN` | `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4` | `ENG_Patched/patch/FIELD.BIN`, exact |
| CALCSCOPE | `0x3447`, `Ported Game/Original Game/CALCSCOPE.BIN` | `0543EABB621A801EF8FC029A46BA5DBC5A933C5148EABBB9550189293A1ADAF2` | `ALF_ORIGINAL/DATA1/CALCSCOPE.BIN`, exact effective bytes |
| BTRTN | `0x3448`, `Ported Game/Original Game/DATA1.ALF` entry | `A2E47F3C6A41EE8C4ED2363BB4D8DA8B5311F99AFA72531BB69119D3A7DA3E4D` | `ALF_ORIGINAL/DATA1/BTRTN.BIN`, exact |

All three identities were checked before using offsets; the projection script independently rechecks FIELD, while the other two hashes are from the no-output VFS probe recorded in `FieldEligibilityScans.md`.

Readable indexes consulted first: `Doc/Readable_BIN_Files/Docs/kamidori-script-file-index.md` and `kamidori-script-calls.csv`. The latter records FIELD→BTRTN at body word 36128, FIELD→CALCSCOPE at 36182, FIELD→BTRTN at 36185, and FIELD→CALCOCC at 36188. The BTRTN call index records one dynamic call at word 755, operand `(12,0)`; no literal script target is listed.

## Numeric trace

FIELD words 36118–36131 write `G[3877804]=0`, write `G[2792329]=342210`, call BTRTN at 36128, then jump to 36177. The later block writes `G[3877804]=local[3]`, sets `G[2792329]=342211`, calls CALCSCOPE, BTRTN, then CALCOCC, at 36182/36185/36188. This sequence is distinct from words 43958–44268. It shows caller-side mode values changing, but does not establish what they represent.

In BTRTN, words 0, 5, 10, 15, and 20 seed local-int slots 11–15 with numeric IDs `0x44B6` through `0x44BA`. At 748, `0x61` binds local pointer 0 from base address `local-int[10]` plus index value `local-int[2]`; at 755 opcode `0x03` calls through that pointer. `local[10]` is therefore an address base, not an integer value that must be initialized. For index values 1–5 the pointer aliases local slots 11–15 and resolves to those five script IDs. BTRTN sets local[2] to 1 at word 145 on one branch or copies `G[338983]` to it at word 153 on the other. The indexed IDs’ file-index roles are all `other / role unresolved`; this proves a bounded numeric dispatch table for indices 1–5, but not which entry is selected in a particular call or what its system-level role is. The effective VFS probe pinned the five RTN_B entries and their hashes in [BattleRoutineCandidateRanking.md](BattleRoutineCandidateRanking.md).

The BTRTN region 639–693 is a predicate path, not demonstrated ranking: it reads indexed values using `local[5]`, `G[1364125]`, and `G[342210]`, computes `local[111]`, `local[112]`, combines them into `local[113]` with opcode `0x56`, and branches at 693. Opcode `0x5D` at 679 is signed `<=` per `Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-05D.txt` and the pinned combat audit. There is no observed candidate-score accumulator or best-candidate replacement in this bounded region.

CALCSCOPE has a bounded scan at words 832–920: initialization is at 832, `local[0]=0`; the loop at 845 increments local 0 and at 852 compares it with 3, exiting to 920. It reads indexed values from `G[345562+local[0]]` and `G[3864384+local[7]]`, combines them at 888, checks another indexed condition at 895–909, and can return at 916. This is at most a three-iteration predicate path based on the numeric stream. It is not evidence of enemy action ranking or participant 1–49 scoring. The remainder includes separate range scans, but their consumers/semantics are outside this narrow callsite check.

## Boundary and falsification

The concrete candidate-order/tie result remains the earlier FIELD scan only: ascending indices 1..49 and immediate return on the first matching row, independently projected in `field_filter_projection.json`. It is a selector/filter rule, not an action or target score.

The proposition “BTRTN itself is the enemy AI chooser” remains unsupported. A separate selected callee, RTN_B005 (`0x44BA`), contains an explicit numeric candidate-score/max-update loop, documented separately; its indexed role and the semantic identity of its candidate rows remain unresolved. Earlier wording that treated local-int[10] as an uninitialized value and left all five targets unresolved was a falsified interpretation: `0x61` consumes the address of local-int[10] as its base. The remaining boundary is which BTRTN branch supplies local[2], how `G[338983]` is authored at each caller, and what the winning candidate index represents. This does not support a complete enemy action or target ranking claim.

## Reproduction and limits

The prior `project_field_filter.py` parses both hash-checked FIELD copies using numeric opcode arities and projects the two scan loops against independent synthetic equations. Run `py -3 "Doc/Game Systems/AI/Ranking/audit_decision_frontier.py" --verify` for a no-write hash/offset check. Run `py -3 "Doc/Game Systems/AI/Ranking/project_rtn_b005_selection.py" --verify` for a no-write raw/equation projection of the indexed candidate-scoring routine. The scripts use `Doc/Readable_BIN_Files/_bin_conversion_opcodes.json`; no script strings are read or emitted. No executable/game/Unity process was launched. These are static projections, not dynamic behavior or a claim of complete AI dependency coverage.
