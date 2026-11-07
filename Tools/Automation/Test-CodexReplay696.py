"""Replay shell exact-player adapter with frozen prior capture/process guards."""
from pathlib import Path
import sys
r=Path.cwd();assert sys.argv[3] in ('replayshell','gallerynavigation','music','appendixtour','title')
mode=sys.argv[3];source=(r/'Tools/Automation/Test-CodexRoom694.py').read_text(encoding='utf-8')
source=source.replace("'galleryviewer'","'replayshell'").replace('GALLERY694_READY','REPLAY696_READY').replace('gallery694-events','replay696-events').replace('Gallery694 authored','Replay696 authored')
source=source.replace("'--canonical-gallery693']","'--canonical-gallery693','--canonical-replay696']")
if mode=='gallerynavigation':
 source=source.replace("'gallery'","'gallerynavigation'").replace('GALLERY693_READY','GALLERY695_READY').replace('gallery693-events','gallery695-events').replace('Gallery693 authored','Gallery695 authored')
source=source.replace('Gallery694 background-only first choice wait/right cancel and unaffected Music/Return/Title; Gallery/Replay cold-refused','Replay696 source-excluded opaque shell/cancel and joined Gallery/Room regressions; registered scene sources refused')
exec(compile(source,str(Path(__file__)), 'exec'))
