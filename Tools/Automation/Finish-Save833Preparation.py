"""Resume only the retained partial preparation;unique failure evidence per occurrence."""
from pathlib import Path
import json,hashlib,runpy,ast
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save833'
proof=OUT/'caller-profile-oracle-correction-A.json';assert proof.is_file() and not (OUT/'HeadlessA').exists()
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
with (OUT/'Prepare-Save833-failed-A.py').open('xb') as f:f.write((ROOT/'Tools/Automation/Prepare-Save833.py').read_bytes())
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
cases=[
('caller-profile-oracle','native-save-load','Headless test used actualTitle instruction expectation instead of retained synthetic-caller baseline'),
('dependent-result-lookup','workflow','Get-Content: Cannot find restore-owned832.json after failed verifier'),
('unexported-probe-cost','performance','Owned832 first-frame costs not exported before failed assertion;unknown,not accepted'),
('preparation-hygiene-conflict','workflow','ValueError: Conflicting identity for existing occurrence: Tools/Artifacts/Save833/caller-profile-oracle-correction-A.json;three records attempted against one evidence identity,registry save was not reached'),
('premature-build-launch','workflow',"Python: cannot open Tools/Automation/Build-Save833.py: No such file or directory;primary issued dependent build after failed preparation. No compiler/player ran.")]
for name,subsystem,raw in cases:
    p=OUT/(name+'-failure-A.json')
    with p.open('x') as f:json.dump(dict(status='RETAINED_FAILURE',raw=raw,context=dict(path=proof.relative_to(ROOT).as_posix(),sha256=sha(proof))),f,indent=2);f.write('\n')
    h['record_failure'](ROOT,dict(test='Save833 preparation recovery '+name,build='Save832A/833preparation',subsystem=subsystem,classification='Retained concrete failed-run/harness occurrence;not rerun unchanged',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save832.py').read_text().replace('Save832','Save833').replace('BUILT832','BUILT833').replace('frozen832','frozen833');ast.parse(s)
    with (ROOT/f'Tools/Automation/{name}-Save833.py').open('x') as f:f.write(s)
with (OUT/'intent-A.json').open('x') as f:json.dump(dict(changes='Only focused test oracle/profile and preassert diagnostic export;runtime832unchanged. Fresh833build once then exactsixstages. No Unity832run after failed selected headlessgate.',
    baseline=proof.relative_to(ROOT).as_posix(),tests='Retirement832/owned832/defaultGame831/ordinaryHost/publication/sourceguard exactbinary;actualTitleUnity833 only afterpasses.',
    workflowCorrection='Require each dependent command exit0 before next;each failure occurrence owns a distinct evidence path. PartialPrepare833retained,not rerun unchanged.',
    limits='No normalUnityUpdate/activeTitleadoption/native/fullruntimevalidator/persistence/2s/33ms acceptance.'),f,indent=2);f.write('\n')
print('Finished retained833preparation;five distinct failure occurrences recorded. Build script exists;no build/player claim.')
