"""Carry the immutable validated runtime package across the Unity setup-method boundary."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save818';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save817.py').read_text().replace('Save817/','Save818/').replace('Save817 ','Save818 ').replace('BUILT817','BUILT818').replace('frozen817','frozen818')
    with (ROOT/f'Tools/Automation/{name}-Save818.py').open('x') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save814.py').read_text().replace('Save814','Save818').replace('CodexLoad814','CodexLoad818').replace('814UnityA','818UnityA')
with (ROOT/'Tools/Automation/Ledger-Save818.py').open('x') as f:f.write(s)
raw="Unity817compiler CS0103 at Sys4CanonicalFieldDevelopment.cs(550,109):runtimeFiles817 was local to Prepare,while its consumer is in PrepareOwned. Headless817 excludes that UNITY-only path and passed scoped components;not Unity acceptance.818passes the same validated immutable package as an explicit PrepareOwned parameter. Complete817Editor/frozen-source/execution logs retained;no player/test launched after failed build. Runtime movie/caller/Sound logic unchanged."
p=OUT/'unity-scope-correction-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_UNITY_COMPILE_CORRECTION',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save817 Unity runtime-package scope',build='failedCodexLoad817A',subsystem='native-save-load',classification='UNITY-only CS0103;no stale player executed',normalized_signature='817-runtimeFiles817-PrepareOwned-scope',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared818 explicit Unity package parameter;817compile failure retained,no failed-build player run.')
