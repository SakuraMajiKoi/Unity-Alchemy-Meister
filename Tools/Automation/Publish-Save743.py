"""Publish scoped743evidence and update current discovery links;no runtime launch."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save743'
p=OUT/'component-result-A.json';d=json.loads(p.read_text())
assert d['status']=='PASS_SCOPED_PRELOAD_INVENTORY'
assert all(hashlib.sha256((ROOT/x['path']).read_bytes()).hexdigest()==x['sha256'] for x in d['evidence'])
sha=hashlib.sha256(p.read_bytes()).hexdigest()
paragraph='Codex743 (2026-10-26): Implemented bounded numeric pre-load control inventory:217tool/byte checks PASS,43on-time and2overdue instructions.20native safetychecks/four functions153instructions PASS,all4ownedprocessesretired;two device functions corroborate existing181owner. Callback20Cgraphics-clock and render/error dependencies explicit,not native audio preservation. No runtime change or B7frontier advance. Three failures retained (path/syntax/rejected import hypothesis);native reviewBcorrects5740BC=GetCurrentThreadId. Checklistv39retains114known/35scopedDONE/79outstanding/15blocked;79+0new-0closed=79,graphunestablished.742source/binary pinsstable,user709Cunchanged;no freshUnity/gameplay/performanceclaim. CurrentUsertestoptional709CWorkshopModeSystemSave/Loadpages→Return. Next:close pre-load consuming-input/sort effects using existing owner/nativeproofs first,then verified caller audio/timer binding beforeB7. See Doc/NativeLoadPrelude743.md,full Doc/SaveLoadChecklist.md and Tools/Artifacts/Save743/component-result-A.json.'
plan=ROOT/'Doc/Plan.md';text=plan.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n')
if 'Codex743 (' in text:assert paragraph in text
else:plan.write_text(first+'\n\n'+paragraph+'\n'+rest,encoding='utf-8')
index=ROOT/'Doc/Game Systems/ResearchIndex.md';text=index.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n')
index.write_text(first+'\n\n[Pre-load callback effect inventory743](../NativeLoadPrelude743.md):217toolchecks/43on-time+2overdue instructions;20safetychecks/four nativefunctions153instructions/all4ownedprocessesretired. Existing181deviceowner reused;20Cgraphics-clock/helper/error/alias effects retained. No runtime or B7advance. [Full checklistv39](../SaveLoadChecklist.md):114known/35scopedDONE/79outstanding/15blocked;0new/0closed,graphunestablished. Threefailuresretained,native reviewBcorrects5740BCimport toGetCurrentThreadId. User709Cunchanged.\n'+rest,encoding='utf-8')
note=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save743.md'
with note.open('a',encoding='utf-8') as f:f.write('\nSafety d4711ca51d644c728a0f37b3794e2a41 passed20checks;live51b79d6c2cad42b3b2368d09e16f7956 passed4functions/153instructions withall4ownedprocessesretired andstable pins. ReviewB is accepted;reviewA retained an incorrect import label now falsified by PE metadata (5740BC=GetCurrentThreadId). 476EF0/476F30corroborate existing181deviceSceneState proof,not newimplementation. No native preservation/B7/gameplay acceptance. See [743audit](../../../NativeLoadPrelude743.md).\n')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='217numeric tool/real-byte checks;20native safetychecks,four functions153instructions,all4ownedprocessesretired. Existing742runtime/source/binary pinsstable;no freshUnity run. Checklistv39all114known/35scopedDONE/79outstanding/15blocked,0new/0closed.',unknowns=d['limitations'],evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,data in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(data)
    receipts.append(dict(response=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
