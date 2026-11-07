"""Reuse admitted historical/full-function native evidence before collection."""
from pathlib import Path
import json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save863'
addresses=['00417d40','00411a40','004803d0','0047c860','0047dac0']
result=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports780.py'))['find'](addresses)
with (OUT/'native-lookup-A.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps({k:[dict(path=p.get('path'),address=p.get('address'),sha256=p.get('sha256')) for p in v] for k,v in result['addresses'].items()}))
