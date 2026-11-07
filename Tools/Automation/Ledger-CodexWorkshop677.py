"""Retain every numeric over-target journal row, including failed Workshop677 runs."""
from pathlib import Path
import csv,json
r=Path.cwd();observations=[]
for a in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexWorkshop677*')):
 journal=a/'frame-journal.tsv'
 if not journal.exists() or not ((a/'execution.json').exists() or (a/'launcher-verification.json').exists()):continue
 rows=[];truncated=0;count=0
 with journal.open(encoding='utf-8-sig',newline='') as f:
  for ordinal,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
   try:
    interval=float(row['intervalMs']);update=float(row['updateMs']);vm=float(row['vmMs']);present=float(row['presentMs'])
    if row.get('frameGate') is None:raise ValueError('partial row')
   except (ValueError,TypeError,KeyError):truncated+=1;continue
   count+=1;ms=max(interval,update)
   if ms>16.67:rows.append(dict(frame=ordinal,ms=ms,script=row['name'],offset=row['offset'],intervalMs=interval,updateMs=update,vmMs=vm,presentMs=present,label=row['stopLabel'],frameGate=row['frameGate']))
 report=dict(run=a.relative_to(r).as_posix(),rows=count,truncatedRows=truncated,slowFrames=rows,above33=sum(x['ms']>=33 for x in rows),maximumMs=max((x['ms'] for x in rows),default=0),scope='Mixed setup, diagnostic capture and active route; hard performance acceptance remains open.')
 path=a/'slow-frames677.json'
 if path.exists():assert json.loads(path.read_text())==report
 else:path.write_text(json.dumps(report,indent=2)+'\n')
 observations.append(dict(run=path.relative_to(r).as_posix(),ms=report['maximumMs'],note=json.dumps({k:report[k] for k in ('rows','truncatedRows','above33')}|{'slowFrames':len(rows)})))
ledger=r/'Doc/FrameBudgetLedger.json';d=json.loads(ledger.read_text(encoding='utf-8-sig'))
entry=next((x for x in d['entries'] if x['id']=='FB-042'),None)
if entry is None:
 entry=dict(id='FB-042',status='open',title='Workshop Mode677 synthesis notification and follow-up',match={'driver':'canonical-workshop677'},where='Every measured row over16.67ms is retained by frame/script/offset and interval/update/VM/presentation values in the linked slow-frames677.json artifacts, including failed runs. Mixed setup/loading and PNG capture do not establish gameplay performance.',likelyCause='Existing Field Mode allocation/readback/GC costs plus diagnostic capture and transition work; individual causes require attribution.',likelySolution='Profile representative active rendering after correctness; remove avoidable costs while preserving immediate complete publication and native timing. Verify all active frames below33ms.',failureIds=['670db98f31e3748eb010655d'],observations=[])
 d['entries'].append(entry)
for o in observations:
 old=next((x for x in entry['observations'] if x['run']==o['run']),None)
 if old is None:entry['observations'].append(o)
 else:assert old==o
ledger.write_text(json.dumps(d,indent=2)+'\n')
print(json.dumps(observations,indent=2))
