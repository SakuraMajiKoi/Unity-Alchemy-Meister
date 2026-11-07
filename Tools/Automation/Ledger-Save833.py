"""Retain all measured slow frames, including the previously unledgered829 headless first-frame costs."""
from pathlib import Path
import json,hashlib,runpy,csv,re,math
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save833';RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad833PlayerA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');ledger=read(ROOT/'Doc/FrameBudgetLedger.json')
def record(name,build,count,samples,maximum,scope,evidence,partial=0):
    slow=[x for x in samples if x['ms']>16.67];above=sum(x['ms']>=33 for x in slow)
    p=OUT/(name+'-budget-A.json');data=dict(count=count,retainedSamples=len(samples),slow=slow,above33=above,maximumMs=maximum,partial=partial,scope=scope,
        evidence=[dict(path=x.relative_to(ROOT).as_posix(),sha256=sha(x)) for x in evidence])
    with p.open('x') as f:json.dump(data,f,indent=2);f.write('\n')
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
    entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,
        likelyCause='Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.',
        likelySolution='Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.',failureIds=[],
        observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,retained=len(samples),slow=len(slow),above33=above,partial=partial)))])
    if above:
        raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,max{maximum}ms'
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build=build,subsystem='performance',classification='Retained diagnostic hard-budget observation;acceptance open',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
    ledger['entries'].append(entry);print(json.dumps(dict(ledger=ident,name=name,count=count,slow=len(slow),above33=above,maximumMs=maximum,partial=partial)))
for milestone,cases in ((832,('townGame831',)),(833,('owned832','townGame831'))):
    root=ROOT/f'Tools/Artifacts/Save{milestone}/VerifiedA'
    if milestone==833:assert read(root/'execution.json')['status']=='PASS_PARTIAL_CANONICAL_RESTORE'
    else:assert (root/'failure.json').is_file() #aggregate failed;only completed default scope below
    samples=[];count=0;maximum=0;files=[]
    for case in cases:
        game=read(root/case/'restore-game831.json');assert game['status']=='PASS_PRIVATE_RESTORED_GAMESESSION_CONTINUATION'
        for name in ('restore-frame824.json','restore-action829.json'):
            p=root/case/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
            samples.extend(dict(case=case,phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
        p=root/case/'restore-game831.json';files.append(p);count+=game['budgetFrames832'];maximum=max(maximum,game['maxBudgetMs832'])
        samples.extend(dict(case=case,phase='forced-budget-preflight',ms=x['ms'],sample=x) for x in game['budgetSamples832'])
    record(f'Save{milestone} measured headless graph and budget passes',f'Save{milestone}A',count,samples,maximum,'Complete measured first-frame/action/forced-budget passes;synthetic caller. Failed832owned probe costs not exported and remain explicit unknown;never inferred from passed833 or default case. No native/Unity/representativegameplay performance acceptance.',files)
actual=read(RUN/'execution.json');assert actual['ownedProcessRetired'] and not actual['changedPins']
log=(RUN/'Player.log').read_text(encoding='utf-8-sig');samples=[]
pattern=r'CANONICAL_RESTORE(828|829)_COST poll=(\d+) milliseconds=([0-9.]+) presents=(\d+) autoDraw=(True|False) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True adoption=False'
for m in re.finditer(pattern,log):samples.append(dict(phase=m[1],poll=int(m[2]),ms=float(m[3]),presents=int(m[4]),automaticDraw=m[5]=='True',source=m[6],opcode=m[7],offset=int(m[8])))
count=int(actual['boundary']['frame828']['complete'])+int(actual['boundary']['action829']['completePasses'])
assert samples and all(math.isfinite(x['ms']) for x in samples)
record('Save833 actual private first-frame and settled day action','CodexLoad833A',count,samples,max(x['ms'] for x in samples),'Actual Title/private Town complete host passes inside diagnostic,first frame and settled ordinary action. All >16.67ms retained;first64/final only for fast action rows. Distinct from outer journal;not representative native/gameplay acceptance.',[RUN/'Player.log',RUN/'execution.json'])
samples=[];count=partial=0;maximum=0
with (RUN/'frame-journal.tsv').open(encoding='utf-8-sig',newline='') as f:
    for i,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
        try:
            values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
            if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError('partial')
        except (KeyError,ValueError,TypeError):partial+=1;continue
        count+=1;ms=max(values[:2]);maximum=max(maximum,ms)
        if ms>16.67:samples.append(dict(frame=i,ms=ms,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],values=values))
record('Save833 outer Unity frame journal','CodexLoad833A',count,samples,maximum,'Every complete outer player journal row over16.67ms;setup/active/terminal diagnostic intervals. Not representative gameplay or native performance acceptance.',[RUN/'frame-journal.tsv',RUN/'execution.json'],partial)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
