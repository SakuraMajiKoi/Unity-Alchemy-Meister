"""Construct the completed saved caller graph; no ordinary execution permission."""
from pathlib import Path
import hashlib,json,runpy,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save815';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save814.py').read_text().replace('Save814/','Save815/').replace('Save814 ','Save815 ').replace('BUILT814','BUILT815').replace('frozen814','frozen815')
    with (ROOT/f'Tools/Automation/{name}-Save815.py').open('x') as f:f.write(s)
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreCallers815.cs.meta'
with p.open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
raw='Tool bookkeeping polled already-consumed exec session97154;write_stdin returned Unknown process id97154. Earlier completion had already verified ProjectProgress unchanged. No process control, test rerun, data/write or source effects;no process remained to poll.'
p=OUT/'completed-session-poll-failure-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_TOOL_BOOKKEEPING_FAILURE',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save815 completed process polling',build='source815',subsystem='tooling',classification='Already-consumed exec session;no process effects',normalized_signature='815-poll-completed97154',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared815 saved caller graph and direct return-service probe;ordinary frames/adoption remain blocked.')
