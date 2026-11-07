"""Ledger measured888 regressions and890 Title construction; no story-frame claim."""
from pathlib import Path
import csv,hashlib,json,math,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save890/BudgetA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
run=ROOT/'Tools/Artifacts/Frontend576/CodexLoad890StoryConstructionA'
assert read(run/'execution.json')['ownedProcessRetired']
OUT.mkdir(exist_ok=False)
ledger=read(ROOT/'Doc/FrameBudgetLedger.json');records=[]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
def record(name,count,samples,maximum,scope,files,partial=0):
    assert not any(x['title']==name for x in ledger['entries'])
    slow=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in slow)
    proof=OUT/(name+'-budget.json')
    with proof.open('x',encoding='utf-8') as f:json.dump(dict(count=count,slow=slow,above33=above,maximumMs=maximum,partial=partial,scope=scope,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in files]),f,indent=2)
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
    entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,
        likelyCause='Private cold preparation/readback and managed/GPU scheduling;individual attribution incomplete.',
        likelySolution='Reduce attributable preparation/readback/scheduling cost while preserving owner/state/order;normal gameplay and2s require separate evidence.',failureIds=[],
        observations=[dict(run=proof.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(slow),above33=above,partial=partial)))])
    if above:
        raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,max{maximum}ms;{scope}'
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build='Save888/Unity890',subsystem='performance',classification='Retained measured budget observation;not normal active story gameplay',normalized_signature=raw,raw_signature=raw,evidence=dict(path=proof.relative_to(ROOT).as_posix(),sha256=sha(proof))),reg))
    ledger['entries'].append(entry);records.append(dict(name=name,ledger=ident,count=count,slow=len(slow),above33=above,maximumMs=maximum,partial=partial))
folder=ROOT/'Tools/Artifacts/Save888/VerifiedA';files=[];samples=[];count=0;maximum=0
for rel,phase in [('workshop/restore-workshop871-first.json','Workshopfirst'),('field/restore-field855-first.json','Fieldfirst'),('map/restore-map839-first.json','Mapfirst')]:
    p=folder/rel;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
    samples.extend(dict(phase=phase,ms=s['Milliseconds'],sample=s) for s in d['frames'])
for rel,phase in [('workshop/restore-workshop871-action.json','Workshopaction'),('field/restore-field855-action.json','Fieldaction'),('map/restore-map838-action.json','Mapaction')]:
    p=folder/rel;d=read(p);files.append(p);count+=d['complete'];maximum=max(maximum,d['maximum'])
    samples.extend(dict(phase=phase,ms=s['ms'],sample=s) for s in d['samples'])
for rel in ('restore-frame824.json','restore-action829.json'):
    p=folder/'town'/rel;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
    samples.extend(dict(phase=rel,ms=s['Milliseconds'],sample=s) for s in d['completeFrames'])
p=folder/'town/restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
samples.extend(dict(phase='Townbudget',ms=s['ms'],sample=s) for s in d['budgetSamples832'])
record('Save888 retained private complete passes',count,samples,maximum,'All exported complete first/action/budget passes in shared regression run. Private diagnostic readback/cold setup included;not normal Unity active/native/wholegame/2s acceptance.',files)
p=folder/'field/minimap863-phases.json'
if p.exists():
    d=read(p);samples=[dict(phase=i,ms=x['CaptureMilliseconds']) for i,x in enumerate(d)]
    record('Save888 intermediate pixel diagnostics',len(samples),samples,max(x['ms'] for x in samples),'Explicit diagnostic readback/hash cost;may overlap containing complete frames;not representative normal active gameplay.',[p])
p=run/'frame-journal.tsv';count=partial=0;samples=[];maximum=0
with p.open(encoding='utf-8-sig',newline='') as f:
    for i,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
        try:
            values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
            if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError('partial')
        except (KeyError,TypeError,ValueError):partial+=1;continue
        count+=1;ms=max(values[:2]);maximum=max(maximum,ms)
        if ms>16.67:samples.append(dict(frame=i,ms=ms,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],values=values))
record('Unity890 Title construction journal',count,samples,maximum,'All complete old Title/native load diagnostic journal rows,including setup/private reconstruction. Zero ordinary restored story frames. Partial rows remain unknown;not story active/native/2s/C3 acceptance.',[p,run/'execution.json'],partial)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_RETAINED_MEASURED_SCOPE',records=records,limits='All complete measured slow exported rows retained. No restored story frame/performance acceptance;synthetic VM/host tests supply no active rendering timings. Normal875active evidence remains scoped and unchanged.'),f,indent=2)
print(json.dumps(records))
