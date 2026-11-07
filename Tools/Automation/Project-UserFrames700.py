"""Opaque numeric timing projection. Never return user log labels or text."""
from pathlib import Path
import csv,json,hashlib,math,sys
def project(journal):
 rows=[];rejected=0
 with journal.open(encoding='utf-8-sig',newline='') as f:
  reader=csv.DictReader(f,delimiter='\t')
  try:
   for ordinal,row in enumerate(reader,1):
    try:
     if row.get('frameGate') is None:raise ValueError()
     times={k:float(row[k]) for k in ('tMs','intervalMs','updateMs','vmMs','presentMs')}
     if not all(math.isfinite(v) for v in times.values()):raise ValueError()
     item=dict(frame=ordinal,**times,scriptId=int(row['script']),offset=int(row['offset'],16))
    except (ValueError,TypeError,KeyError):rejected+=1;continue
    rows.append(item)
  except csv.Error:rejected+=1 # Never publish an error containing source text.
 return dict(rows=rows,rejectedRows=rejected,slowFrames=[x for x in rows if max(x['intervalMs'],x['updateMs'])>16.67],scope='Only numeric columns; name/stopLabel/status/frameGate and all other strings omitted. No protected user output is shown or extracted.')
if __name__=='__main__':
 r=Path(__file__).resolve().parents[2];user=Path(sys.argv[1]).resolve();base=(r/'Tools/Artifacts/Frontend576').resolve()
 assert user.parent==base and user.name.startswith('CodexRoom700User-')
 out=Path(sys.argv[2]).resolve();assert out.is_relative_to((r/'Tools/Artifacts').resolve()) and not out.exists()
 journal=user/'frame-journal.tsv';result=project(journal)
 result.update(journalSha256=hashlib.sha256(journal.read_bytes()).hexdigest(),source=user.relative_to(r).as_posix())
 out.parent.mkdir(parents=True,exist_ok=True)
 with out.open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
 print('Projected numeric timing rows',len(result['rows']),'rejected',result['rejectedRows'])
