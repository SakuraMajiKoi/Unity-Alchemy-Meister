"""Freeze the raw journal/host baseline before linearizing observations."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save775';OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):(OUT/('before-'+name)).write_bytes((ROOT/'Doc'/name).read_bytes())
for rel in ('Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs','Ported Game/Assets/Scripts/Sys4NativeTimingHost.cs','Tools/Probes/CombatBoundaryProbe/Program.cs'):
    p=ROOT/rel;q=OUT/'Before'/rel;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
print('775raw journal/host baseline retained;no runtime edits yet.')
