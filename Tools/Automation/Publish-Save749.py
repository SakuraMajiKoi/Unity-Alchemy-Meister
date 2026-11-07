"""Correct owned requirement association and publish new scoped native evidence."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save749'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
p=OUT/'component-result-A.json';d=read(p);assert d['status']=='PASS_SCOPED_NATIVE_CALLBACK_AUDIT'
assert all(sha(ROOT/r['path'])==r['sha256'] for r in d['evidence']);digest=sha(p)
paragraph='Codex749 (2026-10-26): '+d['scope']+' '+d['limitations']+' Three findings/errors retained:legacy500rowcallbackfalloff,F01/F02association,andavoidable sourcepathlookup. CurrentUsertestoptional709CWorkshopModeSystemSave/Loadpages→Return. Next:resolve source-reader410producer/408consumers andcanonicalowner/clockrecording alongside callbackresource/CRT/alias effects beforeproven callertransfer/B7. See Doc/NativeLoadCleanup749.md and full Doc/SaveLoadChecklist.md.'
plan=ROOT/'Doc/Plan.md';text=plan.read_text(encoding='utf-8-sig');first,_,rest=text.partition('\n');assert 'Codex749 (' not in text
plan.write_text(first+'\n\n'+paragraph+'\n'+rest,encoding='utf-8')
index=ROOT/'Doc/Game Systems/ResearchIndex.md';text=index.read_text(encoding='utf-8-sig');first,_,rest=text.partition('\n');assert 'Callback cleanup749' not in text
index.write_text(first+'\n\n[Callback cleanup749](../NativeLoadCleanup749.md):freshfull683rowcallbackreplaceslegacy500rownumericcap;21coveragechecks+3readerclockproperties+40native safetychecksPASS. Twofreshjobs11functions1194instructions/all8ownedprocessesretired. Destructorbodies/contextcleanup/stream/locale effects narrowed;NEW R08source-reader410→40C/freshtimeGetTimequantized408owner/recordingunfinished. F01inventory/F02transport associationcorrectedwithoutchangingstates. [Full checklistv51](../SaveLoadChecklist.md)118known/38scopedDONE/80outstanding/15blocked;79+1new-0closed=80,graphunestablished. No runtimechange/transfer/B7/adoption/gameplay/writes/performance grant;746pins/user709Cunchanged.\n'+rest,encoding='utf-8')
note=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save749.md'
with note.open('a',encoding='utf-8') as f:f.write('\n749A safety25f513e2b6af466aad81eb34c7deebd6/live234a6adbb6c749f9b3f52ff192f3d711 and749B safety9d48e6d19bc446849ccdb7e83feb78c4/live7798b1f1c6d54f8b80d765d546be5b1f passed40checks/11functions1194instructions/stablepins/all8ownedprocessesretired. Full683row40E6B0replaceslegacy500rowcap;coverage isnot transitiveeffectproof. NEW R08source-readerclockowner unfinished. See [749](../../../NativeLoadCleanup749.md) and Tools/Artifacts/Save749/native-review-A.json.\n')
receipts=[]
def submit(kind,request,fields):
    ident='codex-'+kind+'-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind=kind,created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])],**fields)
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(id=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failed;fulloutputretained:'+ident)
    print(ident,flush=True)
for request,targets in [
 ('claude-request-a14fc76794724d6683426940be255cfb',['codex-response-489cd8ae389b4882b6e8959c1cb44c05','codex-response-bd650101594440b6b54bca3a0d0a922b']),
 ('claude-request-ed6087c4f8ce42498cbccc543e48b9a6',['codex-response-90b123bcb9e3440fb40bf53bdbe56437','codex-response-df3e59aadc0d43c8939d247b76a5e155'])]:
    for ident in targets:
        old=read(ROOT/'Doc/AgentCoordination/responses'/(ident+'.json'));assert old['author']=='codex' and old['request_id']==request
    submit('resolution',request,dict(action='correct',targets=targets,supersedes=[],note='Correct747/748requirementassociation only:F01isimmutablecorpusinventory,F02isnativeS4SDtransport. Earlier nativefindings/sourcepins/testresults remainvalidwithinoriginalscope;no nativepreservation/gameplay acceptance hadbeenclaimed. Withdrawthoseownresponsesand replacewith749scopedresponsewhichpreservesfindingsandexplicitremaininggates. NevereditClaudeorolderrecords.'))
    submit('response',request,dict(disposition='partial',answer=d['scope'],verification_scope='21listingcoveragechecks+3readerclockproperties/8589936bucketendpoints+40nativeoperation safetychecks;twofreshjobs11functions1194instructions/all8ownedprocessesretired. Completecallback683rowsreplacesold500rowlisting;not fullcallee/alias/error graph. Checklistv51all118known/38scopedDONE/80outstanding/15blocked;NEW R08unfinished,0closed. F01/F02associationcorrected;all117oldIDs/states/parentsretained.',unknowns=d['limitations']+' Threefindings/errorsretained. No newUnity/frameperformance sample/delegation/originalexecution;user709Cunchanged.'))
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
