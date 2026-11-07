"""Retain all measured870–875passes; normal exact-player budgets are a separate gate."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save875/BudgetA';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
ledger=read(ROOT/'Doc/FrameBudgetLedger.json');records=[]
def record(name,count,samples,maximum,scope,evidence,partial=0):
    assert not any(x['title']==name for x in ledger['entries'])
    slow=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in slow)
    p=OUT/(name+'-budget-A.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(count=count,slow=slow,above33=above,maximumMs=maximum,partial=partial,scope=scope,evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in evidence]),f,indent=2)
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
    entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,
        likelyCause='Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.',
        likelySolution='Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.',failureIds=[],
        observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(slow),above33=above,partial=partial)))])
    if above:
        raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,max{maximum}ms'
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build='Save875',subsystem='performance',classification='Retained measured budget observation;scope determines acceptance',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
    ledger['entries'].append(entry)
    result=dict(name=name,ledger=ident,count=count,slow=len(slow),above33=above,maximumMs=maximum,partial=partial);records.append(result);print(json.dumps(result))
for n in range(871,876):
    folder=ROOT/f'Tools/Artifacts/Save{n}/VerifiedA';count=0;maximum=0;samples=[];files=[]
    for rel,phase in [('workshop/restore-workshop871-first.json','Workshopfirst'),('field/restore-field855-first.json','Fieldfirst'),('map/restore-map839-first.json','Mapfirst')]:
        p=folder/rel
        if p.exists():
            d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
            samples.extend(dict(phase=phase,ms=x['Milliseconds'],sample=x) for x in d['frames'])
    for rel,phase in [('workshop/restore-workshop871-action.json','Workshopaction'),('field/restore-field855-action.json','Fieldaction'),('map/restore-map838-action.json','Mapaction')]:
        p=folder/rel
        if p.exists():
            d=read(p);files.append(p);count+=d['complete'];maximum=max(maximum,d['maximum'])
            samples.extend(dict(phase=phase,ms=x['ms'],sample=x) for x in d['samples'])
    if (folder/'town/restore-owned832.json').exists():
        for rel in ('restore-frame824.json','restore-action829.json'):
            p=folder/'town'/rel;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
            samples.extend(dict(phase=rel,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
        p=folder/'town/restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
        samples.extend(dict(phase='Townbudget',ms=x['ms'],sample=x) for x in d['budgetSamples832'])
    if files:record(f'Save{n} retained headless complete passes',count,samples,maximum,
        'All exported complete first/action/budget passes,including failed871zero complete passes.872–874purefixture failures occurred before ordinary execution;no frame samples invented. Headless diagnostic GPU/managed scheduling is not native/Unity/gameplay/performance acceptance.',files)
    p=folder/'field/minimap863-phases.json'
    if p.exists():
        d=read(p);values=[dict(phase=i,ms=x['CaptureMilliseconds']) for i,x in enumerate(d)]
        record(f'Save{n} intermediate pixel diagnostic captures',len(values),values,max(x['ms'] for x in values),'Explicit diagnostic readback/hash cost,possibly overlapping a containing frame;not a representative normal active frame.',[p])
for mode in ('Workshop','Field','Map','Town'):
    name='CodexLoad875'+mode+'PlayerA';run=ROOT/'Tools/Artifacts/Frontend576'/name;e=read(run/'execution.json')
    assert e['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' and e['ownedProcessRetired'] and not e['changedPins']
    log=(run/'Player.log').read_text(encoding='utf-8-sig')
    first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log);assert first
    costs=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)];assert costs
    record(name+' private precommit probe',int(first[1]),costs,max(x['ms'] for x in costs),'Complete private candidate passes before replacement,cold/readback/upload included;not normal active/2s acceptance.',[run/'Player.log',run/'execution.json'])
    for rel,phase in [('frame-journal.tsv','oldTitle'),('Reference/restore834-frame-journal.tsv','restoredUpdate')]:
        p=run/rel;count=partial=0;samples=[];maximum=0
        with p.open(encoding='utf-8-sig',newline='') as f:
            for i,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
                try:
                    values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
                    if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError('partial')
                except (KeyError,TypeError,ValueError):partial+=1;continue
                count+=1;ms=max(values[:2]);maximum=max(maximum,ms)
                if ms>16.67:samples.append(dict(frame=i,ms=ms,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],values=values))
        record(name+' '+phase,count,samples,maximum,'Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.',[p,run/'execution.json'],partial)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n')
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
active=[x for x in records if x['name'].endswith(' restoredUpdate')];assert len(active)==4
passed=all(x['above33']==x['partial']==0 for x in active)
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_RETAINED_COMPLETE_MEASUREMENTS' if passed else 'FAIL_ACTIVE_BUDGET_OR_COVERAGE',records=records,activeHardBudgetPassed=passed,limits='All retained measured slow complete passes ledgered. Setup/private/diagnostic observations remain scoped;complete native/fullgraph/wholegame/2s/C3 performance unaccepted.'),f,indent=2)
if not passed:raise SystemExit(1)
