"""Bounded numeric second question: timed callback body and called helper."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save742'
p=ROOT/'Tools/Artifacts/Save709/PolicyH/SAVE.BIN.numeric.json';d=json.loads(p.read_text())
assert d['sha256']=='95c355ac9038558629ea6d3947c956c88166a488f7742c6f83d6f009e3cf0a06'
regions=[(0x3c+7934*4,0x3c+7934*4+100),(33096,33225)]
rows=[x for x in d['instructions'] if any(first<=x['at']<=last for first,last in regions)]
with (OUT/'preload-callbacks-B.json').open('x',encoding='utf-8') as f:
    json.dump(dict(sourceSha256=d['sha256'],numericExportSha256=hashlib.sha256(p.read_bytes()).hexdigest(),regions=regions,rows=rows,scope='Numeric-only bounded callback/helper neighborhoods,not full reachability or semantic closure.'),f,indent=2);f.write('\n')
print(json.dumps(rows))
