"""Publish strengthened immutable handoff evidence;do not edit Claude records."""
from pathlib import Path
from datetime import datetime,timezone
import json,uuid,hashlib,subprocess,traceback,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save833';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
evidence=[dict(path=rel,sha256=sha(ROOT/rel),scope='Selected originalTown05/actualTitle/private single canonical owner,ordinaryday0→1/settledframe/allhostretirement;no activeadoption/native/performance/savingacceptance.') for rel in ('Doc/CanonicalRestoreOwnership833.md','Tools/Artifacts/Save833/component-result-A.json')]
records=[]
try:
    for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
        ident='codex-response-'+uuid.uuid4().hex
        d=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.now(timezone.utc).isoformat(),evidence=evidence,request_id=request,
            answer='833selectedprivateL1/L2:actualguardedUnityTitle→genuineTown05singlecanonicalVM/GameSession/graphics/input/text/Sound/rawTimingowner;normalTick/Present/ordinarydayinput0→1/settledTownframe/callerunchanged/orderedallhostretirement. R02selectedintegrationclosed;R21settledgatealreadyclosed.135known44scopedDONE91outstanding15blocked/7P0;session3new4closed. User709Cunchanged;shippingload/writeandactiveTitleadoptiondisabled.',
            verification_scope='Frozen833ownedfactory+pureeachmemberfailure/reentry/priorfailure/noretry+genuineTownGameSession/inputordinal/budget/action/retirement+affectedordinarychain;exactUnity833AactualTitle/Townsingleowner/action/frame/retirement. First/settledrawhashesmatch830,priorvisualobservationsreused. Failed832testwrongTitle-vs-syntheticcallerexpectationretained;corrected833independent831baselinepass,runtime832unchanged. FB115–118retainmeasuredslowframes;failed832ownedcostsunknown. No focus/globalinput/desktop/protectedcontent/originalsavewrites.',
            unknowns='NormalUnityUpdate/runtimeoutcomevalidator/verifiedcandidatepause/transactionalactiveTitleadoptionnext. L3–L6/fullnative/wholecorpus/effectiveoriginalconfiguration/persistence/writers/restartload/2s/33ms/C3 remain. Restorationgraphincomplete;all retainedrequirements/stagespreserved. Partialdoesnotclosewholehandoff;continueimplementation.',disposition='partial')
        draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+ident+'.json')
        with draft.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
        p=subprocess.run(['C:/Python314/python.exe','-I','-S','-B',str(ROOT/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],cwd=ROOT,capture_output=True,timeout=60)
        (OUT/(ident+'.stdout.log')).write_bytes(p.stdout);(OUT/(ident+'.stderr.log')).write_bytes(p.stderr)
        if p.returncode:raise RuntimeError(p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace'))
        records.append(ident)
    with (OUT/'exchange-publication-A.json').open('x') as f:json.dump(dict(status='PUBLISHED_SCOPED_PARTIAL',responses=records),f,indent=2);f.write('\n')
    print('Published two immutable Codex ownership/selectedL2partialresponses;Claude records unchanged,wholehandoffstillpartial.')
except BaseException:
    raw=traceback.format_exc();p=OUT/'exchange-publication-failure-A.json'
    with p.open('x') as f:json.dump(dict(status='FAIL',raw=raw,published=records),f,indent=2)
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
    h['record_failure'](ROOT,dict(test='Save833 exchange publication',build='833scopedevidence',subsystem='workflow',classification='Retained coordination publication failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);raise
