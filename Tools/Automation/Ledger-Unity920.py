"""Exact920 guarded originalWorkshop crafting andCityreturn: retain every exported slow private/title/active sample."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save920/UnityBudgetA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
runs=[ROOT/'Tools/Artifacts/Frontend576'/name for name in ('CodexLoad920WorkshopEffectsPlayerA','CodexLoad920WorkshopCityPlayerA')]
assert all(read(p/'execution.json')['status'].startswith('PASS_ACTUAL_') for p in runs)
OUT.mkdir(exist_ok=False);ledger=read(ROOT/'Doc/FrameBudgetLedger.json');h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');records=[]
def add(name,samples,scope,files,*,count=None,partial=0,active=False):
    slow=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in samples);maximum=max((s['ms'] for s in samples),default=0)
    path=OUT/(name+'.json');create(path,dict(count=len(samples) if count is None else count,exportedCount=len(samples),slow=slow,above33=above,maximumObservedMs=maximum,partial=partial,scope=scope,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in files]))
    ident='FB-'+str(max(int(e['id'].split('-')[1]) for e in ledger['entries'])+1).zfill(3);title='Unity920 '+name
    entry=dict(id=ident,status='open',title=title,match=dict(driver=title),where=scope,
      likelyCause='Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;No native/wholecorpus/2s/C3performance claim.',
      likelySolution='Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.',failureIds=[],observations=[dict(run=path.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(count=len(samples) if count is None else count,slow=len(slow),above33=above,partial=partial)))])
    if above or partial:
        raw=f'{title}:slow={len(slow)},above33={above},maximum={maximum},partial={partial},active={active}'
        occurrence=OUT/(name+'-failure.json');create(occurrence,dict(raw=raw,scope=scope))
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=title,build='CodexLoad920A',subsystem='performance',classification='Retained normalactive hardinterval failure' if active else 'Retained scoped setup/private cost or incomplete measurement',normalized_signature=raw,raw_signature=raw,evidence=dict(path=occurrence.relative_to(ROOT).as_posix(),sha256=sha(occurrence))),reg))
    ledger['entries'].append(entry);records.append(dict(name=name,id=ident,count=len(samples) if count is None else count,exported=len(samples),slow=len(slow),above33=above,partial=partial,maximumObservedMs=maximum,active=active))
def journal(path):
    samples=[];partial=0
    with path.open(encoding='utf-8-sig',newline='') as f:
        for ordinal,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
            try:
                values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
                assert all(math.isfinite(v) for v in values) and row['frameGate']
            except (KeyError,ValueError,AssertionError):partial+=1;continue
            samples.append(dict(frame=ordinal,ms=max(values[:2]),values=values,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate']))
    return samples,partial
for run in runs:
    profile='workshop-effects' if 'Effects' in run.name else 'workshop-city';log=(run/'Player.log').read_text(encoding='utf-8-sig')
    first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log);assert first
    costs=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
    assert costs and len(costs)>=min(64,int(first[1]))
    add(profile+'-private',costs,'First64plusallslow exported complete private candidate passes before replacement;guarded safe Workshop firstpublication. Not normalactive/native/2s acceptance.',[run/'Player.log',run/'execution.json'],count=int(first[1]))
    for filename,suffix,scope,active in [('frame-journal.tsv','title','All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.',False),('Reference/restore834-frame-journal.tsv','active','NormalUnityUpdate restored Workshop journal rows with safe Workshop/Town publication and physical sound/clock/input owners. Every interval/update maximum retained;not native timing/2s/C3 acceptance.',True)]:
        samples,partial=journal(run/filename);add(profile+'-'+suffix,samples,scope,[run/filename,run/'execution.json'],partial=partial,active=active)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
create(OUT/'execution.json',dict(status='RETAINED_ALL_EXPORTED_920_WORKSHOP_COSTS',records=records,activeHardBudgetPassed=all(x['above33']==0 and x['partial']==0 for x in records if x['active']),scope='Two functional original32 Title/adoption/normalUnity craft or City-return/retirement passes. No wholecorpus/native/actualscene/user/2s/C3 acceptance. Existing899/903failures stayopen.'))
print(json.dumps(records))
