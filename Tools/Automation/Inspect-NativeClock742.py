"""Pin only the timer import named by the retained native restart helper."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save742'
m=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))
data=m['IMAGE'].read_bytes();assert hashlib.sha256(data).hexdigest()==m['PIN']
rows=m['Pe'](data).imports();timer=next(row for row in rows if row['iat']=='005743f0')
assert timer['dll'].lower()=='winmm.dll' and timer['symbol']=='timeGetTime'
with (OUT/'native-clock-import-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PASS_FIXED_METADATA_ONLY',imageSha256=m['PIN'],timerImport=timer,scope='Fixed IATidentity for44C8F0restart;not original clock value/epoch/live native execution.'),f,indent=2);f.write('\n')
print(json.dumps(timer))
