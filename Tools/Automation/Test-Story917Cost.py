"""One fresh guarded00 diagnostic;unchanged normal916failure remains retained."""
from pathlib import Path
import csv,hashlib,json,runpy,sys,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save917/UnityDiagnosticA';BASE=ROOT/'Tools/Automation/Test-TitleRestore916Story00.py'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
assert read(ROOT/'Tools/Artifacts/Save917/VerifiedA/execution.json')['status']=='PASS_FOCUSED_COST_ROLE_AND_EXISTING_ACCOUNTING_REGRESSIONS'
assert read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad917A/execution.json')['status']=='PASS'
OUT.mkdir(exist_ok=False)
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
create('intent.json',dict(baseVerifier=dict(path=BASE.relative_to(ROOT).as_posix(),sha256=sha(BASE)),
  reason='Normal91600ENTERMAP45.482ms failure. One fresh917 addsopt-inVMwall/kernel/managed/loop/CPU andheader/read/black/variant observations.No guessed performancechange. Fullstate/value audits A/B/C proceed fromexistingmappings separately.',
  scope='Diagnosticobserver overhead possible;not normal/native/performanceacceptance. Numericids/costsonly,opaque scene/voice/pre-readbackguard;onlysafeTitlePNG. No userlauncherchange.'))
try:
    source=BASE.read_text(encoding='utf-8-sig');needle="assert '--canonical-diagnostic-quiet' in cmd";assert source.count(needle)==1
    source=source.replace(needle,"cmd+=['--canonical-restore-cost902']\n"+needle)
    (OUT/'derived-verifier.py').open('x',encoding='utf-8').write(source)
    sys.argv=[str(BASE),'CodexLoad917A','CodexLoad917Story00PlayerA']
    try:exec(compile(source,str(OUT/'derived-verifier.py'),'exec'),{'__file__':str(BASE),'__name__':'__main__'})
    except SystemExit as e:
        if e.code not in (None,0):raise
    run=ROOT/'Tools/Artifacts/Frontend576/CodexLoad917Story00PlayerA';result=read(run/'execution.json')
    assert result['status']=='PASS_ACTUAL_GUARDED_SC0000_SUCCESSOR_TITLE_AND_UNITY_GAMEPLAY'
    with (run/'Reference/restore902-vm-costs.tsv').open(encoding='utf-8-sig',newline='') as f:rows=list(csv.DictReader(f,delimiter='\t'))
    assert rows and [int(x['pass']) for x in rows]==list(range(1,len(rows)+1))
    assert all(x['hasTrace']=='True' and x['accountingValid']=='True' for x in rows)
    active=[x for x in rows if x['phase']=='active'];private=[x for x in rows if x['phase']=='private-precommit']
    target=[x for x in active if x['source']=='ENTERMAP.BIN' and x['offset']=='6E0' and x['label']=='native-graphics-wait-requested'];assert len(target)==1
    with (run/'Reference/restore917-image-costs.tsv').open(encoding='utf-8-sig',newline='') as f:images=list(csv.DictReader(f,delimiter='\t'))
    assert images and all(x['completed']=='True' for x in images)
    #902incrementsPassesonlyatEnd;917recordsitinside theouterpass.
    selected=[x for x in images if int(x['passBefore'])==int(target[0]['pass'])-1]
    log=(run/'Player.log').read_text(encoding='utf-8-sig');assert ' dropped=0 numericOnly=True diagnostic=True guarded=True' in log
    old=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad916Story00PlayerA/execution.json')
    assert old['outcome']['sha256']==result['outcome']['sha256']
    create('execution.json',dict(status='PASS_FUNCTIONAL_AND_COMPLETE_NUMERIC_ATTRIBUTION',vmRows=len(rows),active=len(active),private=len(private),imageRows=len(images),target=target[0],targetImageCalls=selected,
        targetImageSums={k:sum(float(x[k]) for x in selected if x[k]!='NA') for k in ('headerMs','blackMs','variantMs','totalMs')},
        targetImageUnknown={k:sum(x[k]=='NA' for x in selected) for k in ('headerMs','blackMs','variantMs')},
        cpuUnavailable=sum(x['cpuStatus']!='available' for x in rows),scope='One diagnosticroute,unchanged guardedoutcome/retirement. Original916normal45.482ms/899/903 failures unresolveduntilindependentlyattributed. CPUcounterscoarse,noschedulerinference. Notnormal/actualscene/native/performance/2s/C3acceptance.'))
    print(json.dumps(dict(status='PASS_917_ATTRIBUTION',target=target[0],imageCalls=len(selected))),flush=True)
except BaseException:
    raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
    h['record_failure'](ROOT,dict(test='917guarded00costattribution',build='CodexLoad917A',subsystem='performance',classification='Retained bounded diagnostic failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print(raw,flush=True);raise SystemExit(1)
