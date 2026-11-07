"""Guarded agent routes only. User-only mode is never launched by this runner."""
from pathlib import Path
import sys
r=Path.cwd();mode=sys.argv[3];assert mode in ('replayrepeat','gallerynavigation','music','appendixtour','title')
source=(r/'Tools/Automation/Test-CodexRoom694.py').read_text(encoding='utf-8')
source=source.replace("'galleryviewer'","'replayrepeat'").replace('GALLERY694_READY','REPLAY699_READY').replace('gallery694-events','replay699-events').replace('Gallery694 authored right cancel clean ROOM return PASS','Replay699 two visits held skip/release/Confirm clean ROOM return PASS')
source=source.replace("'--canonical-gallery693']","'--canonical-gallery693','--canonical-replay696','--canonical-replay-playback698']")
if mode=='gallerynavigation':
 source=source.replace("'gallery'","'gallerynavigation'").replace('GALLERY693_READY','GALLERY695_READY').replace('gallery693-events','gallery695-events').replace('Gallery693 authored','Gallery695 authored')
source=source.replace("startup=subprocess.STARTUPINFO()","assert '--user-room-presentation700' not in cmd, 'Agents require collection quarantine'\nstartup=subprocess.STARTUPINFO()")
exec(compile(source,str(Path(__file__)),'exec'))
