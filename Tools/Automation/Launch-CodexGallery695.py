"""Exact verified Gallery695 corrected namespace preparation and normal local input."""
from pathlib import Path
import json,hashlib
r=Path(__file__).resolve().parents[2]
helper=r/'Tools/Automation/Launch-CodexRoom694.py'
admission=json.loads((r/'Tools/Artifacts/Room695/adopted-room.json').read_text(encoding='utf-8'))
pin=next(p for p in admission['pins'] if p['path']=='Tools/Automation/Launch-CodexRoom694.py')
assert hashlib.sha256(helper.read_bytes()).hexdigest()==pin['sha256'],'Inherited launcher identity changed'
source=helper.read_text(encoding='utf-8')
source=source.replace('Room694','Room695').replace('694','695').replace("('titleRun','viewerRun')","('titleRun','navigationRun','musicRun','appendixRun')")
exec(compile(source,str(Path(__file__)), 'exec'))
