"""Admit the reached DRAWOBJ record family through its existing canonical owner."""
from pathlib import Path
import copy,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save860';OUT.mkdir(exist_ok=False)
def create(path,value):
    with path.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
failure=ROOT/'Tools/Artifacts/Save859/VerifiedA/failure.json';src=ROOT/'Ported Game/Original Game/DRAWOBJ.BIN'
assert sha(src)=='6418f73d45943b98bc6661c0a11a8fdf403d73b6b622110f1eab973162f45780'
evidence=OUT/'object-record-dependency-A.json'
create(evidence,dict(failure=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure)),source=dict(path=src.relative_to(ROOT).as_posix(),sha256=sha(src)),observation='859 passes paired SETOBJ atomics; reaches DRAWOBJ@25C/215. Matching ENG_Patched listing includes230@1F0,215@25C,231@2FC,1FB@5B8/B4C,203@618/78C.',correction='Reuse existing canonical raw record QueryActiveSource (native absent/inactive result-1), ambient atlas reset/set, draw and color operations. Query destination writable/known, all reads known integer operands, exact argument count/continuation, shared registry and source metric/bounds for1FB required. No skipped operations/placeholders; no new native collection.',limits='Source/ordinary-handler contract and historicalnative evidence reused, not full native raw-record contract closure. Fresh exact Field initialization/action and regressions required.'))
doc=ROOT/'Doc/SaveLoadChecklist.json';data=json.loads(doc.read_text());data['document_version']+=1
for ident,group,req in [('X20','graphics','Execute reached215active-object source query during Field initialization through the same raw-record registry with writable known destination and canonical absent/inactive-1 behavior.'),('X21','graphics','Join DRAWOBJ ambient atlas reset/set and draw/color initialization through the existing canonical raw-record owner; preserve integer evaluation/progress, loaded source identity and complete authored object construction before publication.')]:
    row=copy.deepcopy(data['requirements'][-1]);row.update(id=ident,group=group,requirement=req)
    row['stages']=dict(implementation='860 joins215/230/231/1FB/203 existing ordinary handlers with knownness/owner/source/continuation checks.',component='859 concrete DRAWOBJ@25C/215 failure retained; exact Field frame/action and regressions pending.',integration='Actual Field Unity proof pending.',gameplay='Physical entry/native fullgraph/corpus/persistence acceptance remains separate.')
    row['evidence']=[evidence.relative_to(ROOT).as_posix()];row['revealed_by']=['X16','X19','L03'];row['priority_scope']='Concrete859 Field object initialization stop and source-established adjacent object redraw branch.';data['requirements'].append(row)
data['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in data['requirements']);data['critical_path']['first_concrete_failure']='859 DRAWOBJ@25C/215;860 joins existing object query/atlas/draw/color handlers together.'
data['session_status']='ACTIVE860:149known53scopedDONE96outstanding14blocked;90start+6new-0closed. Field initialization/action pending;853 remains verified user build. Fullgraph/native/writing/2s/C3 open.'
doc.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
for kind in ['Build','Verify']:
    old=ROOT/f'Tools/Automation/{kind}-Save859.py';new=ROOT/f'Tools/Automation/{kind}-Save860.py'
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(old.read_text().replace('859','860'))
# Record actual delegation assignment and usage without spilling session bodies.
roll=Path('C:/Users/patri/.codex/sessions/2026/10/30/rollout-2026-10-30T16-24-33-01a18d69-a61a-74d3-b5e3-1d5a3e9985c2.jsonl')
turns=[];usage=[]
for n,line in enumerate(roll.read_text(encoding='utf-8').splitlines(),1):
    r=json.loads(line);p=r.get('payload',{})
    if r.get('type')=='turn_context':turns.append(dict(line=n,model=p.get('model'),effort=p.get('effort')))
    if r.get('type')=='event_msg' and p.get('type')=='token_count':usage.append(dict(line=n,info=p.get('info')))
assert turns and all(r['model']=='gpt-6-luna' and r['effort'] in ('low','medium') for r in turns)
create(OUT/'delegation-review-A.json',dict(agent='/root/luna859_field_input_review',requestedModel='gpt-6-luna',requestedEffort='low',contextMode='none',observed=turns,rollout=str(roll),usage=usage[-1:] or None,review='No definite action geometry/cadence defect. Same mode/day and fresh publication scope accepted. Unity/production input proof remains required. Suggested failure cleanup issue rejected: current RestoreField855Tests already uses using var c at13, including exception disposal. Managed observer route coverage to be established by actual completed action, not inference. No child edits/processes/tests.'))
print('Prepared860; six new dependencies retained; verified recorded Luna low/fresh review.')
