# M017 ascending current-resource target ranking

Verified full54-instruction RTN_M017/44CC body, effective SHA-256 `3e2e52e229d130d3311276c50210b0c2a7648cdb5f529919b39357e687a99c1f`. [method17-01](method17-01/result.json) and [audit](audit_m017.py) retain288 raw/independent-model cases using explicitly mocked MVSEEK/SETMVWORK/SETROUTE. This is a complete caller/ranking contract, not composed route execution.

Require bit0 of `G52C16[0]`, then call context31 and SETMVWORK. Scan participants1..49 ascending; require active bit0, category absent from `G5340A`, and nonzero work-grid cell at their coordinates. Store packed coordinates and **current resource0**, `G545DA[participant*3+0]`, as the key. Secondary keys are fresh zero. Native stable signed ascending sort tries the smallest resource first; ties retain participant order. Duplicate coordinates remain separate candidates.

Try context30 routes in that order. First nonzero returned destination route cell increments `G62004[actor*50+entry]` and sets `G4289=1`. No candidates skip sorting/destination writes. All failed routes leave the last destination published. There is **no opcode60 draw** in this body, including ties; native sort also draws none. The surrounding MVRTN policy can still draw before invoking it.

This differs from [M003](MovementMethods001-003.md), whose candidate gate is similar but key combines wrapped movement score and a fresh roll. The numerical resource0 role is proved; a displayed HP label is outside this script's evidence.

Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_m017.py" method17-02`, using a new directory. Fixtures include equal/negative/extreme keys, overlapping participants, masks, failed/successful routes and usage overflow. Authored value domains, composed native helper behavior and the remaining family are open.
