"""Finish only the checklist section after the retained881preparation failure."""
from pathlib import Path
import copy,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save881'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
raw='''Traceback (most recent call last):
  File "Tools/Automation/Prepare-Save881.py", line 32, in <module>
    assert all(p in ids for p in parents)
AssertionError
'''
p=OUT/'preparation-failure-A.json'
if not p.exists():
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,pathPresentation='Absolute workspace prefix normalized only.',cause='Checklist parent validation cached the original ID set and did not include X32 just appended before checking X33. No checklist file was written. Runtime/meta/test scripts and prior failure registration completed.',correction='Add each new ID to the in-memory validation set. Execute only the reviewed corrected checklist suffix;never repeat prior artifact creation.'),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='881checklist parent validation',build='metadata-only',subsystem='workflow',classification='Retained parent-set bookkeeping failure',normalized_signature='Newly appended parent X32 missing from cached validation set',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
q=OUT/'finish-preparation-failure-A.json'
with q.open('x',encoding='utf-8') as f:json.dump(dict(raw='Traceback (most recent call last):\n  File "Tools/Automation/Finish-Save881Preparation.py", line 17, in <module>\n    assert suffix.startswith("d=json.loads((ROOT/\'Doc/SaveLoadChecklist.json\').read_text())") and \'ids.add(ident)\' in suffix\nAssertionError\n',cause='Text suffix extraction matched stopped=json.loads instead of the line beginning d=json.loads. Safety assertion prevented execution/checklist writes.',correction='Require the exact newline-prefixed statement before extracting the reviewed suffix.'),f,indent=2)
h['record_failure'](ROOT,dict(test='881checklist suffix extraction',build='metadata-only',subsystem='workflow',classification='Retained suffix preflight refusal',normalized_signature='Suffix did not start at exact checklist load statement',raw_signature=q.read_text(),evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
source=(ROOT/'Tools/Automation/Prepare-Save881.py').read_text()
suffix='d=json.loads'+source.split('\nd=json.loads',1)[1]
assert suffix.startswith("d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text())") and 'ids.add(ident)' in suffix
exec(compile(suffix,'Prepare-Save881.py:reviewed-checklist-suffix','exec'),dict(ROOT=ROOT,json=json,copy=copy))
