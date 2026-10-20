from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();out=r/'Tools/Artifacts/Workflow/CodexField652Publication';out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(p,x):
 p.parent.mkdir(parents=True,exist_ok=True)
 with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def pin(p,s):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=s)
def call(args,name):
 p=subprocess.run([sys.executable,*map(str,args)],capture_output=True,timeout=120);(out/name).write_bytes(p.stdout+p.stderr)
 if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
base=r/'Tools/Artifacts/Frontend576';party=base/'CodexFieldDevelopment652PartyA'
assert read(party/'execution.json')['status']=='PARTY_READY'
assert read(party/'reference-comparison.json')['developmentProfileApproved']
evidence=[pin(r/'Doc/CanonicalFieldVerification652.md','Scoped reference/state match, actual Party navigation and persistent user check; visual/full-lifetime/fidelity limits explicit')]
for folder in ['CodexFieldDevelopment651A','CodexFieldDevelopment651PilotA','CodexFieldDevelopment650ReferenceA','CodexFieldDevelopment651ReferenceA','CodexFieldDevelopment652A','CodexFieldDevelopment652B','CodexFieldDevelopment652ReferenceA','CodexFieldDevelopment652PartyA']:
 a=base/folder
 for name in ['intent.json','execution.json','build-success649.txt','owned-cancellation-note.json','failure-event652.json','supplementary-review.json','reference-source-delta.json','reference-comparison.json','Reference/field-globals.tsv','Reference/field-readiness.txt','Reference/preparation-timing.txt','Reference/party-smoke-events.txt']:
  p=a/name
  if p.exists():evidence.append(pin(p,'Exact build or owned diagnostic scope; preserve failures and deliberate timing/visual differences'))
for folder in ['CodexFieldDevelopment652A','CodexFieldDevelopment652B']:
 for name in ['Sys4CanonicalFieldDevelopment.cs','DevelopmentFixtures/CanonicalPartySmoke652.cs','DevelopmentFixtures/CanonicalFieldReference642.cs','DevelopmentFixtures/CanonicalFieldInitialization642.cs','Sys4CanonicalDevelopmentTiming.cs']:
  p=base/folder/'Sources/Ported Game/Assets/Scripts'/name
  if p.exists():evidence.append(pin(p,'Frozen actual build source; route/provider source identity audited across reference/Party builds'))
for name in ['intent.json','execution.json','Result/party-smoke652.json']:
 p=r/'Tools/Artifacts/CombatC3Animated/CodexPartySmoke652C'/name
 if p.exists():evidence.append(pin(p,'360 scoped focused checks, not native/rendered/user acceptance'))
for name in ['restricted-refusal.json','failure-event.json','result.json']:
 p=r/'Tools/Artifacts/Workflow/CodexField652LaunchAdmission'/name
 evidence.append(pin(p,'Launcher admission only: restricted refusal retained; normal-user read-only check passes without player launch'))
for name in ['Play Canonical FIELD Development.cmd','Tools/Automation/Launch-CanonicalFieldDevelopment652.py','Tools/Automation/Test-CodexFieldPlayer652.py','Tools/Automation/Compare-CodexField652.py','.github/workspace.instructions.md','Doc/DevelopmentTestWorkflow.md']:
 p=r/name;q=out/'Snapshots'/name;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());evidence.append(pin(q,'Reviewed launch/diagnostic/policy snapshot; no automatic shutdown in normal user mode'))
scope='652A/B real development builds PASS; 360focused checks PASS. Corrected normal-timing reference and accelerated FIELD match104472global rows/RNG and ten semantic checks; pixel hashes differ, complete graphs/lifetime/native timing unproved. Actual652BParty diagnostic passed entry, Status/return, eight categories and FIELD return; local-input handoff99.0709s, outer114.2191s, still slow. Persistent exact-build launcher prepared, normal-context admission PASS; physical entry/SelectUnit/user close mandatory. Save/load disabled, legacy compatibility parked, C3/performance failures unchanged.'
manifest=base/'CodexCanonicalField652Manifest.json'
save(manifest,dict(schema=1,status='FIELD_SEMANTIC_COMPARISON_AND_PARTY_NAVIGATION_PASS_USER_ENTRY_REQUIRED',scope=scope,evidence=evidence,failureIds=['3134601e9c030947f112b1c0','ee6d47f12906cd0d1e99af26','d6154fa7a7afc549d6369f18'],userTest='Must: root Play Canonical FIELD Development.cmd; Party/Status/categories/right-cancel/Select Unit/manual close. Loading about114seconds; no timed preview.',unresolved=['Pixel discrepancy and native timing','Complete owner/lifetime graph and normal shutdown','Physical input and Select Unit entry','Full item/equipment mutations','Loading speed','All prior C3 and failed frame gates']))
for name in ['Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8');start=s.index('Next actionable step: canonical FIELD fast-start650-651');end=s.index('\n',start)
s=s[:start]+'Next actionable step:652persistent user entry confirmation on root Play Canonical FIELD Development.cmd; agent Party/Status/eight-category/return and reference semantic comparisonPASS, pixel/native/lifetime gatesOPEN. After confirmation verify reachable character/item/equipment actions through the same canonical session. Loading still about114seconds, optimize measured preparation without legacy reconstruction. See Doc/CanonicalFieldVerification652.md.'+s[end:]
s=s.replace('Remaining gates, in dependency order:','Progress652: '+scope+' Manifest:'+manifest.relative_to(r).as_posix()+'.\n\nRemaining gates, in dependency order:',1);p.write_text(s,encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';x=read(p);x['boundaries'].append(dict(id='Canonical FIELD reference and Party development integration652 (Codex cover)',manifest=manifest.relative_to(r).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='No new native acceptance; observed semantic match only',oracle='Independent read-only driver/geometry/publication/runner/launcher review; actual reference state',managed='360focused checks PASS',unity='652A39.3046s/652B31.4997s builds PASS; reference ready; Party/Status/eight-category/FIELD return PASS',production='Canonical owner opt-in profile handed off local input; persistent launcher admitted',acceptance='Mandatory user entry/SelectUnit/manual close OPEN; full Party OPEN; pixel/lifetime/performance/C3 OPEN'),blockers='Required major-system entry confirmation; full character/items/equipment contracts and interactions; measured setup cost; complete visual/ownership/native acceptance'))
p.write_text(json.dumps(x,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
p=r/'Doc/Game Systems/ResearchIndex.md';s=p.read_text(encoding='utf-8');at=s.index('\n');s=s[:at+1]+'\n[Canonical FIELD/Party652](../CanonicalFieldVerification652.md):104472globals/RNG match normal reference; actual Party/Status/eight-category/returnPASS. Persistent user entry check ready; pixels differ, loading still slow, full Party and C3OPEN.\n'+s[at+1:];p.write_text(s,encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',evidence=[pin(manifest,'Actual652reference/Party integration and mandatory user entry gate')],disposition='partial',answer=scope,verification_scope='Actual pinned Unity builds/reference/Party run plus focused checks and independent read-only review. No original process/global input/desktop capture; no save/load enabled.',unknowns='Pixel discrepancy, full resource/context/readmark/Sound lifetimes, physical gestures/SelectUnit/normal close, full item/equipment actions, setup speed and all native/C3/performance gates remain open. Partial because those concrete boundaries have not been verified, not because menu navigation failed.')
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);call([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');call([r/'Tools/Automation/Update-ProjectProgress.py'],'progress.txt');call([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print('Published652 scoped reference/Party evidence; report checked. Mandatory user entry gate remains.')
