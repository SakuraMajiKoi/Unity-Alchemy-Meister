"""Retain every734player frame above16.67ms, including the guarded failure boundary."""
from pathlib import Path
import csv,hashlib,json,math,runpy

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save734'
RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad734PlayerA'
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'))
registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))
def create(name,d):
    p=OUT/name
    with p.open('x',encoding='utf-8') as stream:json.dump(d,stream,indent=2);stream.write('\n')
    return p

run=json.loads((RUN/'execution.json').read_text());assert run['ownedProcessRetired'] and not run['changedPins']
rows=[];count=partial=0
with (RUN/'frame-journal.tsv').open(encoding='utf-8-sig',newline='') as stream:
    for ordinal,row in enumerate(csv.DictReader(stream,delimiter='\t'),1):
        try:
            interval=float(row['intervalMs']);update=float(row['updateMs']);vm=float(row['vmMs']);present=float(row['presentMs'])
            if row.get('frameGate') is None or not all(math.isfinite(x) for x in (interval,update,vm,present)):raise ValueError('partial/nonfinite row')
        except (ValueError,TypeError,KeyError):partial+=1;continue
        count+=1;ms=max(interval,update)
        if ms>16.67:rows.append(dict(frame=ordinal,ms=ms,script=row['name'],offset=row['offset'],intervalMs=interval,updateMs=update,vmMs=vm,presentMs=present,label=row['stopLabel'],frameGate=row['frameGate']))
report=dict(run=RUN.relative_to(ROOT).as_posix(),journalSha256=sha(RUN/'frame-journal.tsv'),rows=count,truncatedRows=partial,
    slowFrames=rows,above33=sum(x['ms']>=33 for x in rows),maximumMs=max((x['ms'] for x in rows),default=0),
    scope='Every complete measured734player journal row over16.67ms;LOGO/Title/Save and terminal diagnostic costs retained. Mixed setup/active/diagnostic intervals,not native or representative active performance acceptance.')
p=create('playerA-slow-frames.json',report)
ledger=ROOT/'Doc/FrameBudgetLedger.json';d=json.loads(ledger.read_text(encoding='utf-8-sig'))
ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in d['entries'])+1).zfill(3)
entry=dict(id=ident,status='open',title='Save734 canonical Title to populated listing and unchanged thumbnail guard',match={'driver':'canonical-title-load734'},
    where=report['scope'],likelyCause='Existing cold setup/render/readback/transition and terminal diagnostic work;per-frame fields retained. Native readiness/active cost attribution remains open.',
    likelySolution='Preserve the complete authored publication while resolving load integration;then measure and remove attributable preparation/readback/dispatch stalls. Hard33ms/2s readiness remain open.',failureIds=[],
    observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=report['maximumMs'],note=json.dumps(dict(rows=count,truncatedRows=partial,slowFrames=len(rows),above33=report['above33'])))])
if report['above33']:
    signature=f"734A journal:{count}complete rows,{len(rows)}over16.67,{report['above33']}at-or-above33,max{report['maximumMs']}ms"
    entry['failureIds'].append(h['record_failure'](ROOT,dict(test='Save734 player frame budget',build='734UnityA',subsystem='performance',classification='Retained mixed frame-budget observation;hard gate remains open',normalized_signature=signature,raw_signature=signature,evidence=pin(p)),registry))
d['entries'].append(entry);ledger.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
# Retain the intentional terminal guard and its diagnostic aggregate as a
# reached unresolved runtime dependency, independently of the test's PASS scope.
log=RUN/'Player.log'
h['record_failure'](ROOT,dict(test='Save734 populated Title load route',build='734UnityA',subsystem='save-thumbnail',
    classification='Expected fail-closed runtime boundary;thumbnail integration unfinished',normalized_signature='SAVE1AF@6C5C guarded before preview resolution',
    raw_signature='InvalidOperationException: Development SAVE listing guard failed closed before authored effects: opcode 0x1AF at 0x6C5C;wrapped by canonical Update diagnostic AggregateException. Expected by bounded test;not gameplay acceptance.',evidence=pin(log)),registry)
p=create('quoted-path-failure.json',dict(raw="Get-Content: A positional parameter cannot be found that accepts argument 'Game\\ProjectSettings\\ProjectVersion.txt'.",correction='Quoted the literal PowerShell path and read exact required Unity version successfully.'))
h['record_failure'](ROOT,dict(test='Save734 discovery',build=None,subsystem='workflow',classification='Tool invocation failure',normalized_signature='Unquoted PowerShell path containing spaces',raw_signature=json.loads(p.read_text())['raw'],evidence=pin(p)),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
print(json.dumps(dict(ledger=ident,rows=count,slow=len(rows),above33=report['above33'],maximumMs=report['maximumMs'],truncatedRows=partial)))
