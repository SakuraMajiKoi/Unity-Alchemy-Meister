from pathlib import Path
import json,runpy,hashlib,uuid
r=Path.cwd();a=r/'Tools/Artifacts/Room693';a.mkdir(exist_ok=True);sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
failures=[('InitA-catalog-bound','Tools/Artifacts/Room693/InitA/run.json','InitA incorrectly bounded native ordinal enumeration by UniqueArchiveEntryCount (name dictionary count), missing INIT2/CGINIT. Its PASS is incomplete discovery only. Corrected B traverses native ordinal catalog to its explicit end and requires INIT2.'),('ShellA-init2-preconditions','Tools/Artifacts/Room693/ShellA/stderr.log','Bare numeric VM INIT2 stopped InvalidOperand at B58; full emitted diagnostics read. No canonical/runtime regression or common cause claimed. Narrowed B to four independently executable table initializers, direct Room/Gallery metadata only; INIT2 engine contract remains canonical owner responsibility.'),('guessed-root-run-path','Tools/Automation/Prepare-CodexRoom693.py','Scoped rg incorrectly named absent Sys4CanonicalInitialRootRun.cs; actual owner discovered via rg --files -uu as Sys4Vm.NativeInitialRootRun.cs. No runtime effect.')]
for test,evidence,detail in failures:
 p=a/(test+'.json')
 if not p.exists():
  p.write_text(json.dumps(dict(status='FAIL_RETAINED',detail=detail,rawEvidence=evidence),indent=2),encoding='utf-8');h['record_failure'](r,dict(test='Room693-'+test,build=None,subsystem='Room693',classification='observed-failure',normalized_signature=detail,raw_signature=detail,evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p))),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
for name in ['Sys4CollectionHeader693.cs','Sys4CanonicalGallerySources693.cs','Sys4CanonicalGallery693.cs','DevelopmentFixtures/CanonicalGallery693.cs']:
 p=r/'Ported Game/Assets/Scripts'/name;p=p.with_suffix(p.suffix+'.meta')
 if not p.exists():p.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
p=r/'Tools/Automation/Test-CodexRoom693.py'
if not p.exists():
 s=(r/'Tools/Automation/Test-CodexRoom692.py').read_text().replace('Room692','Room693').replace('Appendix692','Gallery693')
 s=s.replace("('title','music','appendixtour')","('title','music','gallery','appendixtour')").replace("['--canonical-room689','--canonical-appendix691']","['--canonical-room689','--canonical-appendix691','--canonical-gallery693']")
 s=s.replace("marker='CANONICAL_APPENDIX692_READY' if mode=='appendixtour'", "marker='CANONICAL_GALLERY693_READY' if mode=='gallery' else 'CANONICAL_APPENDIX692_READY' if mode=='appendixtour'")
 s=s.replace("'appendix692-events.txt' if mode=='appendixtour'", "'gallery693-events.txt' if mode=='gallery' else 'appendix692-events.txt' if mode=='appendixtour'")
 s=s.replace("expected='Gallery693 opaque outcomes/repeat/top and nested Cancel/RMB PASS' if mode=='appendixtour'", "expected='Gallery693 authored right cancel clean ROOM return PASS' if mode=='gallery' else 'Appendix692 opaque outcomes/repeat/top and nested Cancel/RMB PASS' if mode=='appendixtour'")
 p.write_text(s,encoding='utf-8')
p=r/'Tools/Automation/Ledger-CodexRoom693.py'
if not p.exists():p.write_text((r/'Tools/Automation/Ledger-CodexRoom692.py').read_text().replace('Room692','Room693').replace('room692','room693').replace('FB-057','FB-058').replace('opaque outcomes/repeat/cancel','Gallery metadata-backed quarantine/entry/cancel/regressions'),encoding='utf-8')
for p in [r/'Tools/Automation/Prepare-CodexRoom693.py',r/'Tools/Automation/Test-CodexRoom693.py',r/'Tools/Automation/Ledger-CodexRoom693.py']:compile(p.read_text(),str(p),'exec')
(a/'syntax-check.json').write_text(json.dumps(dict(status='PASS',scope='Three693 Python helpers compile; no player proof.')),encoding='utf-8')
