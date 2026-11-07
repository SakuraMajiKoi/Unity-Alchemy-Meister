"""Admit actual saved-source BF through the existing private canonical BGM owner."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save810';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save809.py').read_text().replace('Save809/','Save810/').replace('Save809 ','Save810 ').replace('BUILT809','BUILT810').replace('frozen809','frozen810')
    with (ROOT/f'Tools/Automation/{name}-Save810.py').open('x') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save796.py').read_text().replace('Save796','Save810').replace('CodexLoad796','CodexLoad810').replace('796UnityA','810UnityA')
with (ROOT/'Tools/Automation/Ledger-Save810.py').open('x') as f:f.write(s)
raw='Read-only lookup guessed Sys4NativeSaveMusic724.cs and Sys4Vm.NativeSaveAudio724.cs. Both rejected missing paths;no writes/test/native effects. Actual existing Sys4AudioState.cs, Sys4Vm.NativeRestoreMusic784.cs and Sys4Vm.cs canonical audio service consulted. No offsets/data inferred from absent files.'
p=OUT/'lookup-failures-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_LOOKUP_FAILURES',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save810 music source lookup',build='source810',subsystem='native-save-load',classification='Read-only guessed-path failures',normalized_signature='810-music724-path-lookups',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared810 actual BF/private canonical BGM continuation;source lookup failures retained.')
