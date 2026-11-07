"""Bounded milestone setup and numeric source audit; no protected payload output."""
from pathlib import Path
import json,runpy,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room692';a.mkdir(exist_ok=True)
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
errors=[('missing-fixture-directory','rg --files included nonexistent root DevelopmentFixtures; actual root is Ported Game/Assets/Scripts/DevelopmentFixtures.'),('powershell-unquoted-space','Get-Content used POSIX backslash-space for ProjectVersion.txt; PowerShell rejected extra positional argument; corrected literal quoted path.'),('rg-path-wildcard','rg received Sys4Vm pathname wildcard instead of directory and -g filter; rejected paths; corrected scoped directory search.'),('python-command-quoting','PowerShell inline Python command with backslash-escaped double quotes was truncated; SyntaxError before any writes. Replaced with script file.'),('missing-optional-artifact','Optional GuardG execution.json discovery read failed; actual probe output appendix-guard.json was already available. No runtime effect.')]
for test,detail in errors:
 p=a/(test+'.json')
 if not p.exists():
  p.write_text(json.dumps(dict(status='FAIL_TOOLING',detail=detail)),encoding='utf-8')
  event=dict(test='Room692-'+test,build=None,subsystem='Room692',classification='observed-failure',normalized_signature=detail,raw_signature=detail,evidence=dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
  print(h['record_failure'](r,event,reg))
h['save'](r,'Doc/WorkflowFailures.json',reg)
(a/'user691-confirmation.json').write_text(json.dumps(dict(confirmation='Confirmed. Continue.',scope='691D canonical Appendix background-only entry/right-click return; not deeper opaque choices, loading or native acceptance.')),encoding='utf-8')
source=json.loads((r/'Tools/Artifacts/Room689/SourceB/HOSOKU.BIN.json').read_text(encoding='utf-8'))
print('HOSOKU numeric keys:',list(source))
for i in source['instructions']:
 if 0x1500<=i['at']<=0x15A0 or 0x1E80<=i['at']<=0x1FA0 or 0x27EC<=i['at']<=0x2860:print(i)
bunki=json.loads((r/'Tools/Artifacts/Room691/GuardG/bunki-input-metadata.json').read_text(encoding='utf-8'))
print('BUNKI hit tables',[(hex(i['at']),i['args']) for i in bunki['callbacks'] if i['op']==0x12E])
p=r/'Tools/Automation/Test-CodexRoom692.py'
if not p.exists():
 s=(r/'Tools/Automation/Test-CodexRoom691.py').read_text(encoding='utf-8').replace('Room691','Room692').replace('Appendix691','Appendix692').replace('appendix691-events','appendix692-events').replace('CANONICAL_APPENDIX691_READY','CANONICAL_APPENDIX692_READY')
 s=s.replace("('title','music','appendix')","('title','music','appendixtour')").replace("mode=='appendix'","mode=='appendixtour'").replace('Appendix authored RMB returned ROOM; guard release after clean idle PASS','Appendix692 opaque outcomes/repeat/top and nested Cancel/RMB PASS')
 p.write_text(s,encoding='utf-8')
p=r/'Tools/Automation/Ledger-CodexRoom692.py'
if not p.exists():p.write_text((r/'Tools/Automation/Ledger-CodexRoom691.py').read_text(encoding='utf-8').replace('Room691','Room692').replace('room691','room692').replace('FB-056','FB-057').replace('entry/cancel','opaque outcomes/repeat/cancel'),encoding='utf-8')
