"""Retain loading/performance/failure scope after player runs complete."""
from pathlib import Path
import json,re,hashlib,runpy
r=Path.cwd();a=r/'Tools/Artifacts/Room694';read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
setups=[]
for q in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexRoom694Player*')):
 if not (q/'execution.json').exists():continue
 text=(q/'Player.log').read_text(encoding='utf-8')
 setups.extend(dict(run=q.relative_to(r).as_posix(),setupMs=float(ms)) for ms in re.findall(r'PREPARED setupMs=([\d.]+)',text))
out=dict(status='FAIL_2S_CEILING',setups=setups,scope='Diagnostic setup only; end-to-end rendered/controllable readiness not separately measured. Setup already exceeds2s. Background playtester blocked; no speedup/native timing acceptance.')
p=a/'loading-observations.json';assert not p.exists();p.write_text(json.dumps(out,indent=2),encoding='utf-8')
detail='Room694 diagnostic startup setup exceeds2000ms; complete readiness unmeasured, background playtesting blocked.'
h['record_failure'](r,dict(test='Room694-loading-ceiling',subsystem='Room694',build=None,classification='observed-failure',normalized_signature=detail,raw_signature=detail,evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p))),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
fail={k:v for k,v in reg['entries'].items() if '694' in v.get('test','')}
(a/'failure-snapshot.json').write_text(json.dumps(fail,indent=2),encoding='utf-8')
reports=[read(p) for p in sorted(a.glob('*slow-frames.json'))]
(a/'performance-summary.json').write_text(json.dumps(dict(status='OPEN_HARD_33MS',reports=reports,scope='All measured >16.67ms rows including failed attempts; setup/diagnostic/active mixed, native/C3 open.'),indent=2),encoding='utf-8')
print('Retained failures',len(fail),'frame reports',len(reports))
