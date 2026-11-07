from pathlib import Path
import json,runpy,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room693';p=r/'Doc/ProjectProgress.metadata.json';d=json.loads(p.read_text())
for row in d['test_evidence']:
 if row.get('path','').startswith(('Tools/Artifacts/Room692/','Tools/Artifacts/Frontend576/CodexRoom692')):
  row.setdefault('category','Canonical Appendix692 scoped verification');row.setdefault('scope','Numeric guard/source and exact player opaque choices/return; no production/native/loading acceptance.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
diagnostic='''Traceback (most recent call last):
  File "Tools/Automation/Update-ProjectProgress.py", line 293, in <module>
    ok = run(args.root.resolve(), args.check)
  File "Tools/Automation/Update-ProjectProgress.py", line 244, in run
    state = collect(root)
  File "Tools/Automation/Update-ProjectProgress.py", line 145, in collect
    results.append(dict(path=item['path'], values=values, category=item['category'], scope=item['scope']))
KeyError: 'category'
'''
p=a/'progress-metadata-failure.txt'
if not p.exists():
 p.write_text(diagnostic,encoding='utf-8');detail='692 publication appended test_evidence pins without required category/scope, causing Update-ProjectProgress KeyError category. Corrected only those692 rows, preserving hashes/evidence. Full emitted diagnostic read; this retained block abbreviates only absolute workspace prefixes.'
 h['record_failure'](r,dict(test='Room693-692-progress-metadata-schema',build=None,subsystem='Room693',classification='observed-failure',normalized_signature=detail,raw_signature=diagnostic,evidence=dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
