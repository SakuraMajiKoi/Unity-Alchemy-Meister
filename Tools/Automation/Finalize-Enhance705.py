"""Publish the verified Enhance entry boundary; transactions remain a later batch."""
from pathlib import Path
import datetime, hashlib, json, re, runpy, subprocess, uuid
r=Path.cwd();a=r/'Tools/Artifacts/Enhance705';b=r/'Tools/Artifacts/Frontend576/CodexEnhance705C'
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
def create(p,d):
 with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
def write(p,d):p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
assert not (a/'finalized.json').exists()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
stages=read(a/'AcceptanceC/stages.json');assert len(stages)==2 and all(s['exit']==0 for s in stages)
runs={'entry':'Tools/Artifacts/Frontend576/CodexEnhance705PlayerC','craft':'Tools/Artifacts/Frontend576/CodexEnhance705PlayerCraftC'}
for name,path in runs.items():
 e=read(r/path/'execution.json');i=read(r/path/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 assert '--user-room-presentation700' not in i['command']
for p in read(b/'intent.json')['sources']:assert sha(r/p['path'])==p['sha256']
policy=read(a/'PolicyC/enhance-policy.json');assert policy['checks']==31 and len(policy['baseAtlases'])==23 and len(policy['mountedAtlases'])==26
events=(r/runs['entry']/'Reference/enhance705-events.txt').read_text();assert 'native board ready PASS clothing=101 unlocked=1 last=31 money=96970' in events
frame=r/runs['entry']/'Reference/enhance705-board.png';assert sha(frame)=='989c466c8c6beae355c2e9a89c063a8415538f47c3c5bd27c37b8dec059531a8'
old={p['path']:p['sha256'] for p in read(r/'Tools/Artifacts/Frontend576/CodexCollection704I/intent.json')['sources']}
new={p['path']:p['sha256'] for p in read(b/'intent.json')['sources']};changed=[p for p in new if new[p]!=old.get(p)]
assert sorted(Path(p).name for p in changed)==sorted(['CanonicalEnhance705.cs','Sys4CanonicalFieldDevelopment.cs','Sys4CanonicalWorkshopPreparation674.cs','Sys4CanonicalEnhancePreparation705.cs']) and not set(old)-set(new)
guard=[]
for name in ['Sys4CanonicalRegisteredSources.cs','Sys4CanonicalScenarioSourceGuard.cs','Sys4CanonicalAdvText.cs','Sys4NativeAdvText.cs','Sys4CanonicalGallery693.cs','Sys4CanonicalReplayPlayback698.cs','Sys4Vm.NativeSurfaces.cs','Sys4CanonicalBootstrapClient.cs','Sys4CanonicalScriptClosure.cs']:
 p=r/'Ported Game/Assets/Scripts'/name;assert sha(p)==old[p.relative_to(r).as_posix()];guard.append(pin(p))
create(a/'source-audit.json',dict(status='PASS_SCOPED',changed=changed,unchangedOwners=guard,scope='Only Workshop image plan adds authored COINIT atlas family; native opcodes, gameplay flags/transactions, source admission, quarantine and shipping saves unchanged. Remaining runtime changes are opt-in native input fixture and exact first-Present publication fence.'))
src=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text().replace('693','705').replace('FB-058','FB-070').replace('CodexRoom705Player','CodexEnhance705Player').replace('Tools/Artifacts/Room705','Tools/Artifacts/Enhance705')
exec(compile(src,'LedgerEnhance705','exec'),{})
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
setups=[]
for p in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexEnhance705Player*/Player.log')):
 for ms in re.findall(r'CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs=([0-9.]+)',p.read_text(errors='replace')):setups.append(dict(run=p.parent.relative_to(r).as_posix(),setupMs=float(ms)))
create(a/'loading-observations.json',dict(status='FAIL_2S_CEILING',setups=setups,scope='Setup diagnostics only; full loading/2s ceiling remains open, no background playtester.'))
sig='Enhance705 setup remains above2s; loading prerequisite open'
h['record_failure'](r,dict(test='Enhance705-loading',subsystem='Enhance705',build=b.name,classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=pin(a/'loading-observations.json')),reg);h['save'](r,'Doc/WorkflowFailures.json',reg)
fail={k:v for k,v in reg['entries'].items() if v['subsystem'] in ('Enhance705','Room705')};create(a/'complete-failure-snapshot.json',fail)
entry=next(e for e in read(r/'Doc/FrameBudgetLedger.json')['entries'] if e['id']=='FB-070');create(a/'performance-summary.json',dict(status='OPEN_HARD_33MS',observations=entry['observations']))
create(a/'adopted-workshop.json',dict(build=b.relative_to(r).as_posix(),runs=runs,pins=[pin(p) for p in [b/'execution.json',b/'intent.json',a/'source-audit.json',a/'PolicyC/enhance-policy.json',a/'AcceptanceC/stages.json']+[r/path/n for path in runs.values() for n in ('execution.json','intent.json')]]))
launcher=r/'Tools/Automation/Launch-Enhance705.py';assert not launcher.exists()
launcher.write_text('''"""Verified native Enhance entry. Agents use guarded automation or --check-only."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
d=read(r/'Tools/Artifacts/Enhance705/adopted-workshop.json')
for p in d['pins']:assert sha(r/p['path'])==p['sha256']
b=r/d['build'];identity=read(b/'execution.json');assert identity['status']=='PASS'
for path in d['runs'].values():
 e=read(r/path/'execution.json');i=read(r/path/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(read(r/d['runs']['entry']/'intent.json')['command']);cmd.remove('--canonical-diagnostic-quiet')
assert '--user-room-presentation700' not in cmd and '--canonical-workshop-enhance705-tour' in cmd
if '--check-only' in sys.argv:print('PASS exact705C Workshop Enhance entry launcher; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
a=r/'Tools/Artifacts/Frontend576'/('CodexEnhance705User-'+time.strftime('%Y%m%d-%H%M%S'));a.mkdir()
for switch,value in [('-logFile',a/'Quarantined-User-Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')]:cmd[cmd.index(switch)+1]=str(value)
(a/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,agentMustNotInspect=['Quarantined-User-Player.log','raw frame journal labels','protected scene/Room/Gallery/Replay output'],scope='Authored Workshop reconstruction -> native Enhance board, diagnostic inputs detach before local control; no arbitrary progress loading or shipping saves.'),indent=2))
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS);(a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)))
print('Reconstructing Workshop Mode and opening Enhance. Local control begins at the board. Close the window when finished. Save/Load disabled.')
''',encoding='utf-8')
wrapper=r/'Play Workshop Mode Development.cmd'
with (a/'prior-workshop-wrapper.cmd').open('xb') as f:f.write(wrapper.read_bytes())
wrapper.write_text('@echo off\npushd "%~dp0"\n"C:\\Python314\\python.exe" -I -S -B "Tools\\Automation\\Launch-Enhance705.py" %*\npopd\n',encoding='utf-8')
checks=[]
for cmd in [['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(launcher),'--check-only'],'C:\\Windows\\System32\\cmd.exe /d /s /c ""Play Workshop Mode Development.cmd" --check-only"']:
 x=subprocess.run(cmd,cwd=r,capture_output=True,timeout=60);checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode(errors='replace'),stderr=x.stderr.decode(errors='replace')));assert x.returncode==0,checks[-1]
create(a/'launcher-check.json',dict(status='PASS',checks=checks,scope='Python and familiar CMD --check-only; no user player launched.'))
scope='Enhance entry gate corrected as one clothing-atlas family:31 source/refusal/resource checks cover23 base/26 installed atlases. Exact705C native input entry/owned first-Present/rendered board and existing Workshop/Sale/Alchemy/return regression PASS. Initial clothing101/start flag1/marker31 verified. Price/gems/options/permanent-skills/completed-board return remain the next interaction batch; no native/C3/loading/performance/save acceptance.'
user='User test MUST: close old player and run Play Workshop Mode Development.cmd. Let the route reach Enhance, then confirm the visible board and normal pointer/keyboard response; inspect clothing, progress and page controls and report any gate. No protected screenshots/dialogue requested.'
next_step='Next actionable step: after mandatory first-entry confirmation, run one Enhance interaction batch covering available clothing/current progress, board/page controls, gem conservation/cancel, distance-price/payment/material gates, option capacity, permanent Skills and the completed-board return-to-start behavior.'
with (r/'Doc/Enhance705.md').open('a',encoding='utf-8') as f:f.write('\n## Verified705C entry boundary\n\n'+scope+'\n\nAssembly '+identity['assemblySha256']+'. Entry '+format(read(r/runs['entry']/'execution.json')['seconds'],'.2f')+'s; Craft regression '+format(read(r/runs['craft']/'execution.json')['seconds'],'.2f')+'s. Complete game-owned board frame '+sha(frame)+' inspected once: actual connected board/character/clothing/Gem controls, inherited Sales panel removed. A missing atlas and B premature first-sleep capture retained; C waits exact owned17E8 Present. All owned players retired, source/protected pins unchanged. Python/CMD launch checks PASS; familiar Workshop command now opens verified Enhance and detaches driver before user control. FB-070 retains every complete >16.67ms row including failures; hard33ms/loading2s/native/C3 remain open.\n\n'+user+'\n\nMandatory gate: workspace instructions require manual confirmation “at entry to a major gameplay system before deep implementation.” Remaining source-scenario contracts are research, not current user-tested purchases. No first-node reset was invented. '+next_step+'\n')
paths=[r/'Doc/Enhance705.md',a/'adopted-workshop.json',a/'source-audit.json',a/'launcher-check.json',a/'SourceC/source-index.json',a/'PolicyC/enhance-policy.json',a/'complete-failure-snapshot.json',a/'performance-summary.json',a/'loading-observations.json',a/'delegation-final.json',a/'ContractAudit/audit.md',a/'ContractAudit/followup.md']
create(a/'finalized.json',dict(status='PASS_SCOPED',scope=scope,pins=[pin(p) for p in paths]))
summary='Codex705 (2026-10-24): user confirms704 full Room catalog/wardrobe; requests Enhance. '+scope+' Workshop launcher adopts705C after command-only checks. Initial major Enhance entry User test MUST; '+next_step+' Failures/slow rows FB-070 retained; shipping saves disabled, no playtester. See Doc/Enhance705.md. One fresh requested/observed Luna Medium read-only bounded contract audit, context/input/cache metrics retained; primary owns source checking/integration. Dirty work/Claude records preserved.'
for path,text in [('Doc/Plan.md',summary),('Doc/Game Systems/ResearchIndex.md','[Enhance705 entry/preparation](../Enhance705.md): '+scope+' Initial user entry confirmation MUST before the complete interaction batch.')]:
 p=r/path;s=p.read_text();p.write_text(s.split('\n',1)[0]+'\n\n'+text+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
for row in d['boundaries']:
 if row['id']=='Collection704 full Replay catalog and Gallery wardrobe':row['stages']['acceptance']='User confirms combined normal704 Room catalog/wardrobe presentation2026-10-24; native/loading/performance/C3 remain open.';row['blockers']='Enhance, Save/Load/completeness/loading2s/interface and native/performance/C3 remain.'
d['boundaries'].append(dict(id='Enhance705 native board entry',manifest='Tools/Artifacts/Enhance705/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='Existing image/VM/COINIT native evidence reused; no promotion',oracle='Exact effective/Readable numeric producers/consumers; independent visual first-Present check',managed='31 image-family/resource/refusal checks PASS',unity='705C Enhance entry/full board and Workshop/Sale/Alchemy/return PASS',production='Workshop manual launcher command-only checks PASS',acceptance='First major Enhance entry user confirmation MUST; deeper interactions pending'),blockers='First-entry confirmation, complete Enhance transaction batch, Save/Load/completeness/loading2s/interface/native/performance/C3.'))
proofs=[(a/'PolicyC/enhance-policy.json','Image family'),(a/'source-audit.json','Source/guard audit'),(a/'launcher-check.json','Command-only admission')]+[(r/path/'execution.json',name) for name,path in runs.items()]
for p,category in proofs:d['test_evidence'].append(dict(**pin(p),category=category,scope=scope))
d['decisions']+=' User2026-10-24 confirms704 and sets complete Enhance scope: clothes/progress/board/page/Gems/distance price/options/permanent Skills/return start.705 closes only initial entry/rendered board gate; no transaction or reset acceptance inferred.';write(r/'Doc/ProjectProgress.metadata.json',d)
sources=[r/p for p in changed]+[launcher,wrapper,Path(__file__).resolve(),r/'Tools/Automation/Test-Enhance705.py',r/'Tools/Automation/Test-Enhance705Regression.py',r/'Tools/Probes/CombatBoundaryProbe/Enhance705Audit.cs',r/'Tools/Probes/CombatBoundaryProbe/Enhance705Tests.cs',r/'Tools/Probes/CombatBoundaryProbe/Program.cs'];create(a/'source-snapshot.json',[pin(p) for p in sources])
metrics=dict(session_id='codex-enhance705-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(p)['seconds'] for p in (r/'Tools/Artifacts/Frontend576').glob('CodexEnhance705*/execution.json')),automation_scope='Completed705 builds/players only; excludes full/headless time.',provenance=dict(automation_seconds='Retained completed execution counters',working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='No allowance counter'),verified_results=[dict(id=str(i),category=cat,scope=scope,evidence=pin(p)) for i,(p,cat) in enumerate(proofs)],accepted_integrations=[],failure_ids=list(fail),subagents=[read(a/'delegation-final.json')],delegation_reason='Bounded fresh Luna documentation/numeric price/progression audit; primary owns entry/resource integration, actual-frame rejection/review and acceptance.')
print(h['record_metrics'](r,metrics));ids=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
 ident='codex-response-'+uuid.uuid4().hex;record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns='First Enhance entry confirmation, deeper transaction/gem/price/skill/return semantics, Save/Load/completeness/loading2s/native/performance/C3 remain. No Claude return or playtester.',evidence=[dict(**pin(a/'finalized.json'),scope=scope),dict(**pin(a/'source-snapshot.json'),scope='Historical705 source snapshot only.')]);draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');create(draft,record)
 x=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],capture_output=True,timeout=60);(a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr);assert x.returncode==0,x.stderr.decode(errors='replace');ids.append(ident)
create(a/'published-responses.json',ids);print('PASS705 native Enhance entry adopted; initial confirmation and full interaction batch remain')
