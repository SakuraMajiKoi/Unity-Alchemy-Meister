"""Publish sealed observed-binding scope; never close native preservation by inference."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save750'
p=OUT/'component-result-A.json';d=json.loads(p.read_text(encoding='utf-8'))
assert d['status']=='PASS_SCOPED_OBSERVED_CALLER_BINDING'
assert all(hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()==r['sha256'] for r in d['evidence'])
digest=hashlib.sha256(p.read_bytes()).hexdigest()
paragraph='Codex750 (2026-10-26): '+d['scope']+' '+d['limitations']+' Agent test:frozen headless and exact fresh guarded Unity;counts are assertions,not restoration requirements. Current User test optional:existing709C Workshop Mode System Save/Load pages then Return;no new resumed-save test. Next:resolve native caller/backend/clock preservation on normal numbered-load path before admittingB7;retainR08saved-source entry bookkeeping as unfinished. See Doc/NativeObservedCaller750.md and full Doc/SaveLoadChecklist.md.'
for relative,marker,entry in [('Doc/Plan.md','Codex750 (',paragraph),('Doc/Game Systems/ResearchIndex.md','Observed caller binding750','[Observed caller binding750](../NativeObservedCaller750.md):'+d['scope']+' '+d['limitations'])]:
    path=ROOT/relative;text=path.read_text(encoding='utf-8-sig');assert marker not in text
    first,_,rest=text.partition('\n');path.write_text(first+'\n\n'+entry+'\n'+rest,encoding='utf-8')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope=str(d['totalChecks'])+'frozen headless checks including2615focused/324cases;exact fresh750Unity observed same-owner binding/saved track/zero clock→12callback instructions/B7guard/caller unchanged/private retirement. Checklistv53all118retained/38scopedDONE/80outstanding/15blocked;0new/0closed.',unknowns=d['limitations']+' Five avoidable tooling lookup errors plus expected unresolved guard/framebudget observations retained. No subagent or native job this milestone.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(response=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
