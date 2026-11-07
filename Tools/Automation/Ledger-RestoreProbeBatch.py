"""Ledger exported complete private probe timings, including failed batches."""
from pathlib import Path
import hashlib,json,runpy,sys
ROOT=Path(__file__).resolve().parents[2];stage=int(sys.argv[1]);assert stage>=892
base=ROOT/f'Tools/Artifacts/Save{stage}';OUT=base/'BudgetA';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
folder=base/'VerifiedA';files=[];samples=[];count=0;maximum=0
def collect(path,countKey,maxKey,samplesKey,msKey):
    global count,maximum
    if not path.is_file():return
    d=read(path);files.append(path);count+=d[countKey];maximum=max(maximum,d[maxKey])
    samples.extend(dict(phase=path.relative_to(folder).as_posix(),ms=x[msKey],sample=x) for x in d[samplesKey])
for mode,first,action in [('workshop','restore-workshop871-first.json','restore-workshop871-action.json'),('field','restore-field855-first.json','restore-field855-action.json'),('map','restore-map839-first.json','restore-map838-action.json')]:
    collect(folder/mode/first,'CompleteFrameCount','MaximumFrameMilliseconds','frames','Milliseconds')
    collect(folder/mode/action,'complete','maximum','samples','ms')
for name in ('restore-frame824.json','restore-action829.json'):
    collect(folder/'town'/name,'CompleteFrameCount','MaximumFrameMilliseconds','completeFrames','Milliseconds')
collect(folder/'town/restore-game831.json','budgetFrames832','maxBudgetMs832','budgetSamples832','ms')
for mode in ('storyFrame','storyAction','storyContinuation','storyOwned'):
    collect(folder/mode/'story892-costs.json','CompleteFrameCount','MaximumFrameMilliseconds','frames','Milliseconds')
    collect(folder/mode/'story893-costs.json','complete','maximum','samples','ms')
    collect(folder/mode/'story896-costs.json','CompleteFrameCount','MaximumFrameMilliseconds','frames','Milliseconds')
    collect(folder/mode/'story897-costs.json','CompleteFrameCount','MaximumFrameMilliseconds','frames','Milliseconds')
    collect(folder/mode/'story897-first.json','CompleteFrameCount','MaximumFrameMilliseconds','frames','Milliseconds')
assert files,'No exported complete measurements;do not invent timings'
slow=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in slow)
if maximum>16.67:assert max(s['ms'] for s in slow)==maximum,'Maximum missing from retained slow samples'
gap=(folder/'storyOwned/story897-costs.json').is_file() and not (folder/'storyOwned/story897-first.json').is_file()
scope='Every exported measured complete first/action/budget pass;initial64plusallslow samples retained by producers. Private diagnostic GPU/readback/cold/managed/host scheduling scope,includingfailedruns. Not normal Unity active/native/wholegame/2s/C3 acceptance. Synthetic host tests provide no rendering timings. Agent storyframes are generated black before readback,never protectedscene captures.'
if gap:scope+=' COVERAGE GAP:storyOwned first-probe costs were measured internally but not exported;theirvalues/slowcount cannot be recovered. No complete measurement-coverage/performance claim;future harness must export observedFirst855 even on failure.'
proof=OUT/'complete-probes-A.json'
with proof.open('x',encoding='utf-8') as f:json.dump(dict(count=count,slow=slow,above33=above,maximumMs=maximum,scope=scope,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in files]),f,indent=2)
ledger=read(ROOT/'Doc/FrameBudgetLedger.json');name=f'Save{stage} retained complete private probes';assert not any(x['title']==name for x in ledger['entries'])
ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,likelyCause='Cold first-frame work/readbacks,private diagnostic scheduling and host/GPU costs;individual attribution incomplete.',likelySolution='Reduce attributable cost without changing VM/input/owner/order/complete publication;normal active and2s/native performance remain separate gates.',failureIds=[],observations=[dict(run=proof.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(slow),above33=above)))])
if above:
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,max{maximum}ms;{scope}'
    entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build=f'Save{stage}',subsystem='performance',classification='Retained private diagnostic budget observation',normalized_signature=raw,raw_signature=raw,evidence=dict(path=proof.relative_to(ROOT).as_posix(),sha256=sha(proof))),reg));h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
ledger['entries'].append(entry);(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
if gap:
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
    gapProof=OUT/'firstframe-gap-A.json'
    with gapProof.open('x',encoding='utf-8') as f:json.dump(dict(scope=scope,measured=dict(path=proof.relative_to(ROOT).as_posix(),sha256=sha(proof))),f,indent=2)
    h['record_failure'](ROOT,dict(test=f'Save{stage}storyOwnedfirstframe cost coverage',build=f'Save{stage}',subsystem='performance',classification='Retained unexported private measurement coverage gap',normalized_signature='storyOwned observedFirst855 costs unexported',raw_signature=scope,evidence=dict(path=gapProof.relative_to(ROOT).as_posix(),sha256=sha(gapProof))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
result=dict(status='PASS_RETAINED_COMPLETE_PRIVATE_MEASUREMENTS' if not gap else 'RETAINED_EXPORTED_COSTS_WITH_FIRSTFRAME_GAP',ledger=ident,count=count,slow=len(slow),above33=above,maximumMs=maximum,files=len(files),firstFrameCostGap=gap,scope=scope)
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
print(json.dumps({k:v for k,v in result.items() if k!='scope'}))
