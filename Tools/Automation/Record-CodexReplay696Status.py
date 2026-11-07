from pathlib import Path
r=Path.cwd();source=(r/'Tools/Automation/Record-CodexRoom694Status.py').read_text(encoding='utf-8')
source=source.replace('694','696').replace('CodexRoom696Player','CodexReplay696Player')
exec(compile(source,str(Path(__file__)), 'exec'))
