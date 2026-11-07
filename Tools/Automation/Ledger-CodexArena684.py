"""Retain every measured over-target frame of Arena684, including failures."""
from pathlib import Path
import csv,hashlib,json,runpy
r=Path.cwd();base=r/'Tools/Artifacts/Frontend576';area=r/'Tools/Artifacts/Arena684';h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'))
ledger=r/'Doc/FrameBudgetLedger.json';d=json.loads(ledger.read_text(encoding='utf-8'));registry=h['load'](r,'Doc/WorkflowFailures.json')
entry=next((e for e in d['entries'] if e['id']=='FB-049'),None)
if entry is None:
 entry=dict(id='FB-049',status='open',title='Arena684 roster and transition investigation',match={'driver':'canonical-arena684'},where='All complete measured rows above16.67ms retained by frame/script/offset with interval/update/VM/presentation. User journals stop at local handoff; subsequent failure frames unavailable.',likelyCause='Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.',likelySolution='Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.',failureIds=[],observations=[]);d['entries'].append(entry)
paths=sorted(base.glob('CodexArena684Player*'))+sorted(base.glob('CodexMap683User-*'))+sorted(base.glob('CodexArena684User-*'))
for a in paths:
 journal=a/'frame-journal.tsv'
 if not journal.is_file() or (not a.name.startswith(('CodexMap683User-','CodexArena684User-')) and not (a/'execution.json').is_file()):continue
 rows=[];count=partial=0
 with journal.open(encoding='utf-8-sig',newline='') as f:
  for ordinal,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
   try:
    interval=float(row['intervalMs']);update=float(row['updateMs']);vm=float(row['vmMs']);present=float(row['presentMs'])
    if row.get('frameGate') is None:raise ValueError('partial row')
   except (ValueError,TypeError,KeyError):partial+=1;continue
   count+=1;ms=max(interval,update)
   if ms>16.67:rows.append(dict(frame=ordinal,ms=ms,script=row['name'],offset=row['offset'],intervalMs=interval,updateMs=update,vmMs=vm,presentMs=present,label=row['stopLabel'],frameGate=row['frameGate']))
 report=dict(run=a.relative_to(r).as_posix(),journalSha256=hashlib.sha256(journal.read_bytes()).hexdigest(),rows=count,truncatedRows=partial,slowFrames=rows,above33=sum(x['ms']>=33 for x in rows),maximumMs=max((x['ms'] for x in rows),default=0),scope=entry['where'])
 out=area/(a.name+'-slow-frames.json')
 if out.exists():assert json.loads(out.read_text(encoding='utf-8'))==report
 else:out.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
 path=out.relative_to(r).as_posix()
 if not any(x['run']==path for x in entry['observations']):
  entry['observations'].append(dict(run=path,ms=report['maximumMs'],note=json.dumps({k:report[k] for k in ('rows','truncatedRows','above33')}|{'slowFrames':len(rows)})))
  if report['above33']:
   signature='Mixed setup/capture/active journal: '+str(count)+' complete rows, '+str(len(rows))+' above16.67ms, '+str(report['above33'])+' at-or-above33ms, max'+str(report['maximumMs'])+'ms; representative active performance remains open.'
   event=dict(test=a.name+'-performance',build=None,subsystem='Arena684',classification='observed-failure',normalized_signature=signature,raw_signature=signature,evidence=dict(path=path,sha256=hashlib.sha256(out.read_bytes()).hexdigest()))
   entry['failureIds'].append(h['record_failure'](r,event,registry))
 print(a.name,count,len(rows),report['above33'],report['maximumMs'])
ledger.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');h['save'](r,'Doc/WorkflowFailures.json',registry)
