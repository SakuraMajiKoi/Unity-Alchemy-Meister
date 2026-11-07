"""One fresh903 guarded Map route with complete numeric VM attribution."""
from pathlib import Path
import csv,hashlib,json,runpy,sys,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save903/UnityDiagnosticA'
BASE=ROOT/'Tools/Automation/Test-TitleRestore873.py'
PIN='82cec13eaa714629900554f5f4930f295ba5334e3c112922afa0ee32f7e868e9'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
assert sha(BASE)==PIN and read(ROOT/'Tools/Artifacts/Save903/VerifiedA/execution.json')['status']=='PASS_FOCUSED_VM_COST_AND_HOST_REGRESSIONS'
assert read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad903A/execution.json')['status']=='PASS'
OUT.mkdir(exist_ok=False)
def create(name,value):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
create('intent.json',dict(status='PLANNED_SINGLE_FRESH_DIAGNOSTIC',baseVerifier=dict(path=BASE.relative_to(ROOT).as_posix(),sha256=PIN),
    scope='Exactoncebuilt903;originalSAVE02Title/Map/Town via unchanged production admission/input,outcome-before-replacement and allowner retirement. Only opt-in numeric wall/kernel/managed/preloop/current-threadCPU measurements added. Diagnostic observer overhead possible;not normal/native performance acceptance or resolution of old899outlier.',
    reason='902component fixtureheaderfailure retained;903corrects onlyfixture,790new+existinghost/guard/policychecks pass. Newcode explicitly addresses missing attribution of original89933.297msVMslice;no third unchangedrun. Same target25252instructions/ENTERMAP0x6E0 must be reached.',
    reusable='899source/rootmap/townfirst-settledhashmetadata;all899functionalprofiles and normal-frame failures retained. No user-presentation output or game-owned image viewing is required.'))
try:
    source=BASE.read_text(encoding='utf-8-sig');needle="assert '--canonical-user-room-presentation700' not in cmd"
    assert source.count(needle)==1
    source=source.replace(needle,"cmd+=['--canonical-restore-cost902']\n"+needle)
    (OUT/'derived-verifier.py').open('x',encoding='utf-8').write(source)
    sys.argv=[str(BASE),'CodexLoad903A','CodexLoad903MapPlayerA','map']
    try:exec(compile(source,str(OUT/'derived-verifier.py'),'exec'),{'__file__':str(BASE),'__name__':'__main__'})
    except SystemExit as e:
        if e.code not in (None,0):raise
    run=ROOT/'Tools/Artifacts/Frontend576/CodexLoad903MapPlayerA'
    result=read(run/'execution.json');assert result['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'
    with (run/'Reference/restore902-vm-costs.tsv').open(encoding='utf-8-sig',newline='') as f:rows=list(csv.DictReader(f,delimiter='\t'))
    assert rows and [int(x['pass']) for x in rows]==list(range(1,len(rows)+1))
    assert all(x['hasTrace']=='True' and x['accountingValid']=='True' for x in rows)
    assert all(x['cpuStatus']=='available' and x['cpuError']=='0' for x in rows),'CPUavailability unknown;retain failure without inventing counters'
    active=[x for x in rows if x['phase']=='active'];private=[x for x in rows if x['phase']=='private-precommit']
    assert active and private
    target=[x for x in active if x['source']=='ENTERMAP.BIN' and x['offset']=='6E0' and x['label']=='native-graphics-wait-requested']
    assert len(target)==1 and int(target[0]['instructions'])==25252
    old=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad899MapPlayerA/execution.json')['outcome']
    assert all(result['outcome'][key]==old[key] for key in ['firstMapSha256','sha256','before','after'])
    log=(run/'Player.log').read_text(encoding='utf-8-sig')
    marker='CANONICAL_RESTORE902_COST samples='+str(len(rows))+' privatePasses='+str(len(private))+' dropped=0 numericOnly=True diagnostic=True guarded=True'
    assert marker in log
    create('execution.json',dict(status='PASS_FRESH_MAP_FUNCTIONAL_AND_COMPLETE_VM_ATTRIBUTION',rows=len(rows),active=len(active),private=len(private),
        target=target[0],maxima={key:max(float(x[key]) for x in active) for key in ['totalMs','preLoopMs','kernelMs','managedMs','loopOverheadMs','maxKernelMs','maxManagedMs']},
        csv=dict(path=(run/'Reference/restore902-vm-costs.tsv').relative_to(ROOT).as_posix(),sha256=sha(run/'Reference/restore902-vm-costs.tsv')),
        unchangedSafeHashes=True,scope='Numeric metadata only;actualsource-ownedinput/outcome/allretirement and complete ownedVMpassdiagnostics. Calling-thread CPU account precision/boundary skew not schedulerproof. Original899Mapoutlier unresolved unless later independently attributed;no userlauncher change or normal/native/allcorpus/performanceacceptance.'))
    print(json.dumps(dict(status='PASS_FRESH_MAP_VM_ATTRIBUTION',target=target[0],active=len(active))),flush=True)
except BaseException:
    raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
    h['record_failure'](ROOT,dict(test='903guardedMap attribution',build='CodexLoad903A',subsystem='performance',classification='Retained fresh diagnostic failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print(raw);raise SystemExit(1)
