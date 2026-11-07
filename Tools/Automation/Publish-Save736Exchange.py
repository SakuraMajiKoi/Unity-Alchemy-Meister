"""Publish the concrete takeover boundary without closing unverified C3 work."""
from pathlib import Path
import json,uuid,datetime,hashlib,subprocess,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save736'
manifest=OUT/'component-result-B.json';d=json.loads(manifest.read_text());assert d['status']=='PASS_SCOPED_INITIALIZED_TITLE_LOAD_CALLER_GUARD'
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),evidence=[dict(path=manifest.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(manifest.read_bytes()).hexdigest(),scope='Frozen735/736guarded thumbnail/menu/input/caller proofs,allretainedfailures/frames/checklistcopies;no native load/adoption/gameplay acceptance.')],request_id=request,disposition='partial',answer='735/736continue takeover into actualTitleLoad:10originalDATheaders/10header-onlyblackthumbnailresources→pinnedTownslot5→nativeconfirmation→authoredpreload→unchanged1A1@2D28guard. EarlyTitleSAVEinputownerbindingfixed;default row rejection samefinal736CbinaryPASS. No originalthumbnail pixels/sceneCG/voice/globalinput/capture/originalprocess orsavewrites;user709Cunchanged.',verification_scope='736D8973component/regressionchecks+3metriccasesPASS. Actualownedhiddenmuted736UnityCloadcaller anddefaultrejection,samefrozenbinary;source/protected/331DATand331STHheaderpinsstable,ownedprocessesretired,noframes. NEW I05narrowintegrationDONE. Fullchecklistv25:110known/32scopedDONE/78outstanding/15blocked;78+1new-1closed=78. Five736runsall33slowrows/7794complete,8>=33retained;readiness~37sorworseunaccepted.',unknowns='Native1A1didnotexecute;componentfrontier12CALLBACK_LOADinstructions/B7unchanged. A16/A17/A18fullcallerpreservation/helperclosure,source/global/settings/history/resource/clock/audio/input restoration,fullcallback/prologues/AE,independent reconstructedoutcome/adoption,actual resumedgameplay/writing/2s/C3andplaytesterreadinessremainopen. Observedcallerflags0/BGM36/fade0/0/inputslot2areobservationsonly,notdefaults/preservationcertificate;D5x42countsreentrydispatches. Full dependency graphunestablished. Nextbindprivate733reconstruction tothisconcretecaller,resolveB7owners/preservation before adoption.')
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    cmd=[sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()]
    result=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=90)
    with (OUT/(ident+'-publish.stdout.log')).open('xb') as f:f.write(result.stdout)
    with (OUT/(ident+'-publish.stderr.log')).open('xb') as f:f.write(result.stderr)
    receipts.append(dict(response=ident,request=request,draft=draft.relative_to(ROOT).as_posix(),exit=result.returncode))
    if result.returncode:raise RuntimeError('Publication failure retained: '+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
