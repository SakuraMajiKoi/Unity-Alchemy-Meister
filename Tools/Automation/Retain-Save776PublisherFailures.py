"""Retain failed shell generation and its premature dependent invocation."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save776'
failures=[('publisher-generation-quoting-A','Python -c publisher generator failed before writing its target. PowerShell nested double quotes split the Python source at s=s[:a]+\\. SyntaxError: unexpected EOF while parsing. No source/coordination record was written;corrected with apply_patch.'),('publisher-dependent-missing-A',"C:\\Python314\\python.exe: cannot open Tools\\Automation\\Publish-Save775.py: [Errno 2] No such file or directory. Dependent invocation incorrectly proceeded after generator exit1;no publisher process/record ran. Do not continue dependent commands after nonzero setup status.")]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,raw in failures:
    p=OUT/(name+'.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(status='RETAINED_WORKFLOW_FAILURE',raw=raw,unchangedRetries=0),f,indent=2);f.write('\n')
    h['record_failure'](ROOT,dict(test='Save776 '+name,build='none',subsystem='workflow',classification='Shell quoting or dependent command failure',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Both publisher setup failures retained;no failed command retried unchanged.')
