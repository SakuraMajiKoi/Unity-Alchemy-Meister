"""Bounded numeric-only SYSTEM4 entry metadata, pinned to effective source identity."""
from pathlib import Path
import hashlib,json,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save788';OUT.mkdir(exist_ok=False)
p=ROOT/'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SYSTEM4.BIN';b=p.read_bytes()
identity=hashlib.sha256(b).hexdigest()
assert identity=='5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf'
rows=json.loads((ROOT/'Doc/Game Systems/OpcodeInventory.json').read_text())['rows']
arity={r['opcode']:r['catalog_arity'] for r in rows}
result=[];at=0x3c
for _ in range(18):
    op=struct.unpack_from('<I',b,at)[0];n=arity[op];assert 0<=n<=32
    args=[struct.unpack_from('<II',b,at+4+8*i) for i in range(n)]
    result.append(dict(offset=at,opcode=hex(op),arguments=args));at+=4+n*8
    if op==0xae:break
(OUT/'system4-entry-metadata-A.json').write_text(json.dumps(dict(source=p.relative_to(ROOT).as_posix(),sha256=identity,scope='Numeric entry instructions only, no string table/decompilation/game output. Matches admitted effective SYSTEM4 hash.',instructions=result),indent=2))
print(json.dumps(result))

