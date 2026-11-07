"""Retain fail-closed path probe refusal; permit observed dollar in fixed formats."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761'
source=ROOT/'Tools/Automation/Inspect-Save761Paths.py';raw=source.read_text();old="b'%s._\\\\/'";assert old in raw
p=ROOT/'Tools/Automation/Inspect-Save761PathsB.py'
with p.open('x',encoding='utf-8') as f:f.write(raw.replace(old,"b'%s._\\\\/$'").replace('fixed-path-metadata-A.json','fixed-path-metadata-B.json'))
error='Traceback (most recent call last):\n  File "'+str(source)+'", line 11, in <module>\n    assert raw.startswith(b\'%s\') and all(chr(b).isalnum() or b in b\'%s._\\\\/\' for b in raw)\n           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^\nAssertionError\n'
d=dict(status='RETAINED_FAIL_CLOSED_REFUSAL',sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest(),raw=error,
    correction='Metadata-only classifier found byte36 in two known fixed path formats;original A did not expose text. B explicitly permits dollar alongside original ASCII path characters. No unchanged retry or native/file API operation. Original A source retained.')
p=OUT/'path-classifier-refusal-A.json'
with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
print(h['record_failure'](ROOT,dict(test='Save761 fixed path classifier',build='761tooling',subsystem='research-metadata',classification='Overrestrictive path-format allowlist',normalized_signature='Fixed path dollar byte refused',raw_signature=error,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r));h['save'](ROOT,'Doc/WorkflowFailures.json',r)
