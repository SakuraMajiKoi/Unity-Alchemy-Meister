"""Retain exported complete private, Title and active costs, including any failed932 runs."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy,sys
ROOT=Path(__file__).resolve().parents[2]
stage,*names=sys.argv[1:]
assert re.fullmatch('[A-Za-z0-9_-]+',stage) and names
assert all(re.fullmatch('[A-Za-z0-9_-]+',name) for name in names)
OUT=ROOT/'Tools/Artifacts/Save935'/stage;OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'))
reg=h['load'](ROOT,'Doc/WorkflowFailures.json');ledger=read(ROOT/'Doc/FrameBudgetLedger.json');records=[]

def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')

def add(name,samples,scope,files,build,*,count=None,partial=0,active=False):
    slow=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in samples);maximum=max((s['ms'] for s in samples),default=0)
    path=OUT/(name+'.json');create(path,dict(count=len(samples) if count is None else count,exportedCount=len(samples),slow=slow,above33=above,maximumObservedMs=maximum,partial=partial,scope=scope,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in files]))
    ident='FB-'+str(max(int(e['id'].split('-')[1]) for e in ledger['entries'])+1).zfill(3);title='Unity935family '+name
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
    for filename,suffix,active in [('frame-journal.tsv','title-mixed',False),('Reference/restore932-first-frame-journal.tsv','first-restored-mixed',True),('Reference/second932/restore834-frame-journal.tsv','second-active',True),('Reference/restore834-frame-journal.tsv','single-active',True)]:
        path=run/filename
        if not path.exists():continue
        samples=[];partial=0
        with path.open(encoding='utf-8-sig',newline='') as f:
            for ordinal,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
                try:
                    values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
                    assert all(math.isfinite(v) for v in values) and row['frameGate']
                except (KeyError,ValueError,TypeError,AssertionError):partial+=1;continue
                samples.append(dict(frame=ordinal,ms=max(values[:2]),values=values,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],phase='private-construction-handoff' if row['stopLabel']=='verified-native-load-handoff834' and row['name']=='SAVE.BIN' else ('ordinary-Title-SAVE' if suffix=='title-mixed' and row['name'] in ('TITLE.BIN','SAVE.BIN','SBUNKI.BIN','SBUNKIMOVE.BIN') else 'bootstrap-or-ordinary-active')))
        scope=('Restored guarded single-save normal Unity active intervals; no protected output.' if suffix=='single-active' else 'Second restored Town normal Unity active intervals.' if suffix=='second-active' else 'Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI.' if suffix=='first-restored-mixed' else 'Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions.')+' All complete exported rows retained; partial rows separately unaccepted.'
        add(name+'-'+suffix,samples,scope,[path,run/'execution.json'],build,partial=partial,active=active)
        ordinary=[x for x in samples if x['phase']!='private-construction-handoff' and (suffix!='title-mixed' or x['phase']=='ordinary-Title-SAVE')]
        create(OUT/(name+'-'+suffix+'-ordinary-summary.json'),dict(count=len(ordinary),above33=sum(x['ms']>=33 for x in ordinary),maximumMs=max((x['ms'] for x in ordinary),default=None),slow=[x for x in ordinary if x['ms']>16.67],privateConstructionRows=sum(x['phase']=='private-construction-handoff' for x in samples),scope='Source/stop-label-separated ordinary intervals;keeps every mixed row in main ledger;no native/2s/C3 acceptance.'))


    second_first=re.search(r'CANONICAL_SECOND932_FIRST_COST complete=(\d+) milliseconds=([0-9.]+)',log)
    second_costs=[dict(ms=float(m[1]),source=m[2],offset=int(m[3])) for m in re.finditer(r'CANONICAL_SECOND932_COST milliseconds=([0-9.]+) source=(\S+) opcode=[0-9A-F]+ byte=(\d+) complete=True guarded=True',log)]
    if second_first:
        assert second_costs and len(second_costs)>=min(64,int(second_first[1]))
        add(name+'-second-private',second_costs,'Second private candidate complete passes: first64 plus all slow exports. Not normal active or2s acceptance.',[run/'Player.log',run/'execution.json'],build,count=int(second_first[1]))
    observer=[dict(ms=float(m[1]),source=m[2],offset=int(m[3])) for m in re.finditer(r'CANONICAL_OBSERVER932 milliseconds=([0-9.]+) source=(\S+) byte=(\d+) postFrameObserver=True diagnostic=True guarded=True',log)]
    if observer:
        add(name+'-post-frame-observer',observer,'Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.',[run/'Player.log',run/'execution.json'],build)

# Retain the three completed, isolated font-cost probes as private observations.
for number,stage_name in ((934,'HeadlessB'),(935,'HeadlessA'),(935,'HeadlessB')):
    path=ROOT/f'Tools/Artifacts/Save{number}/{stage_name}/fontRegion/restored-font-cost934.json'
    result=read(path);first=result['first'];frames=first['frames'];total=first['CompleteFrameCount']
    assert total>=len(frames)>=min(64,total)
    assert all(math.isfinite(f['Milliseconds']) and f['Milliseconds']>=0 for f in frames)
    assert max(f['Milliseconds'] for f in frames)==first['MaximumFrameMilliseconds']
    samples=[dict(ms=f['Milliseconds'],frame=f) for f in frames]
    add(f'private-{number}-{stage_name}',samples,'Isolated genuine32 font-preparation probe and complete private first-outcome passes; synthetic constructor caller, not normal Unity or loading acceptance. First64 plus all slow passes retained.',[path],f'Save{number}/{stage_name}',count=total)

(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
create(OUT/'execution.json',dict(status='RETAINED_ALL_EXPORTED_COSTS',records=records,scope='Complete exported samples only. Failed/unmeasured/partial state retained. No native/wholecorpus/2s/C3 or prior-failure resolution inferred.'))
print(json.dumps(records))
