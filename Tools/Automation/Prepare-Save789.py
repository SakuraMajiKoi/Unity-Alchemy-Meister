"""Prepare789 image/font continuation; retain788A failed runner and completed regressions."""
from pathlib import Path
import hashlib,json,runpy,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save789';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    old=ROOT/f'Tools/Automation/{name}-Save788.py';s=old.read_text().replace('Save788/','Save789/').replace('Save788 ','Save789 ').replace('BUILT788','BUILT789').replace('frozen788','frozen789')
    if name=='Verify':s=s.replace('--native-load-boundary737','--native-boundary737')
    else:s=s.replace('Partial canonical restore graph/input snapshot/layout initialization','Canonical restore graph/input/layout/image/wait-indicator/font initialization')
    with (ROOT/f'Tools/Automation/{name}-Save789.py').open('x') as f:f.write(s)
for p in (ROOT/'Ported Game/Assets/Scripts').glob('*789.cs'):
    meta=p.with_suffix('.cs.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
raw='Additional788 lookup attempts guessed Sys4NativeSurfaceGeometryRegistry.cs/Sys4NativeSavedRecordGraph723.cs/Sys4Vm.NativeShared762.cs. Subsequent rg --files found Sys4NativeSurfaceGeometry.cs/Sys4NativeSavedRecords723.cs/Sys4Vm.NativeSavedShared762.cs. No implementation assumptions or reference writes resulted; failed reads retained.'
p=OUT/'lookup-correction-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_WORKFLOW_FAILURE',raw=raw),f,indent=2)
h['record_failure'](ROOT,dict(test='Save788 additional path discovery',build='none',subsystem='native-save-load',classification='Workflow lookup failure',normalized_signature='788-additional-guessed-class-filenames',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared789 once-only build/verification; 788 regressions retained.')

