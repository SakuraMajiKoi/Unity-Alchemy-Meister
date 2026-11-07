"""Keep the second distinct source lookup failure, without retrying it."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Tools/Artifacts/Save757/source-lookup2-failure.json'
raw='A subsequent mixed read attempted unverified Sys4NativeSaveCandidate729.cs and failed. No file was created or modified;no unchangedretry. Discover *729* filenames before reading. Retained separately from the record-graph lookup;no native/runtime test failure.'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save757 source lookup2',build='757tooling',subsystem='workflow',classification='Avoidable guessed source filename',normalized_signature='Candidate729 source filename was not discovered first',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r);print('Recorded second distinct source lookup;no retry.')
