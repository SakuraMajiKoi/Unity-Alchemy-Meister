"""Replay shell load-site inventory from matched redacted numeric metadata only."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room695';a.mkdir(exist_ok=True)
p=r/'Tools/Artifacts/Room689/SourceB/HMODE.BIN.json';d=json.loads(p.read_text(encoding='utf-8'));ins=d['instructions']
loads=[i for i in ins if i['op']==0x1F9]
sites=[dict(load=i,context=[j for j in ins if i['at']-150<=j['at']<=i['at']+110]) for i in loads]
waits=[i for i in ins if i['op']==0xC8]
out=dict(status='PASS_METADATA_INVENTORY_ONLY',source=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),sites=sites,waits=waits,scope='Already-redacted numeric script; no scene/Room strings, image payloads, runtime entry, native parity or collection acceptance.')
(a/'replay-load-sites.json').write_text(json.dumps(out,indent=2),encoding='utf-8')
for s in sites:
 print('LOAD',hex(s['load']['at']))
 for i in s['context']:print(hex(i['at']),hex(i['op']),i['args'])
print('WAITS',waits)
