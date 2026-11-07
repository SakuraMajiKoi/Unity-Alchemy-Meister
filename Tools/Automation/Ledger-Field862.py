"""Retain all measured slow frames from the guarded manual-startup regression/fix."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save862/BudgetA';OUT.mkdir(exist_ok=False);milestone='862'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'))
reg=h['load'](ROOT,'Doc/WorkflowFailures.json');ledger=read(ROOT/'Doc/FrameBudgetLedger.json');records=[]
def record(name,count,samples,maximum,scope,evidence,partial=0):
    slow=[x for x in samples if x['ms']>16.67];above=sum(x['ms']>=33 for x in slow)
    p=OUT/(name+'-budget-A.json')
    with p.open('x',encoding='utf-8') as f:
        json.dump(dict(count=count,slow=slow,above33=above,maximumMs=maximum,partial=partial,scope=scope,
            evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in evidence]),f,indent=2);f.write('\n')
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
    entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,
        likelyCause='Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.',
        likelySolution='Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.',failureIds=[],
        observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(slow),above33=above,partial=partial)))])
    if above:
        raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,max{maximum}ms'
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build='Save'+milestone,subsystem='performance',
            classification='Retained measured hard-budget observation; acceptance open',normalized_signature=raw,raw_signature=raw,
            evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
    ledger['entries'].append(entry)
    result=dict(name=name,ledger=ident,count=count,slow=len(slow),above33=above,maximumMs=maximum,partial=partial)
    records.append(result);print(json.dumps(result))


for milestone in [str(i) for i in range(854,863)]:
    root=ROOT/('Tools/Artifacts/Save'+milestone+'/VerifiedA')
    if not root.exists():continue
    samples=[];count=0;maximum=0;files=[]
    p=root/'field855/restore-field855-first.json'
    if p.exists():
        d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
        samples.extend(dict(phase='Fieldfirst',ms=x['Milliseconds'],sample=x) for x in d['frames'])
    p=root/'field855/restore-field855-action.json'
    if p.exists():
        d=read(p);files.append(p);count+=d['complete'];maximum=max(maximum,d['maximum'])
        samples.extend(dict(phase='Fieldaction',ms=x['ms'],sample=x) for x in d['samples'])
    p=root/'map837/restore-map839-first.json'
    if p.exists():
        d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
        samples.extend(dict(phase='Mapfirst',ms=x['Milliseconds'],sample=x) for x in d['frames'])
    p=root/'map837/restore-map838-action.json'
    if p.exists():
        d=read(p);files.append(p);count+=d['complete'];maximum=max(maximum,d['maximum'])
        samples.extend(dict(phase='Mapaction',ms=x['ms'],sample=x) for x in d['samples'])
    if (root/'townRegression/restore-owned832.json').exists():
        for name in ['restore-frame824.json','restore-action829.json']:
            p=root/'townRegression'/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
            samples.extend(dict(phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
        p=root/'townRegression/restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
        samples.extend(dict(phase='Townbudget',ms=x['ms'],sample=x) for x in d['budgetSamples832'])
    if files:
        record('Save'+milestone+' retained headless complete passes',count,samples,maximum,'Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.855compilefailure and856–860source-initstops occurred before ordinary-frame sampling;861failedaction retained complete samples. Historical838lost samples remain unknown,not reconstructed. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.',files)
milestone='862'
for name in ['CodexLoad862FieldPlayerA','CodexLoad862MapPlayerA','CodexLoad862TownPlayerA']:
    run=ROOT/'Tools/Artifacts/Frontend576'/name;e=read(run/'execution.json')
    assert e['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' and e['ownedProcessRetired'] and not e['changedPins']
    log=(run/'Player.log').read_text(encoding='utf-8-sig')
    first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log);assert first
    samples=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
    assert samples
    record(name+' private precommit probe',int(first[1]),samples,max(x['ms'] for x in samples),'Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.',[run/'Player.log',run/'execution.json'])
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
        record(name+' '+phase,count,samples,maximum,'Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.',[p,run/'execution.json'],partial)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n')
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
active=[x for x in records if x['name'].endswith(' restoredUpdate')]
assert len(active)==3
passed=all(x['above33']==0 and x['partial']==0 for x in active)
with (OUT/'execution.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PASS_RETAINED_COMPLETE_MEASUREMENTS' if passed else 'FAIL_ACTIVE_BUDGET_OR_COVERAGE',
                   records=records,activeHardBudgetPassed=passed,
                   limits='All retained slow complete passes recorded.861failed action is retained and remains failed;its frame timings do not make it pass. Historical838missing samples remain unknown. Loading/private preparation/diagnostic samples are not native or 2s/whole-game acceptance.'),f,indent=2);f.write('\n')
if not passed:raise SystemExit(1)
