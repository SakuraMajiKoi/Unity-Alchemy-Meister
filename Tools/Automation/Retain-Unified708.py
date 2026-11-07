"""Retain failures and every complete over-budget frame, including failed attempts."""
from pathlib import Path
import json,hashlib,runpy,re
r=Path.cwd();a=r/'Tools/Artifacts/Unified708';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
for run in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexUnified708*')):
 p=run/'execution.json'
 if not p.exists():continue
 d=json.loads(p.read_text())
 if d['status'] in ('PASS','PARTY_READY','REFERENCE_READY'):continue
 out=a/('failure-'+run.name+'.json')
 diag=run/('Player.log' if (run/'Player.log').exists() else 'build.log')
 text=diag.read_text(errors='replace') if diag.exists() else ''
 errors=re.findall(r'^.*(?:Exception:|error CS|Error:|HRESULT).*$',text,re.M)
 s='; '.join(errors)[:1500] or d['status']
 if not out.exists():
  with out.open('x') as f:json.dump(dict(run=run.relative_to(r).as_posix(),execution=d,errors=errors,diagnosticSha256=sha(diag) if diag.exists() else None),f,indent=2)
 if text and not (a/('failure-'+run.name+'.txt')).exists():
  with (a/('failure-'+run.name+'.txt')).open('x') as f:f.write(text)
 h['record_failure'](r,dict(test=run.name,subsystem='Unified708',build=run.name,classification='observed-failure',normalized_signature=s,raw_signature=s,evidence=dict(path=out.relative_to(r).as_posix(),sha256=sha(out))),reg)
misc=a/'tool-failures.json'
if not misc.exists():
 data=dict(status='FAILED_READ_ONLY_DISCOVERY_COMMANDS',failures=['PowerShell backslash-space escaping split rg source paths','rg wildcard in file path unsupported on Windows (Arena docs, canonical source, GameSession source)','Guessed Sys4Header.cs and Sys4Script.cs paths absent'],correction='Use rg --files first and -g filename globs against an existing directory. No runtime/source effects.')
 with misc.open('x') as f:json.dump(data,f,indent=2)
data=json.loads(misc.read_text());s='; '.join(data['failures'])
h['record_failure'](r,dict(test='708-source-discovery',subsystem='Unified708',build=None,classification='workflow',normalized_signature=s,raw_signature=s,evidence=dict(path=misc.relative_to(r).as_posix(),sha256=sha(misc))),reg)
failure=a/'retention-tool-failure.json'
if not failure.exists():
 with failure.open('x') as f:json.dump(dict(status='FAIL',error='ValueError: Conflicting identity for existing occurrence: Tools/Artifacts/Unified708/tool-failures.json',cause='Multiple distinct failures used one occurrence evidence path; aborted before registry save',correction='One grouped discovery failure per evidence occurrence, idempotent registration of existing artifacts'),f,indent=2)
s=json.loads(failure.read_text())['error']
h['record_failure'](r,dict(test='708-retention-tool',subsystem='Unified708',build=None,classification='workflow',normalized_signature=s,raw_signature=s,evidence=dict(path=failure.relative_to(r).as_posix(),sha256=sha(failure))),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
src=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text().replace('693','708').replace('FB-058','FB-073').replace('CodexRoom708Player','CodexUnified708Player').replace('Tools/Artifacts/Room708','Tools/Artifacts/Unified708')
src=src.replace('Room708 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression','Unified708 shared-build routes / input driver diagnostics').replace("'canonical-room708'","'canonical-unified708'")
exec(compile(src,'LedgerUnified708','exec'),{})
print('708 completed failures and frame rows retained')
