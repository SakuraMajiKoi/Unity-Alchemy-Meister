"""Prepare793 call-return oracle correction and observed catalog/config continuation."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save793';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save792.py').read_text().replace('Save792/','Save793/').replace('Save792 ','Save793 ').replace('BUILT792','BUILT793').replace('frozen792','frozen793')
    with (ROOT/f'Tools/Automation/{name}-Save793.py').open('x') as f:f.write(s)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
raw='792calls fixture hardcoded current auxiliary identity to first prepared source. Runtime advanced through INITCONFIG return into CHECKCONFIG2DE@60, invalidating that entry-only assumption. Frozen792source/binary/failure/fulllogs retained.793checks active source against actual prepared identities/current depth and explicit return count, without changing runtime outcomes to match stale assertion. Native source/return correctness still has separate proof limits.'
p=OUT/'oracle-correction-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_TEST_ORACLE_FAILURE',raw=raw),f,indent=2)
h['record_failure'](ROOT,dict(test='Save792 auxiliary identity assertion',build='frozen792A',subsystem='native-save-load',classification='Test entry-only assumption invalid after intended advancement',normalized_signature='792-current-source-not-always-first-auxiliary',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared793 exact correction/catalog/shared configuration tests;792failure retained.')

