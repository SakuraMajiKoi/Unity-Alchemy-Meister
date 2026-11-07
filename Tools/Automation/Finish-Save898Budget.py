"""Finish partially recorded898budget using distinct failure occurrence evidence."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save898/BudgetA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=OUT/'complete-probes-A.json';d=json.loads(p.read_text(encoding='utf-8'));ledger=json.loads((ROOT/'Doc/FrameBudgetLedger.json').read_text(encoding='utf-8'));entry=next(e for e in ledger['entries'] if e['title']=='Save898 retained complete private probes')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,test,raw in [('ledger-failure-A.json','898budget failure occurrence collision','ValueError: Conflicting identity for existing occurrence: Tools/Artifacts/Save898/BudgetA/complete-probes-A.json. A hard-budget observation and measurement-coverage gap incorrectly shared one occurrence evidence path. Prior ledger/hard-budget write retained;fix gives each event separate immutable evidence.'),('firstframe-gap-A.json','Save898storyOwnedfirstframe cost coverage',d['scope'])]:
    f=OUT/name
    with f.open('x',encoding='utf-8') as stream:json.dump(dict(raw=raw,measured=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),stream,indent=2)
    h['record_failure'](ROOT,dict(test=test,build='Save898',subsystem='performance' if 'gap' in name else 'workflow',classification='Retained measurement coverage gap' if 'gap' in name else 'Retained ledger tool failure',normalized_signature='storyOwned observedFirst855 costs unexported' if 'gap' in name else 'Distinct failures shared one evidence occurrence',raw_signature=raw,evidence=dict(path=f.relative_to(ROOT).as_posix(),sha256=sha(f))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='RETAINED_EXPORTED_COSTS_WITH_FIRSTFRAME_GAP',ledger=entry['id'],count=d['count'],slow=len(d['slow']),above33=d['above33'],maximumMs=d['maximumMs'],firstFrameCostGap=True,scope=d['scope']),f,indent=2)
print('Finished898partial ledger without rerunning probes or overwriting evidence;firstframe costgap remains unknown.')
