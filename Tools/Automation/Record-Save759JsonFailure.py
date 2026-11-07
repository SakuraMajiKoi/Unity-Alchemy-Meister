"""Retain missing Unity module assumption; no stale binary is admitted."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save759';dest=OUT/'BeforeBinaryCorrection';dest.mkdir(exist_ok=False)
for rel in ('Ported Game/Assets/Scripts/Sys4NativeStringLifetime759.cs','Ported Game/Assets/Scripts/Sys4NativeStringUnity759.cs','Tools/Probes/CombatBoundaryProbe/NativeStringReference759Tests.cs'):
    p=dest/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/rel,p)
p=OUT/'unity-json-module-failure.json';raw='FreshUnity759A failed CS0103 JsonUtility notavailable in the current project at Sys4NativeStringUnity759.cs lines49/90. HeadlessAindependentreference/affectedregressions passed, but no759Aplayerwasproduced or tested. Correct fixture to bounded binary reference andnumericJSONresultwithoutadding/changingprojectpackages;retainbefore-source andfreshBbuild. Not a license conclusion;no unchangedretry.'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,buildResult='Tools/Artifacts/Frontend576/CodexLoad759A/execution.json'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save759 Unity JSON module build',build='759UnityA',subsystem='verification-fixture',classification='Unavailable JsonUtility module caused compilation failure',normalized_signature='Sys4NativeStringUnity759 CS0103 JsonUtility',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r);print('Retained759Afailedbuild/before-source;no staleplayer test.')
