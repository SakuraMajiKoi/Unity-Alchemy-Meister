from pathlib import Path
r=Path.cwd();source=(r/'Tools/Automation/Test-CodexReplay696.py').read_text(encoding='utf-8')
source=source.replace('replayshell','replayentry').replace('REPLAY696_READY','REPLAY698_READY').replace('replay696-events','replay698-events').replace('Replay696 authored','Replay698 authored')
source=source.replace("'--canonical-replay696']","'--canonical-replay696','--canonical-replay-playback698']")
source=source.replace('registered scene sources refused','first registered entry allowed only through698 capability; ordinary registered source admission still refused')
exec(compile(source,str(Path(__file__)),'exec'))
