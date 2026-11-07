"""Publish the sealed audit/foundation without closing the broad handoff request."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save770';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
evidence=[];limits=[]
for number in ('769','770'):
    p=ROOT/'Tools/Artifacts'/('Save'+number)/'component-result-A.json';d=json.loads(p.read_text());assert all(sha(ROOT/e['path'])==e['sha256'] for e in d['evidence'])
    evidence.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=d['scope']+' '+d['limitations']));limits.append(d['limitations'])
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer='769batches13nativehelpers760instructions/60safetychecks/1832scopedchecks,identifiesNEW R17startupstatus/module/lifecycleandretains711logicalcodecproof/existingguard.770implementsopt-inrawData-clockrecordingonexistingowner,explicitnativeWinMMversussyntheticsource/orderedDataoperations/version2rawserialization/replay/refusal;1396freshBcomponentchecksafterprimaryretirementreviewcorrection. Defaultjournal1/nativebootstrap/developmentselectionunchanged;fullnativeData/privatecandidate/rawepochresume notintegrated. Allpriorrequirementsandfailuresretained;no shippingload/write/adoption enabled.',verification_scope='Two sealed scoped milestones;'+ ' '.join(e['scope'] for e in evidence),unknowns='Fullrestorationgraphnotaudited:730nativefrontiers/root/alias/virtual/import/error/async/ownercompletenessunestablished. R15->R02/R05/R07rawobservation-publication/retirementdependencyexplicit;in-flightoverlapunaccepted. NativeData408/40C/410/callback/B7/AE/source/clock/audio/input/resource/outcome/adoption/writer/gameplay/2s/33msgatesretained.130known40scopedDONE90outstanding15blocked. Verifiedinternalplayer768A/user709Cunchanged;autonomousnativeauditcontinues.',evidence=evidence)
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    result=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',result.stdout),('stderr',result.stderr)]:
        with (OUT/(ident+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
    assert result.returncode==0,'Publication failed;full logs retained'
    receipts.append(dict(response=ident,request=request,exit=result.returncode));print(ident,flush=True)
with (OUT/'exchange-receipts-A.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
