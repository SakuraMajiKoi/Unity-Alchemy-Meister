"""Retain exported complete private, Title and active costs, including failed923-family runs."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy,sys
ROOT=Path(__file__).resolve().parents[2]
stage,*names=sys.argv[1:]
assert re.fullmatch('[A-Za-z0-9_-]+',stage) and names
assert all(re.fullmatch('[A-Za-z0-9_-]+',name) for name in names)
OUT=ROOT/'Tools/Artifacts/Save923'/stage;OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'))
reg=h['load'](ROOT,'Doc/WorkflowFailures.json');ledger=read(ROOT/'Doc/FrameBudgetLedger.json');records=[]

def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')

def add(name,samples,scope,files,build,*,count=None,partial=0,active=False):
    slow=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in samples);maximum=max((s['ms'] for s in samples),default=0)
    path=OUT/(name+'.json');create(path,dict(count=len(samples) if count is None else count,exportedCount=len(samples),slow=slow,above33=above,maximumObservedMs=maximum,partial=partial,scope=scope,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in files]))
    ident='FB-'+str(max(int(e['id'].split('-')[1]) for e in ledger['entries'])+1).zfill(3);title='Unity923family '+name
    assert not any(e['title']==title for e in ledger['entries'])
    entry=dict(id=ident,status='open',title=title,match=dict(driver=title),where=scope,likelyCause='Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.',likelySolution='Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.',failureIds=[],observations=[dict(run=path.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(count=len(samples) if count is None else count,slow=len(slow),above33=above,partial=partial)))])
    if above or partial:
        raw=f'{title}:slow={len(slow)},above33={above},maximum={maximum},partial={partial},active={active}'
        failure=OUT/(name+'-failure.json');create(failure,dict(raw=raw,scope=scope))
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=title,build=build,subsystem='performance',classification='Retained active hard interval failure' if active else 'Retained setup/private cost or incomplete measurement',normalized_signature=raw,raw_signature=raw,evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure))),reg))
    ledger['entries'].append(entry);records.append(dict(name=name,id=ident,count=len(samples) if count is None else count,exported=len(samples),slow=len(slow),above33=above,partial=partial,maximumObservedMs=maximum,active=active))

for name in names:
    run=ROOT/'Tools/Artifacts/Frontend576'/name;result=read(run/'execution.json');intent=read(run/'intent.json');log=(run/'Player.log').read_text(encoding='utf-8-sig')
    build=Path(intent['command'][0]).parents[1].name
    first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log)
    costs=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
    if first:
        assert costs and len(costs)>=min(64,int(first[1]))
        add(name+'-private',costs,'Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.',[run/'Player.log',run/'execution.json'],build,count=int(first[1]))
    else:
        create(OUT/(name+'-private-unmeasured.json'),dict(status='UNMEASURED',reason='No complete private first-outcome cost export. Do not infer zero cost or candidate success.',runResult=result['status']))
    for filename,suffix,active in [('frame-journal.tsv','title',False),('Reference/restore834-frame-journal.tsv','active',True)]:
        path=run/filename
        if not path.exists():continue
        samples=[];partial=0
        with path.open(encoding='utf-8-sig',newline='') as f:
            for ordinal,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
                try:
                    values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
                    assert all(math.isfinite(v) for v in values) and row['frameGate']
                except (KeyError,ValueError,AssertionError):partial+=1;continue
                samples.append(dict(frame=ordinal,ms=max(values[:2]),values=values,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate']))
        scope='Normal restored Unity active rendering intervals; all complete exported rows, partial rows separately retained.' if active else 'Old Title/bootstrap/loading journal, including private construction. Setup scope; partial exception row cannot establish a complete frame.'
        add(name+'-'+suffix,samples,scope,[path,run/'execution.json'],build,partial=partial,active=active)

(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
create(OUT/'execution.json',dict(status='RETAINED_ALL_EXPORTED_COSTS',records=records,scope='Complete exported samples only. Failed/unmeasured/partial state retained. No native/wholecorpus/2s/C3 or prior-failure resolution inferred.'))
print(json.dumps(records))
