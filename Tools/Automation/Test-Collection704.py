from pathlib import Path
import sys
r=Path.cwd();mode=sys.argv[3];assert mode=='replaycatalog704'
source=(r/'Tools/Automation/Test-CodexRoom694.py').read_text(encoding='utf-8')
source=source.replace("'galleryviewer'","'replaycatalog704'").replace('GALLERY694_READY','REPLAY704_READY').replace('gallery694-events','replay704-events').replace('Gallery694 authored right cancel clean ROOM return PASS','Replay704 complete catalog plus first-entry repeat held skip/release/Confirm clean ROOM return PASS')
source=source.replace("'--canonical-gallery693']","'--canonical-gallery693','--canonical-replay696','--canonical-replay-playback698','--canonical-room701-live-clock','--canonical-replay702-prepare']")
if mode=='gallerynavigation':
 source=source.replace("'gallery'","'gallerynavigation'").replace('GALLERY693_READY','GALLERY695_READY').replace('gallery693-events','gallery695-events').replace('Gallery693 authored','Gallery695 authored')
source=source.replace('startup=subprocess.STARTUPINFO()',"assert '--user-room-presentation700' not in cmd and '--canonical-room701-live-clock' in cmd\nstartup=subprocess.STARTUPINFO()")
source=source.replace('600','1200')
source=source.replace('if marker in log:',"if marker in log:\n    assert 'ROOM701_LIVE_CLOCK detached' in log, 'Real clock not detached'")
exec(compile(source,str(Path(__file__)),'exec'))
