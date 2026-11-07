"""Prepare799 authored shared-canvas continuation with corrected retained preloads."""
from pathlib import Path
import runpy,json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save799';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save798.py').read_text().replace('Save798/','Save799/').replace('Save798 ','Save799 ').replace('BUILT798','BUILT799').replace('frozen798','frozen799')
    with (ROOT/f'Tools/Automation/{name}-Save799.py').open('x') as f:f.write(s)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
raw='During798recovery attempted nonexistent Tools/Artifacts/Save796/VerifiedA/preparation733/execution.json with optional Get-Content.796runner did not define that stage; actual verified execution manifest used. No absence or acceptance inference; use discovered runner stage names.'
p=OUT/'lookup-correction-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_LOOKUP_FAILURE',raw=raw),f,indent=2)
h['record_failure'](ROOT,dict(test='Save798 recovery path',build='none',subsystem='native-save-load',classification='Workflow lookup failure',normalized_signature='798-guessed-nonexistent-preparation-stage',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared799 exact shared-canvas/preload continuation;lookup failure retained.')

