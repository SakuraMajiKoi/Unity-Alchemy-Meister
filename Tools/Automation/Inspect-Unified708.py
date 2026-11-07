"""Small numeric/status projections from completed guarded708 evidence."""
from pathlib import Path
import collections,csv,json,sys
r=Path.cwd();a=r/'Tools/Artifacts/Unified708';mode=sys.argv[1]
if mode=='status':
 tag=sys.argv[2] if len(sys.argv)>2 else 'G';assert tag.isalpha() and len(tag)==1
 p=a/('Acceptance'+tag)/'stages.json';print([(x['stage'],x['exit'],round(x['seconds'],1)) for x in json.loads(p.read_text())] if p.exists() else 'No completed mode stage yet')
elif mode=='shop':
 for label in ('Church','Map'):
  run=r/'Tools/Artifacts/Frontend576'/('CodexUnified708Player'+label+'F')
  if not (run/'execution.json').exists():print(label,'pending');continue
  assert json.loads((run/'execution.json').read_text())['status']=='PASS'
  lines=[x for x in (run/'Player.log').read_text(errors='replace').splitlines() if 'Shop708 native catalog' in x]
  print(label,*lines,sep='\n')
elif mode=='combat':
 run=r/'Tools/Artifacts/Frontend576'/sys.argv[2]
 assert (run/'execution.json').exists(),'Only completed runs'
 rows=list(csv.DictReader((run/'frame-journal.tsv').open(encoding='utf-8-sig'),delimiter='\t'))
 print(dict(collections.Counter(x.get('name') for x in rows)))
else:raise ValueError('Unknown projection')
