"""695 diagnostic adapter; exact-player ownership/pins/capture checks reused unchanged."""
from pathlib import Path
import sys
r=Path.cwd();assert sys.argv[3] in ('gallerynavigation','title')
source=(r/'Tools/Automation/Test-CodexRoom694.py').read_text(encoding='utf-8')
source=source.replace("'galleryviewer'","'gallerynavigation'").replace('GALLERY694_READY','GALLERY695_READY').replace('gallery694-events','gallery695-events').replace('Gallery694 authored','Gallery695 authored')
source=source.replace('Gallery694 background-only first choice wait/right cancel and unaffected Music/Return/Title; Gallery/Replay cold-refused','Gallery695 native page/category wrap and pan clamp/next/cancel; Replay cold-refused')
exec(compile(source,str(Path(__file__)), 'exec'))
