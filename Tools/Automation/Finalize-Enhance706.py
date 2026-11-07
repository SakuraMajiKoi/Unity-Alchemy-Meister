"""Publish the complete reachable Enhance interaction proof and exact manual build."""
from pathlib import Path
import datetime,hashlib,json,re,runpy,subprocess,uuid
r=Path.cwd();a=r/'Tools/Artifacts/Enhance706';b=r/'Tools/Artifacts/Frontend576/CodexEnhance706C'
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
def create(p,d):
 with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
def write(p,d):p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
assert not (a/'finalized.json').exists()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
stages=read(a/'AcceptanceC/stages.json');assert len(stages)==4 and all(s.get('exit',0)==0 and s.get('status','PASS')=='PASS' for s in stages)
runs={name:'Tools/Artifacts/Frontend576/'+run for name,run in [('entry','CodexEnhance706PlayerEntryC'),('interactions','CodexEnhance706PlayerC'),('craft','CodexEnhance706PlayerCraftC'),('title','CodexEnhance706PlayerTitleC')]}
for name,path in runs.items():
 e=read(r/path/'execution.json');i=read(r/path/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 assert '--user-room-presentation700' not in i['command']
for p in read(b/'intent.json')['sources']:assert sha(r/p['path'])==p['sha256']
events=r/runs['interactions']/'Reference/enhance706-events.txt';text=events.read_text()
expected='Enhance706 interactions PASS clothes=23 purchases=30 priceCells=646 skills=8 optionChecks=3 gemChecks=1 remainingLocked=0'
assert expected in text and 'completed board native start return PASS marker=31' in text and 'gem insertion/removal conservation PASS item=271' in text
assert read(a/'PolicyC/enhance-movie-policy.json')['checks']==11
old={p['path']:p['sha256'] for p in read(r/'Tools/Artifacts/Frontend576/CodexEnhance705C/intent.json')['sources']};new={p['path']:p['sha256'] for p in read(b/'intent.json')['sources']}
changed=[p for p in new if new[p]!=old.get(p)]
assert sorted(Path(p).name for p in changed)==sorted(['CanonicalEnhance706.cs','Sys4CanonicalFieldDevelopment.cs','Sys4CanonicalEnhanceMovies706.cs','Sys4CanonicalSession.cs']) and not set(old)-set(new)
guards=[]
for name in ['Sys4CanonicalRegisteredSources.cs','Sys4CanonicalScenarioSourceGuard.cs','Sys4CanonicalAdvText.cs','Sys4NativeAdvText.cs','Sys4CanonicalGallery693.cs','Sys4CanonicalReplayPlayback698.cs','Sys4Vm.NativeSurfaces.cs','Sys4CanonicalBootstrapClient.cs','Sys4CanonicalScriptClosure.cs','Sys4PreparedBattleMovieRuntime.cs','Sys4CanonicalEnhancePreparation705.cs']:
 p=r/'Ported Game/Assets/Scripts'/name;assert sha(p)==old[p.relative_to(r).as_posix()];guards.append(pin(p))
create(a/'source-audit.json',dict(status='PASS_SCOPED',changed=changed,unchangedOwners=guards,scope='Workshop-only authored purchase feedback source admitted before gameplay through existing movie owner. All gameplay arithmetic/flags/stock/skills, native opcodes/movie backend, source admission, quarantine and shipping saves unchanged. Other changes are explicit input-only interaction fixture/dispatch.'))
for filename,expectedHash in [('enhance706-progress.png','502234eef95015771ebc0d3b58bafe467f6148113899fd9de24d943da8e14097'),('enhance706-inserted-gem.png','dc6c9d95e59a4198205854dfdb600af53a7839ebbede8a557eb1580dfae1d001')]:assert sha(r/runs['interactions']/'Reference'/filename)==expectedHash
create(a/'visual-review.json',dict(status='PASS_SCOPED',frames=[pin(r/runs['interactions']/'Reference'/n) for n in ('enhance706-progress.png','enhance706-inserted-gem.png')],scope='Each hash inspected once after completed/pinned run: connected full board, start marker, unlocked socket controls and inserted Gem icon. Safe Workshop UI only. User/native presentation comparison remains required.'))
# Retain all completed attempts before finalizing their pins.
subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Retain-Enhance706.py'],check=True,cwd=r,timeout=60)
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
setups=[]
for p in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexEnhance706Player*/Player.log')):
 for ms in re.findall(r'CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs=([0-9.]+)',p.read_text(errors='replace')):setups.append(dict(run=p.parent.relative_to(r).as_posix(),setupMs=float(ms)))
create(a/'loading-observations.json',dict(status='OPEN_2S_CEILING',setups=setups,scope='Setup observations only; original-equivalent2s loading requirement remains open, no background playtester.'))
sig='Enhance706 setup/loading prerequisite remains above2s'
h['record_failure'](r,dict(test='Enhance706-loading',subsystem='Enhance706',build=b.name,classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=pin(a/'loading-observations.json')),reg);h['save'](r,'Doc/WorkflowFailures.json',reg)
fail={k:v for k,v in reg['entries'].items() if v['subsystem'] in ('Enhance706','Room706')};create(a/'complete-failure-snapshot.json',fail)
ledger=read(r/'Doc/FrameBudgetLedger.json');entry=next(e for e in ledger['entries'] if e['id']=='FB-071');entry['title']='Enhance706 native Workshop clothing/board/purchase/options/Gem interactions and exact-binary regressions';entry['match']={'driver':'canonical-enhance706'};write(r/'Doc/FrameBudgetLedger.json',ledger);create(a/'performance-summary.json',dict(status='OPEN_HARD_33MS',observations=entry['observations']))
# Explicit requested/observed model, fresh context and reported input/cache counters.
pre=read(a/'delegation-preflight.json');p=Path(pre['observed']['file']);data=p.read_bytes();rows=[(n,json.loads(s)) for n,s in enumerate(data.splitlines(),1)]
turns=[dict(line=n,model=d['payload'].get('model'),effort=d['payload'].get('effort')) for n,d in rows if d['type']=='turn_context'];assert turns and all(t['model']=='gpt-6-luna' and t['effort']=='medium' for t in turns)
usage=[dict(line=n,info=d['payload']['info']) for n,d in rows if d['type']=='event_msg' and d['payload'].get('type')=='token_count' and d['payload'].get('info')]
delegation=dict(requestedModel='gpt-6-luna',requestedEffort='medium',contextInheritance='none',sessionId=pre['sessionId'],observed=dict(file=str(p),turns=turns,prefixBytes=len(data),prefixSha256=hashlib.sha256(data).hexdigest()),lastReportedUsage=usage[-1] if usage else None,scope='Recorded assignment/counters, not physical backend attestation, cost or savings. Two bounded option/reset numeric reviews only; primary owns code, independent equations, actual UI execution and acceptance.')
create(a/'delegation-final.json',delegation)
create(a/'adopted-workshop.json',dict(build=b.relative_to(r).as_posix(),runs=runs,pins=[pin(p) for p in [b/'execution.json',b/'intent.json',a/'source-audit.json',a/'PolicyC/enhance-movie-policy.json',a/'AcceptanceC/stages.json']+[r/path/n for path in runs.values() for n in ('execution.json','intent.json')]]))
launcher=r/'Tools/Automation/Launch-Enhance706.py';assert not launcher.exists()
s=(r/'Tools/Automation/Launch-Enhance705.py').read_text().replace('Tools/Artifacts/Enhance705/adopted-workshop.json','Tools/Artifacts/Enhance706/adopted-workshop.json').replace('exact705C','exact706C').replace('CodexEnhance705User-','CodexEnhance706User-')
launcher.write_text(s,encoding='utf-8')
wrapper=r/'Play Workshop Mode Development.cmd';(a/'prior-workshop-wrapper.cmd').write_bytes(wrapper.read_bytes());wrapper.write_text(wrapper.read_text().replace('Launch-Enhance705.py','Launch-Enhance706.py'),encoding='utf-8')
checks=[]
for cmd in [['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(launcher),'--check-only'],'C:\\Windows\\System32\\cmd.exe /d /s /c ""Play Workshop Mode Development.cmd" --check-only"']:
 x=subprocess.run(cmd,cwd=r,capture_output=True,timeout=60);checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode(errors='replace'),stderr=x.stderr.decode(errors='replace')));assert x.returncode==0,checks[-1]
create(a/'launcher-check.json',dict(status='PASS',checks=checks,scope='Python/CMD command-only admission; no manual user player launched. Verified fresh initial Enhance board route, transaction driver not enabled for user.'))
scope='Exact706C native UI PASS:23 available base outfits/character and clothing-page cycles, clothing cancel,30 initial-outfit purchases/full39-node board,646 independently computed distance prices, exact money/two-material debits and unrelated-stock invariance,8 permanent Skills/discovery,3 option checks including first-run rejection, Gem271 cancel/insertion/removal conservation, final native marker return31.11 movie-family/resource/refusal checks and four same-binary entry/interactions/Workshop-return/Title routes PASS. Gameplay state/scripts unchanged; only missing authored80x80 purchase movie preparation corrected.'
limits='Not all26 layouts fully progressed; later-run option caps, every Gem/overflow/payment rejection, native persistence/audio/pixel equivalence, hard33ms/loading2s/C3 remain open. No shipping save/load or background playtester.'
user='User test MUST: close the previous player and run Play Workshop Mode Development.cmd. In Enhance, purchase nodes, inspect the changing price/material requirements, toggle options, swap Gems when a socket is open, change clothing/pages, and return/re-enter. Purchases should animate and return control without freezing. The launcher starts fresh development state; shipping saves remain disabled.'
next_step='Next actionable step: after the combined Enhance confirmation, audit the native Save/Load entry boundaries and complete canonical persistent gameplay owners, then implement the first safe opt-in development save/load transition under Ported Game/Saves/.'
with (r/'Doc/Enhance706.md').open('a',encoding='utf-8') as f:f.write('\n## Verified706C\n\n'+scope+'\n\n'+limits+'\n\nAssembly '+identity['assemblySha256']+'. Initial outfit101 spent90580 of96970, finished6390; start31 and all39 populated nodes unlocked. The first missing17503/MVS902.MPG gate is retained; complete authored3464 load,3440 create80x80, play/wait/release lifetime now prepare through the existing canonical movie owner only for Workshop profiles. Native completion4318/4324/4340 calls the same start initializer4FA8; live marker31 confirmed. The option dialog closes with changes retained; free off/on and run1 second-active rejection verified. Two safe completed hashes inspected once. All owned players retired, unchanged pins, familiar launcher uses exact verified initial entry with local control, no transaction automation for user. Python/CMD check-only PASS. FB-071 retains every complete >16.67ms row including failures; hard33ms and loading2s remain open.\n\n'+user+'\n\n'+next_step+'\n')
paths=[r/'Doc/Enhance706.md',a/'source-audit.json',a/'visual-review.json',a/'launcher-check.json',a/'adopted-workshop.json',a/'PolicyC/enhance-movie-policy.json',a/'complete-failure-snapshot.json',a/'performance-summary.json',a/'loading-observations.json',a/'delegation-final.json',a/'option-contract-review.md',a/'option-reset-followup.md',events]
create(a/'finalized.json',dict(status='PASS_SCOPED',scope=scope,limits=limits,pins=[pin(p) for p in paths]))
summary='Codex706 (2026-10-24): user confirms705 entry. '+scope+' '+limits+' Workshop launcher adopts706C after command-only checks. Combined Enhance User test MUST. '+next_step+' Dirty work/Claude records preserved; one verified fresh Luna Medium review with context/input/cache metrics, primary owns integration.'
for path,text in [('Doc/Plan.md',summary),('Doc/Game Systems/ResearchIndex.md','[Enhance706 full initial board](../Enhance706.md): '+scope+' '+limits+' Combined presentation confirmation pending; Save/Load follows.')]:
 p=r/path;s=p.read_text();p.write_text(s.split('\n',1)[0]+'\n\n'+text+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
for row in d['boundaries']:
 if row['id']=='Enhance705 native board entry':row['stages']['acceptance']='User confirms initial native Enhance entry2026-10-24;706 follows with transactions.';row['blockers']='Complete Enhance interaction/native/loading/performance/save acceptance remains separate.'
d['boundaries'].append(dict(id='Enhance706 complete initial board interactions',manifest='Tools/Artifacts/Enhance706/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='Existing VM/image/movie/FIFO contracts reused; no full native promotion',oracle='Independent Dijkstra prices compared646 native-script cells; exact transaction/stock/skill/option/Gem assertions',managed='11 movie source/lifetime/refusal checks PASS',unity='Four same706C owned routes PASS; initial outfit fully progressed and start marker restored',production='Manual Workshop launcher exact initial-entry route + command-only checks PASS',acceptance='Combined user Enhance interaction confirmation MUST'),blockers=limits+' '+next_step))
proofs=[(a/'PolicyC/enhance-movie-policy.json','Movie source policy'),(a/'source-audit.json','Source audit'),(a/'launcher-check.json','Command-only admission')]+[(r/path/'execution.json',name) for name,path in runs.items()]
for p,category in proofs:d['test_evidence'].append(dict(**pin(p),category=category,scope=scope))
d['decisions']+=' User2026-10-24 confirms705 entry.706 verifies all30 initial-outfit purchases/full board and native return31; manual confirmation and broader edge/native/loading/performance/save gates retained.';write(r/'Doc/ProjectProgress.metadata.json',d)
sources=[r/p for p in changed]+[launcher,wrapper,Path(__file__).resolve(),r/'Tools/Automation/Test-Enhance706.py',r/'Tools/Probes/CombatBoundaryProbe/Enhance706Tests.cs',r/'Tools/Probes/CombatBoundaryProbe/Program.cs'];create(a/'source-snapshot.json',[pin(p) for p in sources])
metrics=dict(session_id='codex-enhance706-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(p).get('seconds') or 0 for p in (r/'Tools/Artifacts/Frontend576').glob('CodexEnhance706*/execution.json')),automation_scope='Completed706 builds/players only, excluding headless and research.',provenance=dict(automation_seconds='Completed execution counters',working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='No allowance counter'),verified_results=[dict(id=str(i),category=cat,scope=scope,evidence=pin(p)) for i,(p,cat) in enumerate(proofs)],accepted_integrations=[],failure_ids=list(fail),subagents=[delegation],delegation_reason='Bounded independent option/reset review; primary owns source analysis, preparation correction, equations, live integration/review and acceptance.')
print(h['record_metrics'](r,metrics));ids=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
 ident='codex-response-'+uuid.uuid4().hex;record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns=limits,evidence=[dict(**pin(a/'finalized.json'),scope=scope),dict(**pin(a/'source-snapshot.json'),scope='Historical706 source snapshot.')]);draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');create(draft,record)
 x=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],capture_output=True,timeout=60);(a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr);assert x.returncode==0,x.stderr.decode(errors='replace');ids.append(ident)
create(a/'published-responses.json',ids);print('PASS706 complete initial Enhance board/transaction proof adopted; combined user check then Save/Load audit')
