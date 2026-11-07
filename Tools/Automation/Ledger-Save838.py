"""Retain all measured slow frames from the guarded manual-startup regression/fix."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save838'/sys.argv[1];OUT.mkdir(exist_ok=False);milestone='837' if sys.argv[1]=='retained837' else '838'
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


root=ROOT/('Tools/Artifacts/Save'+milestone+'/VerifiedA')
assert read(root/'execution.json')['status']=='PASS_SELECTED_MAP_CORE_AND_AFFECTED_REGRESSIONS'
samples=[];count=0;maximum=0;files=[]
p=root/'map837/restore-map837.json';d=read(p)['first'];files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
samples.extend(dict(phase='Mapfirst',ms=x['Milliseconds'],sample=x) for x in d['frames'])
if milestone=='838':
    p=root/'map837/restore-map838-action.json';d=read(p);files.append(p);count+=d['complete'];maximum=max(maximum,d['maximum'])
    samples.extend(dict(phase='Mapaction',ms=x['ms'],sample=x) for x in d['samples'])
for name in ('restore-frame824.json','restore-action829.json'):
    p=root/'townRegression'/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
    samples.extend(dict(phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
p=root/'townRegression/restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
samples.extend(dict(phase='budget',ms=x['ms'],sample=x) for x in d['budgetSamples832'])
record('Save'+milestone+' headless complete passes',count,samples,maximum,'Measured genuine Map/Town synthetic-caller preparation/first frame/action/budget passes;all slow retained. Not native/Unity/whole-game performance acceptance.',files)
runs=['CodexLoad837MapPlayerA'] if milestone=='837' else ['CodexLoad838MapPlayerA','CodexLoad838TownPlayerA']
for name in runs:
    run=ROOT/'Tools/Artifacts/Frontend576'/name;e=read(run/'execution.json')
    expected='FAIL_EXCEPTION' if milestone=='837' else 'PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'
    assert e['status']==expected and e['ownedProcessRetired'] and not e['changedPins']
    log=(run/'Player.log').read_text(encoding='utf-8-sig')
    first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log);assert first
    samples=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
    assert samples
    record(name+' private precommit probe',int(first[1]),samples,max(x['ms'] for x in samples),'Complete private candidate passes before verified replacement, including native readback/Unity upload. Setup costs remain unaccepted.',[run/'Player.log',run/'execution.json'])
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
        record(name+' '+phase,count,samples,maximum,'Every complete measured row. oldTitle includes loading/setup. Failed837terminal font pass is not a complete frame;missing terminal cost is unknown. Partial rows retained as unknown. No2s/native/whole-game acceptance.',[p,run/'execution.json'],partial)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n')
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
