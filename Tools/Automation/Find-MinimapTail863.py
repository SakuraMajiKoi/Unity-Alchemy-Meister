"""Look up full-frame preparation/presentation callees without collecting code."""
from pathlib import Path
import json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save863'
addresses=['0047b370','0047d450','00476ef0','00478160','00486d50']
result=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports780.py'))['find'](addresses)
with (OUT/'native-lookup-B.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps({k:[dict(path=p.get('path'),address=p.get('address'),sha256=p.get('sha256')) for p in v] for k,v in result['addresses'].items()}))
