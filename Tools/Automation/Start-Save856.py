"""Retain855compiler failures;fix test assignment and existing trace-detach API."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save856';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
for name in ['Tools/Probes/CombatBoundaryProbe/RestoreField855Tests.cs','Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRestoreField855.cs']:
    p=ROOT/name;q=OUT/'Before'/name;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
p=ROOT/'Tools/Artifacts/Save855/HeadlessA/failure.json'
with (OUT/'compiler-correction-A.json').open('x',encoding='utf-8') as f:json.dump(dict(evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),cause='855test emitted possibly-unassigned short-circuit out variable days;new diagnostic called nonexistent RouteTrace.Dispose instead of its existing Detach API. No test/player followed the failed build.',correction='Read mode/day in separate checked calls;reuse RouteTrace.Detach. Preserve all runtime guards and original855failure.'),f,indent=2)
for old,new in [('Build-Save855.py','Build-Save856.py'),('Verify-Save855.py','Verify-Save856.py')]:
    s=(ROOT/'Tools/Automation'/old).read_text().replace('Save855','Save856').replace('BUILT855','BUILT856').replace('frozen855','frozen856')
    with (ROOT/'Tools/Automation'/new).open('x',encoding='utf-8') as f:f.write(s)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==127;d['document_version']=128
for r in d['requirements']:
    if r['id']=='X16':r['evidence'].append('Tools/Artifacts/Save856/compiler-correction-A.json');r['stages']['component']+=';855compiler rejected testdays assignment and wrong RouteTrace.Dispose API;856corrects before any execution. Runtime/preparation/native guards unchanged.'
d['session_status']='ACTIVE856:144known53scopedDONE91outstanding14blocked;90start+1newX16-0closed=91.855compiler failures retained/corrected;fresh856firstFieldframe/action pending. Existing853userprofiles unchanged;graph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
print('Retained855compile failure;prepared fresh856with two bounded corrections/checklist128.')
