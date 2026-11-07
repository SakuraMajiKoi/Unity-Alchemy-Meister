from pathlib import Path
import sys
r=Path.cwd();assert sys.argv[3]=='galleryclothing704'
source=(r/'Tools/Automation/Test-CodexRoom700.py').read_text(encoding='utf-8').replace('gallerynavigation','galleryclothing704')
exec(compile(source,str(Path(__file__)),'exec'))
