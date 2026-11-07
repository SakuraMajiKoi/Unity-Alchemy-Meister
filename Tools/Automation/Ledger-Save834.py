"""Ledger the frozen834 measured scopes;retain missing precommit private probe export explicitly."""
from pathlib import Path
import json,hashlib,runpy,csv,math
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save834';RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad834PlayerA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');ledger=read(ROOT/'Doc/FrameBudgetLedger.json')
def record(name,count,samples,maximum,scope,evidence,partial=0):
    slow=[x for x in samples if x['ms']>16.67];above=sum(x['ms']>=33 for x in slow)
    p=OUT/(name+'-budget-A.json')
    with p.open('x') as f:json.dump(dict(count=count,slow=slow,above33=above,maximumMs=maximum,partial=partial,scope=scope,evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in evidence]),f,indent=2);f.write('\n')
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
    entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,likelyCause='Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.',likelySolution='Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.',failureIds=[],observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(slow),above33=above,partial=partial)))])
    if above:
        raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,max{maximum}ms'
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build='834A',subsystem='performance',classification='Retained measured hard-budget observation;acceptance open',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
    ledger['entries'].append(entry);print(json.dumps(dict(ledger=ident,count=count,slow=len(slow),above33=above,maximumMs=maximum,partial=partial)))
root=OUT/'VerifiedA';assert read(root/'execution.json')['status']=='PASS_PARTIAL_CANONICAL_RESTORE'
samples=[];count=0;maximum=0;files=[]
for case in ('owned832','townGame831'):
    for name in ('restore-frame824.json','restore-action829.json'):
        p=root/case/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
        samples.extend(dict(case=case,phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
    p=root/case/'restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
    samples.extend(dict(case=case,phase='budget',ms=x['ms'],sample=x) for x in d['budgetSamples832'])
record('Save834 headless complete passes',count,samples,maximum,'Measured genuineTown syntheticcaller first/action/budget passes;allslow retained. Not native/Unity/representativegameplay acceptance.',files)
assert read(RUN/'execution.json')['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'
for name,relative,scope in [('Save834 old Title journal','frame-journal.tsv','Old Title setup/load/pause/retirement journal;long blocked handover includes private construction,not representative gameplay or2sreadiness.'),('Save834 restored Unity Update journal','Reference/restore834-frame-journal.tsv','Actual restored GameSession ordinary Unity Update/input/day/transition/settled output,including native capture/upload/publication. Not native/wholegame/performance acceptance.')]:
    p=RUN/relative;count=partial=0;samples=[];maximum=0
    with p.open(encoding='utf-8-sig',newline='') as f:
        for i,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
            try:
                values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
                if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError('partial')
            except (KeyError,ValueError,TypeError):partial+=1;continue
            count+=1;ms=max(values[:2]);maximum=max(maximum,ms)
            if ms>16.67:samples.append(dict(frame=i,ms=ms,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],values=values))
    record(name,count,samples,maximum,scope,[p,RUN/'execution.json'],partial)
p=OUT/'unexported-precommit-cost-A.json'
with p.open('x') as f:json.dump(dict(status='UNCOVERED_PRIVATE_PRECOMMIT_COST_EXPORT',scope='834private candidate first-probe measured samples stayed in memory;new Unity wrapper did not export them. Outer oldTitle load duration includes it but cannot reconstruct individual costs. Process ended;do not infer missing costs from833or later835.',next='Export client.First.CompleteFrames before request/activation in changed835profile;retain834coveragefailure,do not rerun unchanged834.'),f,indent=2);f.write('\n')
h['record_failure'](ROOT,dict(test='Save834 private precommit first-probe cost export',build='834A',subsystem='performance',classification='Retained missing measurement export scope;no performance acceptance',normalized_signature='Private precommit first-probe costs not exported',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n');h['save'](ROOT,'Doc/WorkflowFailures.json',reg);runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
