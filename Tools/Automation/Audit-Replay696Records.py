from pathlib import Path
import json
r=Path.cwd();d=json.loads((r/'Tools/Artifacts/Room689/SourceB/HMODE.BIN.json').read_text(encoding='utf-8'))
print('HMODE effective hash',d['sha256'])
for i in d['instructions']:
 if i['op'] in (0x1FB,0x108) or (0x4DA0<=i['at']<=0x4F10):print(hex(i['at']),hex(i['op']),i['args'])
