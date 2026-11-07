"""Adopt the frozen verified binary; retain separate execution and fidelity claims."""
from pathlib import Path
import datetime,hashlib,json,re,runpy,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/Unified708';b=r/'Tools/Artifacts/Frontend576/CodexUnified708G'
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
def create(p,d):
 if p.exists():assert read(p)==d,p
 else:
  with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
def write(p,d):p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
py=['C:/Python314/python.exe','-I','-S','-B','-X','utf8']
assert read(a/'FinalG/result.json')['status']=='PASS'
identity=read(b/'execution.json');assert identity['status']=='PASS'
current={x['path']:x['sha256'] for x in read(b/'intent.json')['sources']}
assert all(sha(r/p)==v for p,v in current.items())
old={x['path']:x['sha256'] for x in read(r/'Tools/Artifacts/Frontend576/CodexOpcode707C/intent.json')['sources']}
changed=[p for p in current if current[p]!=old.get(p)]
expected=['Sys4CanonicalFieldDevelopment.cs','Sys4CanonicalScriptClosure.cs','CanonicalMap681.cs','CanonicalArenaExchange684.cs','CanonicalRouteDrivers.cs']
assert sorted(Path(p).name for p in changed)==sorted(expected) and not set(old)-set(current)
prior={x['path']:x['sha256'] for x in read(r/'Tools/Artifacts/Frontend576/CodexUnified708F/intent.json')['sources']}
assert [Path(p).name for p in current if current[p]!=prior.get(p)]==['CanonicalArenaExchange684.cs']
create(a/'source-audit.json',dict(status='PASS_SCOPED',changed=[pin(r/p) for p in changed],unchangedSourceCount=len(current)-len(changed),fToG='Only active-automation state>0 guard in Arena observer. No VM opcode, native integer kernel, protected admission/quarantine or shipping save changes.',scope='Explicit development shared Town/Map/Workshop preparation, existing686 first-run device profile, numeric Shop observation and source-proven Arena input driver. Defaults outside the development provider unchanged.',limits='Manual arena-trace684 intentionally retains old read-only choice-record observer after handoff. Extra diagnostic allocation/logging means it is not a performance baseline. Other freshHeldPoll=false callers remain an unverified ordering contract, not a reproduced failure.'))
subprocess.run(py+['Tools/Automation/Retain-Unified708.py'],check=True,cwd=r,timeout=120)
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
supplement=dict(status='RETAINED_WORKFLOW_FAILURES',failures=[
 dict(name='Premature ArenaC admission',error='Build execution.json/player not yet available; refused before player launch',capture='Original tool stderr was truncated; complete raw stderr unavailable. Empty run root retained; actual C2 is a separate completed failed attempt.',correction='Wait for fresh successful build result before any exact-player test.'),
 dict(name='Discovery and inline probes',error='Additional guessed source paths, Windows wildcard file paths, shell escaping and unmatched inline Python parenthesis failed read-only commands',capture='Complete raw terminal output not retained for every discovery command; known errors retained here without claiming complete capture.',correction='Discover paths with rg --files; use filename globs with an existing directory and standalone scripts.'),
 dict(name='Wrong diagnostic target',error='17526 was labeled SELBOMB; effective source identifies it as STATUS. Correct SELBOMB is17534.',correction='Literal FIELD C764 call and effective source identity checked; no gameplay implementation relied on the wrong label.'),
 dict(name='Interrupted F Replay',error='FAIL_EXIT after deliberate retirement of exact owned player during source review',evidence=pin(a/'f-source-review-stop.json'),correction='Retained as controlled source-review interruption, not game freeze. F never adopted; complete fresh G batch required.')])
create(a/'workflow-failure-supplement.json',supplement)
for path,test,signature in [
 (a/'workflow-failure-supplement.json','708-workflow-supplement','Read-only workflow/capture limitations and controlled F interruption retained'),
 (a/'PreparationD/run.json','708-preparation-D','Canonical script closure: town transition requires debug entry'),
 (a/'probe-encoding-failure.json','708-encoding','cp932 UnicodeDecodeError then stdout None; probe did not run'),
 (a/'probe-import-failure.json','708-import','Stock708Audit missing runtime namespace; build failed and probe did not run')]:
 # Earlier registration may already own the evidence: preserve its identity.
 ref=pin(path);owned=any(o['evidence']==ref for e in reg['entries'].values() for o in e['occurrences'].values())
 if not owned:h['record_failure'](r,dict(test=test,subsystem='Unified708',build=None,classification='workflow',normalized_signature=signature,raw_signature=signature,evidence=ref),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
sessions=[]
for name,file in [
 ('stock','rollout-2026-10-24T17-00-13-01a16e6d-350e-7811-ada1-270d72aad5d0.jsonl'),
 ('input','rollout-2026-10-24T19-57-35-01a16f0f-9a01-7321-921c-e0de6a293ea5.jsonl'),
 ('save-boundary','rollout-2026-10-24T20-23-10-01a16f27-0468-7263-acc2-2e6f9ef397ff.jsonl')]:
 p=Path('C:/Users/patri/.codex/sessions/2026/10/24')/file;data=p.read_bytes();rows=[(n,json.loads(s)) for n,s in enumerate(data.splitlines(),1)]
 turns=[dict(line=n,model=d['payload'].get('model'),effort=d['payload'].get('effort')) for n,d in rows if d['type']=='turn_context']
 assert turns and all(t['model']=='gpt-6-luna' and t['effort'] in ('medium','low') for t in turns)
 usages=[dict(line=n,info=d['payload']['info']) for n,d in rows if d['type']=='event_msg' and d['payload'].get('type')=='token_count' and d['payload'].get('info')]
 meta=next(d['payload'] for n,d in rows if d['type']=='session_meta')
 sessions.append(dict(task=name,requestedModel='gpt-6-luna',requestedEffort='medium',modelSelection='explicit spawn override',contextInheritance='none',sessionId=meta.get('id'),observed=dict(file=str(p),turns=turns,prefixBytes=len(data),prefixSha256=hashlib.sha256(data).hexdigest()),lastReportedUsage=usages[-1] if usages else None,scope='Recorded assignment/counters, not physical backend attestation or cost/savings. Fresh focused context, read-only research; primary integration and final acceptance.'))
create(a/'delegation-final.json',dict(status='PASS_RECORDED_ASSIGNMENT',sessions=sessions,primaryReview='Stock findings checked against effective numeric source and same-build live state. Input hypotheses independently falsified/refined through retained runs; final G exchange verified. Save709 is a boundary audit only, no implementation or native persistence acceptance.'))
stages=read(a/'AcceptanceG/stages.json');assert len(stages)==19 and all(x['exit']==0 for x in stages)
runs={x['stage']:r/'Tools/Artifacts/Frontend576'/x['run'] for x in stages}
runs.update(Arena=r/'Tools/Artifacts/Frontend576/CodexUnified708PlayerArenaG',Manual=r/'Tools/Artifacts/Frontend576/CodexUnified708PlayerManualG')
for label,path in runs.items():
 e=read(path/'execution.json');i=read(path/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 assert '--user-room-presentation700' not in i['command']
frame=runs['Arena']/'Reference/arena684-exchange-return.png'
assert sha(frame)=='257beff9dae3e4713f77b5b9b059f293a3d3958523f4cc34bf82ccf6ab136f59'
shop=runs['Church']/'Reference/shop682-entry.png'
assert sha(shop)=='ec91793d8f19f46fc921ac570dc4892df4ffe22c47b5db8fd9e41e55b326df27'
create(a/'visual-review.json',dict(status='PASS_SCOPED',newFrame=pin(frame),observation='Completed safe Field Mode frame reviewed once after recorded hash: returned arena field, movement grid, top controls and level64 selected participant shown; no dialogue/choice overlay visible in this sample. Not a full-match/transition or native pixel proof.',reusedFrame=pin(shop),reuse='Shop menu hash exactly matches inspected707C ordinary menu; prior observation reused.',quarantine='No Room/Gallery/Replay protected image or user output inspected.'))
stock={}
for label in ('Church','Map'):
 lines=[line for line in (runs[label]/'Player.log').read_text(errors='replace').splitlines() if 'Shop708 native catalog' in line]
 assert lines,label;stock[label]=dict(execution=pin(runs[label]/'execution.json'),observations=lines)
create(a/'live-stock-G.json',dict(status='PASS_SCOPED_NUMERIC_OBSERVATION',profiles=stock,interpretation='Workshop unwritten progression gate/all34 catalog cells zero; Map G7EA49=10/first15 base items populated. Effective SHINIT isolated execution agrees. No fabricated stock/state or native-original timing parity inferred.'))
result=runs['StateRead']/'Reference/workshop675-result.txt';comparison=runs['StateRead']/'Reference/workshop675-comparison.tsv'
assert 'action=verified-reconstruct' in result.read_text() and comparison.stat().st_size==0
create(a/'named-state-verification.json',dict(status='PASS_SCOPED',result=pin(result),comparison=pin(comparison),comparedFields=int(re.search(r'fields=(\d+)',result.read_text()).group(1)),scope='Independent exact-build initial named recipe outcome verified before local input. No arbitrary current-progress save, general owner serialization or active-session replacement.'))
setups=[]
for label,path in runs.items():
 for ms in re.findall(r'CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs=([0-9.]+)',(path/'Player.log').read_text(errors='replace')):setups.append(dict(stage=label,setupMs=float(ms)))
create(a/'loading-observations.json',dict(status='OPEN_2S_CEILING',setups=setups,scope='Setup counters only, not launch/action-to-ready loading. Two-second loading and representative active hard33ms gates remain open; no background playtester.'))
ref=pin(a/'loading-observations.json');sig='Unified708 setup still exceeds2s; end-to-end loading and performance remain open'
h['record_failure'](r,dict(test='Unified708-loading',subsystem='Unified708',build=b.name,classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=ref),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
ledger=read(r/'Doc/FrameBudgetLedger.json');entry=next(x for x in ledger['entries'] if x['id']=='FB-073')
create(a/'performance-summary.json',dict(status='OPEN_HARD_33MS',ledger='FB-073',observations=entry['observations'],scope='Every complete measured >16.67ms row retained, including failed diagnostics; mixed setup/capture/active costs. Does not pass33ms or native timing.'))
failed={k:v for k,v in reg['entries'].items() if v['subsystem'] in ('Unified708','Room708')};create(a/'complete-failure-snapshot.json',failed)
def manual(label,room=False):
 cmd=list(read(runs[label]/'intent.json')['command'])
 for flag in ('--canonical-diagnostic-quiet','--canonical-opcode-audit707'):
  cmd=[x for x in cmd if x!=flag]
 if room:
  while '--canonical-field-report' in cmd:
   n=cmd.index('--canonical-field-report');del cmd[n:n+2]
  cmd+=['--user-room-presentation700']
 return cmd
profiles={}
for mode,label,scope in [
 ('field','Field','Canonical Field Mode initial entry'),('dungeon','Dungeon','Authored debug dungeon Field Mode'),('shina','Shina','Authored Shina debug Field Mode'),('generated','Generated','Fresh YAML-generated debug Field Mode'),
 ('map','MapEntry','Map Mode ALLMAP normal local entry'),('arena','ArenaEntry','Map Mode Arena diagnostic trace entry; passive choice logging remains enabled, not a performance baseline'),
 ('workshop','Manual','Workshop Mode normal Enhance board entry with diagnostic inputs detached'),('state','StateRead','Verified build-specific initial Workshop Mode recipe reconstruction; not arbitrary current progress'),
 ('title','RoomTitle','Title entry and normal user Room presentation; agents command-check only'),('room','RoomTitle','Title entry and normal user Room presentation; agents command-check only')]:
 profiles[mode]=dict(command=manual(label,mode in ('title','room')),verificationRuns=[runs[label].relative_to(r).as_posix()],scope=scope,message='Opening '+scope+'.')
slot=r/'Ported Game/Saves/DevelopmentWorkshop675/reference708G.wds';assert slot.is_file()
pins=[pin(b/'execution.json'),pin(b/'intent.json'),pin(a/'FinalG/result.json'),pin(a/'source-audit.json'),pin(a/'AuditG/coverage-summary.json'),pin(slot)]
for path in runs.values():pins.extend(pin(path/n) for n in ('intent.json','execution.json'))
layers=set()
for mode,profile in profiles.items():
 cmd=profile['command']
 if '--canonical-debug-field-layer' in cmd:
  layers.add(Path(cmd[cmd.index('--canonical-debug-field-layer')+1]))
for layer in sorted(layers):
 assert layer.is_relative_to(r/'Tools/Artifacts')
 pins.extend(pin(p) for p in sorted(layer.rglob('*')) if p.is_file())
create(a/'adopted.json',dict(build=b.relative_to(r).as_posix(),pins=pins,profiles=profiles))
wrappers={
 'Play Canonical FIELD Development.cmd':'field','Play Debug Field Map.cmd':'dungeon','Play Debug Field Map (Shina).cmd':'shina','Play Debug Field Map (Generated).cmd':'generated',
 'Play Map Mode Development.cmd':'map','Play Map Mode Development Arena Transition.cmd':'arena','Play Map Mode Development Arena Trace.cmd':'arena',
 'Play Workshop Mode Development.cmd':'workshop','Play Workshop Mode Development State.cmd':'state','Play Extra Stories Development.cmd':'title','Play Eushully Room Development.cmd':'room'}
backup=a/'prior-wrappers';backup.mkdir(exist_ok=True)
assert {p.name for p in r.glob('Play*.cmd')}==set(wrappers),'Unexpected development wrapper inventory'
for name,mode in wrappers.items():
 p=r/name;before=backup/name
 if not before.exists():
  with before.open('xb') as f:f.write(p.read_bytes())
 p.write_text('@echo off\npushd "%~dp0"\n"C:\\Python314\\python.exe" -I -S -B -X utf8 "Tools\\Automation\\Launch-Unified708.py" '+mode+' %*\nset "launch_status=%errorlevel%"\npopd\nexit /b %launch_status%\n',encoding='utf-8')
checks=[]
for mode in profiles:
 cmd=py+['Tools/Automation/Launch-Unified708.py',mode,'--check-only'];x=subprocess.run(cmd,cwd=r,capture_output=True,timeout=150)
 checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode(errors='replace'),stderr=x.stderr.decode(errors='replace')));assert x.returncode==0,checks[-1]
for name in wrappers:
 cmd='C:\\Windows\\System32\\cmd.exe /d /s /c ""'+name+'" --check-only"';x=subprocess.run(cmd,cwd=r,capture_output=True,timeout=150)
 checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode(errors='replace'),stderr=x.stderr.decode(errors='replace')));assert x.returncode==0,checks[-1]
create(a/'launcher-check.json',dict(status='PASS',checks=checks,scope='10 Python profiles and11 actual CMD wrappers, check-only. Room/Title unguarded user players never launched; all agent tests guarded.'))
coverage=read(a/'AuditG/coverage-summary.json');n=coverage['observedRegisteredLowerBound']
scope=f'One708G development binary:20 audit-enabled bounded guarded routes plus default-off Workshop entry PASS; all11 current Play launchers share it. Real highest-roster80/64/52 Arena BTL exchange and Field return included. At least{n}/437 registered IDs observed;68 complete native contracts unchanged.48 preparation and4 isolated Shop gate checks, unchanged source-guard suites PASS. Workshop/Map stock difference confirmed as authored profile state, not binary inconsistency. Fresh reference708G recipe reconstructed/verified before input.'
limits='Execution counts are not native semantic acceptance. One exchange is not a complete automated Arena win/reward/unlock/Town return. Full canonical current-progress Save/Load and native slots, unknown opcodes/operand cases, native graphics/audio/timing, loading2s, hard33ms and C3 remain open; no background playtester.'
user='User test MUST: close the older player, run Play Workshop Mode Development.cmd and check Enhance -> Workshop -> Town -> Church, Sell/Uncurse and reopen. Then use Play Map Mode Development.cmd and check Town/Church Buy stock. Verify ordinary visible transitions on this shared build; report any gate. No protected screenshots or dialogue needed.'
nextstep='Next actionable step: implement the opt-in canonical Workshop current-progress Save/Load boundary using the709 owner audit, verifying a reconstructed candidate before replacing the session; shipping Save/Load stays disabled.'
p=r/'Doc/Unified708.md';s=p.read_text();marker='\n## Verified shared build708G\n'
if marker not in s:
 s=s.replace('# Shared development build708 — in progress','# Shared development build708 — verified development scope').replace('Existing launchers remain adopted707/older until the replacement passes its own admission and routes.','All11 development launchers now adopt the verified708G binary. Earlier investigation notes below describe retained intermediate evidence; the final result is recorded at the end.').replace('Two bounded fresh-context investigations','Three bounded fresh-context investigations').replace('stock gates and Arena input.','stock gates, Arena input and the subsequent native Save/Load boundary.').replace('Live Shop values and execution timing still require the same-build comparison.','The final same-build comparison confirms the gate/catalog difference; exact original-engine SHINIT timing is not separately proved.').replace('Its outcome remains pending here; the corrected observer must use the non-kernel cleanup boundary and actual predicate/selected value.','E failed because that write was kernel-invisible; G observes the non-kernel cleanup boundary with the actual predicate/selected value and passes.').replace('Actual Unity profile verification is still required.','Final708G Unity profile verification passes as scoped below.')
 p.write_text(s+marker+'\n'+scope+'\n\n'+limits+'\n\nManual Arena Trace retains intentional read-only choice logging and is not a performance baseline. The new input observer/assertion is active only during automation; the integer kernel remains enabled. Earlier failed hypotheses and the deliberately interrupted F run remain retained, not counted as passes. See [all437-row audit](Opcode708Audit.md), failure/slow-frame evidence under Tools/Artifacts/Unified708 and [Save709 boundary audit](../Tools/Artifacts/Save709/boundary-audit.json).\n\n'+user+'\n\n'+nextstep+'\n',encoding='utf-8')
paths=[a/'source-audit.json',a/'AuditG/coverage-summary.json',a/'AuditG/opcode-coverage.csv',a/'FinalG/result.json',a/'launcher-check.json',a/'adopted.json',a/'live-stock-G.json',a/'named-state-verification.json',a/'visual-review.json',a/'complete-failure-snapshot.json',a/'workflow-failure-supplement.json',a/'performance-summary.json',a/'loading-observations.json',a/'delegation-final.json',a/'PreparationE/unified-preparation.json',a/'StockPolicyE/stock-gates.json',a/'input-final-review.json',a/'stock-consumer.json',a/'stock-profile.json',r/'Tools/Artifacts/Arena686/native-first-run-proof.json',r/'Tools/Artifacts/Save709/boundary-audit.json',r/'Doc/Unified708.md',r/'Doc/Opcode708Audit.md',r/'Doc/Save709.md']
create(a/'finalized.json',dict(status='PASS_SCOPED_SHARED_BUILD_PARTIAL_OPCODE_AUDIT',scope=scope,limits=limits,pins=[pin(p) for p in paths]))
toolSources=['Prepare-Unified708.py','Retain-Unified708.py','Run-Unified708Acceptance.py','Run-Unified708FinalVerification.py','Test-Unified708Entry.py','Test-Unified708State.py','Inspect-Unified708.py','Aggregate-Unified708.py','Launch-Unified708.py','Finalize-Unified708.py']
probeSources=['Stock708Audit.cs','Unified708PreparationTests.cs','Program.cs']
create(a/'source-snapshot.json',[pin(r/p) for p in changed]+[pin(r/'Tools/Automation'/p) for p in toolSources]+[pin(r/'Tools/Probes/CombatBoundaryProbe'/p) for p in probeSources]+[pin(r/p) for p in wrappers])
summary='Codex708 (2026-10-24): '+scope+' '+limits+' '+user+' '+nextstep
p=r/'Doc/Plan.md';s=p.read_text()
if 'Codex708 (2026-10-24):' not in s:p.write_text(s.split('\n',1)[0]+'\n\n'+summary+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/Game Systems/ResearchIndex.md';s=p.read_text()
if '[Shared708G development build]' not in s:p.write_text(s.split('\n',1)[0]+'\n\n[Shared708G development build](../Opcode708Audit.md): '+scope+' '+limits+' [Current-progress Save709 boundary](../Save709.md) is next.\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
if not any(x['id']=='Unified708 shared development build' for x in d['boundaries']):
 for row in d['boundaries']:
  if row['id']=='Opcode707 shared-build audit and Workshop Church':row['stages']['acceptance']='User confirms707C Church entry, Sell/Uncurse and return2026-10-24; shared708G normal-presentation check is separate.'
 d['boundaries'].append(dict(id='Unified708 shared development build',manifest='Tools/Artifacts/Unified708/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='68/437 complete contracts unchanged; source-derived startup/menu/sole-command boundaries',oracle='All437 rows retained; numeric stock gates and independent recipe comparison',managed='48 cold preparation +4 Shop gate cases and unchanged source guards PASS',unity='20 audited guarded routes plus default-off normal Workshop entry PASS; one exact binary',production='All11 manual development wrappers adopt708G; command-only checks PASS; shipping persistence disabled',acceptance='Shared build normal-presentation/cross-mode User test MUST; opcode/native/C3 acceptance remains open'),blockers=limits+' '+nextstep))
 proofpaths=[(a/'FinalG/result.json','Same-binary integration'),(a/'PreparationE/unified-preparation.json','Development preparation'),(a/'StockPolicyE/stock-gates.json','Numeric Shop gates'),(a/'launcher-check.json','Command-only launch admission')]+[(path/'execution.json',label) for label,path in runs.items()]
 for p,cat in proofpaths:d['test_evidence'].append(dict(**pin(p),category=cat,scope=scope))
 d['decisions']+=' User2026-10-24 requests complete shared build/opcode audit before Save/Load/performance.708G consolidates11 launchers; all437 semantic states remain explicit.';write(r/'Doc/ProjectProgress.metadata.json',d)
else:proofpaths=[(a/'FinalG/result.json','Same-binary integration'),(a/'PreparationE/unified-preparation.json','Development preparation'),(a/'StockPolicyE/stock-gates.json','Numeric Shop gates'),(a/'launcher-check.json','Command-only launch admission')]+[(path/'execution.json',label) for label,path in runs.items()]
metrics=dict(session_id='codex-unified708-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(p).get('seconds') or 0 for p in (r/'Tools/Artifacts/Frontend576').glob('CodexUnified708*/execution.json')),automation_scope='Completed708 builds and players; separate from wall time and headless checks.',provenance=dict(automation_seconds='Completed execution counters',working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='No available counter'),verified_results=[dict(id=str(i),category=cat,scope=scope,evidence=pin(p)) for i,(p,cat) in enumerate(proofpaths)],unacceptedAuditEvidence=pin(a/'AuditG/coverage-summary.json'),accepted_integrations=[],failure_ids=list(failed),subagents=sessions,delegation_reason='Independent fresh Luna Medium stock/input/native-save boundary reviews; primary architecture, fixes, failure interpretation, build/tests, integration and acceptance.')
print(h['record_metrics'](r,metrics))
if not (a/'published-responses.json').exists():
 ids=[]
 for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
  ident='codex-response-'+uuid.uuid4().hex;record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns=limits,evidence=[dict(**pin(a/'finalized.json'),scope=scope),dict(**pin(a/'source-snapshot.json'),scope='Historical708 source and manual wrapper snapshot')]);draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');create(draft,record)
  x=subprocess.run(py+['Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],cwd=r,capture_output=True,timeout=90)
  (a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr);assert x.returncode==0,x.stderr.decode(errors='replace');ids.append(ident)
 create(a/'published-responses.json',ids)
print('PASS708G adopted; shared user smoke test MUST; Save709 next; native/performance/C3 open')
