"""Numeric INIT2 loop bounds; no strings, table data or protected content."""
from pathlib import Path
import hashlib,json,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save805';OUT.mkdir(exist_ok=False)
arity={r['opcode']:r['catalog_arity'] for r in json.loads((ROOT/'Doc/Game Systems/OpcodeInventory.json').read_text())['rows']}
p=ROOT/'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/INIT2.BIN';b=p.read_bytes()
assert hashlib.sha256(b).hexdigest()=='a60b27687b52d51c06ecfb1371e3aea7393b45a21612bb3715992ef2970925f8'
at=60;rows=[]
while at<=2700:
    op=struct.unpack_from('<I',b,at)[0];n=arity[op]
    if at>=2120:rows.append(dict(offset=at,opcode=hex(op),arguments=[struct.unpack_from('<II',b,at+4+i*8) for i in range(n)]))
    at+=4+n*8
    if op==2:break
data=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(b).hexdigest(),instructions=rows,scope='Numeric authored code only;effective INIT2 pin matches804 prepared source. No table/string decoding or execution.')
with (OUT/'init-loop-metadata-A.json').open('x') as f:json.dump(data,f,indent=2)
for row in rows:print(row)
