from pathlib import Path
import json
r=Path.cwd();d=json.loads((r/'Tools/Artifacts/Room689/SourceB/CGMODE.BIN.json').read_text(encoding='utf-8'));ins=d['instructions'];selected=set()
for n,i in enumerate(ins):
 if any((a['type']==3 and a['value']==0x2D3018) or (a['type']==9 and a['value']==200668) for a in i['args']):selected.update(range(max(0,n-3),min(len(ins),n+4)))
out=[ins[n] for n in sorted(selected)]
(r/'Tools/Artifacts/Room695/actor-rows-source.json').write_text(json.dumps(dict(sourceSha256=d['sha256'],instructions=out),indent=2),encoding='utf-8')
for i in out:print(hex(i['at']),hex(i['op']),i['args'])
