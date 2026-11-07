from pathlib import Path
import hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Tools/Artifacts/Save743/import-hypothesis-failure.txt'
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));d=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save743 rejected import hypothesis',build=None,subsystem='native research',classification='Falsified import identity hypothesis and corrected review label',normalized_signature='5740BC GetCurrentThreadId differs from guessed GetLastError',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),d)
h['save'](ROOT,'Doc/WorkflowFailures.json',d)
print('Retained rejected import hypothesis;reviewBcorrected observed GetCurrentThreadId;no unchanged retry.')
