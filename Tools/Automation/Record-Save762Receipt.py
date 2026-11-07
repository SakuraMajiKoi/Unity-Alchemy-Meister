"""Retain an unnecessary optional receipt read without repeating it."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save762';p=OUT/'premature-receipt-read.json'
d=dict(status='RETAINED_WORKFLOW_FAILURE',command='Get-Content Tools/Artifacts/Save762/exchange-receipts-A.json -ErrorAction SilentlyContinue',
    exit=1,raw='No error text was emitted because the optional read used SilentlyContinue. The receipt had not been created/published yet. Earlier successful output in the combined command is retained in the tool record.',
    correction='No unchanged retry;publish after sealing,then read known receipt only. Use path existence/discovery for optional metadata. This was a read,not a failed or partial publication;no coordination record changed.')
with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
print(h['record_failure'](ROOT,dict(test='Save762 premature receipt read',build='762tooling',subsystem='workflow-discovery',classification='Optional metadata read before publication',normalized_signature='Save762 exchange receipt missing beforepublication',raw_signature=d['raw'],evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r));h['save'](ROOT,'Doc/WorkflowFailures.json',r)
