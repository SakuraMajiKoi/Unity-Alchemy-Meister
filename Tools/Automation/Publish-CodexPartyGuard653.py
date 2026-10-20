from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();base=r/'Tools/Artifacts/Frontend576';out=r/'Tools/Artifacts/Workflow/CodexPartyGuard653Publication';out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(p,x):
 p.parent.mkdir(parents=True,exist_ok=True)
 with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def pin(p,s):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=s)
def call(args,name):
 x=subprocess.run([sys.executable,*map(str,args)],capture_output=True,timeout=120);(out/name).write_bytes(x.stdout+x.stderr)
 if x.returncode:raise RuntimeError((x.stdout+x.stderr).decode('utf-8',errors='replace'))
party=base/'CodexFieldDevelopment653PartyA';assert read(party/'execution.json')['status']=='PARTY_READY'
assert read(party/'reference-comparison.json')['developmentProfileApproved']
log=(party/'Player.log').read_text(encoding='utf-8',errors='replace');import re
confirmations=int(re.search(r'guardConfirmations=(\d+)',log).group(1));assert confirmations>0
evidence=[pin(r/'Doc/CanonicalPartyLiveGuard653.md','User failure, exact zero-inset cause, guard-path correction and unchanged acceptance limits')]
for folder in ['CodexPartyLive653UserFailure','CodexFieldDevelopment653A','CodexFieldDevelopment653PartyA']:
 a=base/folder
 for p in sorted(a.rglob('*')):
  if p.is_file() and p.name in ['failure.json','failure-event.json','regression-failure-event.json','intent.json','execution.json','build-success649.txt','reference-source-delta.json','reference-comparison.json','field-readiness.txt','field-globals.tsv','party-smoke-events.txt','preparation-timing.txt','frame-comparison.json','launcher-admission.json']:
   evidence.append(pin(p,'Pinned653build/guarded-menu/state or retained user failure; no physical-input or native acceptance'))
for folder in ['CodexPartyLive653RegressionA','CodexPartyLive653RegressionB','CodexPartyLive653RegressionC']:
 a=r/'Tools/Artifacts/CombatC3Animated'/folder
 for name in ['intent.json','execution.json','test.stdout.log','test.stderr.log']:
  p=a/name
  if p.exists():evidence.append(pin(p,'Pre-fix reproduction or scoped post-fix managed checks; failures retained'))
for name in ['Sys4CanonicalDevelopmentInput.cs','Sys4CanonicalFieldDevelopment.cs']:
 evidence.append(pin(base/'CodexFieldDevelopment653A/Sources/Ported Game/Assets/Scripts'/name,'Frozen actual653Aproduction guard/integration source'))
for name in ['Tools/Automation/Launch-CanonicalFieldDevelopment652.py','Play Canonical FIELD Development.cmd','Tools/Automation/Compare-CodexField653.py']:
 p=r/name;q=out/'Snapshots'/name;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());evidence.append(pin(q,'Corrected exact-build persistent launcher/comparison; no diagnostic lifetime'))
scope='653corrects actual652user Party freeze: Save/Load guard strictly read authored unwritten FIELD insets0..3. Sparse regression reproduced exact failure;368focused checksPASS after narrow zero-default repair, strict remaining geometry and unchanged save backups. Guard now active during staged menu diagnostics; actual653Party/Status/eight-category/FIELD returnPASS with '+str(confirmations)+'confirm-down samples (not click count). Reference104472globals/RNG/readiness match; pixels/full graphs/native/C3/performance remainOPEN. Exact corrected persistent build admitted; physical Party/SelectUnit/manual-close recheck mandatory.'
manifest=base/'CodexPartyGuard653Manifest.json';save(manifest,dict(schema=1,status='BLOCKING_GUARD_DEFECT_CORRECTED_AGENT_VERIFIED_MANUAL_RECHECK_REQUIRED',scope=scope,evidence=evidence,failureIds=['eaf3aa6c0a51db150e7563a4','b42068e6613061a7f8ddb8a0'],supersedesUserLaunchRecommendation652=True,guardConfirmationSamples=confirmations,currentUserTest='Must: same root Play Canonical FIELD Development.cmd; click Party, return, try Select Unit. User closes player. Saving/loading disabled.',physicalInputAccepted=False,C3Accepted=False))
for name in ['Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8');start=s.index('Next actionable step:652persistent user entry');end=s.index('\n',start);s=s[:start]+'Next actionable step:653corrected manual Party/SelectUnit click check on same root launcher. Agent reproduced/fixed live zero-inset guard crash and passed guarded menu/state checks. User interaction remains unaccepted until repeat check; then continue character/item/equipment actions on the running session. See Doc/CanonicalPartyLiveGuard653.md.'+s[end:];s=s.replace('Remaining gates, in dependency order:','Progress653: '+scope+' Manifest:'+manifest.relative_to(r).as_posix()+'.\n\nRemaining gates, in dependency order:',1);s=s.replace('See forthcoming653integration evidence','See Doc/CanonicalPartyLiveGuard653.md');p.write_text(s,encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';x=read(p);x['boundaries'].append(dict(id='Actual user Party freeze and guard repair653 (Codex cover)',manifest=manifest.relative_to(r).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Reuse FIELD integer-read and authored-copy provenance; no new native acceptance',oracle='Independent read-only geometry/guard integration audit; actual user logs',managed='Exact pre-fix exception reproduced;368focused checks PASS after repair',unity='653Aactual build PASS; guarded Party/Status/eight-category/FIELD return PASS',production='Same guard exercised before staged menu and user input; corrected exact-build launcher admitted',acceptance='652user FAIL retained;653manual recheck OPEN; full Party/native/C3/performance OPEN'),blockers='Physical Party/SelectUnit entry and normal close; full item/equipment actions; pixel/resource/lifetime/loading/performance limits unchanged'));p.write_text(json.dumps(x,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
p=r/'Doc/Game Systems/ResearchIndex.md';s=p.read_text(encoding='utf-8');at=s.index('\n');s=s[:at+1]+'\n[Party user guard repair653](../CanonicalPartyLiveGuard653.md):652user clickFAILED; narrow FIELD zero-inset correction and guarded-menu runtimePASS,368focused checksPASS. Corrected launcher ready; mandatory physical recheck remains.\n'+s[at+1:];p.write_text(s,encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',evidence=[pin(manifest,'Actual652user failure and653guard correction/verification; recommendation superseded')],disposition='partial',answer=scope,verification_scope='Three preserved user failures, exact managed reproduction, corrected368checks and actual guarded Unity menu run; no global input/desktop capture/original process.',unknowns='Physical mouse/SelectUnit/normal-close recheck mandatory; full character/items/equipment, pixel discrepancy, owner lifetimes, loading and native/C3/performance gates remain open. Prior652navigation did not cover this live guard; no user success is claimed.')
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);call([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');call([r/'Tools/Automation/Update-ProjectProgress.py'],'progress.txt');call([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print('Published653 user failure/correction and guarded player evidence; report verified.')
