"""Retain source baseline and the failed guessed-path lookup before edits."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save773'
OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):
    (OUT/('before-'+name)).write_bytes((ROOT/'Doc'/name).read_bytes())
paths=['Ported Game/Assets/Scripts/Sys4Vm.NativeSaveCandidate712.cs','Ported Game/Assets/Scripts/Sys4TimerState.cs','Tools/Probes/CombatBoundaryProbe/Program.cs']
for name in paths:
    p=ROOT/name;q=OUT/'Before'/name;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
raw='rg: Ported Game/Assets/Scripts/Sys4Vm.NativeSaveCallback717.cs: The system cannot find the file specified. (os error 2)\nrg: Ported Game/Assets/Scripts/Sys4Vm.NativeLoadInitialization718.cs: The system cannot find the file specified. (os error 2)\nrg: Ported Game/Assets/Scripts/Sys4Vm.NativeSaveCandidate729.cs: The system cannot find the file specified. (os error 2)'
p=OUT/'failed-path-lookup-A.json';p.write_text(json.dumps(dict(status='FAIL',exit=1,raw=raw,correction='Discover with rg --files; actual Transitions717,Initialization718,Candidate712. No failed path retried.'),indent=2)+'\n',encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save773 source path lookup',build='none',subsystem='workflow',classification='Guessed filenames failed',normalized_signature='Save773 guessed native-save partial paths absent',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('773baseline and failed lookup retained; no runtime change yet.')
