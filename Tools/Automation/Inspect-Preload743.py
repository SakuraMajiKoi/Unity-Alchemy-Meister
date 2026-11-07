"""Pinned, bounded numeric-only SAVE helper inspection; exclusive evidence output."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save743'
OUT.mkdir(exist_ok=False)
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
check=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(check.read_text())
assert d['document_version']==37
create(OUT/'checklist-before.json',d)
d.update(document_version=38,session='20261026-743',session_status='Bounded pre-load callback/helper effect audit;79 inherited outstanding;native load/adoption guards retained.')
check.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
p=ROOT/'Tools/Artifacts/Save709/PolicyH/SAVE.BIN.numeric.json'
data=json.loads(p.read_text())
assert data['sha256']=='95c355ac9038558629ea6d3947c956c88166a488f7742c6f83d6f009e3cf0a06'
rows=[x for x in data['instructions'] if 31796<=x['at']<=32556]
result=dict(sourceSha256=data['sha256'],exportSha256=hashlib.sha256(p.read_bytes()).hexdigest(),region=[31796,32556],rows=rows,scope='Numeric metadata only;region boundary is not a function boundary or reachability certificate.')
create(OUT/'preload-helper-A.json',result)
print(json.dumps(rows))
