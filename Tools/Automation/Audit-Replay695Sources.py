"""Derive bounded source sets from prior numeric initializer evidence only."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room695';p=r/'Tools/Artifacts/Room693/InitB/init-catalog-assignments.json';d=json.loads(p.read_text(encoding='utf-8'))
reports=[];protected=set();safe=set()
for s in d['scripts']:
 if not s['name'].endswith(('SPINIT.BIN','EUINIT.BIN')):continue
 writes={x['cell']:x['value'] for x in s['literalGlobalWrites']}
 thumbs={v for k,v in writes.items() if 1271577+50<=k<1271577+20*50 and (k-1271577)%50!=0 and v}
 portraits={writes.get(0xFEC4E+2*c+1,0) for c in range(1,20)}-{0}
 faces={writes.get(0xFEC4E+2*c,0) for c in range(1,20)}-{0}
 protected.update(thumbs|portraits);safe.update(faces)
 reports.append(dict(name=s['name'],sha256=s['sha256'],thumbnailIds=sorted(thumbs),optionalPresentationIds=sorted(portraits),categoryColumn0=sorted(faces)))
out=dict(status='PASS_NUMERIC_INVENTORY_ONLY',source=p.relative_to(r).as_posix(),sourceSha256=hashlib.sha256(p.read_bytes()).hexdigest(),scripts=reports,protectedCount=len(protected),safeColumn0Count=len(safe),overlap=sorted(protected&safe),scope='Known HMODE lookup families against prior literal initializer numeric evidence only. Conservative optional-column1 proposed quarantine, not semantic content classification or complete add-on/live provenance; no media/header lookup, runtime admission or acceptance.')
(a/'replay-source-inventory.json').write_text(json.dumps(out,indent=2),encoding='utf-8')
print('Replay source metadata:',len(reports),'scripts, proposed protected',len(protected),'safe column0',len(safe),'overlap',len(protected&safe))
for s in reports:print(s['name'],len(s['thumbnailIds']),len(s['optionalPresentationIds']),len(s['categoryColumn0']))
