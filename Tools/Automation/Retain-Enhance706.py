"""Retain completed706 attempts, full safe diagnostics and all slow-frame rows."""
from pathlib import Path
import json,hashlib,runpy,sys,re
r=Path.cwd();a=r/'Tools/Artifacts/Enhance706';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
for run in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexEnhance706*')):
 p=run/'execution.json'
 if not p.exists():continue
 d=json.loads(p.read_text())
 if d['status']=='PASS':continue
 key='failure-'+run.name;out=a/(key+'.json')
 if out.exists():continue
 diagnostic=run/'Player.log' if (run/'Player.log').exists() else run/'build.log'
 text=diagnostic.read_text(errors='replace') if diagnostic.exists() else ''
 errors=re.findall(r'^.*(?:Exception:|error CS|Error:|HRESULT).*$' ,text,re.M)
 s='; '.join(errors)[:1500] or d['status']
 out.write_text(json.dumps(dict(run=run.relative_to(r).as_posix(),execution=d,errors=errors,diagnosticSha256=sha(diagnostic) if diagnostic.exists() else None),indent=2))
 if text:(a/(key+'.txt')).write_text(text)
 h['record_failure'](r,dict(test=run.name,subsystem='Enhance706',build=run.name,classification='observed-failure',normalized_signature=s,raw_signature=s,evidence=dict(path=out.relative_to(r).as_posix(),sha256=sha(out))),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
src=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text().replace('693','706').replace('FB-058','FB-071').replace('CodexRoom706Player','CodexEnhance706Player').replace('Tools/Artifacts/Room706','Tools/Artifacts/Enhance706')
exec(compile(src,'LedgerEnhance706','exec'),{})
print('Retained completed706 failures and frame rows')
