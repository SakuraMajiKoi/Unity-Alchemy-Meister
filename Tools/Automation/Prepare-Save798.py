"""Prepare798 guard-first correction; retain reviewed797 source/binary without acceptance."""
from pathlib import Path
import json,runpy,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save798';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save797.py').read_text().replace('Save797/','Save798/').replace('Save797 ','Save798 ').replace('BUILT797','BUILT798').replace('frozen797','frozen798')
    if name=='Verify':s=s.replace("[('preloads797',","[('refusal798','--restore-preload-refusal798'),('preloads797',")
    with (ROOT/f'Tools/Automation/{name}-Save798.py').open('x') as f:f.write(s)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
raw='Luna source review confirmed797 restored06prepared source/locals/cache before native constructor-key/self-debugger guard. Native006 checks before source load. Frozen797source/binary retained as BUILT_ONLY;not executed or accepted.798splits existing canonical preloader admission/consumption, performs progress5 and exactly one native guard check before support VFS/cache/local allocation, then uses shared consumption. New actual-invalid-key component fixture requires unchanged support-source count and terminal candidate refusal.'
p=OUT/'guard-order-review-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_REVIEW_FAILURE',raw=raw),f,indent=2)
h['record_failure'](ROOT,dict(test='Save797 retained preload guard ordering',build='frozen797A source review',subsystem='native-save-load',classification='Native guard ordering corrected before execution acceptance',normalized_signature='797-preload-preparation-before-guard',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared798 guard-first regression and retained797review failure.')

