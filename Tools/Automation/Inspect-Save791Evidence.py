"""Reuse native791 call/return/local evidence; no new collection."""
from pathlib import Path
import json,runpy,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save791';OUT.mkdir(exist_ok=False)
result=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports780.py'))['find'](['00419f90','0040e6b0','00418360'])
p=OUT/'native-reuse-A.json'
with p.open('x') as f:json.dump(result,f,indent=2)
for address,rows in result['addresses'].items():print(address,json.dumps(rows[:2]))

