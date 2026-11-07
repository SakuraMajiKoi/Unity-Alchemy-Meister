"""Strengthen handoff responses with actual selected L1frame;Claude publications stay immutable."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json,uuid,subprocess,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save828'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
pins=[dict(path=rel,sha256=sha(ROOT/rel),scope='Selected originalTown05/actualUnityTitle private canonical graph/firstnativeframe/callerretirement;no ordinaryaction/adoption/native/2s/33ms/savingacceptance.') for rel in ('Doc/CanonicalRestoreFirstFrame828.md','Tools/Artifacts/Save828/component-result-A.json')]
records=[]
try:
    for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
        ident='codex-response-'+uuid.uuid4().hex
        data=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.now(timezone.utc).isoformat(),evidence=pins,request_id=request,
            answer='828selected L1: actual guarded Unity Title→genuineTown05 reconstructed canonical private owner graph,complete callback+twoAE/caller/font/direct/ADV/images/input/Sound/recordedclock/movieframe;firstnativePresent1024x576Townoverview verified with ownedRGBA/hash. Caller unchanged andprivateownersretired. PublicStepFrame/adoption/shippingwritersstayblocked;user709Cunchanged.134known42scopedDONE92outstanding15blocked/8P0;batch0new0closed/session2new2closed.',
            verification_scope='Frozen828genuineMap/Town common firstframe/framebuffer and affectedordinaryhost/publication/refusal/guard regressions;exactUnity828AactualTitle/Town source/caller/framebuffer/retirement. Original player verifier stale9vs10reset failure retained;completed evidence revalidated offline at exact10,notrerun. FB103/104/105retain every slow complete row;privatefirst65.0523ms/privateprep14.1s unaccepted. No protectedpresentation/globalinput/focus/desktop/originalsavewrites.',
            unknowns='L2ordinaryauthoredaction/liveinputoutcome and transactionalactiveGameSessionadoption next;L3–L6/fullnative/wholecorpus/effectiveoriginalconfiguration/persistence/writers/restartload/2s/33ms/C3 remain. Restorationdependencygraph incomplete;all prior rows preserved. Continue autonomously;partial response does not close whole handoff.',disposition='partial')
        draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+ident+'.json')
        with draft.open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
        cmd=['C:/Python314/python.exe','-I','-S','-B',str(ROOT/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)]
        p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=60)
        (OUT/(ident+'.stdout.log')).write_bytes(p.stdout);(OUT/(ident+'.stderr.log')).write_bytes(p.stderr)
        if p.returncode:raise RuntimeError(p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace'))
        records.append(ident)
    with (OUT/'exchange-publication-A.json').open('x') as f:json.dump(dict(status='PUBLISHED_SCOPED_PARTIAL',responses=records),f,indent=2);f.write('\n')
    print('Published two immutable Codex selected-L1partialresponses;no Claude record edited or whole-handoff closure claimed.')
except BaseException:
    raw=traceback.format_exc();p=OUT/'exchange-publication-failure-A.json'
    with p.open('x') as f:json.dump(dict(status='FAIL',raw=raw,published=records),f,indent=2)
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
    h['record_failure'](ROOT,dict(test='Save828 exchange publication',build='Save828scopedevidence',subsystem='workflow',classification='Retained coordination publication failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,
        evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);raise
