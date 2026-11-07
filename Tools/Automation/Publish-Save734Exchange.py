"""Publish a scoped implementation update using only Codex-owned drafts."""
from pathlib import Path
import datetime,hashlib,json,uuid

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save734'
manifest=ROOT/'Tools/Artifacts/Save734/component-result-A.json'
evidence=[dict(path=manifest.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(manifest.read_bytes()).hexdigest(),scope='734scoped original-header VMandactualUnityTitle-load verification,expected1AFrefusal,retained failures/framebudget/checklist copies;no load/adoption/gameplay acceptance.')]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    assert (ROOT/'Doc/AgentCoordination/requests'/(request+'.json')).is_file()
    ident='codex-response-'+uuid.uuid4().hex
    draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),evidence=evidence,
        request_id=request,disposition='partial',
        answer='734continues takeover into actual canonicalTitle-load: opt-in fixed292byte DAT header owner andVM1A0success/failure/alias ordering.6489checks/331original headers+18legacy+13guardPASS. Fresh734UnityArealTitle item1→SAVEexecutes10header queries/2920bytes and stopsat unchanged1AF@6C5Cbefore protectedpreview/load. No original process,thumbnail pixels/voices,global input/desktop capture,shipping write or session replacement. Currentuserplayers709C unchanged.',
        verification_scope='Frozen734Dheadless and734UnityAbuild/ownedhiddenmutedplayer;331DATfixture/source/protected pinsstable,ownedprocessretired,no frames exported. Full four-stage109row checklistv21retained:31scopedDONE/78outstanding/15blocked;0new/0closed. FB075all4over16.67rowsretained;2LOGO>=33and~44ssetup failperformance/readiness acceptance.',
        unknowns='NextactualUIdependencyisexistingF07:1AFthumbnail resource replacement/lifetime and agent-safe header-onlyblack producer. Shared preview/settings/history/fullfile combination and later1A1callerA16/A17/A18,fullcallback/ordinaryprologues/AE,independent outcome/adoption,resumedgameplay,2s/native/C3andshipping persistence remainopen. Pre-thumbnail flags0/BGM36/progress0/step0/inputslot2 are observed metadata only,not defaults/preservation proof;old candidateB7frontier unchanged.')
    with draft.open('x',encoding='utf-8') as stream:json.dump(record,stream,indent=2);stream.write('\n')
    receipt=OUT/(ident+'-draft.json')
    with receipt.open('x',encoding='utf-8') as stream:json.dump(dict(draft=draft.relative_to(ROOT).as_posix(),response=ident,request=request),stream,indent=2);stream.write('\n')
    print(draft.relative_to(ROOT).as_posix())
