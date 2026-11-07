"""Publish strengthened scoped handoff responses;never edit Claude records."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json,subprocess,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save853'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
pins=[dict(path=rel,sha256=sha(ROOT/rel),scope='Selected853guarded originalMap02/Town05 integration and complete retained requirement counts;physical Map entry/native/corpus/persistence/writer/2s/C3/graph completeness remain open. PublicationBcorrects a provenance-only attestation error,not runtime evidence.') for rel in (
    'Doc/CanonicalRestoreMap853.md','Tools/Artifacts/Save853/component-result-B.json','Tools/Artifacts/Save853/selected-integration-A.json','Tools/Artifacts/Save853/user-launcher-check-B.json','Tools/Artifacts/Save853/BudgetA/execution.json')]
published=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex
    data=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.now(timezone.utc).isoformat(),evidence=pins,request_id=request,
        answer='OriginalSAVE02MapMode now restores through independent rawmode/day+firstframe verification before Title replacement,then ordinary region/selector navigation reaches settledTown/day0unchanged in normalUnityUpdate. Same853binary retains originalTown05day0→1. Restored font/freshsurface/preview/target services reused. Savedparentreturn corrected from in-flight call7016to authenticated decodedcontinuation7028,preventing repeatedALLMAP. Native-source subset reused;no newcollection or shippingwriter. X12/X13/X14/X15/V13/A23close at selectedintegration scope;wholehandoff remains partial.',
        verification_scope='Frozen853.NET8.0.403six affected stages pass,including28Map checks/zeroactionVFSreads/ownedmusicadopt0→1/rebuild0→0;Town/caller179/boundary37/normalHost/guard regressions. FreshUnity6000.5.8f1build853Apassed before exactguardedMap and Townplayers. Actualmanualstartup/productionLoad/rawreceipt/changedcandidate+duplicate refusal/oldretirement/sameownedwindowdevicebind/normalUpdate/settledframe/newgraphSoundTimingretirement pass. ActiveMap2946rows/max25.545ms/4slow;Town1745/max25.37ms/3slow;none>=33. Allretainedcomplete slow rows ledgeredFB132–161. SafeMap/Townhashobservations reused;no protected content/userlog/desktop/globalinput/focus/originalsavewrite. Both persistent wrapperscheck-onlypassed;no userplayerlaunched.',
        unknowns='Mandatory physical/persistent newMap entry remains:PlayOriginalSavesMapModeDevelopment→Title→LoadData/firstpageSAVE02(thirdrow)→Town/day0unchanged. Startupjournal43.16s/loadconstructionframe52.76s remain farabove2s;not exactlaunch/readiness/nativeacceptance. Checklist125retains143known53scopedDONE90outstanding14blocked5P0;batch89start+7new-6closed=90. ConditionalW11policy boundbutnotexecuted.838failedMapsampleslost/unknown. FieldMode/STUDIO/VisualNovelMode and otheroriginalprofiles/repeatedLoad/native/wholecorpus/persistence/writers/C3/fullgraph remainopen. Next afterentryconfirmation:metadata-selectedzero-resource originalFieldModesave and ordinaryaction. Priorfailedstages/oracles/124msframe/sourceversion/provenanceerrors retained,not erased.',
        disposition='partial')
    draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+ident+'.json')
    with draft.open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
    p=subprocess.run(['C:/Python314/python.exe','-I','-S','-B',str(ROOT/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],cwd=ROOT,capture_output=True,timeout=60)
    (OUT/(ident+'.stdout.log')).write_bytes(p.stdout);(OUT/(ident+'.stderr.log')).write_bytes(p.stderr)
    assert p.returncode==0,p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace')
    published.append(ident)
with (OUT/'exchange-publication-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PUBLISHED_SCOPED_PARTIAL',responses=published),f,indent=2);f.write('\n')
print('Published853Map/Town integration partialresponses for C020/C021;Claude records unchanged.')
