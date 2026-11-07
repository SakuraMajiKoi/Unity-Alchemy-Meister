"""Retain the incorrect opcode-index lookup;use the documented actual path thereafter."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Tools/Artifacts/Save830/opcode-index-lookup-failure-A.json'
d=dict(status='FAILED_READ_ONLY_LOOKUP',attempted='Doc/OpcodeIndex.md',actual='Doc/Game Systems/OpcodeIndex.md',raw="Get-Content: Cannot find path 'Doc/OpcodeIndex.md' because it does not exist.",cause='Primary omitted documented Game Systems path;no source/evidence mutation or runtime execution. Corrected to named workspace path,not retried unchanged.')
with p.open('x') as f:json.dump(d,f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save830 opcode index lookup',build='source-only',subsystem='workflow',classification='Retained avoidable read-only path lookup failure',normalized_signature=d['raw'],raw_signature=d['raw'],evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
print('Recorded lookup failure;actual path read.')
