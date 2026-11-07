"""Retain a Windows literal wildcard lookup failure without retrying it."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Tools/Artifacts/Save759/wildcard-search-failure.json';raw='A read-only rg query passed Tools/Automation/Prepare-Save710*.py as a literal Windows path and failed os123. Corrected to directory Tools/Automation plus -g Prepare-Save710*.py. No source/data/native/runtime mutation;no unchangedretry.'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save759 literal wildcard search',build='759tooling',subsystem='workflow',classification='Avoidable Windows wildcard path error',normalized_signature='rg literal Prepare-Save710 wildcard os123',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r);print('Recorded literal wildcard query;corrected directory/glob search.')
