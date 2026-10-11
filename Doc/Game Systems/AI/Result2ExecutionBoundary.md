# Result2 selection-to-battle boundary

FIELD effective4547 SHA `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4` supplies both recovered callers. Logical identities are established by the Readable index:3432 is DRAWCHP,448F is BTL,447F is SELACT. Numeric instruction bodies are decoded only within the safe selected ranges; no scene strings/assets are viewed or executed.

[Result2 wrapper audit](audit_result2_execution.py), [result2-01](result2-01/result.json):42 instructions,1,024 fixtures. [Battle resume audit](audit_battle_resume.py), [resume-01](resume-01/result.json):28 instructions in two control windows,240 fixtures. Subordinate helpers, scripts and native services are explicitly opaque; configured wait/pending/active effects test caller behavior rather than claim native effects.

## FIELD579C..5893

If G428D is zero, set acting participant flag17 and issue native21D/203 service tuples with logical IDs40000+actor and41900. If G428D is nonzero and G3070==9, bypass preparation and redraw, going directly to cleanup. Other pending modes enter shared helper8C45.

Call8C45; a nonzero L2F54 returns immediately, retaining the temporary flag. Otherwise call A461, AD28 and **DRAWCHP3432**, set G3070=9 and call A753. Again, nonzero L2F54 returns before cleanup. These early returns do not clear G428D in this caller; mocked helper effects determine its value.

Cleanup clears G428D. If the actor remains active, issue1F7(41900,1), query the actor-coordinate stage bit in G1EC65[stage*100+y], and issue203(40000+actor,0,255-or0,FFFFFF). Always clear actor flag17 and set flag8, including an inactive actor. This wrapper itself neither changes G538C3 nor G60C4A[actor], but its opaque children may; selection survival through those children is not yet proved. No direct opcode60 occurs here.

## Shared8C45 caller and BTL ordering

Normal G428D==0 enters preparation8C68..8DE5. Its paired BTRTN/ATSEEK/CALCSCOPE subregion is separately [verified](FieldBattleRoutineCallOrder.md). The wider preparation remains opaque to the resume audit. Preparation's final window clears F29DA, sets G3070=6, calls A753 and can return early on nonzero L2F54.

Pending G428D!=0 resumes by exact G3070:6 starts at8DFB,8 starts at8E2B, all other modes skip to8E40. The completed scripted order is:

1. Clear G428D; call **BTL448F** at8E00.
2. Call1752, then BBEF twice with L2F86=first participant and second participant.
3. Set bit1 of G428A, set G3070=8, call A753; return early if L2F54!=0.
4. Clear G428D, set G3070=7, call A753; return early if L2F54!=0.
5. Clear G428D and continue at8E45.

Resuming mode6 skips fresh preparation/phase6 wait but invokes BTL. Resuming mode8 skips BTL and goes to phase7. The meaning and producer of G428D/L2F54, real wait timing and BTL's state/RNG effects remain unknown in these projections. Re-entering with arbitrary states is not a demonstrated native route. Event handling after8E45 is outside the audit and must retain existing quarantine guards; this research never executes it.

This joins [FIELD result dispatch](PolicyResultDispatch.md), the51..54 selectors, the shared battle caller and [post-action retry](ActionRetryGate.md) structurally. It does not prove a complete live enemy turn or native RNG stream. Middle preparation also conditionally calls SELACT when either participant category is1 and G428A bit4 isclear; action changes inside SELACT remain a dependency.

Reproduce with new directories:

`C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_result2_execution.py" result2-02`

`C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_battle_resume.py" resume-02`

Native integer addressing, bits and conditional jumps reuse unchanged pinned proofs; OpenMaid VM lifecycle/collection sources remain comparison hypotheses as recorded in prior FIELD investigations. No new opcode191/resource-measurement semantics are claimed. Priority: inspect selected SELACT numeric writers of G60C4A and resolve BBEF and A753 return-state effects, then compose policy→selection→caller with one modeled stream.
