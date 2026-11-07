"""Retain the sole controlled899 Map repeat; do not resolve its first outlier."""
from pathlib import Path
import csv, hashlib, json, math, re, runpy

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save900/MapTraceReviewA'
RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad899MapPlayerB'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
result=read(RUN/'execution.json')
assert result['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' and result['ownedProcessRetired'] and not result['changedPins']
intent=read(RUN/'intent.json');assert intent['command'][-2:]==['--canonical-slow-instructions','2']
assert read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad899A/execution.json')==intent['buildIdentity']

def rows(path):
    with path.open(encoding='utf-8-sig',newline='') as stream:return list(csv.DictReader(stream,delimiter='\t'))

def journal(path):
    samples=[];partial=0
    for i,row in enumerate(rows(path),1):
        try:
            values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
            assert row['frameGate'] and all(math.isfinite(x) for x in values)
        except (KeyError,ValueError,AssertionError):partial+=1;continue
        samples.append(dict(frame=i,ms=max(values[:2]),source=row['name'],offset=row['offset'],label=row['stopLabel'],values=values,instructions=row['instructions'],frameGate=row['frameGate']))
    return samples,partial

normal,partial=journal(RUN/'Reference/restore834-frame-journal.tsv')
target=[s for s in normal if s['source']=='ENTERMAP.BIN' and s['label']=='native-graphics-wait-requested']
assert len(target)==1 and target[0]['instructions']=='25252' and not partial
log=(RUN/'Player.log').read_text(encoding='utf-8-sig')
slow=[dict(source=m[1],offset=m[2],opcode=m[3],ms=float(m[4])) for m in re.finditer(r'CANONICAL_SLOW_INSTRUCTION script=(\S+) offset=([0-9A-F]+) opcode=([0-9A-F]+) ms=([0-9.]+)',log)]
old=read(ROOT/'Tools/Artifacts/Save875/adopted-user-profiles-A.json')
prior=next(ROOT/p for p in old['verificationRuns'] if 'Map' in p)
priorTarget=[row for row in rows(prior/'Reference/restore834-frame-journal.tsv') if row['name']=='ENTERMAP.BIN' and row['stopLabel']=='native-graphics-wait-requested']
assert len(priorTarget)==1 and priorTarget[0]['instructions']=='25252'
OUT.mkdir(exist_ok=False)
ledger=read(ROOT/'Doc/FrameBudgetLedger.json')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json');records=[]
def create(path,value):
    with path.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
def record(name,samples,partial,scope,files):
    maximum=max(s['ms'] for s in samples);slowRows=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in samples)
    p=OUT/(name+'.json');create(p,dict(count=len(samples),slow=slowRows,maximumObservedMs=maximum,above33=above,partial=partial,scope=scope,evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in files]))
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
    title='Unity900 retained899MapB '+name;assert not any(x['title']==title for x in ledger['entries'])
    entry=dict(id=ident,status='open',title=title,match=dict(driver=title),where=scope,
        likelyCause='No concrete cause established for originalMapA VM33.297ms. Repeat targetVM7.841ms, no ENTERMAP nonkernel instruction>=2ms; kernel/manager/scheduling attribution unavailable.',
        likelySolution='Keep original failure and full consolidation gate open;no guessed handler prewarming or state/pacing changes. This single diagnostic repeat cannot prove normal/native performance acceptance.',failureIds=[],
        observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(count=len(samples),slow=len(slowRows),above33=above,partial=partial)))])
    if above or partial:
        occurrence=OUT/(name+'-occurrence.json');raw=f'{name}:observed={len(samples)},above33={above},partial={partial},maximum={maximum}'
        create(occurrence,dict(status='RETAINED_SCOPED_BUDGET_OBSERVATION',raw=raw,scope=scope))
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=title,build='CodexLoad899A',subsystem='performance',classification='Retained setup/diagnostic cost or incomplete coverage;see scope',normalized_signature=raw,raw_signature=raw,evidence=dict(path=occurrence.relative_to(ROOT).as_posix(),sha256=sha(occurrence))),registry))
    ledger['entries'].append(entry);records.append(dict(name=name,ledger=ident,count=len(samples),slow=len(slowRows),maximumObservedMs=maximum,above33=above,partial=partial))
private=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)',log);assert first and len(private)==int(first[1]) and len(private)<64
record('private-precommit',private,0,'Complete private candidate passes before replacement;first64+allslow exported and total<64. Cold/upload/readback/setup;not active gameplay acceptance.',[RUN/'Player.log',RUN/'execution.json'])
oldRows,oldPartial=journal(RUN/'frame-journal.tsv')
record('old-title',oldRows,oldPartial,'All measured oldTitle/bootstrap/load-listing/construction rows;setup/loading scope,not gameplay gate.',[RUN/'frame-journal.tsv',RUN/'execution.json'])
record('restored-diagnostic',normal,partial,'Every measured restored update with existing2ms nonkernel measurement hook;no pixel diagnostic. Functional samebinary pass. Observer overhead possible;does not erase originalMapA hardgate failure or establish normal/native acceptance.',[RUN/'Reference/restore834-frame-journal.tsv',RUN/'execution.json'])
create(OUT/'slow-opcodes.json',dict(records=slow,limits='Only nonkernel instruction bodies,20Cexcluded;no per-kernel/manager/CPUvswall attribution. No ENTERMAP match doesnot prove no source/service/scheduling cost.'))
failure=OUT/'query-path-failure.json';create(failure,dict(raw='rg: Ported Game/Assets/Scripts/Sys4CanonicalCore.cs: The system cannot find the file specified. (os error 2)',correction='No such guessed source path used further;canonical closure/session/VM existing files were inspected. No runtime/data mutation.'))
h['record_failure'](ROOT,dict(test='900source query core-path',build='tool-only',subsystem='workflow',classification='Read-only source query path failure',normalized_signature='Missing guessed Sys4CanonicalCore.cs',raw_signature=read(failure)['raw'],evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure))),registry)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',registry);runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
create(OUT/'execution.json',dict(status='PASS_CONTROLLED_REPEAT_ORIGINAL_FAILURE_UNRESOLVED',records=records,target=target[0],prior875=priorTarget[0],
    initialFailure='Tools/Artifacts/Save899/UnityBudgetB/occurrence-010-CodexLoad899MapPlayerA_restored_journal-hard_gate.json',
    normal899ConsolidationGatePassed=False,causeEstablished=False,
    scope='Sole controlled repeat. MapA39.917ms retained/unresolved;MapBtarget17.415ms/VM7.841ms and max23.799ms do not retroactively pass MapA or full normal899adoption. Existing875profiles remain pinned;no further unchanged Map run planned.'))
print(json.dumps(dict(status='RETAINED_MAP_REPEAT_WITH_OPEN_ORIGINAL_GATE',records=records,targetMs=target[0]['ms'])))
