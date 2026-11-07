"""Fixed native writer path/IAT metadata. No file operations or registry access."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761'
m=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));data=m['IMAGE'].read_bytes()
assert hashlib.sha256(data).hexdigest()==m['PIN'];pe=m['Pe'](data)
imports={r['iat']:r for r in pe.imports()};paths=[]
for address in (0x575c70,0x575b8c,0x575c3c,0x575c30,0x575c24,0x575c18):
    raw=pe.va_bytes(address,64).split(b'\0',1)[0]
    # Explicit path formats only: refuse instead of exposing unexpected text.
    assert raw.startswith(b'%s') and all(chr(b).isalnum() or b in b'%s._\\/$' for b in raw)
    paths.append(dict(address=f'{address:08x}',format=raw.decode('ascii'),sha256=hashlib.sha256(raw).hexdigest()))
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/4a3107e8147c4037b0dcf62f93d0bac2/exports/function-0040c7c0.txt'
d=dict(status='PASS_FIXED_PATH_METADATA',imageSha256=m['PIN'],source=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()),
    imports=[imports[x] for x in ('005740e0','005740e4')],paths=paths,
    scope='Six reviewed40C7C0 path-format constants and two fixed IAT identities only. No save bytes,registry/installed paths,file operation/original process/protected content access. Does not certify overwrite/rollback/durability/path safety.')
with (OUT/'fixed-path-metadata-B.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
print(json.dumps(dict(status=d['status'],imports=d['imports'],paths=paths)))
