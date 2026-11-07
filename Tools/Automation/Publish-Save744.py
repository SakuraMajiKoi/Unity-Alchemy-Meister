"""Publish sealed744evidence;new Codex records only,explicit UTF8documents."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save744'
p=OUT/'component-result-A.json';d=json.loads(p.read_text(encoding='utf-8'))
assert d['status']=='PASS_SCOPED_TIMED_INPUT'
assert all(hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()==r['sha256'] for r in d['evidence'])
digest=hashlib.sha256(p.read_bytes()).hexdigest()
paragraph='Codex744 (2026-10-26): Fixed missing nativeD5initial inputflush via existingcanonical owner,before operand/timer/sort and once per wait. HeadlessApre-fix34failedconditions/65checks retained once;fixedfrozenB1081checks(65new+1016regressions)PASS,0errors/136warnings. Fresh744UnityAexactbinary actualTitleLoad/slot5confirmation/prelude→oneflush/pending0/inputslot2across42D5dispatches,onefreshclockorigin→coherentprivateprefix12/B7guard,observedcallerunchanged/privateownersretired,noframeexports/adoption/writes. NEW I06narrowintegrationDONE;A18/I01/I02/R03/A16/fullcontrollerclock/sort/hostpump/preservation/B7/AE/outcome/gameplayremainopen. Checklistv41all115known/36scopedDONE/79outstanding/15blocked;79+1new-1closed=79,allprior114IDs/stagesretained,graphunestablished. Private323.7044msnotfullload;FB087all6slowrows/1747complete,3>=33/max164.425msretained. Four failures retained (pre-fix regression,pathlookup,expectedguard,mixedbudget);no unchangedfailedretry. User709Cunchanged,currentUsertestoptionalWorkshopModeSystemSave/Loadpages→Return. No newnativeprocess/delegation. Next:close native pre-load sort/host-manager effects using existing source/ownerproofs first,then verifiedcaller audio/timer binding beforeB7. See Doc/NativeTimedInput744.md,full Doc/SaveLoadChecklist.md,Tools/Artifacts/Save744/component-result-A.json.'
plan=ROOT/'Doc/Plan.md';text=plan.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n')
if 'Codex744 (' in text:assert paragraph in text
else:plan.write_text(first+'\n\n'+paragraph+'\n'+rest,encoding='utf-8')
index=ROOT/'Doc/Game Systems/ResearchIndex.md';text=index.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n')
assert 'Native timed-wait input744' not in text
index.write_text(first+'\n\n[Native timed-wait input744](../NativeTimedInput744.md):missingD5initialflush reproduced34/65conditions;existingcanonicalflushnowbeforeoperand/timer/sort,onceperwait. Fixed1081checks/65new andfresh744UnityAactualpreludeoneflush across42D5dispatches→privateprefix/B7guardPASS. NEW I06narrowintegrationDONE;fullinput/sort/host/controllerclock/preservation/load/adoption/gameplayremainopen. [Full checklistv41](../SaveLoadChecklist.md)115known/36scopedDONE/79outstanding/15blocked;1new/1closed,graphunestablished. FB087all6slowrows/3>=33retained;user709Cunchanged.\n'+rest,encoding='utf-8')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='Pre-fix744A34failedconditions/65checks;fixedB1081checks including65D5inputchecksPASS. Fresh744UnityAactualTitleLoadprelude oneflush/pending0/inputslot2across42D5dispatches→coherentprivateprefix12/B7guard,observedcallerunchanged/privateownersretired. Fullchecklistv41retains115known/36scopedDONE/79outstanding/15blocked;79+1newI06-1closedI06=79.',unknowns=d['limitations']+' Existing input journal observations/codec reused;oldmissing-flush native input histories cannot silently normalize. FB0876slowrows/3>=33unaccepted;fourfailures retained. No mandatory newUsertest;existing709Cpages/return optional.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(response=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
