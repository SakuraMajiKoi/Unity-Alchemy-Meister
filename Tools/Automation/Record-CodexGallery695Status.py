from pathlib import Path
r=Path.cwd();source=(r/'Tools/Automation/Record-CodexRoom694Status.py').read_text(encoding='utf-8')
source=source.replace('694','695').replace('CodexRoom695Player','CodexGallery695Player')
exec(compile(source,str(Path(__file__)), 'exec'))
