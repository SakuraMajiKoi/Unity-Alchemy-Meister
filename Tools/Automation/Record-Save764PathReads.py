"""Retain two nonexistent build-runner path reads; neither executed a process."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save764';h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,raw in [('Build-CanonicalFieldDevelopment.py','rg: Tools/Automation/Build-CanonicalFieldDevelopment.py: IO error for operation on Tools/Automation/Build-CanonicalFieldDevelopment.py: The system cannot find the file specified. (os error 2)'),('Build-CanonicalFieldDevelopment648.py','Get-Content Tools/Automation/Build-CanonicalFieldDevelopment648.py -ErrorAction SilentlyContinue returnedexit1;error text suppressed by that command,not recoverable.')]:
    p=OUT/(name+'.failed-read.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',raw=raw,correction='rg --files and source-content search found actualBuild-CodexFieldDevelopment646.py;exactknownpathread/launchednormalguarded. No nonexistent-path retry.'),f,indent=2)
    h['record_failure'](ROOT,dict(test='Save764 build runner discovery',build='none',subsystem='workflow',classification='Guessed nonexistent runner path',normalized_signature='764missing '+name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print('Two failed build-path reads retained;actual646runnerdiscovered/used,noneofmissingpaths executed.')
