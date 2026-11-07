"""Retain source-review cleanup defect before testing; scoped shared return retirement."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save816';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save815.py').read_text().replace('Save815/','Save816/').replace('Save815 ','Save816 ').replace('BUILT815','BUILT816').replace('frozen815','frozen816')
    with (ROOT/f'Tools/Automation/{name}-Save816.py').open('x') as f:f.write(s)
raw='815primary source review before execution:DisposeNativeContextRecord clears only callback bank/block word;RestoreExternalCaller would leave returned saved source in _nativeContexts, and TryActivateNativeContext would accept it later.815binary built only,never executed/accepted.816marks restored-source caller frames explicitly and retires the sequential saved child via the same logical removal used by791ordinary auxiliary returns;host slot37 and other ordinary profiles remain unchanged. Current saved local owner diagnostic follows restored parent. Native418360 parent+1 cleanup/716proofs reused;broader legacy context lifecycle remains V08 unclosed.'
p=OUT/'return-retirement-review-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_PRETEST_SOURCE_REVIEW_DEFECT',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save815 restored caller return retirement review',build='815BUILT_ONLY',subsystem='native-save-load',classification='Primary source review defect;corrected before test',normalized_signature='815-returned-saved-child-context-stale',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared816 scoped saved-child retirement;815built-only review failure retained.')
