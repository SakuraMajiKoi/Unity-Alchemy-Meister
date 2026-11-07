"""Execute only actually reached source AE through713/717 and owned Data completion."""
from pathlib import Path
import json,hashlib,runpy,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save806';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save804.py').read_text().replace('Save804/','Save806/').replace('Save804 ','Save806 ').replace('BUILT804','BUILT806').replace('frozen804','frozen806')
    with (ROOT/f'Tools/Automation/{name}-Save806.py').open('x') as f:f.write(s)
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreMarkers806.cs.meta'
with p.open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
raw='Read-only query guessed nonexistent Sys4Vm.NativeSaveValueAliases714.cs;actual StageNativeSaveValueAliases714 is in Sys4Vm.NativeSaveFrames714.cs discovered via rg. Rejected before data/writes. No failing test repeated.'
p=OUT/'lookup-failure-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_LOOKUP_FAILURE',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save806 native value alias lookup',build='source806',subsystem='native-save-load',classification='Read-only guessed-path failure',normalized_signature='806-value-alias-filename',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared806 actual AE/source sequence;budget1M is a diagnostic bound,not native timing or a frame.')
