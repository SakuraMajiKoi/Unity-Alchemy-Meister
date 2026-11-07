"""Bounded config source metadata only; never decode or emit string values."""
from pathlib import Path
import hashlib,json,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save792';OUT.mkdir(exist_ok=False)
arity={r['opcode']:r['catalog_arity'] for r in json.loads((ROOT/'Doc/Game Systems/OpcodeInventory.json').read_text())['rows']}
sources=[]
for name in ('LOADCONFIG','INITCONFIG','CHECKCONFIG'):
    p=ROOT/f'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/{name}.BIN';b=p.read_bytes();rows=[];at=60
    for _ in range(200):
        op=struct.unpack_from('<I',b,at)[0];n=arity[op]
        rows.append(dict(offset=at,opcode=hex(op),arguments=[struct.unpack_from('<II',b,at+4+i*8) for i in range(n)]))
        at+=4+n*8
        if op==2:break
    sources.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(b).hexdigest(),instructions=rows))
p=OUT/'config-source-metadata-A.json'
with p.open('x') as f:json.dump(dict(scope='Numeric instructions only;effective identity must still match guarded VFS before offsets reused.',sources=sources),f,indent=2)
for s in sources:print(json.dumps(dict(path=s['path'],sha256=s['sha256'],instructions=s['instructions'])))

