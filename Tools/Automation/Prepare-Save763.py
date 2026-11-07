"""Retain763 baseline and the one failed guessed-path read, without altering evidence."""
from pathlib import Path
import json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save763';OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):
    shutil.copyfile(ROOT/'Doc'/name,OUT/('before-'+name))
p=OUT/'failed-path-read-A.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',command='Get-Content Tools/Probes/CombatBoundaryProbe/Sys4NativeSaveSlot710Tests.cs -TotalCount 30',diagnostic='Cannot find path Tools/Probes/CombatBoundaryProbe/Sys4NativeSaveSlot710Tests.cs because it does not exist.',correction='Discover with rg --files first; actual reusable NativeCandidate712Tests.cs read. No retry of missing path.'),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save763 source discovery',build='none',subsystem='workflow',classification='Guessed nonexistent probe source path',normalized_signature='763guessed Sys4NativeSaveSlot710Tests.cs missing',raw_signature='Cannot find path Tools/Probes/CombatBoundaryProbe/Sys4NativeSaveSlot710Tests.cs because it does not exist.',evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=h['sha'](ROOT,p.relative_to(ROOT).as_posix()))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('763baseline retained; failed path read recorded; no native/runtime state changed.')
