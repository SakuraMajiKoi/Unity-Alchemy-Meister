"""Publish scoped747results through Codex-owned records and discovery links."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save747'
p=OUT/'component-result-A.json';d=json.loads(p.read_text(encoding='utf-8'))
assert d['status']=='PASS_SCOPED_NATIVE_RECEIVER_AUDIT'
assert all(hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()==r['sha256'] for r in d['evidence'])
digest=hashlib.sha256(p.read_bytes()).hexdigest()
paragraph='Codex747 (2026-10-26): '+d['scope']+' '+d['limitations']+' One avoidable Windows wildcard lookup retained;no failednative/test run. CurrentUsertestoptional709CWorkshopModeSystemSave/Loadpages→Return. Next:joinmode3receiver inventory to parser/callback resource/clock dependency proof,then bind proven callerfade/timer without overwriting savedmusic beforeB7. See Doc/NativeLoadReceivers747.md and full Doc/SaveLoadChecklist.md.'
plan=ROOT/'Doc/Plan.md';text=plan.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n')
if 'Codex747 (' in text:assert paragraph in text
else:plan.write_text(first+'\n\n'+paragraph+'\n'+rest,encoding='utf-8')
index=ROOT/'Doc/Game Systems/ResearchIndex.md';text=index.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n');assert 'Numbered-load receivers747' not in text
index.write_text(first+'\n\n[Numbered-load receivers747](../NativeLoadReceivers747.md):new numeric mode3inventory607/1256instructions53/101calls;36toolchecks+20native safetychecks/fivefunctions652instructionsPASS,all4ownedprocessesretired.403EA0inputreset/44E710streamunlock/4309C0reader410atVM+518C separated from music410atVM+A503C;not callerpreservation. No runtimechange;746source/binarypinsunchanged. [Full checklistv47](../SaveLoadChecklist.md)117known/38scopedDONE/79outstanding/15blocked;79+0new-0closed=79,graphunestablished. Parser/virtual/CRT/error/alias/clock/backend/B7/adoption/gameplay/performance/writes open;user709Cunchanged.\n'+rest,encoding='utf-8')
note=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save747.md'
with note.open('a',encoding='utf-8') as f:f.write('\nSafety a8a1cd79fd484f75975896c0d8bc29f0 passed20checks;live b76e75dc1e584854ac30ff86c4b22173 passedfivefunctions652instructions,twiceequaldecompilerhashes/stablepins/all4ownedprocessesretired. Directreceiver review narrows effects,not full nativepreservation or B7permit. See [747](../../../NativeLoadReceivers747.md) and Tools/Artifacts/Save747/native-review-A.json.\n')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='36strictinventorychecks+20nativeoperation safetychecks;freshfivefunctions652instructions/directreceiver/import review. No runtimechange;746source/binarypinsunchanged only. Checklistv47 retainsall117IDs/38scopedDONE/79outstanding/15blocked;0new/0closed.',unknowns=d['limitations']+' One avoidable pathlookup retained;no newrenderedframe or performanceacceptance. No delegation/originalexecution.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(response=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
