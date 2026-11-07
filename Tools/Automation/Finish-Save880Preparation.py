"""Finish failed bookkeeping without re-running or overwriting880preparation."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save880'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'lookup-failures-A.json'
h['record_failure'](ROOT,dict(test='879callback diagnostic lookups',build='879',subsystem='workflow',classification='Retained failed lookups',normalized_signature='Early callback stop omitted terminal artifact;second invalid literal rg glob',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r)
raw='''Traceback (most recent call last):
  File "Tools/Automation/Prepare-Save880.py", line 15, in <module>
    for f in failures:h['record_failure'](ROOT,dict(test='879callback diagnostic lookup',build='879',subsystem='workflow',classification='Retained failed lookup',normalized_signature=f['raw'],raw_signature=json.dumps(f),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r)
  File "Tools/Automation/Workflow-Hygiene.py", line 131, in record_failure
    raise ValueError('Conflicting identity for existing occurrence: ' + ref['path'])
ValueError: Conflicting identity for existing occurrence: Tools/Artifacts/Save880/lookup-failures-A.json
'''
p=OUT/'preparation-failure-A.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,pathPresentation='Absolute workspace prefix normalized only; all diagnostic lines retained.',cause='Two different events used the same evidence occurrence hash;registry enforces one owner per immutable occurrence. Failed before registry save. Build/Verify scripts had already been created.',correction='Register combined lookup evidence once,then separate preparation failure. No retry or overwrite. Build880started from the already-created script while bookkeeping was incomplete;source/test intent was already written.'),f,indent=2)
h['record_failure'](ROOT,dict(test='880preparation bookkeeping',build='880',subsystem='workflow',classification='Retained occurrence identity conflict',normalized_signature='Conflicting identity for existing occurrence',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r)
h['save'](ROOT,'Doc/WorkflowFailures.json',r)
log=Path('C:/Users/patri/.codex/sessions/2026/11/04/rollout-2026-11-04T15-21-27-01a1a6ef-abbc-79c1-9eb6-424732505ba2.jsonl')
contexts=[];usage=[]
for n,line in enumerate(log.read_text(encoding='utf-8').splitlines(),1):
    record=json.loads(line);payload=record.get('payload',{})
    if record.get('type')=='turn_context':contexts.append(dict(line=n,model=payload.get('model'),effort=payload.get('effort')))
    if record.get('type')=='event_msg' and payload.get('type')=='token_count' and payload.get('info'):usage.append(dict(line=n,total=payload['info'].get('total_token_usage'),last=payload['info'].get('last_token_usage')))
assert contexts and all(c['model']=='gpt-6-luna' and c['effort'] in ('low','medium') for c in contexts)
with (OUT/'delegation-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(task='/root/luna880_callback_contract',requestedModel='gpt-6-luna',requestedEffort='low',contextInheritance='none',recordedAssignment=contexts,usage=usage[-1] if usage else None,source=str(log),scope='Resolved rollout assignment only;not physical backend/cost/savings attestation.',review='Read-only local opcode137absence confirmed;nativecontract not found by child. Primary independently verifies actual stop and existing native evidence;no finding promotes a pass.'),f,indent=2)
print(json.dumps(dict(status='BOOKKEEPING_COMPLETED',observed=contexts,usage=usage[-1] if usage else None)))
