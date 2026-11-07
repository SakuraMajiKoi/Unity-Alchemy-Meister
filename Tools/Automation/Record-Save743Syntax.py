from pathlib import Path
import hashlib,runpy
ROOT=Path(__file__).resolve().parents[2]
p=ROOT/'Tools/Artifacts/Save743/review-syntax-failure.txt'
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));d=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save743 review-script syntax',build=None,subsystem='workflow',classification='Retained tooling implementation failure',normalized_signature='reserved return keyword used as dict argument',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),d)
h['save'](ROOT,'Doc/WorkflowFailures.json',d)
print('Retained743syntax failure and pre-fix source;no unchanged failed retry.')
