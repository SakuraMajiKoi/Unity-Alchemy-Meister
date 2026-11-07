"""Keep the failed source filename lookup; discover before reading next time."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Tools/Artifacts/Save757/source-lookup-failure.json'
raw='Get-Content attempted unverified Sys4NativeSavedRecordGraph723.cs and failed;class lives under another filename. Other reads succeeded,so mixed shell exit0 didnotmeanallreadsworked. Correctiveaction:rg--files *723* before boundedread;no unchangedretry.'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save757 source lookup',build='757tooling',subsystem='workflow',classification='Avoidable guessed source filename',normalized_signature='Record graph class filename was not discovered first',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r);print('Recorded missing source path;not retried.')
