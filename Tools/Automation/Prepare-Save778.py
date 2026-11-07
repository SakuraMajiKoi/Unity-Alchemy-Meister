"""Freeze pre-edit sources and checklist before bounded Data publication work."""
from pathlib import Path
import shutil,json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save778';OUT.mkdir(exist_ok=False)
paths=['Doc/SaveLoadChecklist.json','Doc/SaveLoadRestorationGraph.json']+['Ported Game/Assets/Scripts/'+n for n in ('ISys4RecordedHostClock.cs','Sys4TimerState.cs','WorkspaceHostClockJournal.cs','Sys4Vm.NativeDataClock773.cs')]+['Tools/Probes/CombatBoundaryProbe/Program.cs']
pins=[]
for rel in paths:
    p=ROOT/rel;q=OUT/'Before'/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q);pins.append(dict(path=rel,sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
with (OUT/'before-pins.json').open('x') as f:json.dump(pins,f,indent=2)
print('PREPARED778')
