from pathlib import Path
import json,hashlib
r=Path(__file__).resolve().parents[2];helper=r/'Tools/Automation/Launch-CodexReplay697.py'
d=json.loads((r/'Tools/Artifacts/Room698/adopted-room.json').read_text(encoding='utf-8'));pin=next(p for p in d['pins'] if p['path']=='Tools/Automation/Launch-CodexReplay697.py');assert hashlib.sha256(helper.read_bytes()).hexdigest()==pin['sha256']
source=helper.read_text(encoding='utf-8').replace('Room697','Room698').replace('CodexReplay697','CodexReplay698').replace("('navigationRun','titleRun')","('entryRun','galleryRun','musicRun','appendixRun','extraRun','titleRun')")
source=source.replace("and '--canonical-replay696' in cmd","and '--canonical-replay696' in cmd and '--canonical-replay-playback698' in cmd")
source=source.replace('exact697 Room Replay navigation','exact698 guarded first Replay entry')
source=source.replace('Replay page/category navigation, black previews/right return. No scene selection; registered playback and shipping persistence disabled.','First Replay entry only: native ID text projection, black publication and suppressed voice until authored return. All other registered entries and shipping persistence refused.')
source=source.replace('Room player ready to launch. In Replay, hover a preview, use Left/Right for pages and wheel for categories; right-click returns. Do not select an entry; playback remains refused.','Room player ready to launch. Only the first Replay entry is supported. Its presentation stays black under quarantine; Confirm advances native messages until authored return. Do not select other entries. Right-click returns from the menu to Room.')
exec(compile(source,str(Path(__file__)),'exec'))
