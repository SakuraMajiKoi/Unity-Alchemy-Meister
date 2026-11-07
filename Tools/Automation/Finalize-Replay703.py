"""Adopt the bounded reviewed Replay roots after guarded exact-binary verification."""
from pathlib import Path
import json,hashlib,runpy,subprocess,re,datetime,uuid
r=Path.cwd();a=r/'Tools/Artifacts/Room703';b=r/'Tools/Artifacts/Frontend576/CodexReplay703B'
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
def create(p,d):
 with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
def update(p,d):p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
assert not (a/'finalized.json').exists()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert len(read(a/'AcceptanceB/stages.json'))==6 and all(x['exit']==0 for x in read(a/'AcceptanceB/stages.json'))
runs={k:'Tools/Artifacts/Frontend576/CodexReplay703Player'+tag+'B' for k,tag in [('repeatRun','Batch'),('galleryRun','Gallery'),('musicRun','Music'),('appendixRun','Appendix'),('titleRun','Title'),('extraRun','Extra')]}
for k,path in runs.items():
 e=read(r/path/'execution.json');i=read(r/path/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins'] and '--user-room-presentation700' not in i['command']
 assert all(i['buildIdentity'][key]==identity[key] for key in ('assemblySha256','executableSha256'))
 if k!='extraRun':assert e['frames'] and all(Path(x['path']).name=='title688.png' and x['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' for x in e['frames'])
for p in read(b/'intent.json')['sources']:assert sha(r/p['path'])==p['sha256']
for name,count in [('reviewed-roots-policy.json',61),('prepared-music-policy.json',10),('user-profile-policy.json',22),('replay-policy.json',11)]:assert read(a/'PolicyA'/name)['checks']==count
events=(r/runs['repeatRun']/'Reference/replay703-events.txt').read_text(encoding='utf-8')
assert events.count('first native message ID-only/black publication/voice PASS')==4 and 'slots1,2,3,1 held skip/release/Confirm clean ROOM return PASS' in events
assert re.findall(r'registered entry yielded before first opcode PASS root=([0-9A-F]+)',events)==['432E','4330','4332','432E']
old={x['path']:x['sha256'] for x in read(r/'Tools/Artifacts/Frontend576/CodexRoom702B/intent.json')['sources']};new={x['path']:x['sha256'] for x in read(b/'intent.json')['sources']}
changed=[p for p in new if old.get(p)!=new[p]]
expected=['Sys4CanonicalRegisteredSources.cs','Sys4CanonicalReplayPlayback698.cs','Sys4CanonicalAdvText.cs','Sys4CanonicalFieldDevelopment.cs','Sys4ReplayAdmission703.cs','CanonicalReplay703.cs']
assert sorted(Path(p).name for p in changed)==sorted(expected) and not set(old)-set(new)
tail='    internal static Sys4CanonicalRegisteredSources Read('
p=r/'Ported Game/Assets/Scripts/Sys4CanonicalRegisteredSources.cs'
assert p.read_text(encoding='utf-8').split(tail,1)[1]==(a/'Sys4CanonicalRegisteredSources.cs.before').read_text(encoding='utf-8').split(tail,1)[1]
guard=[]
for name in ['Sys4CanonicalScenarioSourceGuard.cs','Sys4UserRoomPresentation700.cs','Sys4CanonicalGallery693.cs','Sys4CanonicalReplay696.cs','Sys4NativeImagePreparation701.cs','Sys4Vm.NativeSurfaces.cs','Sys4Vm.ReplayPresentation698.cs','Sys4CanonicalBootstrapClient.cs']:
 p=r/'Ported Game/Assets/Scripts'/name;assert sha(p)==old[p.relative_to(r).as_posix()];guard.append(pin(p))
create(a/'source-audit.json',dict(status='PASS_SCOPED',changed=changed,unchangedGuardOwners=guard,generalRegisteredGuardTailUnchanged=True,scope='Only explicit live HMODE capability extends to audited exact-hash/category1/slots1..3 roots. All general registry/cold/numeric/logical alias/dependency guards unchanged. Native ID-only placeholder/black/voice and music source-instance owner bridge unchanged; selected root lifetime now dynamic. Not normal protected-presentation acceptance.'))
src=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text().replace('693','703').replace('FB-058','FB-068').replace('CodexRoom703Player','CodexReplay703Player');exec(compile(src,'Ledger703','exec'),{})
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
setups=[]
for p in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexReplay703Player*/Player.log')):
 for ms in re.findall(r'CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs=([0-9.]+)',p.read_text(encoding='utf-8',errors='replace')):setups.append(dict(run=p.parent.relative_to(r).as_posix(),setupMs=float(ms)))
assert setups and max(x['setupMs'] for x in setups)>2000
create(a/'loading-observations.json',dict(status='FAIL_2S_CEILING',setups=setups,scope='Setup diagnostic counters only, not full launch/action-to-control readiness. Loading prerequisite remains unmet; no playtester.'))
sig='Replay703 setup/loading remains above2s; end-to-end loading acceptance open'
h['record_failure'](r,dict(test='Replay703-loading',subsystem='Room703',build='CodexReplay703B',classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=pin(a/'loading-observations.json')),reg);h['save'](r,'Doc/WorkflowFailures.json',reg)
fail={k:v for k,v in reg['entries'].items() if v['subsystem']=='Room703'};create(a/'complete-failure-snapshot.json',fail)
entry=next(x for x in read(r/'Doc/FrameBudgetLedger.json')['entries'] if x['id']=='FB-068');create(a/'performance-summary.json',dict(status='OPEN_HARD_33MS',observations=entry['observations'],scope='All complete measured >16.67ms rows retained; mixed setup/diagnostic/active, hard33ms/native/C3 open.'))
pins=[pin(p) for p in [b/'execution.json',b/'intent.json',a/'source-audit.json',a/'PolicyA/reviewed-roots-policy.json',a/'AuditA/first-page-control.json',a/'acceptance-planB.json',a/'AcceptanceB/stages.json']+[r/path/n for path in runs.values() for n in ('execution.json','intent.json')]]
create(a/'adopted-room.json',dict(build=b.relative_to(r).as_posix(),**runs,pins=pins))
launcher=r/'Tools/Automation/Launch-CodexRoom703.py';assert not launcher.exists()
ls=(r/'Tools/Automation/Launch-CodexRoom702.py').read_text(encoding='utf-8').replace('Room702','Room703').replace('exact702','exact703')
ls=ls.replace('Only the already admitted first Replay scene; other Replay entries remain unsupported.','Only reviewed first-category Replay slots1..3; other Replay entries remain unsupported.')
ls=ls.replace('Only the already admitted first Replay scene; other registered roots and shipping persistence remain refused.','Only reviewed first-category Replay slots1..3; other registered roots and shipping persistence remain refused.')
ls=ls.replace('Test Gallery/Appendix and the first Replay preview; other Replay entries remain unsupported.','Test the first category Replay previews1,2,3; other Replay entries remain unsupported.')
launcher.write_text(ls,encoding='utf-8')
wrapper=r/'Play Eushully Room Development.cmd'
with (a/'prior-room-wrapper.cmd').open('xb') as f:f.write(wrapper.read_bytes())
wrapper.write_bytes(wrapper.read_bytes().replace(b'Launch-CodexRoom702.py',b'Launch-CodexRoom703.py'))
checks=[]
for cmd in [['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(launcher),'--check-only'],'C:\\Windows\\System32\\cmd.exe /d /s /c ""Play Eushully Room Development.cmd" --check-only"']:
 x=subprocess.run(cmd,cwd=r,capture_output=True,timeout=60);checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode('utf-8',errors='replace'),stderr=x.stderr.decode('utf-8',errors='replace')));assert x.returncode==0,checks[-1]
create(a/'launcher-check.json',dict(status='PASS',checks=checks,scope='Python and actual familiar CMD check-only; no user-profile process launched.'))
scope='703 three reviewed exact-hash/author-cell Replay roots, same live source/guard/music/retirement owners.61+10+22+11 policy checks and six exact-binary guarded routes PASS; batch visits slots1,2,3,1 with common preparation and native skip/release/Confirm/Room. Additional roots/general source guards remain refused; normal new-root user confirmation mandatory. Loading2s/hard33ms/native/C3/save acceptance open.'
with (r/'Doc/EushullyRoom703.md').open('a',encoding='utf-8') as f:
 f.write('\n\n## Verified703B\n\n'+scope+'\n\nAssembly '+identity['assemblySha256']+'. '+', '.join(k+' '+format(read(r/path/'execution.json')['seconds'],'.2f')+'s PASS' for k,path in runs.items())+'. All owned players retired, pins unchanged, safe Title hash unchanged. Python/CMD user launcher check-only PASS; familiar Room command adopts703B. No protected export, original presentation-text inspection or voice audition by agents. Authored VM string/state evaluation remains unchanged. Source/hash guard tail audit retained;104 focused checks, eight-root numeric audit does not admit later five.\n\nAll failures/slow frames FB-068 retained; normal/loading/native/C3 acceptance separate, no playtester. Primary owns coupled capability/lifetime integration, no new delegation/model/token/cost claim.\n\nCurrent User test **must**: close old player, run Play Eushully Room Development.cmd. In the initial Replay category/page, try previews2 and3, then preview1 again; advance/hold-release Ctrl, finish each and return to the menu/Room. Only these first three are admitted. No protected screenshots/dialogue/audio requested. Next actionable step: bounded graphics-owner/dependency audit for first-page slots4..8 before additional admission, then Enhance/Clothing in Workshop Mode.\n')
paths=[r/'Doc/EushullyRoom703.md',a/'adopted-room.json',a/'source-audit.json',a/'launcher-check.json',a/'AuditA/first-page-control.json',a/'PolicyA/reviewed-roots-policy.json',a/'PolicyA/prepared-music-policy.json',a/'PolicyA/user-profile-policy.json',a/'PolicyA/replay-policy.json',a/'complete-failure-snapshot.json',a/'performance-summary.json',a/'loading-observations.json',a/'batchA-failure.txt']
create(a/'finalized.json',dict(status='PASS_SCOPED',scope=scope,build=b.relative_to(r).as_posix(),pins=[pin(p) for p in paths]))
summary='Codex703 (2026-10-24): user confirms702B normal first Replay. Bounded numeric audit of first eight roots: next two share first-root opcode subset/helpers; later five graphics families remain deferred/refused. Exact-hash/category1/slots1..3 manifest and dynamic selected-root source/yield/preparation/music/retirement capability verified.104 focused checks and six exact703B guarded routes PASS; common-preparation batch visits1,2,3,1 with skip/release/Confirm/Room. A input-neutral-hover failure retained; B changes only fixture neutral movement, production/source guard tail unchanged. Room launcher adopts703B after Python/CMD check-only; agents always guarded, no protected output inspected. User test MUST: initial-category previews2/3 then1, complete/re-enter/Room. Next actionable step: bounded first-page4..8 graphics-owner/dependency audit before additional admission; Enhance/Clothing follows. All failures/slow rows FB-068, hard33ms/loading2s/native/C3/shipping saves open, no playtester. See Doc/EushullyRoom703.md. No new delegation/model/token/cost claim; dirty work/Claude records preserved.'
for path,entrytext in [('Doc/Plan.md',summary),('Doc/Game Systems/ResearchIndex.md','[Replay703 three reviewed roots](../EushullyRoom703.md): first eight numeric audit, only slots1..3 admitted by exact hash/author cell.104 focused checks and six guarded703B routes PASS, actual common-preparation visits1/2/3/1; new-root user normal test MUST. Later roots/general guards/native/loading/C3 open.')]:
 p=r/path;s=p.read_text(encoding='utf-8');p.write_text(s.split('\n',1)[0]+'\n\n'+entrytext+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
for row in d['boundaries']:
 if row['id']=='Replay702 prepared music root capability':row['stages']['acceptance']='User confirms702B first Replay normal playback/return;703 adds two reviewed roots pending normal user check.';row['blockers']='First root confirmed; broader/new roots and loading/native/C3 separate.'
d['boundaries'].append(dict(id='Replay703 three reviewed exact-hash roots',manifest='Tools/Artifacts/Room703/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='Existing HMODE/source/graphics proof reused; no new native promotion',oracle='Metadata/control-family/hash audit; actual protected presentation not inspected',managed='104 manifest/source-instance/profile/producer checks PASS',unity='Six exact703B guarded routes PASS; four common-preparation visits1/2/3/1',production='Room manual launcher703B command-only validation PASS; general guard tail unchanged',acceptance='New normal roots2/3 User test MUST; later roots/loading2s/hard33ms/native/C3 open'),blockers='New-root user confirmation, later first-page graphics families, broader Replay, Enhance/Clothing, Save/Load/completeness/loading2s before playtester.'))
proofs=[(a/'PolicyA'/n,n) for n in ('reviewed-roots-policy.json','prepared-music-policy.json','user-profile-policy.json','replay-policy.json')]+[(a/'source-audit.json','Guard tail audit'),(a/'launcher-check.json','Manual command-only admission')]+[(r/path/'execution.json',key) for key,path in runs.items()]
for p,cat in proofs:d['test_evidence'].append(dict(**pin(p),category=cat,scope=scope))
d['decisions']+=' User confirms702B first Replay;703 admits reviewed initial-category slots1..3, general guards unchanged. New roots require normal user confirmation; later roots/native/loading/save not accepted.';update(r/'Doc/ProjectProgress.metadata.json',d)
sources=[r/p for p in changed]+[launcher,wrapper,Path(__file__).resolve(),r/'Tools/Automation/Test-Room703.py',r/'Tools/Probes/CombatBoundaryProbe/Replay703Audit.cs',r/'Tools/Probes/CombatBoundaryProbe/Replay703Tests.cs',r/'Tools/Probes/CombatBoundaryProbe/Program.cs'];create(a/'source-snapshot.json',[pin(p) for p in sources])
session=dict(session_id='codex-replay703-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(q)['seconds'] for q in (r/'Tools/Artifacts/Frontend576').glob('CodexReplay703*/execution.json')),automation_scope='Completed703 Unity builds/guarded players only; excludes total/headless/docs.',provenance=dict(working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='No allowance counter'),verified_results=[dict(id=str(i),category=cat,scope=scope,evidence=pin(p)) for i,(p,cat) in enumerate(proofs)],accepted_integrations=[],failure_ids=list(fail),subagents=[],delegation_reason='Primary owns coupled capability/native lifetime/guard integration and acceptance; no new delegated model/context/token/cost claim.')
print(h['record_metrics'](r,session));ids=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
 ident='codex-response-'+uuid.uuid4().hex;record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns='Normal roots2/3 confirmation, later graphics families/broader Replay, Enhance/Clothing, Save/Load/completeness/loading2s/native/performance/C3 remain; no Claude return/playtester.',evidence=[dict(**pin(a/'finalized.json'),scope=scope),dict(**pin(a/'source-snapshot.json'),scope='Historical703 source snapshot only.')])
 draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');create(draft,record)
 x=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],capture_output=True,timeout=60)
 (a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr);assert x.returncode==0,x.stderr.decode('utf-8');ids.append(ident)
create(a/'published-responses.json',ids);print('PASS703 reviewed three-root expansion adopted; user normal confirmation required, agents always guarded')
