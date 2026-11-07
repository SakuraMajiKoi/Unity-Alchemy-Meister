"""Independent ledger traces: never infer session start from a post-change row."""
from pathlib import Path
import json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save759/MetricsB';OUT.mkdir(exist_ok=False);counts=runpy.run_path(str(ROOT/'Tools/Automation/Update-SaveLoadChecklist.py'))['counts']
def row(i,state='unfinished',introduced='baseline724'):return dict(id=i,state=state,introduced_session=introduced)
def snap(session,rows):return dict(session=session,requirements=rows)
checks=0
def check(data,history,start,end,new,done):
    global checks
    c=counts(data,[dict(snapshot=x) for x in history]);assert (c['session_start_outstanding'],c['outstanding'],c['new'],c['newly_done'])==(start,end,new,done);checks+=1
a=snap('a',[row('old'),row('fixed','done')]);b=snap('b',[row('old','done'),row('fixed','done')]);c=snap('c',[row('old','done'),row('fixed','done'),row('new',introduced='c')])
check(a,[],1,1,0,0)
check(snap("a",[row("old","done"),row("fixed","done")]),[a],1,0,0,1)
check(b,[a],1,0,0,1)
check(b,[a,b],1,0,0,1)
check(b,[a,b,b],1,0,0,1)
check(c,[a,b],0,1,1,0)
check(c,[a,b,c],0,1,1,0)
d=snap('c',[row('old','done'),row('fixed','done'),row('new','done','c')]);check(d,[a,b,c],0,0,1,1)
before=json.loads((ROOT/'Tools/Artifacts/Save759/checklist-before.json').read_text());current=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());history=[json.loads(s)['snapshot'] for s in (ROOT/'Doc/SaveLoadChecklist.history.jsonl').read_text().splitlines()];check(current,history,84,83,0,1)
with (OUT/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_SCOPED_SESSION_METRICS',checks=checks,scope='Nine independent baseline/import/newrow/first-publication/repeated-publication/realM07closure traces;no requirement status/target changes.'),f,indent=2);f.write('\n')
print('PASS nine session metric traces;real759start84/end83/closed1.')
