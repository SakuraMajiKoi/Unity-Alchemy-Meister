"""Retain pending907/908 guarded private complete-pass observations."""
from pathlib import Path
import hashlib,json,runpy,math
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save909/BudgetA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
ledger=read(ROOT/'Doc/FrameBudgetLedger.json')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');records=[]
files=[]
for n in (907,908):
    base=ROOT/f'Tools/Artifacts/Save{n}'
    files.extend(p for p in base.rglob('*.json') if p.name in ('first-costs907.json','story897-first.json','story897-costs.json'))
assert len(files)==13
for path in sorted(files):
    data=read(path);frames=data['frames'];total=data['CompleteFrameCount']
    assert all(math.isfinite(f['Milliseconds']) and f['Milliseconds']>=0 for f in frames)
    assert total>=len(frames) and max(f['Milliseconds'] for f in frames)==data['MaximumFrameMilliseconds']
    slow=[f for f in frames if f['Milliseconds']>16.67];above=sum(f['Milliseconds']>=33 for f in frames)
    # Producers export first64 PLUS every slow pass, so omitted passes are bounded, not fabricated.
    assert len(frames)>=min(64,total)
    rel=path.relative_to(ROOT).as_posix();sample=OUT/('sample'+str(len(records))+'.json')
    create(sample,dict(source=rel,sha256=sha(path),completeCount=total,exportedCount=len(frames),maximumMs=data['MaximumFrameMilliseconds'],slow=slow,above33=above,
        scope='Private candidate firstoutcome or owned private continuation. First64plusallslow export;omitted fast passes not reconstructed. Not normalUnity/gameplay/native/2s/C3 acceptance.'))
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
    title='Guarded private story '+rel.split('Save')[1].replace('/',' ')
    entry=dict(id=ident,status='open',title=title,match=dict(driver=title),where='Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.',
        likelyCause='Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.',
        likelySolution='Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.',failureIds=[],
        observations=[dict(run=sample.relative_to(ROOT).as_posix(),ms=data['MaximumFrameMilliseconds'],note=json.dumps(dict(total=total,exported=len(frames),slow=len(slow),above33=above)))])
    if above:
        raw=f'{title}: privatecompletepasses>=33ms={above};maximum={data["MaximumFrameMilliseconds"]}'
        failure=OUT/('occurrence'+str(len(records))+'.json');create(failure,dict(raw=raw,source=rel,scope='Private/setup,notnormalactiveframeacceptance'))
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=title,build=rel.split('/')[2],subsystem='performance',classification='Retained private setup frame observation;not normalactive acceptance',normalized_signature=raw,raw_signature=raw,evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure))),reg))
    ledger['entries'].append(entry);records.append(dict(id=ident,path=rel,count=total,slow=len(slow),above33=above,maximumMs=data['MaximumFrameMilliseconds']))
raw="Get-Content queried Save909/HeadlessA/source-pins-A.json, which does not exist. Discovered build uses intent.json sources;read frozen intent instead. No test or evidence changed."
p=OUT/'missing-pin-query.json';create(p,dict(raw=raw))
h['record_failure'](ROOT,dict(test='909pinfilenamequery',build='tool-only',subsystem='workflow',classification='Retained wrong filename query',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8')
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
create(OUT/'execution.json',dict(status='RETAINED_ALL_PENDING_PRIVATE_STORY_COMPLETE_PASS_COSTS',records=records,scope='908failedcallback and909diagnostic stop before FirstFrame;no complete frame cost exists for those failures. Normalbudgetfailures899/903 remain open.'))
print(json.dumps(records))
