"""Retain877test compile failure and freeze the definite-assignment correction."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save878';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert 'CS0165' in read(ROOT/'Tools/Artifacts/Save877/HeadlessA/failure.json')['raw']
with (OUT/'compiler-correction-A.json').open('x',encoding='utf-8') as f:json.dump(dict(cause='877physical test declared outkey only behind a short-circuit &&,then serialized it. Compiler could not infer Check throws on false.',correction='Separate resourceidentity and packedkey checks;each out call definitely executes. Production877resource transaction unchanged. No877test binary executed.',failed=dict(path='Tools/Artifacts/Save877/HeadlessA/failure.json',sha256=sha(ROOT/'Tools/Artifacts/Save877/HeadlessA/failure.json'))),f,indent=2)
for kind in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{kind}-Save877.py').read_text().replace('Save877','Save878').replace('BUILT877','BUILT878').replace('frozen877','frozen878')
    with (ROOT/f'Tools/Automation/{kind}-Save878.py').open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(reason='Firstexecution after test-only definite-assignment correction;production source and selected native resource contract unchanged. Pure row/order/key/lease/fault cases then exact66privatephysicaldescriptor construction. Guard/source/frame/adoption/writer constraints unchanged.',parent=dict(path='Tools/Artifacts/Save877/test-intent-A.json',sha256=sha(ROOT/'Tools/Artifacts/Save877/test-intent-A.json'))),f,indent=2)
print('Prepared878test compile correction;877failure retained;no production change.')
