"""Account the completed focused canonical GameSession boundary, without acceptance promotion."""
from pathlib import Path
import json,hashlib,subprocess,sys,uuid,datetime
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/'CodexCanonicalGame555Publication';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p,scope='Retained identity; only the stated fixture scope is verified.'):
    return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def command(args,name,expected=0):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True,text=True)
    (out/name).write_text(p.stdout+p.stderr,encoding='utf-8');assert p.returncode==expected,p.stdout+p.stderr
    return p.stdout
run=a/'CodexCanonicalGame555C';rep=read(run/'canonical-session533.json');identity=read(run/'identity.json')
plan=read(r/'Tools/Artifacts/Workflow/Plans/codex-functional-game-session-555c.json')
assert rep['status']==identity['status']=='PASS' and rep['gameSessionClient'] and rep['gameSessionSameVm']
assert rep['gameSessionInputCount']==rep['gameSessionInputOrdinal']==rep['passes']==824
assert rep['gameSessionFrameCalls']==824 and read(run/'game-session-retirement555.json')['status']=='PASS'
assert all(pin(r/x['path'])['sha256']==x['sha256'].lower() for x in plan['source_pins'])
assert all(pin(r/p)['sha256']==h.lower() for p,h in zip(identity['protectedPaths'],identity['protectedHashes']))
assert read(a/'CodexCanonicalGame555A/Result/result.json')['checks']==27
assert read(a/'CodexCanonicalGame555A/execution.json')['status']=='PASS'
assert read(a/'CodexCanonicalGameCompile555B/identity.json')['status']=='PASS'
for name in ['Plan.md','ProjectProgress.metadata.json','WorkflowFailures.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
command([r/'Tools/Automation/Frame-Budget-Ledger.py','check',run],'ledger-check.txt')
scope='555 focused GameSession connection PASS:27managed adoption/input-history/identity/budget/guard/retirement checks, actual Unity compile and21.38second LOGO client. Same canonical VM/VFS/frame/movie graph,824input ordinals/passes/frame calls, joined movie/device retirement PASS; active frame max8.4547ms/no over-target frames. Inert LOGO input and fixture bootstrap are explicit; no production frontend/live-input/save/first-battle/native acceptance.'
save(out/'analysis.json',dict(status='PASS_SCOPED_GAMESESSION_CONNECTION',scope=scope,sourcePinsStable=True,protectedPinsStable=True,checks=27,passes=824,activeFrameMaxMs=rep['activeFrameMaxMs'],remaining=['live window-local native input','production bootstrap/helper deployment/frontend renderer','audible audio integration','full owner persistence/versioning','first-battle production integration and formal timing/performance/user acceptance'],retainedFailures=['FB-012 and prior frame failures unchanged','553F1372.5894ms failure FB-016 remains open;554 bounded fixtures did not reproduce it'],productionActivated=False))
# Two guarded maintenance attempts stopped before any writes. Exact original tool
# traceback was not persisted: record this limitation, never reconstruct a fake log.
guard_dirs=[a/'CodexCanonicalGameSession555Integration-53074bc1e4d34bb5b6e9c4c916e7c751',a/'CodexCanonicalGameSession555Integration-8293b2fbe3b4408cb24907a74d764563']
guard_files=[p for d in guard_dirs for p in d.iterdir() if p.is_file()]
save(out/'maintenance-failures.json',dict(status='RETAINED_PREWRITE_GUARD_FAILURES',attempts=[dict(path=d.relative_to(r).as_posix(),failure=reason) for d,reason in zip(guard_dirs,['Mixed newline exact-match guard','Ambiguous StepFrame anchor also matched PrologueReadyInfo'])],evidence=[pin(p) for p in guard_files],limits='Original full emitted traceback not persisted; this is recovered summary plus retained prewrite snapshots, not complete failure-output proof. Both attempts stopped before source writes; successful integration is a separate fresh attempt.'))
event=dict(test='Canonical GameSession555 source integration prewrite guards',build=None,subsystem='integration maintenance',classification='prewrite source anchor guard failures',normalized_signature='555 mixed newline and ambiguous StepFrame anchors stopped before writes',raw_signature='Two retained prewrite attempts; full original tool traceback not persisted. Mixed newline guard then duplicate StepFrame anchor. No runtime execution from failed attempts.',evidence=pin(out/'maintenance-failures.json'),measurements=dict(attempts=2,sourceWritesBeforeFailure=0,fullOriginalDiagnosticAvailable=False),manifests=[])
save(out/'maintenance-event.json',event)
command([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',out/'maintenance-event.json'],'maintenance-registration.txt')
mp=a/'CodexCanonicalGame555Manifest.json'
reports=[out/'analysis.json',out/'ledger-check.txt',out/'maintenance-failures.json',out/'maintenance-registration.txt',a/'CodexCanonicalGame555A/Result/result.json',a/'CodexCanonicalGame555A/execution.json',a/'CodexCanonicalGameCompile555B/identity.json',run/'identity.json',run/'canonical-session533.json',run/'game-session-retirement555.json',r/'Tools/Artifacts/Workflow/CodexFunctionalGameSession555C/stages.json']
save(mp,dict(status='PASS_SCOPED_GAMESESSION_CONNECTION',scope=scope,reports=[pin(p) for p in reports],sources=plan['source_pins'],nativeParity=False,productionActivated=False))
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Canonical GameSession focused connection555 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'],scope=scope,stages=dict(native='no new native acceptance',oracle='555numeric supplied-owner contracts, real existing LOGO EOF/frame checks',managed='27focused adoption and guard checks PASS',unity='compile and real GameSession LOGO client PASS;824passes/8.4547ms/retirement',production='runtime GameSession consumes canonical graph; default frontend/live input/bootstrap/save not activated',acceptance='C3 and all formal gates open'),blockers='Window-local live input and production bootstrap/presentation/audio, full owner persistence, formal first-battle/timing/performance/manual gates. FB012/FB016 unchanged.'));p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1
s=s.replace(marker,'Progress555: '+scope+' Manifest:Tools/Artifacts/CombatC3Animated/CodexCanonicalGame555Manifest.json.'+nl*2+marker)
start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+'Next actionable step: bind the existing native input/device owners to the canonical GameSession host with focused input ordering/configuration/edge fixtures and actual Unity injection; reuse existing window-local/recorded input and frontend presentation rather than invent bindings. Then complete production bootstrap and renderer/audio wiring. Keep incomplete saves fail-closed and every formal C3 timing/performance/manual gate open; no full battle interval-tuning replay.'+s[end:];p.write_bytes(s.encode())
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope+' Continuing functional integration per2026-10-16user steering, with all prior timing failures retained. C020 remains partial because full production/bootstrap/input/save and formal acceptance are unfinished, not because publication is a stopping point.',verification_scope='One focused managed build27checks, actual pinned Unity6000.5.8f1 compile and short LOGO GameSession client; stable source/protected pins, real cleanup marker, zero over-target frames. No full battle replay.',unknowns='Production frontend/bootstrap live input/audio and fully versioned owner save/replay; first-battle production acceptance, exact timing parity and FB016cause/recurrence remain open. Historical restricted investigations stay parked.',evidence=[pin(mp,scope)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);command([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt')
print(scope)
