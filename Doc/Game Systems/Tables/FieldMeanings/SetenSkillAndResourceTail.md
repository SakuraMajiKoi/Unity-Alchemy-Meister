# SETEN skill publication and inactive resource tail

Verified numerical script behavior; no game/runtime execution. Effective SETEN SHA-256 `95d63c449231fdf7d40ce8cb7b1825a8270196eec5310e42eaf87c7bb64ed3ac`, 267 instructions, body end word761. Reproduce with `C:\Python314\python.exe -B "Doc/Game Systems/Tables/FieldMeanings/audit_seten_skill_and_resource_tail.py" <new-run>`.

[Result](seten-tail-01/result.json): PASS108 supplied states,67 available instructions. Numerical decoding and separate equations compare every modeled global; skill publication write order is compared. Native fresh-local initialization/copy/fill dependencies are pinned through unchanged [growth proof](growth-02/result.json) and [revision proof](complete-revision-02/result.json). Revision itself is a supplied boundary in this audit.

At words564..66C, template `G2BACFC[t*8+0..3]` becomes participant `G546A2[p*11+0..3]`. Slots4,5,6 clear to0; template skills4..7 become participant slots7..10. CALCREVISE343D is called next, so equipment grants may rebuild the cleared slots. Template507 authored skills1/481/47 therefore publish `[1,481,0,0,0,0,0,47,0,0,0]` under the documented cold/literal profile, before revision.

At words66F..760, only if `(G53C16[p]&1)==0`, current resources `G545DA[p*3+j]` copy the post-revision stat columns `G54062[p*14+10+j]`, j0..2. Ten cells each of `G6338C[p*10]` and `G63580[p*10]` clear. Nonzero template equipment slots0 and1 are inserted at the matching list slots, with marker1; slot2 is not inserted. Incoming negative equipment IDs also satisfy this branch in the supplied edge fixture. Finally `G60C4A[p]=0`.

When bit0 is set, all these resources/lists/action values remain unchanged. Flags800001 and200001 are active for this tail, independently of CALCREVISE's different baseline predicate `(flag&800001)==1`. Adjacent list cells remain unchanged in the tested fixtures. These are observed bank roles, not recovered display names or a complete inventory schema.

Unknown: full startup state, string/name opcode192 effects, complete SETEN child composition, callback queues, live thread RNG and actual stage placement. No fresh draw occurs in either selected segment; that does not exclude draws in growth, revision descendants or native callbacks. No failures in this retained run.
