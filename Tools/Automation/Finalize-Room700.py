"""Publish only after guarded exact-binary checks; never launch user mode."""
from pathlib import Path
import json,hashlib,subprocess,runpy,datetime,uuid,sys
r=Path.cwd();suffix=sys.argv[1];assert suffix in ('A','B','C','D');a=r/'Tools/Artifacts/Room700';b=r/('Tools/Artifacts/Frontend576/CodexRoom700'+suffix)
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
 with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
def update(p,d):p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
assert not (a/'finalized.json').exists()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert len(read(a/('Acceptance'+suffix)/'stages.json'))==6 and all(s['exit']==0 for s in read(a/('Acceptance'+suffix)/'stages.json'))
runs={k:'Tools/Artifacts/Frontend576/CodexRoom700Player'+tag+suffix for k,tag in [('repeatRun','Repeat'),('galleryRun','Gallery'),('musicRun','Music'),('appendixRun','Appendix'),('titleRun','Title'),('extraRun','Extra')]}
for key,path in runs.items():
 e=read(r/path/'execution.json');i=read(r/path/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert '--user-room-presentation700' not in i['command']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 if key!='extraRun':assert e['frames'] and all(Path(f['path']).name=='title688.png' and f['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' for f in e['frames'])
for pin in read(b/'intent.json')['sources']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
events=(r/runs['repeatRun']/'Reference/replay699-events.txt').read_text(encoding='utf-8')
assert events.count('first native message ID-only/black publication/voice PASS')==2
assert events.count('held skip release rearmed native wait PASS')==2
assert 'two visits held skip/release/Confirm clean ROOM return PASS' in events
headless=[('PolicyA/user-profile-policy.json',22),('ReplayPolicyA/replay-policy.json',11),('MetadataA/replay-metadata.json',23),('HeaderA/collection-header.json',37),('ProjectionA/numeric-projection-tests.json',8)]
for path,n in headless:assert read(a/path)['status']=='PASS' and read(a/path)['checks']==n
audit=read(a/'source-audit.json');assert audit['status']=='PASS_SCOPED'
for fact in audit['facts']:assert sha(r/fact['path'])==fact['sha256']
assert 'User tests use normal presentation' in (r/'.github/workspace.instructions.md').read_text(encoding='utf-8')
# Construct a separate user-only launcher. Its check-only path never starts Unity.
launcher=r/'Tools/Automation/Launch-CodexRoom700.py';assert not launcher.exists()
launcher.write_text('''"""MANUAL USER ONLY. Agents may run --check-only, never launch this profile."""
from pathlib import Path
import json,hashlib,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
d=read(r/'Tools/Artifacts/Room700/adopted-room.json')
for pin in d['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
b=r/d['build'];identity=read(b/'execution.json');assert identity['status']=='PASS'
for key in ('repeatRun','galleryRun','musicRun','appendixRun','titleRun','extraRun'):
 e=read(r/d[key]/'execution.json');i=read(r/d[key]/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert '--user-room-presentation700' not in i['command']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(read(r/d['titleRun']/'intent.json')['command'])
cmd.remove('--canonical-diagnostic-quiet')
at=cmd.index('--canonical-field-report');del cmd[at:at+2]
cmd.append('--user-room-presentation700')
allowed={'--canonical-field-development','--canonical-title-development','--canonical-appends','--canonical-room689','--canonical-appendix691','--canonical-gallery693','--canonical-replay696','--canonical-replay-playback698','--canonical-frame-journal'}
assert not any(s.startswith('--canonical-') and s not in allowed for s in cmd)
assert all(s in cmd for s in allowed-{'--canonical-appends','--canonical-frame-journal'})
assert '--canonical-field-report' not in cmd and '--canonical-room689-test' not in cmd
if '--check-only' in sys.argv:
 print('PASS exact700 user-only launcher configuration; guarded evidence verified; no unguarded process launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
out=r/'Tools/Artifacts/Frontend576'/('CodexRoom700User-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
for flag,value in (('-logFile',out/'Quarantined-User-Player.log'),('--canonical-frame-journal',out/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
(out/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,userPresentation=True,agentMayRead=['launch.json','owned-process.json','numeric projection from Project-UserFrames700.py'],agentMustNotInspect=['Quarantined-User-Player.log','raw frame-journal.tsv labels','screen pixels','scene text','voices'],scope='Manual user normal Room presentation. Only the already admitted first Replay scene; other registered roots and shipping persistence remain refused. No diagnostic frame export.'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(out/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('User Room player launched with normal presentation. Test Gallery/Appendix and the first Replay preview; other Replay entries remain unsupported. Agents must use the separate guarded automation.')
''',encoding='utf-8')
wrapper=r/'Play Eushully Room Development.cmd';old=wrapper.read_text(encoding='utf-8');assert 'Launch-CodexReplay699.py' in old
(a/'prior-room-wrapper.cmd').write_text(old,encoding='utf-8');wrapper.write_text(old.replace('Launch-CodexReplay699.py','Launch-CodexRoom700.py'),encoding='utf-8')
paths=[b.relative_to(r).as_posix()+'/'+n for n in ('execution.json','intent.json')]+[path+'/'+n for path in runs.values() for n in ('execution.json','intent.json')]+['Tools/Artifacts/Room700/'+n for n in ('source-audit.json','acceptance-plan'+suffix+'.json','Acceptance'+suffix+'/stages.json')]+[launcher.relative_to(r).as_posix(),wrapper.relative_to(r).as_posix(),'Tools/Automation/Test-CodexRoom700.py','Tools/Automation/Test-CodexRoom694.py','Tools/Automation/Test-CodexTitle688.py']
create(a/'adopted-room.json',dict(build=b.relative_to(r).as_posix(),**runs,pins=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Guarded agent six-route verification; separate manual-only normal presentation command, never launched by agents. First registered source capability unchanged.'))
checks=[]
for command in [['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Launch-CodexRoom700.py','--check-only'],'C:\\Windows\\System32\\cmd.exe /d /s /c ""Play Eushully Room Development.cmd" --check-only"']:
 x=subprocess.run(command,cwd=r,capture_output=True,timeout=30);checks.append(dict(command=command,exit=x.returncode,stdout=x.stdout.decode('utf-8',errors='replace'),stderr=x.stderr.decode('utf-8',errors='replace')));assert x.returncode==0,checks[-1]
create(a/'launcher-check.json',dict(status='PASS',checks=checks,scope='Python and actual CMD user command configuration only; no unguarded player launched.'))
# Independent helper globals: ledger's per-row update float must not shadow functions.
src=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text(encoding='utf-8').replace('693','700').replace('FB-058','FB-065').replace('CodexRoom700Player','CodexRoom700Player')
exec(compile(src,'Ledger-Room700','exec'),{})
src=(r/'Tools/Automation/Record-CodexRoom694Status.py').read_text(encoding='utf-8').replace('694','700')
exec(compile(src,'Status-Room700','exec'),{})
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](r,'Doc/WorkflowFailures.json')
tooling=dict(status='TOOL_POLL_ERROR_RECOVERED',diagnostic='write_stdin failed: Unknown process id17115 after user Continue; not a game/headless failure.',recovery='Read completed PolicyA/run.json and user-profile-policy.json: build/run exit0,22checks PASS. No test repeated.',additionalDiscoveryError='Get-Content Tools/Artifacts/Room700/AcceptanceA/stages.json reported missing while the serial runner was still active. The runner writes that aggregate only at completion. Switched to reading completed per-run execution manifests; no test failure or retry.',scope='Tool process-handle/discovery delivery only; unchanged successful artifacts retained.')
create(a/'poll-delivery-error.json',tooling)
h['record_failure'](r,dict(test='Room700-poll-delivery',subsystem='Room700',build=None,classification='observed-failure',normalized_signature=tooling['diagnostic'],raw_signature=json.dumps(tooling),evidence=dict(path='Tools/Artifacts/Room700/poll-delivery-error.json',sha256=sha(a/'poll-delivery-error.json'))),registry);h['save'](r,'Doc/WorkflowFailures.json',registry)
fail={k:v for k,v in registry['entries'].items() if '700' in v.get('test','')}
# Status helper snapshot predates the final delivery error: retain it and add a complete snapshot.
create(a/'complete-failure-snapshot.json',fail)
scope='Separate explicit manual user normal Room presentation from always-guarded agent diagnostics; same exact first Replay source ID/hash/origin and ordinary registered dependency refusal. Four headless contracts and six same-binary guarded routes plus command-only manual launcher admission PASS. User normal pixels/text/voices not inspected or accepted by agents; visual/audio User test MUST. Broader Replay/loading2s/hard33ms/native/C3/shipping saves remain open.'
with (r/'Doc/EushullyRoom700.md').open('a',encoding='utf-8') as f:
 f.write('\n## Verified build and current test\n\n'+b.name+' build PASS; assembly `'+identity['assemblySha256']+'`. Headless22 user-profile policy,11 Replay/no-original-string-evaluation,23 metadata/refusal and37 bounded-header checks PASS. Same-binary guarded runs: '+', '.join(k+' '+format(read(r/path/'execution.json')['seconds'],'.2f')+'s PASS' for k,path in runs.items())+'. All guarded players retired, no changed pins; safe Title hash unchanged. Numeric repeat events:\n\n```text\n'+events+'\n```\n\n')
 f.write('Python and actual CMD check-only validation PASS. The root Room command now launches the explicit **user-only normal presentation** profile when the user runs it; agents must never launch that command without --check-only. Agent Test-CodexRoom700.py has an explicit pre-launch refusal of the user flag, and Replay fixture refuses the user profile. The user session has no diagnostic report/capture option and Capture refuses it before encoding. User-player log and raw journal labels are quarantined; only launch metadata and the numeric-only Project-UserFrames700.py output may be read by agents. Eight synthetic projection checks PASS, omitting all original string columns and rejecting nonfinite/truncated rows. No unguarded user process was launched in this milestone.\n\n')
 f.write('All failures retained (initial automatic rejection, recovered tool polling, loading/performance); FB-065 contains every complete measured >16.67ms row. Hard33ms/native/C3/loading2s remain open, no playtester. Automatic review approved the same preparation command only after static source-admission evidence and pure policy checks; source ID/hash/child guards never broadened. No new delegated session or cost/token claim.\n\n')
 f.write('Current User test **must**: close the old player and run Play Eushully Room Development.cmd. In Room, open Gallery and return, open Appendix and return, then select only the first Replay preview. Expect normal presentation rather than black/ID-only output; advance, hold/release Ctrl, complete and re-enter the same preview, then return to Room. Report only whether presentation/progression/return work; no scene screenshots/text/audio are needed. This is the required first visible/audio acceptance of the separate user profile; agents cannot perform it. Other Replay entries remain refused. Next actionable step: after that confirmation, audit bounded additional maintained Replay roots and their dependencies before expanding source admission; then Enhance/Clothing in Workshop Mode.\n')
paths=['Doc/EushullyRoom700.md']+['Tools/Artifacts/Room700/'+n for n in ('adopted-room.json','source-audit.json','launcher-check.json','complete-failure-snapshot.json','performance-summary.json','loading-observations.json','review-provenance-correction.json')]+['Tools/Artifacts/Room700/'+p for p,_ in headless]+['Tools/Artifacts/Room700Review/proposal-audit.json','Tools/Artifacts/Room700Review/automatic-approval-rejection.json']
create(a/'finalized.json',dict(status='PASS_SCOPED',scope=scope,build=b.relative_to(r).as_posix(),pins=[dict(path=p,sha256=sha(r/p)) for p in paths]))
summary='Codex700 (2026-10-24): user confirms699D and requests unguarded user tests, agents always guarded. Explicit manual-only user profile rejects diagnostics/capture/reference/batch; fresh real-image cache/normal shared text preparation/voice enabled only for user. Agent defaults remain guarded; exact first Replay ID/hash/origin and ordinary dependency admission unchanged.22+11+23+37 headless checks and six same-binary guarded routes PASS on '+b.name+'; Python/CMD user command check-only PASS, no unguarded player launched. Room wrapper adopts user-only normal presentation. Initial auto-review rejection retained; static audit/pure policy evidence preceded approved exact retry. User test MUST: Gallery/Appendix entry-return, first Replay only normal presentation/advance/Ctrl/re-entry/Room; agents cannot inspect that output. Next actionable step: bounded broader Replay dependency audit after visible/audio confirmation, then Enhance in Workshop Mode. All failures/slow rows FB-065 retained; loading2s/hard33ms/native/C3/shipping persistence OPEN, no playtester. See Doc/EushullyRoom700.md. No delegation/model/token/cost claim; dirty work/Claude records preserved.'
for path,entry in [('Doc/Plan.md',summary),('Doc/Game Systems/ResearchIndex.md','[Room700 separate user presentation and agent quarantine](../EushullyRoom700.md): user-only normal cache/text/voice path, unchanged source admission; four headless contracts/six guarded player routes/command-only user launcher validation PASS. User normal visual/audio confirmation MUST; agents always guarded.')]:
 p=r/path;s=p.read_text(encoding='utf-8');p.write_text(s.split('\n',1)[0]+'\n\n'+entry+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
for row in d['boundaries']:
 if row['id']=='Canonical Replay699 repeat and held skip':row['stages']['acceptance']='User confirms699D repeat/Ctrl2026-10-24; now requests normal user presentation, agents always guarded.';row['blockers']='Guarded repeat confirmed; normal user presentation/broader admission/native/loading remain separate.'
d['boundaries'].append(dict(id='Room700 user presentation separated from agent quarantine',manifest='Tools/Artifacts/Room700/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='Existing698 source/native evidence reused; no new native promotion',oracle='Synthetic command-policy/inverse source audit; user normal visual/audio remains manual',managed='22 user policy,11 Replay producer,23 metadata/refusal,37 header contracts PASS',unity='Six exact-binary guarded routes PASS; no unguarded agent run',production='User-only Room launcher normal presentation, command validation PASS; source admission unchanged, shipping saves disabled',acceptance='First normal user visual/audio test MUST; native/loading/performance/C3 open'),blockers='User normal presentation confirmation, broader Replay, Enhance/Clothing, Save/Load/completeness/loading2s before playtester.'))
proofs=[('Tools/Artifacts/Room700/'+p,p) for p,_ in headless]+[(path+'/execution.json',key) for key,path in runs.items()]+[('Tools/Artifacts/Room700/source-audit.json','Inverse/source-admission audit'),('Tools/Artifacts/Room700/launcher-check.json','User command-only launcher admission')]
for path,category in proofs:d['test_evidence'].append(dict(path=path,sha256=sha(r/path),category=category,scope=scope))
d['decisions']+=' User confirms699D and requests normal unguarded user tests while agents always guarded.700 separates profiles and blocks diagnostic capture in user mode. Guarded proofs PASS; actual user visual/audio pending. Source admission/loading/native/C3 unchanged.';update(p,d)
sources=[r/p['path'] for p in audit['facts']]+[r/'Ported Game/Assets/Scripts/Sys4UserRoomPresentation700.cs',r/'Tools/Probes/CombatBoundaryProbe/Room700PolicyTests.cs',r/'Tools/Probes/CombatBoundaryProbe/Program.cs',r/'.github/workspace.instructions.md',launcher,wrapper]+list((r/'Tools/Automation').glob('*700*.py'))
create(a/'source-snapshot.json',[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sorted(set(sources))])
session=dict(session_id='codex-room700-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(q)['seconds'] for q in (r/'Tools/Artifacts/Frontend576').glob('CodexRoom700*/execution.json')),automation_scope='Completed700 Unity build/guarded players only; excludes headless/docs/total cost.',provenance=dict(working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='No allowance counter'),verified_results=[dict(id=str(i),category=cat,scope=scope,evidence=dict(path=path,sha256=sha(r/path))) for i,(path,cat) in enumerate(proofs)],accepted_integrations=[],failure_ids=list(fail),subagents=[],delegation_reason='Primary owns coupled user/agent cache and presentation boundary integration/acceptance; no delegated session/model/context/token/cost claim.')
print(h['record_metrics'](r,session))
ids=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
 ident='codex-response-'+uuid.uuid4().hex;record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns='First normal user visual/audio confirmation pending; broader Replay, Enhance, Save/Load/completeness/loading2s/native/performance/C3 remain. No unguarded agent run/playtester/Claude return.',evidence=[dict(path='Tools/Artifacts/Room700/finalized.json',sha256=sha(a/'finalized.json'),scope=scope),dict(path='Tools/Artifacts/Room700/source-snapshot.json',sha256=sha(a/'source-snapshot.json'),scope='Historical700 source identities only.')])
 draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');create(draft,record)
 x=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],capture_output=True,timeout=60)
 (a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr);assert x.returncode==0,x.stderr.decode('utf-8');ids.append(ident)
create(a/'published-responses.json',ids);print('PASS700 adopted user-only launcher; agents remain guarded')
