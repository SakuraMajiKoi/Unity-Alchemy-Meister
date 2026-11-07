"""Inspect numeric SYSTEM4 initialization only; never inspect string table."""
from pathlib import Path
import hashlib,json,struct
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SYSTEM4.BIN';b=p.read_bytes()
assert hashlib.sha256(b).hexdigest()=='5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf'
arity={r['opcode']:r['catalog_arity'] for r in json.loads((ROOT/'Doc/Game Systems/OpcodeInventory.json').read_text())['rows']}
rows=[];at=644
while at<2300:
    op=struct.unpack_from('<I',b,at)[0];n=arity[op]
    rows.append(dict(offset=at,opcode=hex(op),arguments=[struct.unpack_from('<II',b,at+4+i*8) for i in range(n)]));at+=4+8*n
out=ROOT/'Tools/Artifacts/Save788/system4-tail-metadata-A.json'
with out.open('x') as f:json.dump(dict(scope='Pinned SYSTEM4 numeric-only source initialization, not text/pixels.',instructions=rows),f,indent=2)
print(json.dumps(rows))

