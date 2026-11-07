from pathlib import Path
import json
r=Path.cwd();d=json.loads((r/'Tools/Artifacts/Room689/SourceB/CGMODE.BIN.json').read_text(encoding='utf-8'))
selected=[i for i in d['instructions'] if 0x6DA0<=i['at']<=0x6FF0]
(r/'Tools/Artifacts/Room695/portrait-flow.json').write_text(json.dumps(dict(sourceSha256=d['sha256'],instructions=selected),indent=2),encoding='utf-8')
for i in selected:print(hex(i['at']),hex(i['op']),i['args'])
