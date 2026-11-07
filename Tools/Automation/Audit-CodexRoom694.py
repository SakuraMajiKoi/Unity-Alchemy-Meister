"""Bounded numeric control audit; already-redacted source, no asset payloads."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room694';a.mkdir(exist_ok=True)
p=r/'Tools/Artifacts/Room689/SourceB/CGMODE.BIN.json'
d=json.loads(p.read_text(encoding='utf-8'))
selected=[i for i in d['instructions'] if (0x940<=i['at']<=0xB00 or 0x4400<=i['at']<=0x4CA0 or 0x73B0<=i['at']<=0x7480)]
o=dict(source=str(p.relative_to(r)),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),instructions=selected)
(a/'control-audit.json').write_text(json.dumps(o,indent=2),encoding='utf-8')
for i in selected:print(hex(i['at']),hex(i['op']),i['args'])
