"""Publish scoped746results through Codex-owned records and discovery links."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save746'
p=OUT/'component-result-A.json';d=json.loads(p.read_text(encoding='utf-8'))
assert d['status']=='PASS_SCOPED_NATIVE_TIMED_SORT'
assert all(hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()==r['sha256'] for r in d['evidence'])
digest=hashlib.sha256(p.read_bytes()).hexdigest()
paragraph='Codex746 (2026-10-26): '+d['scope']+' '+d['limitations']+' Private356.9608ms is not full load;FB089 retains7slow/1912complete intervals,3>=33/max184.405ms. Six failures retained:pre-fix,expectedguard,mixedbudget,and3avoidable path lookups. CurrentUsertestoptional709CWorkshopModeSystemSave/Loadpages→Return. Next:recover/bind caller audio-timer state to actual private owners before B7admission. See Doc/NativeTimedSort746.md and full Doc/SaveLoadChecklist.md.'
plan=ROOT/'Doc/Plan.md';text=plan.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n')
if 'Codex746 (' in text:assert paragraph in text
else:plan.write_text(first+'\n\n'+paragraph+'\n'+rest,encoding='utf-8')
index=ROOT/'Doc/Game Systems/ResearchIndex.md';text=index.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n');assert 'Native timed-row sorting746' not in text
index.write_text(first+'\n\n[Native timed-row sorting746](../NativeTimedSort746.md):signed timestamp/second and native insertion/median/partition/heap movement for valid owned rows.1332checks/211sort andfresh746UnityAone42row sort→guardedprivateprefixPASS;ties/heap component-only.40native safetychecks/four newfunctions316instructions/eightownedprocessesretired;nine-function1025instruction normal sortfamily reviewed. V12scopedDONE;[full checklistv45](../SaveLoadChecklist.md)117known/38scopedDONE/79outstanding/15blocked;80+0new-1closed=79,graphunestablished. Caller audio-timer/B7/adoption/gameplay/performance/writes remainopen;FB0897slow/3>=33;user709Cunchanged.\n'+rest,encoding='utf-8')
note=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save746.md'
with note.open('a',encoding='utf-8') as f:f.write('\n746A safety f56aa48c92c847d285d1bd8f2865a9d8/live9f826bdb3e6d4195bb575d8ec28444d9 and746B safety f11a85f2907b49949d5e3482a54aae15/live3c24e0c67b0b45b08d41a34a2c6f0cab passed40checks/four newfunctions316instructions/all8ownedprocessesretired withstablepins.746A exposed leaf423940/418150;normal owned-row nine-function1025instruction family reviewed. No malformed/nativeprocess differential/B7/adoption/gameplay acceptance. See [746](../../../NativeTimedSort746.md) and Tools/Artifacts/Save746/native-review-A.json.\n')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='1332checks/211sort;fresh746UnityAone42row sort/41polls/oneflush→privateprefix12/B7guard;ties/heap component-only.40native safetychecks/316newinstructions/nine-function1025instruction static familyreview. Checklistv45 retains117known/38scopedDONE/79outstanding/15blocked;0new/1scopedclosure(V12).',unknowns=d['limitations']+' FB089all7slowintervals/3>=33unaccepted;six failures retained. CurrentUsertestoptionalexisting709Cpages/returnonly. No newdelegation/nativeoriginalexecution.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(response=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
