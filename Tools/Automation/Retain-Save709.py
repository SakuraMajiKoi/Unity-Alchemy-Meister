"""Retain Save709 failures and complete frame-budget samples without promotion."""
from pathlib import Path
import hashlib,json,re,runpy
r=Path.cwd();a=r/'Tools/Artifacts/Save709';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
def add(test,path,sig,build=None):
 ref=dict(path=path.relative_to(r).as_posix(),sha256=sha(path))
 if any(o['evidence']==ref for e in reg['entries'].values() for o in e['occurrences'].values()):return
 h['record_failure'](r,dict(test=test,subsystem='Save709',build=build,classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=ref),reg)
for directory in ('DeferredF','StrictF'):
 p=a/directory/'run.json'
 if p.exists() and json.loads(p.read_text())['result']!='PASS':add(directory,p,'Prepared target initialization stage3 HRESULT0x8876086A; assertions not reached')
for name,signature in [('B-stale-captures.json','SaveB captures precede complete SAVE publication and show System instead'),('B-capture-review-stop.json','Controlled source-review retirement of exact owned B player; not game freeze')]:
 p=a/name
 if p.exists():add('709-'+name,p,signature)
for run in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexSave709*')):
 p=run/'execution.json'
 if not p.exists():continue
 d=json.loads(p.read_text())
 if d['status']=='PASS':continue
 diag=run/('Player.log' if (run/'Player.log').exists() else 'build.log');body=diag.read_text(errors='replace') if diag.exists() else ''
 errors=re.findall(r'^.*(?:Exception:|error CS|Error:|HRESULT).*$',body,re.M);sig='; '.join(errors)[:1500] or d['status']
 out=a/('failure-'+run.name+'.json')
 if not out.exists():
  with out.open('x') as f:json.dump(dict(run=run.relative_to(r).as_posix(),execution=d,errors=errors,diagnosticSha256=sha(diag) if diag.exists() else None),f,indent=2)
 if body and not (a/('failure-'+run.name+'.txt')).exists():
  with (a/('failure-'+run.name+'.txt')).open('x') as f:f.write(body)
 add(run.name,out,sig,run.name)
h['save'](r,'Doc/WorkflowFailures.json',reg)
src=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text().replace('693','709').replace('FB-058','FB-074').replace('CodexRoom709Player','CodexSave709Player').replace('Tools/Artifacts/Room709','Tools/Artifacts/Save709')
src=src.replace('Room709 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression','Save709 native save-boundary and guarded Workshop/System listing routes').replace("'canonical-room709'","'canonical-save709'")
exec(compile(src,'LedgerSave709','exec'),{})
print('Save709 completed failures and every complete over-target frame retained')
