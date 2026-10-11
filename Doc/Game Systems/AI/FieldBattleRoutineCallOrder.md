# FIELD's paired-participant BTRTN call sequence

Verified caller control flow: FIELD words8CAD..8D5F use the **values** of G538C2/G538C3 as two participant IDs, gate automatic BTRTN setup by participant categories and flag bit0, then call CALCSCOPE→BTRTN→CALCBTPARAM for the second participant. This joins the corrected [weight producer](WeightProducerRaw.md) and recovered [B001..B004 family](Ranking/BattleRoutineFamily.md)/[B005 ranking](Ranking/BattleRoutineCandidateRanking.md) to a concrete FIELD caller. It does not yet establish the whole enemy-turn controller or movement policy.

Effective FIELD `0x4547` is the214,932-byte patch, SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`. Decode the index-established8,563 instructions; retained offsets are body words, file byte=`0x3C+4*word`. Define `a=G538C2`, `b=G538C3`.

At words8CAD..8CD0, FIELD reads categories `G60CAE[a]` and `G60CAE[b]`, compares each to1 and ORs the booleans. If either category is1, execution enters8CD7, outside this audit; the automatic sequence below is skipped. No player/enemy faction name is inferred for category1 from this gate alone.

When neither category is1, bit0 of G428A selects two arms:

| Condition | Verified caller sequence |
|---|---|
| bit0 set | G3B2BAC=0 at8D16; G2A9B89=`a` at8D1B; BTRTN0x3448 at8D20; jump to8D51 |
| bit0 clear | context-call opcode8 to context29 at8D26; after return, read `b`'s X/Y from G60CE0/G60D12; load G3B2BAC=`G5293D[y*27+x]` at8D4C |
| both arms | G2A9B89=`b` at8D51; CALCSCOPE0x3447 at8D56; BTRTN0x3448 at8D59; CALCBTPARAM0x3431 at8D5C |

The optional first BTRTN call has no adjacent preceding CALCSCOPE call in this block. Its inherited list/count provenance therefore needs upstream investigation. The second call follows CALCSCOPE and uses the participant global as assigned before it; actual callee mutations must be respected when executing the sequence. The context29 activation can execute retained script state and modify globals; the coordinate reads occur after its return. An identity mock for that activation proves the caller's instructions, not its actual returned state.

This corrects two claims in the preserved [earlier owner-frontier report](Ranking/DecisionOwnerFrontier.md): the assignments at decimal words36123/36177 are typed global reads, not literal IDs342210/342211, and the call at36188 targets CALCBTPARAM, not CALCOCC. The earlier report's bounded pointer-dispatch evidence remains useful, but its caller description must not supply an implementation oracle. The new audit asserts both raw `(type3, global)` source tuples and the exact0x3431 call tuple before running fixtures.

Reproduce: `python -B "Doc/Game Systems/AI/audit_field_btrtn_call_order.py" NEW_RUN_NAME`. [caller-01/result.json](caller-01/result.json) retains33 decoded instructions and36 fixture cases over category0/1/4 and flags0/1/2/3. Calls record selected participant and selector inputs; global writes and branch exits are independently compared. Participant7/49, coordinates3/4 and selector13 are supplied test values, not authored defaults. External calls/context activation are identity mocks. No callee policy, context29 outcome, native gameplay execution, protected content or runtime integration is claimed.

Readable indexes, effective VFS and the pinned native pointer/MOV/branch contracts used in previous FIELD studies establish provenance. OpenMaid's available ScriptLifecycle comparison is recorded in the [SETEN audit](../Tables/FieldMeanings/SetenTemplateGrowth.md); it cannot name participant categories or this mode flag. The paired IDs are descriptive, with full caller ownership and initiative semantics unknown.

Next dependencies: recover the prior writes of G538C2/G538C3 and G428A and the setup/retained entry of context29; establish CALCSCOPE's mutations before BTRTN; link the movement-selection owner to this block. The separate thirty-record ADDEN setup selector remains separate from action ranking.
