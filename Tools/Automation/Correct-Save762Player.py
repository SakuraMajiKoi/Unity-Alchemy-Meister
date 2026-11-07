"""Retain failed template assertion; select the observed753 buffer-guard prefix."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save762';p=ROOT/'Tools/Automation/Prepare-Save762Player.py'
shutil.copyfile(p,OUT/'player-preparer-before.py');s=p.read_text();assert s.count('CANONICAL_TITLE_LOAD750_OBSERVED')==2
s=s.replace('CANONICAL_TITLE_LOAD750_OBSERVED','CANONICAL_TITLE_LOAD753_BUFFERS')
with (ROOT/'Tools/Automation/Prepare-Save762PlayerB.py').open('x',encoding='utf-8') as f:f.write(s)
raw='Traceback (most recent call last):\n  File "'+str(p)+'", line 8, in <module>\n    assert mark in s\n           ^^^^^^^^^\nAssertionError\n'
q=OUT/'player-preparation-failure-A.json'
with q.open('x',encoding='utf-8') as f:json.dump(dict(status='RETAINED_TEMPLATE_ASSERTION_FAILURE',raw=raw,sourceSha256=hashlib.sha256(p.read_bytes()).hexdigest(),correction='753driver starts its result guard with753BUFFERS,not750OBSERVED. Corrected freshBpreparer retainsall originalconditions andprefixes762sharedmarker;A createdno runnerorplayer. No unchangedretry.'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
print(h['record_failure'](ROOT,dict(test='Save762 player preparer',build='762tooling',subsystem='workflow-template',classification='Unverified guard-prefix template assertion',normalized_signature='753driver guardstartsBUFFERS notOBSERVED',raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(q.read_bytes()).hexdigest())),r));h['save'](ROOT,'Doc/WorkflowFailures.json',r)
