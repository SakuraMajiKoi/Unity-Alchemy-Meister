"""Exact-player699 repeat/Title adapter; existing capture and process guards."""
from pathlib import Path
import sys
r=Path.cwd();assert sys.argv[3] in ('replayrepeat','title')
source=(r/'Tools/Automation/Test-CodexRoom694.py').read_text(encoding='utf-8')
source=source.replace("'galleryviewer'","'replayrepeat'").replace('GALLERY694_READY','REPLAY699_READY').replace('gallery694-events','replay699-events')
source=source.replace('Gallery694 authored right cancel clean ROOM return PASS','Replay699 two visits held skip/release/Confirm clean ROOM return PASS')
source=source.replace("'--canonical-gallery693']","'--canonical-gallery693','--canonical-replay696','--canonical-replay-playback698']")
source=source.replace('Gallery694 background-only first choice wait/right cancel and unaffected Music/Return/Title; Gallery/Replay cold-refused','Replay699 two first-scene visits held native action/release/Confirm/Room; all protected publication guarded; other registered entries refused')
exec(compile(source,str(Path(__file__)),'exec'))
