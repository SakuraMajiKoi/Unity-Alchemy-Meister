from pathlib import Path
import json,hashlib,runpy
r=Path.cwd();a=r/'Tools/Artifacts/Enhance706';h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
failures=[
 'PowerShell rg operand Tools/Artifacts/DebugField669/CodexWorkshop673/*.json rejected as invalid filename; no target read; use discovered paths or directory search.',
 'Guessed Sys4Vm.ControlFlow.cs absent; discovered Sys4Vm.cs via rg --files.',
 'Guessed Sys4CanonicalMoviePreparation.cs absent; discovered Sys4CanonicalMovieStack.cs/Session.cs via rg --files.',
 'Guessed Sys4Script.cs absent; discovered Sys4ScriptParser.cs via rg --files.',
 'Owned test termination verification asserted immediately before process retirement completed; corrected to bounded polling of that PID.'
]
for n,s in enumerate(failures,1):
 p=a/f'misc-failure-{n}.json';assert not p.exists();p.write_text(json.dumps(dict(failure=s,scope='Investigation/cleanup tooling, no gameplay semantics inferred or immutable reference changes'),indent=2))
 h['record_failure'](r,dict(test='Enhance706-investigation',subsystem='Enhance706',build=None,classification='observed-failure',normalized_signature=s,raw_signature=s,evidence=dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
print('Investigation and cleanup failure evidence retained')
