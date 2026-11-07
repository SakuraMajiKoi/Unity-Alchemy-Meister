"""Retain848successful Map action plus wrong autosave assertion;keep conditional gate."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save849';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
action=ROOT/'Tools/Artifacts/Save848/VerifiedA/map837/restore-map838-action.json';a=json.loads(action.read_text());assert a['settled']
with (OUT/'autosave-oracle-correction-A.json').open('x') as f:json.dump(dict(status='CORRECTED_UNREACHED_AUTOSAVE_EXPECTATION',evidence=dict(path=action.relative_to(ROOT).as_posix(),sha256=sha(action)),
    observation='848decoded caller continuation fixes Map→Town: settled outcome/day/no-latefont/fresh occurrences checks pass. The remaining assertion wrongly requires autosave refusal count>0.19Ewas reached in the erroneous replayed ALLMAPinitialization path;the correct selected transition need not invoke it.',
    correction='Keep explicit pre-IO refusal policy bound,verify bound/source/operands/no-write semantics separately,report actual refusal count without forcing execution. Demote W11 from selected-routeP0 to conditionalP2 and retain it unfinished at integration target. Do not mark native saving complete or alter authored state to trigger a counter.'),f,indent=2);f.write('\n')
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==119;d['document_version']=120
for r in d['requirements']:
    if r['id']=='W11':
        r['selected_route_priority']='P2';r['priority_scope']='After848corrected parent return,selected ordinaryMap→Town does not reach19E. Policy remains required for conditional automatic-save sites;not a demonstrated successful-route blocker. Keep integration/nativewriter scope unfinished.'
        r['evidence'].append('Tools/Artifacts/Save849/autosave-oracle-correction-A.json');r['stages']['component']+=';848ordinaryaction settlesTown but counter>0 oracle was wrong;849checks policy binding and reports naturally observed count,does not force autosave or claim integration execution.'
d['critical_path']['outstanding_p0']=10;d['critical_path']['first_concrete_failure']='848Map→Town ordinary action settles;remaining failed assertion was an unneeded positive autosave counter.849corrects oracle,keeps conditional W11P2,then exactUnity integration.'
d['session_status']='ACTIVE837–849:142known47scopedDONE95outstanding14blocked/10P0;89start+6new-0closed=95.848actualheadless Map→Town settled;remainingautosavecounteroracle corrected849. W11retainedconditionalP2;freshfinalheadless/Unity pending;graphincomplete.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
for src,dest in [('Build-Save848.py','Build-Save849.py'),('Verify-Save848.py','Verify-Save849.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save848','Save849').replace('BUILT848','BUILT849').replace('frozen848','frozen849')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Retained848settled Map action/wrong autosaveoracle;W11P2unfinished;checklist120/95outstanding/fresh849stages.')
