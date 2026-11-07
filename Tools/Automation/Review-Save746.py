"""Retain bounded sort-family closure and failed reproduction; no native execution."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save746'
ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
collections=[('7b5d2c964cdd44f1b5f706200395127d',{'00425450'}),('8943c7b2c5a14ee98626f989a4937406',{'00424c90','00423830','00423720','00425070'}),('9f826bdb3e6d4195bb575d8ec28444d9',{'004244c0','00418f30'}),('3c24e0c67b0b45b08d41a34a2c6f0cab',{'00423940','00418150'})]
facts=[]
for attempt,targets in collections:
    folder=ATT/attempt;result=read(folder/'result.json')
    assert result['status']=='PASS' and result['process']['active_processes_after']==0
    for row in result['acceptance']['functions']:
        if row['address'] not in targets:continue
        p=folder/'exports'/('function-'+row['address']+'.txt');assert sha(p)==row['disassembly_sha256']
        rows=[re.fullmatch(r'([0-9a-f]{8})\s+(\S+)\s*(.*)',s).groups() for s in p.read_text(encoding='utf-8').splitlines() if re.match(r'^[0-9a-f]{8}  ',s)]
        assert len(rows)==row['instructions'];starts={a for a,_,_ in rows}
        branches=[dict(at=a,target=v) for a,op,v in rows if op.startswith('J') and v.startswith('0x') and v[2:].zfill(8) not in starts]
        calls=[dict(at=a,target=v) for a,op,v in rows if op=='CALL']
        absoluteMemory=[dict(at=a,operand=v) for a,_,v in rows if re.search(r'\[0x[0-9a-f]+\]',v)]
        facts.append(dict(address=row['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),calls=calls,outsideBranches=branches,absoluteMemory=absoluteMemory))
known={r['address'] for r in facts};assert len(known)==9 and sum(r['instructions'] for r in facts)==1025
assert all(not r['outsideBranches'] and not r['absoluteMemory'] and all(c['target'].startswith('0x') and c['target'][2:].zfill(8) in known for c in r['calls']) for r in facts)
for r in facts:
    if r['address'] in ('00423940','00418150'):assert not r['calls']
for ident in ('f56aa48c92c847d285d1bd8f2865a9d8','f11a85f2907b49949d5e3482a54aae15'):
    d=read(ATT/ident/'result.json');assert d['status']=='PASS' and d['tests']==20
a=read(OUT/'HeadlessA/sort746/sort746.json');b=read(OUT/'HeadlessB/sort746/sort746.json')
assert a['checks']==142 and len(a['failures'])==49 and b['checks']==211 and b['status']=='PASS'
create(OUT/'native-review-A.json',dict(status='SCOPED_NORMAL_OWNED_ROW_SORT_REVIEW',functions=facts,instructions=1025,newInstructions=316,newFunctions=4,nativeSafetyChecks=40,ownedProcessesRetired=8,
    review='Primary checked complete nine numeric listings against managed signed two-key/whole-row insertion,median,partition,recursion and heap control flow. Closed direct call/branch family for valid disjoint stack/owned row storage;no indirect calls,imports or absolute memory in these listings. This is static evidence,not original-process differential execution.',
    frontierCorrection='745remaining4244C0/418F30were the known frontier,not a complete closure claim.746A exposed423940and418150;746B confirms both leaves.423720makeheap also calls418150directly.',
    constants={'425466':'insertion row limit0x20','4244D1':'inclusive endpoint distance>0x28 uses sampled median','4244DF':'sample count/8','42547F..425492':'positive budget=half+quarter','418F6A..418F79':'equal children select right'},
    oracles='211checks/116cases;142original checks retained,49pre-fix failures. Independent LINQ unique two-key ordering;native branch-derived literal equal-key partition33 and heap4 goldens;sampled median/equal-group goldens;random duplicate-key tests verify ordering/permutation only,not exact tie-oracle.',
    limits='V12normal owned-row ordering only. No malformed-pointer/invalidextent/allocation-error equivalence,whole D5vector/input/host closure,native physicalclock/controller,caller audio/timer preservation,B7/AE/load/adoption/writes/gameplay/2s acceptance.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'HeadlessA/sort746.stderr.log'
h['record_failure'](ROOT,dict(test='Save746 pre-fix native timed sort',build='746HeadlessA',subsystem='VM/native timed rows',classification='Expected pre-fix regression reproducer',normalized_signature='timestamp-only comparator and stable ties differ from native signed two-key sort',raw_signature=p.read_text(encoding='utf-8'),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
for number,raw in enumerate(('Get-Content Tools/Automation/Save-Load-Checklist.py: path does not exist; guessed filename instead of rg discovery.','rg Doc/NativeTimedClock742.md: path does not exist; guessed filename instead of rg discovery.'),1):
    p=OUT/('tooling-failure-'+str(number)+'.json');create(p,dict(diagnostic=raw,correction='Discovered real paths using rg --files;no failed command repeated;no source/test/game impact.'))
    h['record_failure'](ROOT,dict(test='Save746 documentation path lookup '+str(number),build='746tooling',subsystem='workflow',classification='Avoidable tooling path error',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
create(OUT/'risk.json',dict(change='Native-input D5 only now uses recovered normal16byte-row sort;clock-only legacy method unchanged. Full regression justified by timed callback ordering and serialized VM state. FrozenHeadlessB then freshUnity exactbinary route reaches42row sort once before existing guardedload.',delegation='Primary retained coupled native/VM integration;no delegation or model routing assertion.',uncovered='Original process differential/native malformed pointer/allocation/wholehost preservation and resumed gameplay remain open.'))
print('Nine-function normal sort closure pinned;49pre-fix failures and2tooling errors retained.')
