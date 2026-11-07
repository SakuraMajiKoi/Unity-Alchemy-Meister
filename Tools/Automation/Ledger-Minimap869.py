"""Retain863–869 measurements; judge normal869active profiles independently of pixel diagnostics."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save869/BudgetA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
OUT.mkdir(exist_ok=False)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'))
reg=h['load'](ROOT,'Doc/WorkflowFailures.json');ledger=read(ROOT/'Doc/FrameBudgetLedger.json');records=[]
assert not any(x['title'].startswith(('Save863','Save864','Save865','Save868','CodexLoad863','CodexLoad869')) for x in ledger['entries'])
def record(name,count,samples,maximum,scope,evidence,partial=0):
    slow=[x for x in samples if x['ms']>16.67];above=sum(x['ms']>=33 for x in slow)
    p=OUT/(name+'-budget-A.json')
    with p.open('x',encoding='utf-8') as f:
        json.dump(dict(count=count,slow=slow,above33=above,maximumMs=maximum,partial=partial,scope=scope,
            evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in evidence]),f,indent=2)
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
    entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,
        likelyCause='Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.',
        likelySolution='Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.',failureIds=[],
        observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(slow),above33=above,partial=partial)))])
    if above:
        raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,max{maximum}ms'
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build='Save869',subsystem='performance',
            classification='Retained measured hard-budget observation; see setup/diagnostic or active scope',normalized_signature=raw,raw_signature=raw,
            evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
    ledger['entries'].append(entry)
    result=dict(name=name,ledger=ident,count=count,slow=len(slow),above33=above,maximumMs=maximum,partial=partial)
    records.append(result);print(json.dumps(result))

for milestone in range(863,869):
    root=ROOT/f'Tools/Artifacts/Save{milestone}/VerifiedA'
    if not root.exists():continue
    samples=[];count=0;maximum=0;files=[]
    for filename,phase in [('field855/restore-field855-first.json','Fieldfirst'),('map837/restore-map839-first.json','Mapfirst')]:
        p=root/filename
        if p.exists():
            d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
            samples.extend(dict(phase=phase,ms=x['Milliseconds'],sample=x) for x in d['frames'])
    for filename,phase in [('field855/restore-field855-action.json','Fieldaction'),('map837/restore-map838-action.json','Mapaction')]:
        p=root/filename
        if p.exists():
            d=read(p);files.append(p);count+=d['complete'];maximum=max(maximum,d['maximum'])
            samples.extend(dict(phase=phase,ms=x['ms'],sample=x) for x in d['samples'])
    if (root/'townRegression/restore-owned832.json').exists():
        for name in ['restore-frame824.json','restore-action829.json']:
            p=root/'townRegression'/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
            samples.extend(dict(phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
        p=root/'townRegression/restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
        samples.extend(dict(phase='Townbudget',ms=x['ms'],sample=x) for x in d['budgetSamples832'])
    if files:
        record(f'Save{milestone} retained headless complete passes',count,samples,maximum,
            'Every exported complete first/action/budget pass, including failed864first-frame samples. Pixel/readback diagnostic where enabled; no native/Unity/physical/2s acceptance.866oracle failure and867built-only produced no ordinary pass samples.',files)
    p=root/'field855/minimap863-phases.json'
    if p.exists():
        d=read(p);values=[dict(phase=i,ms=x['CaptureMilliseconds']) for i,x in enumerate(d)]
        record(f'Save{milestone} pixel diagnostic captures',len(values),values,max(x['ms'] for x in values),
            'Explicit diagnostic GPU readback/hash/region check cost, not a representative active game frame; may overlap containing frame measurement. Samples are not globally disjoint.',[p])

runs=[('CodexLoad863FieldReproA',False),('CodexLoad869FieldPixelsA',False),
    ('CodexLoad869FieldPlayerA',True),('CodexLoad869MapPlayerA',True),('CodexLoad869TownPlayerA',True)]
for name,normal in runs:
    run=ROOT/'Tools/Artifacts/Frontend576'/name;e=read(run/'execution.json')
    assert e['ownedProcessRetired'] and not e['changedPins']
    assert e['status'] in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','CAPTURED_MINIMAP_REPRO_DIAGNOSTIC')
    log=(run/'Player.log').read_text(encoding='utf-8-sig')
    first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log);assert first
    samples=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
    assert samples
    record(name+' private precommit probe',int(first[1]),samples,max(x['ms'] for x in samples),
        'Complete private candidate passes before verified replacement; cold setup/native readback/upload. Loading/2s remains unaccepted.',[run/'Player.log',run/'execution.json'])
    captures=[dict(phase=m[1],ms=float(m[2])) for m in re.finditer(r'CANONICAL_MINIMAP863 stage=(\S+).*? captureMs=([0-9.]+)',log)]
    if normal:assert not captures
    elif captures:
        assert len(captures)==3
        record(name+' pixel diagnostic captures',len(captures),captures,max(x['ms'] for x in captures),
            'Explicit GPU readback/hash/region diagnostic cost. Overlaps diagnostic Update frame; not a normal active workload or native parity.',[run/'Player.log',run/'execution.json'])
    for relative,phase in [('frame-journal.tsv','oldTitle'),('Reference/restore834-frame-journal.tsv','restoredUpdate')]:
        p=run/relative;count=partial=0;samples=[];maximum=0
        with p.open(encoding='utf-8-sig',newline='') as f:
            for i,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
                try:
                    values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
                    if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError('partial')
                except (KeyError,ValueError,TypeError):partial+=1;continue
                count+=1;ms=max(values[:2]);maximum=max(maximum,ms)
                if ms>16.67:samples.append(dict(frame=i,ms=ms,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],values=values))
        record(name+' '+phase,count,samples,maximum,
            'All complete measured rows. OldTitle includes construction/loading. '+('Normal active complete publication/action, without diagnostic readbacks.' if normal else 'Pixel diagnostic workload with explicit readback; not normal active performance acceptance.')+' Partial rows remain unknown; native/wholegame/2s/C3 open.',[p,run/'execution.json'],partial)

(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n')
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
active=[x for x in records if x['name'] in [name+' restoredUpdate' for name,normal in runs if normal]]
assert len(active)==3
passed=all(x['above33']==0 and x['partial']==0 for x in active)
with (OUT/'execution.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PASS_RETAINED_COMPLETE_MEASUREMENTS' if passed else 'FAIL_ACTIVE_BUDGET_OR_COVERAGE',
        records=records,activeHardBudgetPassed=passed,
        limits='Diagnostic capture/private/setup/failed samples retained with scope, not gameplay or2s acceptance. Every exported measured slow complete pass ledgered. Complete restoration graph/native/wholegame/C3 remain open.'),f,indent=2)
if not passed:raise SystemExit(1)
