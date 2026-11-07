"""Retain all measured slow frames from the guarded manual-startup regression/fix."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save839'/sys.argv[1];OUT.mkdir(exist_ok=False);milestone='838'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'))
reg=h['load'](ROOT,'Doc/WorkflowFailures.json');ledger=read(ROOT/'Doc/FrameBudgetLedger.json')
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
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build='CodexLoad'+milestone+'A',subsystem='performance',
            classification='Retained measured hard-budget observation; acceptance open',normalized_signature=raw,raw_signature=raw,
            evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
    ledger['entries'].append(entry)
    print(json.dumps(dict(ledger=ident,count=count,slow=len(slow),above33=above,maximumMs=maximum,partial=partial)))



root=ROOT/'Tools/Artifacts/Save838/VerifiedA';assert (root/'failure.json').exists()
samples=[];count=0;maximum=0;files=[]
for name in ('restore-frame824.json','restore-action829.json'):
    p=root/'townRegression'/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
    samples.extend(dict(phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
p=root/'townRegression/restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
samples.extend(dict(phase='budget',ms=x['ms'],sample=x) for x in d['budgetSamples832'])
record('Save838 retained Town component passes',count,samples,maximum,'Measured838Town regression passes.838Map failed later and its local samples were not exported;that gap is retained separately,never inferred from another run.',files)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n')
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
