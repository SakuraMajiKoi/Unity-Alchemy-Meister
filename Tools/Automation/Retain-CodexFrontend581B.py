"""Preserve581Bcompiler failure before correcting nullable trace diagnostics."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=r/'Tools/Artifacts/Frontend576/CodexFrontend581PlayerB';out=a/'CodexFrontend581FailureB';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2,ensure_ascii=False);f.write('\n')
def pin(p,scope):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/name).write_bytes(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
    return p.stdout.decode('utf-8')
ident=read(run/'identity.json');assert ident['status']=='FAIL' and not ident['violations'] and len(ident['stages'])==1 and ident['stages'][0]['name']=='build' and ident['player'] is None
snapshots=[]
for x in ident['sources']:
    p=r/x['path'];assert sha(p)==x['sha256'].lower();q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snapshots.append(pin(q,'Frozen581Bcompiler failure source; no player execution.'))
raw=(run/'build.log').read_bytes()+b'\nCOMPLETE RUNNER FAILURE\n'+(r/'Tools/Artifacts/Workflow/CodexFrontend581StagesB/build-and-player-frontend.log').read_bytes();(out/'full-diagnostics.bin').write_bytes(raw)
event=dict(test='581BsafeTITLEdiagnostic compile',build=None,subsystem='Explicit frontend fixture terminal diagnostics',classification='Compile failure before player build/run; nullable StopByteOffset assigned to int',normalized_signature='CanonicalFrontend576Probe ObserveTick CS0266 int? StopByteOffset to int',raw_signature=raw.decode('utf-8',errors='replace'),evidence=pin(out/'full-diagnostics.bin','Full compiler/associated warning and runner diagnostics.'),measurements=dict(playerExecuted=False),manifests=[])
save(out/'failure-event.json',event);fid=json.loads(cmd([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',out/'failure-event.json'],'registration.txt'))['failure_id']
scope='581Bfresh Unity compile failed CS0266 on nullable trace offset; no player executed, no new native/frame/cleanup proof. Full logs/current source preserved before fix.581Araw81.3976ms/FB024and all earlier failures remain open; planned200khostpass/90s/nativepacing/33ms contracts unchanged.'
mp=a/'CodexFrontend581FailureBManifest.json';save(mp,dict(schema=1,status='COMPILE_FAIL_NO_PLAYER',scope=scope,c3='OPEN',c4='GATED',failureId=fid,sourceSnapshots=snapshots,evidence=[pin(p,scope) for p in [run/'identity.json',run/'build.log',out/'full-diagnostics.bin']],unknowns=['Corrected nullable diagnostics and synthetic failure cleanup not yet executed','Actual TITLEroute and all native/default/input/window/audio/save/manual/failed frame gates']))
for name in ['Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1;s=s.replace(marker,'Progress581Bcompilefailed: '+scope+' Manifest:Tools/Artifacts/CombatC3Animated/CodexFrontend581FailureBManifest.json.'+nl*2+marker);p.write_bytes(s.encode())
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Frontend581Bcompile failure (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=dict(native='not executed',oracle='prior bounded source review did not catch nullable diagnostics type',managed='Unitycompilefailed; no player',unity='not executed',production='no integration acceptance',acceptance='C3OPEN C4gated; all failures retained'),blockers='Nullable trace offset diagnostic fix then focused failure fixture before nativeTitleintegration.'));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='Fresh exact Unity compile only; failed before player generation/execution. Full compiler/associated warnings and source retained; no stale binary used.',unknowns='Synthetic cleanup/diagnostics and actualTITLEroute pending corrected compile; all previous raw/native/default/save/manual gates remain open.',evidence=[pin(mp,scope)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print(json.dumps(dict(status='COMPILE_FAIL_RETAINED',failureId=fid)))
