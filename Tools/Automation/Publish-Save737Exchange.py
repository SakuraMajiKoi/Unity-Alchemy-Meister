"""Publish scoped private-load integration; retain unclosed takeover gates."""
from pathlib import Path
import json,uuid,datetime,hashlib,subprocess,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save737'
manifest=OUT/'component-result-A.json';d=json.loads(manifest.read_text());assert d['status']=='PASS_SCOPED_PRIVATE_CALLER_PREFIX'
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),evidence=[dict(path=manifest.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(manifest.read_bytes()).hexdigest(),scope=d['scope']+' '+d['limitations'])],request_id=request,disposition='partial',answer='Connected guarded initialized TitleLoadcaller to private733reconstruction. Owningthread/currentinstruction captures managed audio/flags/timer without backend/clock effects. ActualUnityfresh muted Sound/graphics and samecandidateSE execute12CALLBACK_LOADinstructions to retainedB7refusal, retire privateowners and compare observedcaller unchanged. No normal1A1dispatch/adoption/writes/userlauncher changes.',verification_scope='Frozen737B186545scoped component/regressionchecks;fresh737UnityAactualguardedroute/privateprefix and source/protected/fixturepins stable,ownedplayerretired,noframeexports. All measuredslowframes and failures retained. Fullchecklistv27:110known/32scopedDONE/78outstanding/15blocked;78+0new-0closed=78. Full dependency graphunestablished.',unknowns='Native audio preservation/helper/clock closure,retained nonpositiveSEbuffers,completecanonicalowner reconstruction/fullcallback/AE,independent outcome verification,session adoption,resumedgameplay/savewriting/2s/frame/C3acceptance remainopen. MCPcallgraph explicitly incomplete;observed caller snapshot is neither native preservation nor candidate defaults. Nextresolve B7preservation/backend/clock using concrete pairedcaller/candidate before extendingcallback.')
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    result=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,data in [('stdout',result.stdout),('stderr',result.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(data)
    receipts.append(dict(response=ident,request=request,draft=draft.relative_to(ROOT).as_posix(),exit=result.returncode))
    if result.returncode:raise RuntimeError('Publication failure retained: '+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
