"""Publish scoped745results through Codex-owned records and discovery links."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save745'
p=OUT/'component-result-A.json';d=json.loads(p.read_text(encoding='utf-8'))
assert d['status']=='PASS_SCOPED_TIMED_MANAGER'
assert all(hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()==r['sha256'] for r in d['evidence'])
digest=hashlib.sha256(p.read_bytes()).hexdigest()
paragraph='Codex745 (2026-10-26): '+d['scope']+' '+d['limitations']+' Private312.7537msnotfullload;FB088all5slowrows/1793complete,2>=33/max102.221msretained. Three failures retained (pre-fix reproduction,expectedguard,mixedbudget);no unchangedfailedretry. CurrentUsertestoptional709CWorkshopModeSystemSave/Loadpages→Return. Next:resolveV12remaining4244C0/418F30and implement verified timed-row ordering before completingcaller audio/timer binding andB7admission. See Doc/NativeTimedManager745.md,full Doc/SaveLoadChecklist.md,Tools/Artifacts/Save745/component-result-A.json.'
plan=ROOT/'Doc/Plan.md';text=plan.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n')
if 'Codex745 (' in text:assert paragraph in text
else:plan.write_text(first+'\n\n'+paragraph+'\n'+rest,encoding='utf-8')
index=ROOT/'Doc/Game Systems/ResearchIndex.md';text=index.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n');assert 'Timed manager ordering745' not in text
index.write_text(first+'\n\n[Timed manager ordering745](../NativeTimedManager745.md):per-poll consume/clear/freshelapsed and cancel-before-sleep/callback/cancelreturn corrected.1121checks/40new andfresh745UnityAnon-cancel prelude41polls/oneflush→privateprefix/B7guardPASS;cancelvariantscomponent-only.20native safetychecks/four sortfunctions615instructions/all4ownedprocessesretired. NEW I07narrowintegrationDONE;NEW V12secondarysignedsortkeyunfinished,4244C0/418F30/equal-key/alias/errorsremain. [Full checklistv43](../SaveLoadChecklist.md)117known/37scopedDONE/80outstanding/15blocked;79+2new-1closed=80,allprior115IDsretained,graphunestablished. FB0885slowrows/2>=33unaccepted;user709Cunchanged.\n'+rest,encoding='utf-8')
note=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save745.md'
with note.open('a',encoding='utf-8') as f:f.write('\nSafety97982af1914d41cdac9d81c94249fafa passed20checks;live8943c7b2c5a14ee98626f989a4937406 passed4functions/615instructions withall4ownedprocessesretired andstablepins. Criticalcomparison review exposes signedsecondkey,NEW V12unfinished;4244C0/418F30/tie/alias/error closure remains. No native sort parity/B7/adoption/gameplay acceptance. See [745](../../../NativeTimedManager745.md) and Tools/Artifacts/Save745/native-review-A.json.\n')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='Pre-fix745A21failedconditions/40checks;fixedB1121checks/40newPASS. Fresh745UnityAactualnoncancelTitleprelude41polls/cursor41/oneflush→privateprefix12/B7guard;cancelvariantscomponent-only.20native safetychecks/615instructions/all4ownedprocessesretired. Checklistv43retains117known/37scopedDONE/80outstanding/15blocked;2new(I07,V12),1closed(I07).',unknowns=d['limitations']+' FB088all5slowrows/2>=33unaccepted;three failures retained. CurrentUsertestoptionalexisting709Cpages/returnonly. No newdelegation/nativeoriginalexecution.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(response=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
