"""Admit known scalar bit operations and retain rejected lookup paths."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save803';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save802.py').read_text().replace('Save802/','Save803/').replace('Save802 ','Save803 ').replace('BUILT802','BUILT803').replace('frozen802','frozen803')
    with (ROOT/f'Tools/Automation/{name}-Save803.py').open('x') as f:f.write(s)
raw='Read-only searches guessed two nonexistent716 source filenames and Doc/OpenMaidEngine root. Rejected with missing-path diagnostics;no data/writes/test effects. Actual Sys4Vm.NativeSaveSources716.cs and Text-Handler-and-Text-Draw-References/OpenMaidEngine/OpenMaidEngine-develop discovered using rg paths and consulted. No repeated unchanged failing execution.'
p=OUT/'lookup-failures-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_LOOKUP_FAILURES',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save802 source/dependency lookup',build='source802',subsystem='native-save-load',classification='Read-only guessed-path failures',normalized_signature='802-716-and-OpenMaid-path-lookup',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared803 known scalar bit operations;lookup failures retained.')
