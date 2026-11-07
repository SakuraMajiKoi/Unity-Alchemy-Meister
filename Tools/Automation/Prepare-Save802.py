"""Freeze the selected native append-callback integration and retain lookup failure."""
from pathlib import Path
import json,hashlib,runpy,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save802';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save801.py').read_text().replace('Save801/','Save802/').replace('Save801 ','Save802 ').replace('BUILT801','BUILT802').replace('frozen801','frozen802')
    with (ROOT/f'Tools/Automation/{name}-Save802.py').open('x') as f:f.write(s)
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreAppend802.cs.meta'
with p.open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
raw='Read-only lookup guessed Sys4Vm.NativeRestorePreload797.cs (singular); actual discovered file is Sys4Vm.NativeRestorePreloads797.cs. PowerShell rejected nonexistent path; no writes or test execution. Subsequent lookup uses rg --files and actual returned name.'
p=OUT/'lookup-failure-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_LOOKUP_FAILURE',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save802 source lookup',build='source802',subsystem='native-save-load',classification='Read-only guessed-path failure',normalized_signature='802-singular-preload-filename',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared802 append source/host return integration; source lookup failure retained.')
