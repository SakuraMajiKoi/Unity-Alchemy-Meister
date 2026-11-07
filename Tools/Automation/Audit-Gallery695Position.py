from pathlib import Path
import json
r=Path.cwd();p=r/'Tools/Artifacts/Room689/SourceB/CGMODE.BIN.json';d=json.loads(p.read_text(encoding='utf-8'));ins=d['instructions'];selected=set()
for n,i in enumerate(ins):
 if (0x2800<=i['at']<=0x3300 and any(a['type']==3 and a['value'] in (0x100F9E,0x101B56) for a in i['args'])) or (0x7510<=i['at']<=0x75AC):
  selected.update(range(max(0,n-2),min(len(ins),n+4)))
out=dict(sourceSha256=d['sha256'],instructions=[ins[n] for n in sorted(selected)],scope='Matched redacted numeric operands only; position/page lookup, no asset payload or text.')
(r/'Tools/Artifacts/Room695/thumbnail-position-source.json').write_text(json.dumps(out,indent=2),encoding='utf-8')
for i in out['instructions']:print(hex(i['at']),hex(i['op']),i['args'])
