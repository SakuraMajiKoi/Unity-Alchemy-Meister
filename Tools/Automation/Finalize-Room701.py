"""Adopt only the verified correction; validate user launcher without starting it."""
from pathlib import Path
import json,hashlib,subprocess,runpy,re,datetime,uuid
r=Path.cwd();a=r/'Tools/Artifacts/Room701';b=r/'Tools/Artifacts/Frontend576/CodexRoom701D'
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
 if p.exists():
  assert read(p)==d, 'Conflicting retained evidence: '+str(p)
  return
 with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
def update(p,d):p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
assert not (a/'finalized.json').exists()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
stages=read(a/'AcceptanceD/stages.json');assert len(stages)==6 and all(s['exit']==0 for s in stages)
runs={k:'Tools/Artifacts/Frontend576/CodexRoom701Player'+tag+'D' for k,tag in [('repeatRun','Repeat'),('galleryRun','Gallery'),('musicRun','Music'),('appendixRun','Appendix'),('titleRun','Title'),('extraRun','Extra')]}
for key,path in runs.items():
 e=read(r/path/'execution.json');i=read(r/path/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert '--user-room-presentation700' not in i['command']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 if key!='extraRun':assert e['frames'] and all(Path(f['path']).name=='title688.png' and f['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' for f in e['frames'])
for x in read(b/'intent.json')['sources']:assert sha(r/x['path'])==x['sha256'],x['path']
assert read(a/'KeyTestsD/image-key-tests.json')['checks']==26 and read(a/'KeyTestsD/user-profile-policy.json')['checks']==22
old={x['path']:x['sha256'] for x in read(r/'Tools/Artifacts/Frontend576/CodexRoom700A/intent.json')['sources']}
new={x['path']:x['sha256'] for x in read(b/'intent.json')['sources']}
changed=[p for p in new if new[p]!=old.get(p)]
expected=['Sys4CanonicalFieldDevelopment.cs','Sys4CanonicalReplayPlayback698.cs','Sys4CanonicalSession.cs','Sys4NativeImagePreparation701.cs','Sys4Vm.NativeSurfaces.cs']
assert sorted(Path(p).name for p in changed)==sorted(expected) and not set(old)-set(new)
facts=[]
for name in ('Sys4CanonicalRegisteredSources.cs','Sys4CanonicalScenarioSourceGuard.cs','Sys4UserRoomPresentation700.cs','Sys4CanonicalGallery693.cs','Sys4CanonicalReplay696.cs','Sys4CanonicalAdvText.cs'):
 p=r/'Ported Game/Assets/Scripts'/name;assert old[p.relative_to(r).as_posix()]==sha(p);facts.append(pin(p))
for key in ('galleryRun','repeatRun'):
 log=(r/runs[key]/'Player.log').read_text(encoding='utf-8',errors='replace')
 assert 'ROOM701_LIVE_CLOCK detached' in log and 'raw=FFFFFFFF packed=0 guarded=True' in log
create(a/'source-audit.json',dict(status='PASS_SCOPED',changed=changed,unchangedAdmissionAndGuard=facts,scope='Exactly five C# deltas from700A: shared existing signed conversion, user/guarded preparation, guarded live-clock diagnostic. Registered source admission, user policy, Gallery/Replay guard and normal ADV preparation byte-identical. Protected content never decoded by these agent checks.'))
exec(compile((r/'Tools/Automation/Ledger-CodexRoom693.py').read_text().replace('693','701').replace('FB-058','FB-066'),'ledger701','exec'),{})
ledger=read(r/'Doc/FrameBudgetLedger.json');entry=next(x for x in ledger['entries'] if x['id']=='FB-066')
entry['likelyCause']='Mixed preparation/loading/active costs; first user menu transition completes. Confirmed late-preparation raw/native packed key mismatch corrected; remaining active costs need attribution.'
update(r/'Doc/FrameBudgetLedger.json',ledger)
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](r,'Doc/WorkflowFailures.json')
tooling={'scope':'Additional read-only tooling failures; no reference or user-process mutation','errors':['Windows rg literal wildcard paths Doc/Combat*Image* and Doc/Native*Image* were invalid; no evidence inferred, switched to scoped -g search.','Get-Content failed: Tools/Automation/Build-Frontend576.py and Ported Game/Assets/Scripts/Sys4PreparedImageLoader.cs do not exist. Corrected using rg --files.','rg failed: Sys4NativeSurfaceGeometryRegistry.cs and Sys4NativeImageLoad.cs guessed as standalone files; actual native branch found via directory-scoped search in Sys4Vm.NativeSurfaces.cs.','Get-Content failed: Tools/Automation/Run-MilestoneStages.py does not exist. Corrected using rg --files to Run-TestStages.py.','Silent optional read Tools/Artifacts/Room701/buildC.json found no file; no build result inferred. Actual build identity is Frontend576/CodexRoom701C/execution.json.']}
create(a/'additional-tooling-failures.json',tooling)
sig='Room701 read-only guessed file paths and literal wildcard search failures; corrected with scoped file discovery'
h['record_failure'](r,dict(test='Room701-additional-tooling',subsystem='Room701',build=None,classification='observed-failure',normalized_signature=sig,raw_signature=json.dumps(tooling),evidence=pin(a/'additional-tooling-failures.json')),registry)
setups=[]
for p in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexRoom701Player*/Player.log')):
 for ms in re.findall(r'CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs=([0-9.]+)',p.read_text(encoding='utf-8',errors='replace')):setups.append(dict(run=p.parent.relative_to(r).as_posix(),setupMs=float(ms)))
# Setup markers are diagnostics, not launch-to-control acceptance.
assert setups and any(x['setupMs']>2000 for x in setups)
create(a/'loading-observations.json',dict(status='OPEN_2S_CEILING',setups=setups,scope='Setup counters only; no launch/action-to-rendered-controllable <=2s claim. Loading prerequisite remains open; no background playtester.'))
sig='Room701 loading2s prerequisite remains unmet; guarded setup/loading and end-to-end acceptance open'
h['record_failure'](r,dict(test='Room701-loading',subsystem='Room701',build='CodexRoom701D',classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=pin(a/'loading-observations.json')),registry)
h['save'](r,'Doc/WorkflowFailures.json',registry)
fail={k:v for k,v in registry['entries'].items() if v['subsystem']=='Room701'};create(a/'complete-failure-snapshot-final.json',fail)
create(a/'performance-summary.json',dict(status='OPEN_HARD_33MS',ledger='FB-066',observations=entry['observations'],scope='Every complete >16.67ms row retained; mixed setup/diagnostic/active scope. Native/hard33ms not accepted.'))
adopt=dict(build=b.relative_to(r).as_posix(),**runs,pins=[])
for p in [b/'execution.json',b/'intent.json']+[r/path/n for path in runs.values() for n in ('execution.json','intent.json')]+[a/'source-audit.json',a/'KeyTestsD/image-key-tests.json',a/'KeyTestsD/user-profile-policy.json']:
 adopt['pins'].append(pin(p))
create(a/'adopted-room.json',adopt)
launcher=r/'Tools/Automation/Launch-CodexRoom701.py'
launcher_source=(r/'Tools/Automation/Launch-CodexRoom700.py').read_text(encoding='utf-8').replace('Room700','Room701').replace('exact700','exact701')
if launcher.exists():assert launcher.read_text(encoding='utf-8')==launcher_source
else:launcher.write_text(launcher_source,encoding='utf-8')
wrapper=r/'Play Eushully Room Development.cmd'
if not (a/'familiar-wrapper-before.cmd').exists():
 with (a/'familiar-wrapper-before.cmd').open('xb') as f:f.write(wrapper.read_bytes())
wrapper_source=(a/'familiar-wrapper-before.cmd').read_bytes().replace(b'Launch-CodexRoom700.py',b'Launch-CodexRoom701.py')
if wrapper.read_bytes()!=wrapper_source:wrapper.write_bytes(wrapper_source)
checks=[]
for cmd in (['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(launcher),'--check-only'],'C:\\Windows\\System32\\cmd.exe /d /s /c ""Play Eushully Room Development.cmd" --check-only"'):
 x=subprocess.run(cmd,cwd=r,capture_output=True,timeout=60);checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode('utf-8',errors='replace'),stderr=x.stderr.decode('utf-8',errors='replace')))
 assert x.returncode==0,checks[-1]
create(a/'launcher-check.json',dict(status='PASS',checks=checks,scope='Python and familiar CMD check-only, no unguarded process launched.'))
scope='701 native signed colour-key cache correction;26 focused/22 user-policy checks, six exact-binary guarded live-clock Gallery/repeated Replay and Room/Title/Extra routes, separate manual user launcher check-only. Native/hard33ms/loading2s/C3 remain open; protected user presentation requires manual confirmation.'
with (r/'Doc/EushullyRoom701.md').open('a',encoding='utf-8') as f:
 f.write('\n\n## Verified correction701D\n\n'+scope+'\n\n'+json.dumps(identity,indent=2)+'\n\n')
 f.write('Same-binary guarded results: '+', '.join(k+' '+format(read(r/path/'execution.json')['seconds'],'.2f')+'s PASS' for k,path in runs.items())+'. All owned players retired, pins unchanged; safe Title hash unchanged. No protected screenshot/text/voice inspection or agent unguarded launch. Only familiar Room launcher adopts701D, prior700 artifacts preserved. Source audit and every complete slow row retained under FB-066. CompileA failure and read-only tooling mistakes retained; no unchanged failed retry. Primary owns coupled integration; no new subagent/model/token/cost claim.\n\n')
 f.write('Current User test **must**: close the old player, run Play Eushully Room Development.cmd, open Gallery, browse/select then return; open Replay and select only the first preview, advance/Ctrl/return and re-enter. Normal presentation is user-only. Report entry/progression/return status only; no scene screenshots/text/audio needed. Appendix already confirmed on700A and guarded regression passes701D. Next actionable step: after normal entry correction confirmation, bounded maintained Replay dependency audit, then Enhance/Clothing in Workshop Mode. Shipping saves/loading2s/native/performance/C3 remain open, no playtester.\n')
paths=[r/'Doc/EushullyRoom701.md',a/'adopted-room.json',a/'source-audit.json',a/'launcher-check.json',a/'KeyTestsD/image-key-tests.json',a/'KeyTestsD/user-profile-policy.json',a/'complete-failure-snapshot-final.json',a/'performance-summary.json',a/'loading-observations.json',a/'finalize-attempt1-failure.json']
create(a/'finalized.json',dict(status='PASS_SCOPED',scope=scope,build=b.relative_to(r).as_posix(),pins=[pin(p) for p in paths]))
summary='Codex701 (2026-10-24): user confirms Appendix700A, Gallery/Replay stall. Numeric-only journals show Room fade completes; guarded live-clock/scope/metadata diagnostics falsify fade/header assumptions. Confirmed raw -1 versus native packed0 cache mismatch; shared existing native conversion now used by user/guarded preparation.26 cache/22 policy checks and six exact701D guarded Gallery/repeated Replay/Music-reset/Appendix/Title/Extra routes PASS. Room user launcher adopts701D after Python/CMD check-only; agents always guarded, no protected user output inspected. User test MUST: normal Gallery entry/browse/return and first Replay entry/progression/re-entry/Room. Next actionable step: bounded additional maintained Replay dependency audit after correction confirmation, then Enhance/Clothing in Workshop Mode. Every failure/slow row FB-066 retained; hard33ms/loading2s/native/C3/shipping saves open, no playtester. See Doc/EushullyRoom701.md. No new delegation/model/token/cost claim; dirty work/Claude records preserved.'
for path,entrytext in [('Doc/Plan.md',summary),('Doc/Game Systems/ResearchIndex.md','[Room701 signed image-key correction](../EushullyRoom701.md): user Gallery/Replay raw-key mismatch corrected;26 cache/22 policy and six guarded exact701D routes PASS. User normal entry correction test MUST; source admission unchanged, agents always guarded, native/loading/C3 open.')]:
 p=r/path;s=p.read_text(encoding='utf-8');p.write_text(s.split('\n',1)[0]+'\n\n'+entrytext+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
for row in d['boundaries']:
 if row['id']=='Room700 user presentation separated from agent quarantine':row['stages']['acceptance']='User confirms Appendix; Gallery/Replay stalled in700A.701 key correction verified under guard; normal user retest mandatory.';row['blockers']='Superseded by701 correction; broader Replay/native/loading/C3 remain open.'
d['boundaries'].append(dict(id='Room701 native image key cache correction',manifest='Tools/Artifacts/Room701/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='Existing1F9/249 signed key semantics reused; no new native promotion',oracle='Synthetic cold/wrong-key cache and independent expected key table; no real protected-pixel oracle',managed='26 cache/22 user-policy checks PASS; source admission/guard audit PASS',unity='Six exact701D guarded routes PASS including real-clock Gallery and repeated Replay',production='Separate manual user Room launcher adopts701D after check-only; source admission unchanged',acceptance='Normal Gallery/Replay correction MUST user retest; loading2s/hard33ms/native/C3 open'),blockers='Normal user correction confirmation, broader Replay, Enhance/Clothing, Save/Load/completeness/loading2s before playtester.'))
proofs=[(a/'KeyTestsD/image-key-tests.json','Cache regression'),(a/'KeyTestsD/user-profile-policy.json','User policy'),(a/'source-audit.json','Admission audit'),(a/'launcher-check.json','User command-only launcher')]+[(r/path/'execution.json',key) for key,path in runs.items()]
for p,cat in proofs:d['test_evidence'].append(dict(path=p.relative_to(r).as_posix(),sha256=sha(p),category=cat,scope=scope))
d['decisions']+=' User confirms Appendix700A; Gallery/Replay reported stalled.701 corrects native packed colour key cache identity. User normal correction check remains mandatory; agents always guarded. No loading/native/C3/save promotion.';update(r/'Doc/ProjectProgress.metadata.json',d)
sources=[r/p for p in changed]+[launcher,wrapper,Path(__file__).resolve(),r/'Tools/Probes/CombatBoundaryProbe/Room701KeyTests.cs',r/'Tools/Probes/CombatBoundaryProbe/Collection701HeaderAudit.cs',r/'Tools/Automation/Test-Room701Diagnostic.py']
create(a/'source-snapshot.json',[pin(p) for p in sources])
session=dict(session_id='codex-room701-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(q)['seconds'] for q in (r/'Tools/Artifacts/Frontend576').glob('CodexRoom701*/execution.json')),automation_scope='Completed701 Unity builds/guarded players only; excludes headless/docs/total cost.',provenance=dict(working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='No allowance counter'),verified_results=[dict(id=str(i),category=cat,scope=scope,evidence=pin(p)) for i,(p,cat) in enumerate(proofs)],accepted_integrations=[],failure_ids=list(fail),subagents=[],delegation_reason='Primary owns coupled cache/native/preparation correction and acceptance. No new delegated model/context/token/cost claim.')
print(h['record_metrics'](r,session))
ids=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
 ident='codex-response-'+uuid.uuid4().hex;record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns='Normal user correction confirmation, broader Replay, Enhance/Clothing, Save/Load/completeness/loading2s/native/performance/C3 remain. No unguarded agent run/playtester/Claude return.',evidence=[dict(**pin(a/'finalized.json'),scope=scope),dict(**pin(a/'source-snapshot.json'),scope='Historical701 source snapshot only.')])
 draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');create(draft,record)
 x=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],capture_output=True,timeout=60)
 (a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr);assert x.returncode==0,x.stderr.decode('utf-8');ids.append(ident)
create(a/'published-responses.json',ids);print('PASS701 correction adopted; mandatory user presentation retest, agents always guarded')
