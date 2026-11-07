"""Retain two discovery/orchestration failures without rerunning either command."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save760'
items=[('source-lookup-failure.json','source lookup','Guessed nonexistent source filename',
    'Sys4NativeSaveCandidate712.cs missing',
    "Get-Content: Cannot find path 'D:\\Downloads\\Kamidori Alchemy Meister (Aroduc 1.1 plus tweaks)\\Kamidori Alchemy Meister - Copy\\Ported Game\\Assets\\Scripts\\Sys4NativeSaveCandidate712.cs' because it does not exist.",
    'rg --files discovered Sys4Vm.NativeSaveCandidate712.cs; corrected read succeeded. No unchanged retry.'),
    ('failure-recorder-quoting.json','failure recorder','PowerShell/Python nested quoting error',
     'failure recorder inline Python SyntaxError unclosed brace',
     'File "<string>", line 1\n... d={... ,\'raw\':\\\nSyntaxError: \'{\' was never closed\nFull traceback had only this inline script line and parser diagnostic; no file/process/native action occurred.',
     'Replaced fragile inline quoted Python with this reviewed workspace script. Original failure still retained; no unchanged retry.')]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
for filename,test,classification,signature,raw,correction in items:
    p=OUT/filename
    with p.open('x',encoding='utf-8') as f:json.dump(dict(status='RETAINED_FAILURE',raw=raw,correction=correction),f,indent=2);f.write('\n')
    print(h['record_failure'](ROOT,dict(test='Save760 '+test,build='760tooling',subsystem='workflow-discovery',classification=classification,normalized_signature=signature,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),registry))
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
