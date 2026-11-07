"""Verified canonical Replay shell; registered-scene entry remains refused."""
from pathlib import Path
import json,hashlib
r=Path(__file__).resolve().parents[2];helper=r/'Tools/Automation/Launch-CodexRoom694.py'
admission=json.loads((r/'Tools/Artifacts/Room696/adopted-room.json').read_text(encoding='utf-8'));pin=next(p for p in admission['pins'] if p['path']=='Tools/Automation/Launch-CodexRoom694.py')
assert hashlib.sha256(helper.read_bytes()).hexdigest()==pin['sha256'],'Inherited launcher identity changed'
source=helper.read_text(encoding='utf-8').replace('Room694','Room696').replace('694','696').replace("('titleRun','viewerRun')","('titleRun','replayRun','galleryRun','musicRun','appendixRun')")
source=source.replace("'--canonical-gallery693'))","'--canonical-gallery693','--canonical-replay696'))")
source=source.replace('Gallery native viewer/next entry/cancel with protected sources black; Replay refused.','Gallery plus Replay shell/source-excluded black previews/cancel; registered scene playback refused.')
source=source.replace('Room development player launched. Gallery thumbnails and full images remain black. Select a thumbnail, Confirm advances, right click returns to thumbnails, then Room. Replay remains refused.','Room development player launched. Replay (second button) opens with black previews and right click returns to Room. Entry playback is still refused; test the menu and return only. Gallery/Music/Appendix remain available.')
exec(compile(source,str(Path(__file__)), 'exec'))
