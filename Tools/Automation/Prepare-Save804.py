"""Correct the host-retention oracle without altering runtime implementation."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save804';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save803.py').read_text().replace('Save803/','Save804/').replace('Save803 ','Save804 ').replace('BUILT803','BUILT804').replace('frozen803','frozen804')
    with (ROOT/f'Tools/Automation/{name}-Save804.py').open('x') as f:f.write(s)
raw='803 test used TryReadPreloadedContext for host callback slot37. That accessor requires NativePreloaded, exclusively the opcode006 retained-preload flag; positive host callback slot37 is retained by -10 return but is not an opcode006 preload. Corrected test reads the existing actual source/parent diagnostic accessors. No runtime changes for this correction;803 complete stderr/failure/frozen source retained. No original writes or adoption.'
p=OUT/'oracle-correction-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_ORACLE_CORRECTION',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save803 host callback retained-context oracle',build='803HeadlessA',subsystem='native-save-load',classification='Test accessor contract error;corrected without runtime change',normalized_signature='803-host37-not-opcode006-preload',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared804 host-retention oracle correction;803failure retained.')
