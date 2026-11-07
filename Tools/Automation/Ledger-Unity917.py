"""Retain all917 opt-in diagnostic private/title/active complete frame costs."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save917/UnityBudgetA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
runs=[ROOT/'Tools/Artifacts/Frontend576'/name for name in ('CodexLoad917Story00PlayerA',)]
assert all(read(p/'execution.json')['status'].startswith('PASS_ACTUAL_GUARDED') for p in runs)
OUT.mkdir(exist_ok=False);ledger=read(ROOT/'Doc/FrameBudgetLedger.json');h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');records=[]
def add(name,samples,scope,files,*,count=None,partial=0,active=False):
    slow=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in samples);maximum=max((s['ms'] for s in samples),default=0)
    path=OUT/(name+'.json');create(path,dict(count=len(samples) if count is None else count,exportedCount=len(samples),slow=slow,above33=above,maximumObservedMs=maximum,partial=partial,scope=scope,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in files]))
    ident='FB-'+str(max(int(e['id'].split('-')[1]) for e in ledger['entries'])+1).zfill(3);title='Unity917 '+name
    entry=dict(id=ident,status='open',title=title,match=dict(driver=title),where=scope,
      likelyCause='Opt-in917 diagnostic overhead is included. ENTERMAP6E0 diagnostic pass1318 has47.04msVM and26.2468ms header-only/generatedblack preparation;see Save917/UnityDiagnosticA/execution.json. This is not a cause finding for unrelated normal899/903/916 failures or real scene raster.',
      likelySolution='Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.',failureIds=[],observations=[dict(run=path.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(count=len(samples) if count is None else count,slow=len(slow),above33=above,partial=partial)))])
    if above or partial:
        raw=f'{title}:slow={len(slow)},above33={above},maximum={maximum},partial={partial},active={active}'
        occurrence=OUT/(name+'-failure.json');create(occurrence,dict(raw=raw,scope=scope))
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=title,build='CodexLoad917A',subsystem='performance',classification='Retained normalactive hardinterval failure' if active else 'Retained scoped setup/private cost or incomplete measurement',normalized_signature=raw,raw_signature=raw,evidence=dict(path=occurrence.relative_to(ROOT).as_posix(),sha256=sha(occurrence))),reg))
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
    profile='story00' if '00' in run.name else 'story66';log=(run/'Player.log').read_text(encoding='utf-8-sig')
    first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log);assert first
    costs=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
    assert costs and len(costs)>=min(64,int(first[1]))
    add(profile+'-private',costs,'First64plusallslow exported complete private candidate passes before replacement;generatedblack guarded firstpublication. Not normalactive/native/2s acceptance.',[run/'Player.log',run/'execution.json'],count=int(first[1]))
    for filename,suffix,scope,active in [('frame-journal.tsv','title','All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.',False),('Reference/restore834-frame-journal.tsv','active','Opt-in917 diagnostic UnityUpdate with extra VM/image-cost observation and opaque black publication. Every interval/update retained;not normal-profile/native/2s/C3 acceptance.',True)]:
        samples,partial=journal(run/filename);add(profile+'-'+suffix,samples,scope,[run/filename,run/'execution.json'],partial=partial,active=active)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
create(OUT/'execution.json',dict(status='RETAINED_ALL_EXPORTED_917_DIAGNOSTIC_COSTS',records=records,diagnosticActiveHardBudgetPassed=all(x['above33']==0 and x['partial']==0 for x in records if x['active']),scope='One diagnostic functional Title/adoption/ordinaryinput/retirement pass;probe overhead included. Existing916 normal45.482ms failure remains open. No wholecorpus/native/actualscene/user/2s/C3 acceptance. Existing899/903failures stayopen.'))
print(json.dumps(records))
