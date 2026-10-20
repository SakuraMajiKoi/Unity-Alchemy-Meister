"""Publish the focused input production-seam improvement, preserving all open gates."""
from pathlib import Path
import json,hashlib,subprocess,sys,uuid,datetime
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/'CodexCanonicalInput556Publication';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p,scope='Retained scoped proof only.'):
    return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
run=a/'CodexCanonicalInput556B';rep=read(run/'canonical-session533.json');identity=read(run/'identity.json')
plan=read(r/'Tools/Artifacts/Workflow/Plans/codex-canonical-input-556b.json')
assert rep['status']==identity['status']=='PASS' and rep['gameSessionSameVm'] and rep['passes']==824
assert read(run/'canonical-input-unity556.json')['checks']==9
assert read(run/'game-session-retirement555.json')['status']=='PASS'
assert all(pin(r/x['path'])['sha256']==x['sha256'].lower() for x in plan['source_pins'])
assert all(pin(r/p)['sha256']==h.lower() for p,h in zip(identity['protectedPaths'],identity['protectedHashes']))
assert read(a/'CodexCanonicalInput556A/execution.json')['status']=='PASS'
results=a/'CodexCanonicalInput556A/Result'
checks=sum(read(results/n)['checks'] for n in ['canonical-window-input556.json','native-owned-window-input-tests.json','result.json','host-clock-journal-tests.json']);assert checks==244
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Frame-Budget-Ledger.py'),'check',str(run)],capture_output=True,text=True);(out/'ledger-check.txt').write_text(p.stdout+p.stderr);assert p.returncode==0,p.stdout+p.stderr
scope='556 canonical input seam PASS:244managed checks (18new,80window,27GameSession,119journal),9Unity Mono numeric native callback/replay checks, same-VM824pass real LOGO GameSession client max8.3636ms/zero over-target frames and joined retirement. Builder accepts existing window device host; bindings reach same sampled device; pointer/wheel snapshots exclude duplicate legacy actions. Injected API only; physical input and default production frontend remain unactivated.'
snap=out/'sources';snap.mkdir()
changed=['Sys4NativeWindowInput.cs','Sys4CanonicalSession.cs','Sys4CanonicalGameSessionOwner.cs','Sys4CanonicalHostInput.cs']
for name in changed:(snap/name).write_bytes((r/'Ported Game/Assets/Scripts'/name).read_bytes())
for name in ['CanonicalInputUnity556Probe.cs','CanonicalSessionUnityProbe.cs']:(snap/name).write_bytes((r/'Ported Game/Assets/Editor'/name).read_bytes())
save(out/'analysis.json',dict(status='PASS_SCOPED_INPUT_INTEGRATION',scope=scope,managedChecks=checks,unityInputChecks=9,sourcePinsStable=True,protectedPinsStable=True,productionActivated=False,remaining=['real window/hardware/manual input and cursor contracts','production bootstrap/catalog/seed/helper deployment','Unity visible backbuffer/frontend binding','audible audio and full producer persistence','canonical first-battle production route and exact timing/performance/user acceptance'],retained='FB012/FB015/FB016 and all prior timing failures remain;554 bounded nonreproduction does not resolve1.37second cause.'))
mp=a/'CodexCanonicalInput556Manifest.json';reports=[out/'analysis.json',out/'ledger-check.txt',a/'CodexCanonicalInput556A/execution.json',*[results/n for n in ['canonical-window-input556.json','native-owned-window-input-tests.json','result.json','host-clock-journal-tests.json']],run/'identity.json',run/'canonical-session533.json',run/'canonical-input-unity556.json',run/'game-session-retirement555.json',r/'Tools/Artifacts/Workflow/CodexCanonicalInput556B/stages.json',*snap.iterdir()]
save(mp,dict(status='PASS_SCOPED_INPUT_INTEGRATION',scope=scope,reports=[pin(p) for p in reports],sources=plan['source_pins'],nativeParity=False,productionActivated=False))
for name in ['Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Canonical window input production seam556 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'],scope=scope,stages=dict(native='no native contract promotion',oracle='existing window/device contracts; supplied numeric callback expectation',managed='244focused checks PASS',unity='9injected input dispatch/replay checks and real canonical LOGO GameSession client PASS',production='canonical builder now accepts native window owner; physical capture/frontend not activated',acceptance='C3/formal gates open'),blockers='Visible Unity backbuffer consumer, authentic production bootstrap/catalog/seed/helper deployment, physical input/cursor, audible audio, versioned saves and same-build first-battle/native timing/performance/manual acceptance.'));p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1
s=s.replace(marker,'Progress556: '+scope+' Manifest:Tools/Artifacts/CombatC3Animated/CodexCanonicalInput556Manifest.json.'+nl*2+marker)
start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+'Next actionable step: connect the canonical presented backbuffer to the Unity frontend through a focused owned-frame presentation fixture, preserving the existing renderer/clock/input owners and accounting full publication cost. Then complete authentic production bootstrap/catalog/seed/helper/audio and versioned saves. No unguarded collection entry/default frontend activation or full battle interval-tuning replay; all C3/native timing/performance/manual gates stay open.'+s[end:];p.write_bytes(s.encode())
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope+' Following user functional-completeness priority, next connect the presented canonical backbuffer to Unity frontend with a focused fixture; bootstrap/save/audio/physical acceptance remain explicit dependencies.',verification_scope='Frozen runtime/probe managed build244checks and one40.4second Unity6000.5.8f1 run including9injected numeric native callback/replay checks and actual real GameSession LOGO lifecycle. No physical input polling/hook or full battle replay; source/protected pins and frame ledger PASS.',unknowns='Production visible frontend/bootstrap/authentic constructor/catalog/helper deploy, physical input/cursor/audio, versioned all-owner persistence and native/user acceptance.1.37second failurecause/recurrence unresolved. Historical restricted operations remain parked.',evidence=[pin(mp,scope)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record)
p=subprocess.run([sys.executable,str(r/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],capture_output=True,text=True);(out/'exchange.txt').write_text(p.stdout+p.stderr);assert p.returncode==0,p.stdout+p.stderr
print(scope)
