import sys,json,hashlib
from pathlib import Path
sys.path.insert(0,str(Path('Tools/DebugField').resolve()))
import gamefiles,sys4codec
out=Path('Tools/Artifacts/Workshop673/Audit');out.mkdir(parents=True,exist_ok=False)
g=gamefiles.GameFiles('Ported Game/Original Game')
result={}
for name in ('SYSTEM4.BIN','FIELD.BIN','TOWN.BIN','SIINIT.BIN','STUDIO.BIN'):
 raw=g.read(name);s=sys4codec.decode(raw);p=60;rows=[]
 for op,args in s.instructions:
  if (name=='SYSTEM4.BIN' and 0x1B30<=p<=0x1C70) or (name=='FIELD.BIN' and 0xCADA<=p<=0xCB70) or (name in ('TOWN.BIN','STUDIO.BIN') and op in (3,0x1F9,0x249,0x1F8,0xC8,0x20C,0xBC)):
   rows.append(dict(offset=hex(p),op=hex(op),args=[(t,hex(v) if isinstance(v,int) else 'opaque') for t,v in args]))
  p+=4+8*len(args)
 matches=[]
 for q in Path('Doc/Readable_BIN_Files').glob('**/'+name):
  if hashlib.sha256(q.read_bytes()).digest()==hashlib.sha256(raw).digest():matches.append(q.as_posix())
 result[name]=dict(sha256=hashlib.sha256(raw).hexdigest(),source=g.sources[name],readableMatches=matches,numeric=rows)
(out/'numeric.json').write_text(json.dumps(result,indent=2))
for name,row in result.items():
 print(name,row['sha256'],row['readableMatches'])
 if name in ('TOWN.BIN','SYSTEM4.BIN','FIELD.BIN'):print(json.dumps(row['numeric']))
