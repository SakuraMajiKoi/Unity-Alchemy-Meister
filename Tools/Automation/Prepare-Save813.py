"""Admit proved same-kind fresh local pointer copies; verify completed source sequence."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save813';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save812.py').read_text().replace('Save812/','Save813/').replace('Save812 ','Save813 ').replace('BUILT812','BUILT813').replace('frozen812','frozen813')
    with (ROOT/f'Tools/Automation/{name}-Save813.py').open('x') as f:f.write(s)
raw='Read-only guessed Sys4CanonicalFieldDevelopment.Title688.cs lookup failed;actual driver/configuration is in Sys4CanonicalFieldDevelopment.cs and discovered DevelopmentFixtures/CanonicalTitleLoad736.cs. No edits or effects from failed query;actual source/input guard paths remain unchanged.'
p=OUT/'lookup-failure-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_LOOKUP_FAILURE',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save813 Title driver lookup',build='source813',subsystem='native-save-load',classification='Read-only guessed-path failure',normalized_signature='813-Title688-driver-filename',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared813 typed pointer copy and all-source marker/cutoff assertions;no adoption or ordinary frame permit.')
