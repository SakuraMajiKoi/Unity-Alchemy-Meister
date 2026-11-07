from pathlib import Path
r=Path.cwd();source=(r/'Tools/Automation/Test-CodexReplay696.py').read_text(encoding='utf-8')
source=source.replace('replayshell','replaynavigation').replace('REPLAY696_READY','REPLAY697_READY').replace('replay696-events','replay697-events').replace('Replay696 authored','Replay697 authored')
exec(compile(source,str(Path(__file__)),'exec'))
