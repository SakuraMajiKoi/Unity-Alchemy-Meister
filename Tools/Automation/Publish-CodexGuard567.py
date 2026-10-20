"""Publish narrow pre-resolution and lifetime contracts with their remaining boundaries."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/'CodexGuard567Publication';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def pin(p,scope):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def run(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/name).write_bytes(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError(p.stdout.decode('utf-8',errors='replace')+p.stderr.decode('utf-8',errors='replace'))
ud=a/'CodexGuard567UnityA';rep=read(ud/'canonical-guard-unity567.json');identity=read(ud/'identity.json');plan=read(r/'Tools/Artifacts/Workflow/Plans/codex-guard-567-unity.json')
assert rep['status']==identity['status']=='PASS' and rep['checks']==13
assert all(sha(r/x['path'])==x['sha256'].lower() for x in plan['sourcePins'])
assert all(sha(r/p)==h.lower() for p,h in zip(identity['protectedPaths'],identity['protectedHashes']))
managed=a/'CodexGuard567ManagedA';assert read(managed/'execution.json')['status']=='PASS' and read(managed/'Result/canonical-guard-lifetime567.json')['checks']==13
for name in ['Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
snapshots=[]
for x in plan['sourcePins']:
    p=r/x['path'];dest=out/'Sources'/x['path'];dest.parent.mkdir(parents=True,exist_ok=True)
    with dest.open('xb') as f:f.write(p.read_bytes())
    snapshots.append(pin(dest,'Exact567 source, ordinary success paths versus retained failure boundaries; no native failure equivalence.'))
scope='567known registered nested scenario dependencies now reject before VFS metadata/byte access, including before cached/unparsable checks, using maintained opaque Replay metadata snapshot after before-load hook. Movie construction preserves setup+cleanup errors and partial runtime; session refuses dependent-device disposal and retry while movie retirement is unproved.13shared synthetic checks PASS.NET and Unity Mono;24preflight/save and affected562canonical budget/input/clock suite PASS. No protected payload, actual native failure or gameplay/performance acceptance.'
manifest=dict(schema=1,status='PASS_SCOPED_GUARD_LIFETIME',scope=scope,productionActivated=False,c3='OPEN',c4='GATED',newManagedChecks=13,unityMonoChecks=13,regression='24preflight/save and affected562canonical suite PASS on exact successful567binary; no full route or first-frame replay.',sourceSnapshots=snapshots,evidence=[pin(p,scope) for p in [managed/'execution.json',managed/'Result/canonical-guard-lifetime567.json',managed/'regression.stdout.log',ud/'identity.json',ud/'canonical-guard-unity567.json',ud/'canonical-guard-lifetime567.json']],
    ownership='Primary owns all567source/integration/execution. Initial564Luna reviews informed changes; later guard follow-up usage failure retained. No exhausted-review retry or model reroute.',
    nativeScope='No new native opcode semantics. Synthetic opaque registry/owned fixture bytes, unstarted runtime and injected completed/faulted cleanup tasks only. Actual native timeout/device destruction failure and safe successful normal retirement remain distinct proof levels.',
    unknowns=['Global cached script resolver and cold-closure source admission, canonical protected image/source/destination/text/voice quarantine remain open; snapshot covers one synchronous preparation boundary','No fresh full first-battle view/gameplay route here;566loading and564/565publication remain scoped prior evidence','Production-responsive119.8secondcold flow, native epoch/window/input/player/audio/full producer persistence/manual acceptance','FB012/FB015/FB016/FB018 and exact timing failures remain open; no repeated first-frame/full-battle optimization replay'])
mp=a/'CodexGuard567Manifest.json';save(mp,manifest)
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1
s=s.replace(marker,'Progress567: '+scope+' Global source/image/destination/text/voice quarantine remains open. Manifest:Tools/Artifacts/CombatC3Animated/CodexGuard567Manifest.json.'+nl*2+marker)
start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+'Next actionable step: audit opaque registered-scene IDs against the cold/cached script closure before widening canonical activation, then connect the shared bootstrap/GameSession to one controlled first-battle view route using established input/route drivers. No protected payload or repeated restricted operations. Default activation/saves,119.8secondcold load, FB018 and all prior native/performance/manual gates stay open.'+s[end:];p.write_bytes(s.encode())
meta_path=r/'Doc/ProjectProgress.metadata.json';meta=read(meta_path)
meta['boundaries'].append(dict(id='Canonical scenario-source guard/movie failure567 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=dict(native='no new native semantics or actual failure injection',oracle='synthetic opaque registry/own bytes, explicit exception identity and dependent lifetime witnesses',managed='13new checks plus24preflight/save and affected562canonical suite PASS',unity='13same pure contract checks in actual Mono, no native render/failure/gameplay gate',production='nested-source admission and failure retention now shared runtime; default frontend/full quarantine gated',acceptance='C3OPEN; all existing failed frame/timing/manual gates remain'),blockers='Cold/cached script admission, full protected source/destination/text/voice guards; shared first-battle view route, responsive cold loading, native failure/window/input/player/audio/persistence/timing/performance/manual acceptance.'))
meta_path.write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope+' These are strengthened intermediate contracts, not closure of default activation or C3. Next cold/cached registry admission audit and meaningful shared first-battle view route.',verification_scope='13shared synthetic own-source/lifetime checks on SDK8.0.403and Unity6000.5.8f1Mono; successful exact567build and selected affected canonical suite. Native error paths not induced; dependency device/retry refusal and full exception preservation checked with unstarted runtime/injected tasks. No protected content or new Ghidra work.',unknowns='Cold/cached global script admission and complete protected image/source/destination/text/voice guards; shared first-battle view/gameplay path, responsive loading, actual native failure/epoch/window/input/player/audio/full persistence/manual acceptance. All prior timing/FB012/FB015/FB016/FB018failures stay open.',evidence=[pin(mp,scope)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);run([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt')
run([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');run([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt')
print(scope)
