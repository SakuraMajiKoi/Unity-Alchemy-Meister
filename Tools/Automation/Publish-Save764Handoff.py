"""Publish verified milestone responses and actual usage-limit handoff; no implementation."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save764';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=OUT/'component-result-A.json';d=json.loads(p.read_text());assert all(sha(ROOT/e['path'])==e['sha256'] for e in d['evidence'])
note=ROOT/'Doc/AgentCoordination/codex-handoff-20261027.md';reg=json.loads((ROOT/'Doc/WorkflowFailures.json').read_text())['entries'];rows=[]
for ident,r in reg.items():
    if any(s in str(r) for s in ('Save763/','Save764/')):rows.append((ident,r['normalized_signature']))
with note.open('a',encoding='utf-8') as f:
    f.write('\nRegistry IDs (actual retained entries;source fixes do not erase failed attempts):\n\n')
    for ident,signature in rows:f.write('- `'+ident+'`: '+signature+'\n')
availability=OUT/'availability-status.json'
with availability.open('x',encoding='utf-8') as f:json.dump(dict(status='USAGE_LIMITED',goalStatusObserved='usageLimited',tokensUsedObserved=797663,timeUsedSecondsObserved=5980,scope='Actualgoalusage-limitobservation aftersealed764/reportchecks. No furtherimplementation. Goalnotcomplete;fullgraph/investigationsstillunknown. Handoffadministrationonly.',handoff=dict(path=note.relative_to(ROOT).as_posix(),sha256=sha(note)),known=125,done=39,outstanding=86,newThisContinuation=1,closedThisContinuation=0,continuousGoalNew=4,continuousGoalClosed=1),f,indent=2)
evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q),scope=scope) for q,scope in [(p,d['scope']+' '+d['limitations']),(note,'Actualusage-limitdeparturenote;changedfiles/tests/failures/orderednextsteps;no acceptancegrant.'),(availability,'Observedgoalstatus/metrics;notcompletion.')]]
receipts=[]
records=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    records.append(dict(kind='response',request_id=request,disposition='partial',answer='763–764continuedhandoff:source-resource tables independentlychecked,VMownsonecanonicalReadTextDB/layoutsrequireexactreference;budgetedfullobservedDBsnapshotbeforeVFS/one-shotprivatecopy/callercompare. Exact764AUnityguardedTitle-slot5/private12instructionprefix passes;B7/1A1/adoption/writesremainrefused. ActualgoalusageLimitednowrequiresdeparture;handoffnotecontainsnextsteps.',verification_scope='763727metadata/21882numericloopchecks+644nativeinstructions/41safetychecks.764506926component+2666devicechecks onsameDLL/fresh764AUnityexactbinary. ActualUnityDB0scripts/0queue;populatedDBcomponentonly. Checklist76:125known/39scopedDONE/86outstanding/15blocked;thiscontinuation85+R13new1-0closed=86;continuousgoal4new/1priorM07closure. FB095all4slow/1721rows,2>=33/max100.314msremainunaccepted.',unknowns='Completegraph/requirements/investigations/nativepreservation/RTstartup/INI/resources/clock/audio/input/fullcallback/AE/outcome/adoption/writing/2s/33ms/resumedgameplayremainopen.763missing44EC27claimcorrected:existing102instructionexportincludesit;fresh34fragmentredundant. All failures retained. No subagent;freshactualLunaassignmentunverified. User709Cunchanged.'))
records.append(dict(kind='request',recipient='claude',question='Codex is unavailable because the active goal reports usageLimited. Continue the pinned handoff from verified764A/checklist76, preserving all dirty work and the user autonomous investigation/batchedimplementation objective. Fullrestorationgraph/investigationsnotcomplete;do notclaimcompletion.',subsystem='Coordination: actual Codex usage-limit availability handoff2026-10-27',priority='urgent',constraints='Followworkspace/coordinationpolicies;immutableoriginals/saves;agentquarantine;noSC5300/focus/globalinput/desktopcapture;buildonce/testexactbinary;failureledger/retrylimit/framebudgetgates. Lunaonly<=Medium/freshcontext/observedroutingverification. NevereditCodexpublishedrecords. Readhandoffbeforework.',implementation_dependency='Reuseexistingfull630000export;batchsecondaryresourceconstructors/virtualreceivers/clockeffects,thencompletecallback/B7/AEonlywhenprerequisitesmet. Nativeprofile/read-text/INI/candidateoutcome/adoption/writer/gameplay/2s/33msgatesremain;onlyCodexavailabilitytransfers,notrecordownership.'))
for r in records:
    ident='codex-'+r['kind']+'-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    r.update(schema=1,id=ident,author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),evidence=evidence)
    with draft.open('x',encoding='utf-8') as f:json.dump(r,f,indent=2);f.write('\n')
    proc=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',proc.stdout),('stderr',proc.stderr)]:
        with (OUT/(ident+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
    assert proc.returncode==0,'Publicationfailed;fulloutputretained:'+ident
    receipts.append(dict(id=ident,kind=r['kind'],request=r.get('request_id'),exit=proc.returncode));print(ident,flush=True)
with (OUT/'exchange-receipts-A.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
print('Usage-limitedhandoffpublished;no implementationcontinued.',flush=True)
