"""Ledger exact retained896Title and private story costs without rerunning it."""
from pathlib import Path
import csv,hashlib,json,math,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save896/UnityBudgetA';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
run=ROOT/'Tools/Artifacts/Frontend576/CodexLoad896StoryContinuationA';proof=ROOT/'Tools/Artifacts/Save896/VerifierCorrectionA/execution.json'
assert read(proof)['status']=='PASS_EXACT_RETAINED_PLAYER_CORRECTED_CAPTURE_ORACLE'
ledger=read(ROOT/'Doc/FrameBudgetLedger.json');h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');records=[]
def add(name,count,samples,scope,files,partial=0,completeMaximumKnown=True):
    slow=[s for s in samples if s['ms']>16.67];above=sum(s['ms']>=33 for s in slow);maximum=max((s['ms'] for s in samples),default=0)
    p=OUT/(name+'-A.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(count=count,slow=slow,above33=above,maximumExportedSampleMs=maximum,completeMaximumKnown=completeMaximumKnown,partial=partial,scope=scope,evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in files]),f,indent=2)
    ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3);assert not any(x['title']==name for x in ledger['entries'])
    entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,likelyCause='Title/setup/diagnostic readback and native/managed scheduling;individual attribution incomplete.',likelySolution='Reduce attributable cost without changing input/state/native waits/publication;normalactive/native/2s/C3gates separate.',failureIds=[],observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(slow),above33=above,partial=partial,completeMaximumKnown=completeMaximumKnown)))])
    if above:
        raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,maxExported{maximum}ms;{scope}'
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build='Unity896exact retainedA',subsystem='performance',classification='Retained scoped diagnostic budget observation',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
    ledger['entries'].append(entry);records.append(dict(name=name,ledger=ident,count=count,slow=len(slow),above33=above,maximumExportedSampleMs=maximum,completeMaximumKnown=completeMaximumKnown,partial=partial))
log=(run/'Player.log').read_text(encoding='utf-8-sig')
samples=[dict(phase=m[1],ms=float(m[2]),source=m[3],opcode=m[4],offset=int(m[5])) for m in re.finditer(r'CANONICAL_STORY896_COST phase=(\S+) milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True',log)]
first=[s for s in samples if s['phase']=='first'];assert 0<len(first)<64
# Producer exports every first64 and all slow frames; fewer64firstsamples
# establishes exact first-frame count. Action total is explicit in its marker.
count=len(first)+read(proof)['completeActionFrames'];known=any(s['ms']>16.67 for s in samples)
add('Unity896 private guarded continuation',count,samples,'ActualTitle private reconstructed story firstPresent/one acknowledgement/choice wait before anyreplacement. First64+allslow exported;no slow sample means the complete maximum is only bounded<=16.67ms,not equal to exported fastsamplemaximum. Generatedblackevidence before readback;not normalUnityUpdate/native/wholegame/2s/C3 acceptance.',[run/'Player.log',proof],completeMaximumKnown=known)
p=run/'frame-journal.tsv';count=partial=0;samples=[]
with p.open(encoding='utf-8-sig',newline='') as f:
    for i,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
        try:
            vals=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
            if not row.get('frameGate') or not all(math.isfinite(x) for x in vals):raise ValueError('partial')
        except (KeyError,ValueError,TypeError):partial+=1;continue
        count+=1;samples.append(dict(frame=i,ms=max(vals[:2]),source=row['name'],offset=row['offset'],label=row['stopLabel'],values=vals))
add('Unity896 old Title journal',count,samples,'All complete measured oldTitle/startup/loadlisting rows;separate from private story samples. Final deliberate pre1A1failure observer has no complete emitted oldTitle row. Total116.85sautomation includes launch/bootstrap/UI/cold preparation/continuation/retirement and isnot complete loadreadiness timing. Partial rows remain unknown.',[p,proof],partial)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg);runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_RETAINED_EXACT_PLAYER_SCOPES',records=records,scope='All exported measured complete slow rows retained;private/oldTitle scopes distinct. No activeadoption/newnormalStory/native/2s/C3 performance acceptance.'),f,indent=2)
print(json.dumps(records))
