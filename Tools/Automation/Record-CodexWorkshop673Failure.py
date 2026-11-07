from pathlib import Path
import sys,json,hashlib,runpy
root=Path.cwd();path=Path(sys.argv[1]);test=sys.argv[2];detail=sys.argv[3]
h=runpy.run_path(str(root/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](root,'Doc/WorkflowFailures.json')
event=dict(test=test,build=sys.argv[4] if len(sys.argv)>4 else None,subsystem='Workshop673',classification='observed-failure',normalized_signature=detail,raw_signature=detail,evidence=dict(path=path.as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest()))
print(h['record_failure'](root,event,registry));h['save'](root,'Doc/WorkflowFailures.json',registry)
