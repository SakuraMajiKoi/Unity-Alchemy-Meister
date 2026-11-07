"""Read exactly three fixed EH scope headers and level-zero entries; numeric metadata only."""
from pathlib import Path
import hashlib,json,runpy,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752'
m=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=m['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==m['PIN'];pe=m['Pe'](raw)
sources=[(0x5b2ff0,'Doc/Game Systems/ToolingIsolation/Attempts/93decd6477b44a54b1e5de55bc6c9d4c/exports/function-00558230.txt'),(0x5b3010,'Doc/Game Systems/ToolingIsolation/Attempts/d9a3f02054554c62b046ea790ea40103/exports/function-0055828e.txt'),(0x5b3030,'Doc/Game Systems/ToolingIsolation/Attempts/d9a3f02054554c62b046ea790ea40103/exports/function-005582f1.txt')]
facts=[]
for address,name in sources:
    p=ROOT/name;text=p.read_text(encoding='utf-8');assert 'PUSH 0x'+format(address,'x') in text
    data=pe.va_bytes(address,28);words=struct.unpack('<7I',data)
    facts.append(dict(address=f'{address:08x}',header=[f'{x:08x}' for x in words[:4]],levelZero=dict(parent=f'{words[4]:08x}',filter=f'{words[5]:08x}',handler=f'{words[6]:08x}'),bytesSha256=hashlib.sha256(data).hexdigest(),provenance=dict(path=name,sha256=hashlib.sha256(p.read_bytes()).hexdigest())))
with (OUT/'fixed-scope-metadata-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_FIXED_METADATA',imageSha256=m['PIN'],scopes=facts,scope='Exactly84bytes:three7DWORDlevel0scope records named by pinned numeric PUSH operands. Header/level layout from560620offset0..C/level*12+10..18;allthree callers setstate0. No strings/assets/native execution or arbitrary memory/complete exception proof.'),f,indent=2);f.write('\n')
print(json.dumps(dict(status='PASS_FIXED_METADATA',scopes=facts)))
