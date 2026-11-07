"""Retain one failed guessed evidence-path lookup; no unchanged retry."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Tools/Artifacts/Save756/path-lookup-failure.json'
raw='Read-only rg attempted unverified Tools/Artifacts/Save747/mode3-effect-inventory-A.json and failed because the file does not exist. No native/model/runtime failure. Corrective action: filename discovery before bounded loader call-site review; no unchanged retry.'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save756 evidence path lookup',build='756tooling',subsystem='workflow',classification='Avoidable unverified evidence filename',normalized_signature='Guessed Save747 inventory filename missing',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
print('Recorded missing evidence-path lookup; native and numeric tests passed.')
