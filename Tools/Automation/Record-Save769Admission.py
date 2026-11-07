"""Pin safety admission and retain a failed optional source-path read."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/9e1aec8d73714e4e9c56bb983e1a0500/result.json';d=json.loads(p.read_text());assert d['status']=='PASS' and d['tests']==20 and d['failures']==0 and d['errors']==0
with (OUT/'safety-admission-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS',tests=20,path=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=d['scope']),f,indent=2)
assert not (ROOT/'Tools/Automation/Publish-Save766.py').exists()
raw='Optional Get-Content Tools/Automation/Publish-Save766.py -ErrorAction SilentlyContinue failed because that guessed path does not exist; no content emitted, no retry or publication. Use discovered existing publication sources only.'
p=OUT/'missing-publisher-path-failure.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save769 missing optional publisher source',build=None,subsystem='workflow',classification='Retained tooling failure',normalized_signature='Guessed milestone publisher filename',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Pinned20safetychecks/zero failures;fixed native batch admitted,optional failed read retained.')
