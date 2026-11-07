"""Ledger all complete measured736rows, per frozen-player run."""
from pathlib import Path
import sys,csv,hashlib,json,math,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save736'
name=sys.argv[1];assert name in ('CodexLoad736RejectA','CodexLoad736PlayerA','CodexLoad736RejectB','CodexLoad736PlayerB','CodexLoad736PlayerC')
RUN=ROOT/'Tools/Artifacts/Frontend576'/name
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    p=OUT/name
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
    return p
r=json.loads((RUN/'execution.json').read_text());assert r['ownedProcessRetired'] and not r['changedPins']
rows=[];count=partial=0
with (RUN/'frame-journal.tsv').open(encoding='utf-8-sig',newline='') as f:
    for ordinal,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
        try:
            values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
            if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError('partial')
        except (ValueError,TypeError,KeyError):partial+=1;continue
        count+=1;ms=max(values[:2])
        if ms>16.67:rows.append(dict(frame=ordinal,ms=ms,script=row['name'],offset=row['offset'],intervalMs=values[0],updateMs=values[1],vmMs=values[2],presentMs=values[3],label=row['stopLabel'],frameGate=row['frameGate']))
report=dict(run=RUN.relative_to(ROOT).as_posix(),journalSha256=sha(RUN/'frame-journal.tsv'),rows=count,truncatedRows=partial,slowFrames=rows,above33=sum(x['ms']>=33 for x in rows),maximumMs=max((x['ms'] for x in rows),default=0),scope='Every complete measured736journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.')
p=create(name+'-slow-frames.json',report)
ledger=ROOT/'Doc/FrameBudgetLedger.json';d=json.loads(ledger.read_text(encoding='utf-8-sig'));ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in d['entries'])+1).zfill(3)
entry=dict(id=ident,status='open',title='Save736 guarded canonical Title-load '+name,match={'driver':name},where=report['scope'],likelyCause='Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.',likelySolution='Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.',failureIds=[],observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=report['maximumMs'],note=json.dumps(dict(rows=count,truncatedRows=partial,slowFrames=len(rows),above33=report['above33'])))])
if report['above33']:
    signature=f"{name}:{count}complete rows,{len(rows)}over16.67,{report['above33']}at-or-above33,max{report['maximumMs']}ms"
    entry['failureIds'].append(h['record_failure'](ROOT,dict(test='Save736 player frame budget '+name,build='736UnityA',subsystem='performance',classification='Retained mixed frame-budget observation;hard gate remains open',normalized_signature=signature,raw_signature=signature,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry))
d['entries'].append(entry);ledger.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
print(json.dumps(dict(run=name,ledger=ident,rows=count,slow=len(rows),above33=report['above33'],maximumMs=report['maximumMs'],truncatedRows=partial)))
