"""Publish sealed observed-binding scope; never close native preservation by inference."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751'
p=OUT/'component-result-A.json';d=json.loads(p.read_text(encoding='utf-8'))
assert d['status']=='PASS_SCOPED_NATIVE_BUFFER_EFFECTS'
assert all(hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()==r['sha256'] for r in d['evidence'])
digest=hashlib.sha256(p.read_bytes()).hexdigest()
paragraph='Codex751 (2026-10-26): '+d['scope']+' '+d['limitations']+' Agent test:synthetic numeric-buffer interpreter vsindependentbytearrays and twofixednativecollections;counts are assertions,not restoration requirements;750runtimepinsunchanged. Current User test optional:existing709C Workshop Mode System Save/Load pages then Return;no new resumed-save test. Next:collectfourfixed R09compilerarrayEHhelpers5605C0/560605/5582D9/55833Ebeforecaller-preservation/B7;retain12callerbufferpreconditions andR08saved-sourceentryunfinished. See Doc/NativeBufferEffects751.md and full Doc/SaveLoadChecklist.md.'
for relative,marker,entry in [('Doc/Plan.md','Codex751 (',paragraph),('Doc/Game Systems/ResearchIndex.md','Native buffer effects751','[Native buffer effects751](../NativeBufferEffects751.md):'+d['scope']+' '+d['limitations'])]:
    path=ROOT/relative;text=path.read_text(encoding='utf-8-sig');assert marker not in text
    first,_,rest=text.partition('\n');path.write_text(first+'\n\n'+entry+'\n'+rest,encoding='utf-8')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='270007synthetic byte assertions/54000cases;700numericinstructions/60tablecells exercised.40pre-job safetychecks/twofreshjobs13exports922rows,11distinctfinal790/all8ownedprocessesretired. Checklistv55all118oldIDsretained+NEW R09:119known/38scopedDONE/81outstanding/15blocked;1new/0closed. No runtimechange/newUnitysample;750pinsunchanged only.',unknowns=d['limitations']+' Five tooling/preflight failures retained,including rejected751B;A/Cjobs and both buffer suites passed. No subagent or newframe sample.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(response=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
