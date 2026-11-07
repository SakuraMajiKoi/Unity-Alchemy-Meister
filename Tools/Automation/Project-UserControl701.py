"""Read only fixed numeric journal fields; never publish arbitrary strings."""
from pathlib import Path
import csv,re,json,hashlib
r=Path.cwd();out=[]
for p in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexRoom700User-*')):
 rows=[]
 with (p/'frame-journal.tsv').open(encoding='utf-8-sig',newline='') as f:
  for row in csv.DictReader(f,delimiter='\t'):
   try:script=int(row['script']);offset=int(row['offset'],16)
   except (ValueError,TypeError,KeyError):continue
   if script!=17739 or offset!=0x197C:continue
   numbers={}
   for key,base in [('A5198',16),('635D8',10),('9D73C',10),('hostPasses',10),('np',10),('ci',10),('prep',10),('req',10),('drew',10),('dirty',10)]:
    token=re.search(r'(?:^|;)'+key+r'=(-?[0-9A-Fa-f]+)(?:;|$)',row.get('frameGate') or '')
    if token:
     try:numbers[key]=int(token.group(1),base)
     except ValueError:pass
   rows.append(numbers)
 out.append(dict(source=p.name,matchingRows=len(rows),last=rows[-3:],distinct=[dict(t) for t in sorted({tuple(sorted(x.items())) for x in rows})]))
a=r/'Tools/Artifacts/Room701';q=a/'user-control-numeric.json';assert not q.exists();q.write_text(json.dumps(dict(scope='Only fixed numeric fields from the proven Sys4CanonicalFrameJournal writer; raw labels/status/name and user Player logs not inspected. No original text/image/voice output.',writerSha256=hashlib.sha256((r/'Ported Game/Assets/Scripts/Sys4CanonicalFrameJournal.cs').read_bytes()).hexdigest(),observations=out),indent=2),encoding='utf-8')
print(json.dumps(out,indent=2))
