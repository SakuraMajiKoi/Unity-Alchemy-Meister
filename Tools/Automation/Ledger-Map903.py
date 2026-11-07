"""Retain every slow observed903VM/journal sample with diagnostic scopes."""
from pathlib import Path
import csv,hashlib,json,re,runpy,math
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save903/BudgetA';RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad903MapPlayerA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert read(ROOT/'Tools/Artifacts/Save903/UnityDiagnosticA/execution.json')['status']=='PASS_FRESH_MAP_FUNCTIONAL_AND_COMPLETE_VM_ATTRIBUTION'
OUT.mkdir(exist_ok=False);ledger=read(ROOT/'Doc/FrameBudgetLedger.json');h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');records=[]
def create(path,value):
    with path.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
def add(name,samples,scope,files,partial=0,count=None):
    slow=[x for x in samples if x['ms']>16.67];maximum=max((x['ms'] for x in samples),default=0);above=sum(x['ms']>=33 for x in samples)
    path=OUT/(name+'.json');create(path,dict(count=len(samples) if count is None else count,slow=slow,above33=above,maximumObservedMs=maximum,partial=partial,scope=scope,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in files]))
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3);title='Unity903 Map diagnostic '+name
    assert not any(x['title']==title for x in ledger['entries'])
    entry=dict(id=ident,status='open',title=title,match=dict(driver=title),where=scope,likelyCause='TargetVM10.7887ms:managed10.4663/nativeinteger0.2702/preloop0.0042;maxhandlerTOWN BF@71C8.9935ms. Separate39.08msinterval has update8.592/VM0.029/present8.559ms;outside-update portion unattributed,zeroGC. Neither observation explains original899VM33.297ms.',likelySolution='Retain originalfailure;use attributed owner work only for evidence-backed changes. No guessed music restart/state/wait change or claim that interval gaps are harmless. DiagnosticCPUaccounting is quantized/boundary-skewed,not scheduler proof.',failureIds=[],observations=[dict(run=path.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(count=len(samples),slow=len(slow),above33=above,partial=partial)))])
    if above or partial:
        failure=OUT/(name+'-occurrence.json');raw=f'{title}:samples={len(samples)},slow={len(slow)},above33={above},partial={partial},maximum={maximum}'
        create(failure,dict(raw=raw,scope=scope));entry['failureIds'].append(h['record_failure'](ROOT,dict(test=title,build='CodexLoad903A',subsystem='performance',classification='Retained scoped diagnostic/setup frame budget failure;not normal acceptance',normalized_signature=raw,raw_signature=raw,evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure))),reg))
    ledger['entries'].append(entry);records.append(dict(name=name,id=ident,count=len(samples),slow=len(slow),above33=above,maximumObservedMs=maximum,partial=partial))
def journal(path):
    samples=[];partial=0
    with path.open(encoding='utf-8-sig',newline='') as f:
        for i,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
            try:
                values=[float(row[k]) for k in ['intervalMs','updateMs','vmMs','presentMs']]
                assert all(math.isfinite(x) for x in values) and row['frameGate']
            except (KeyError,ValueError,AssertionError):partial+=1;continue
            samples.append(dict(frame=i,ms=max(values[:2]),source=row['name'],offset=row['offset'],label=row['stopLabel'],values=values,frameGate=row['frameGate']))
    return samples,partial
log=(RUN/'Player.log').read_text(encoding='utf-8-sig')
costs=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log);assert first and costs
add('private-complete-probe',costs,'Exported first64plusallslow complete private candidate passes before replacement;exact complete maximum only if allsamples exported. Cold/setup/readback scope,not active gameplay.',[RUN/'Player.log',RUN/'execution.json'],count=int(first[1]))
for filename,title,scope in [('frame-journal.tsv','old-title','All measured oldTitle/bootstrap/loading rows;setup not active gameplay.'),('Reference/restore834-frame-journal.tsv','restored-journal','All measured restored updates with opt-in cost902observer.39.08msinterval hard failure retained;no normal-profile acceptance. Immediate completepublication/state/input hashes/retirement verified separately.')]:
    samples,partial=journal(RUN/filename);add(title,samples,scope,[RUN/filename,RUN/'execution.json'],partial)
with (RUN/'Reference/restore902-vm-costs.tsv').open(encoding='utf-8-sig',newline='') as f:rows=list(csv.DictReader(f,delimiter='\t'))
for phase in ['private-precommit','active']:
    samples=[dict(ms=float(r['totalMs']),**r) for r in rows if r['phase']==phase]
    add('vm-'+phase,samples,'Every recorded VMpass,including blocked/budget passes;not complete rendering frames. CPUGetThreadTimes counters mayquantize beyondwallspan;never subtract to infer waits or scheduling. Instrumentation retained every pass,dropped0.',[RUN/'Reference/restore902-vm-costs.tsv',ROOT/'Tools/Artifacts/Save903/UnityDiagnosticA/execution.json'])
for name,raw in [('font-query','rg: Sys4CanonicalSession.NativeRestoreFont838.cs: file not found. Actual BF purpose was music,so unrelated speculative font query was abandoned.'),('sound-query','rg: Sys4NativeDirectSoundPcmSound.cs: file not found. Future class searches must discover the source filename first.')]:
    p=OUT/(name+'-failure.json');create(p,dict(status='RETAINED_SOURCE_QUERY_FAILURE',raw=raw))
    h['record_failure'](ROOT,dict(test='903'+name,build='tool-only',subsystem='workflow',classification='Read-only guessed source path correction',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg);runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
create(OUT/'execution.json',dict(status='RETAINED_DIAGNOSTIC_SCOPES_WITH_UNRESOLVED_FRAME_GAPS',records=records,original899CauseEstablished=False,normalProfileBudgetAccepted=False,scope='Functionally verified903Map;no normaluserlauncheradoption/native/allcorpus/2s/C3 acceptance. Original89939.917ms and newdiagnostic39.08ms retained without asserting sharedcause.'))
print(json.dumps(records))
