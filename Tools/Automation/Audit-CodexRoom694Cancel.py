from pathlib import Path
import json
r=Path.cwd();p=r/'Tools/Artifacts/Room689/SourceB/CGMODE.BIN.json';d=json.loads(p.read_text(encoding='utf-8'))
for i in d['instructions']:
 if 0x54F0<=i['at']<=0x56B0 or 0x5AB0<=i['at']<=0x5C90:print(hex(i['at']),hex(i['op']),i['args'])
