"""Pin bounded numeric SYSTEM4 initialization through its first authored AE."""
from pathlib import Path
import json,hashlib,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save800';OUT.mkdir(exist_ok=False)
p=ROOT/'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SYSTEM4.BIN';b=p.read_bytes()
assert hashlib.sha256(b).hexdigest()=='5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf'
arity={r['opcode']:r['catalog_arity'] for r in json.loads((ROOT/'Doc/Game Systems/OpcodeInventory.json').read_text())['rows']}
rows=[];at=2320
for _ in range(200):
    op=struct.unpack_from('<I',b,at)[0];n=arity[op]
    assert 0<=n<=32
    args=[struct.unpack_from('<II',b,at+4+8*i) for i in range(n)]
    assert all(t<0x8000 for t,v in args)
    rows.append(dict(offset=at,opcode=hex(op),arguments=args));at+=4+8*n
    if op==0xae:break
with (OUT/'root-init-to-AE-metadata-A.json').open('x') as f:json.dump(dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(b).hexdigest(),scope='Numeric-only framing;not execution. Source hash matches effective root. No string/data-table extraction.',instructions=rows),f,indent=2)
print(json.dumps(rows))

