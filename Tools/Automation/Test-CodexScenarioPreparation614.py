"""One guarded real-resource preparation fixture, never a full game route.
Fresh output/build once. Raw frame failure remains a failure independently of
successful preparation and retirement. Do not rerun this publisher/runner root.
"""
from pathlib import Path
import subprocess,json,hashlib,time,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/sys.argv[1];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(name,obj):
    with (out/name).open('x',encoding='utf-8') as f:json.dump(obj,f,indent=2);f.write('\n')
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
baseline=read(r/'Tools/Artifacts/Frontend576/CodexFrontend604PlayerA/identity.json')
protected=[dict(path=p,sha256=h.lower()) for p,h in zip(baseline['protectedPaths'],baseline['protectedHashes'])]
dependencies=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sorted([*(r/'Ported Game/Assets/Plugins/x86_64').glob('sys4_*.dll'),*(r/'Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32').glob('*')]) if p.is_file()]
save('intent.json',dict(scope='614focused guarded actual scenario11543 preparation twice after one FirstBattle shared bootstrap/LOGO publication; numeric stage diagnostics only. Cold font/globals/direct-bank context is not authentic11543entry, no fullroute/native/Unity/frame/save acceptance.',changed=['613local immutable-script literal-write index in ADV preparation; numeric query/script/instruction counters. Same612fixture: one GameSessionTick plus explicit native presentation, then two direct owner preparation calls, no further tick/input/display.'],reason='613differential and synthetic guard/VFS/closure checks precede this single post-change actual workload measurement. Prior612cold closure664.78ms is source hypothesis only; same cold fixture, not authentic599phase or causal comparison. Reuse612real owner/cleanup proof only within recorded source; rerun necessary because ADV traversal changed. No fullbattle timing-only replay. Existing hidden D3D/Sound permission, diagnostic mute, protected source guards, timeout420s and helper60s deadlines unchanged.',sources=pins,dependencies=dependencies,protected=protected,priorEvidence=['Tools/Artifacts/CombatC3Animated/CodexFrontend599Manifest.json','Tools/Artifacts/CombatC3Animated/CodexLiteralCallWrites613Manifest.json','Tools/Artifacts/CombatC3Animated/CodexScenarioPreparation612Manifest.json','Tools/Artifacts/CombatC3Animated/CodexBootstrap604Manifest.json']))
assert all(sha(r/x['path'])==x['sha256'] for x in protected)
sdk='C:/Program Files/dotnet/dotnet.exe';cwd=r/'Tools/Probes/NativeMovieTimingProbe';stages=[]
def run(name,cmd,timeout):
    start=time.perf_counter()
    try:p=subprocess.run(cmd,cwd=cwd,stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=timeout)
    except subprocess.TimeoutExpired as e:
        (out/(name+'.stdout.log')).write_bytes(e.stdout or b'');(out/(name+'.stderr.log')).write_bytes(e.stderr or b'')
        stages.append(dict(stage=name,exit=None,timeout=True,seconds=time.perf_counter()-start,command=cmd))
        save('execution.json',dict(status='TIMEOUT',stages=stages,retirementVerified=False));raise
    (out/(name+'.stdout.log')).write_bytes(p.stdout);(out/(name+'.stderr.log')).write_bytes(p.stderr)
    stages.append(dict(stage=name,exit=p.returncode,seconds=time.perf_counter()-start,command=cmd));return p
version=run('sdk',[sdk,'--version'],30);assert version.returncode==0 and version.stdout.decode().strip()=='8.0.403'
p=run('build',[sdk,'build',str(r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(out/'Build'),'-p:BaseIntermediateOutputPath='+str(out/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
if p.returncode:
    save('execution.json',dict(status='FAIL_BUILD',stages=stages));raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
assembly=out/'Build/CombatBoundaryProbe.dll';assert assembly.is_file();(out/'Result').mkdir()
p=run('test',[sdk,str(assembly),str(r),str(out/'Result'),'--scenario-preparation612'],420)
source_stable=all(sha(r/x['path'])==x['sha256'] for x in pins)
dependency_stable=all(sha(r/x['path'])==x['sha256'] for x in dependencies)
protected_stable=all(sha(r/x['path'])==x['sha256'] for x in protected)
rep=read(out/'Result/scenario-preparation612.json') if (out/'Result/scenario-preparation612.json').is_file() else None
valid=rep is not None and rep['functional'] and rep['preparationAndRetirementVerified'] and rep['retired'] and rep['soundRetired'] and not rep['activeGameAfterDisposeAttempt']
status=rep['status'] if valid and source_stable and dependency_stable and protected_stable else 'FAIL'
save('execution.json',dict(status=status,stages=stages,sdk='8.0.403',assemblySha256=sha(assembly),sourcePinsStable=source_stable,dependencyPinsStable=dependency_stable,protectedPinsStable=protected_stable,functionalPreparation=valid))
if p.returncode:
    raw=(p.stdout+p.stderr).decode(errors='replace');print(raw)
    event=dict(test='612focused real scenario preparation and firstLOGOcomponent',build=sha(assembly),subsystem='Canonical native bootstrap/scenario preparation',classification='Retained actual raw frame failure' if valid and rep['frameFailure'] else 'Focused diagnostic failure; see original full emitted chain',normalized_signature='612first LOGO GameSession Tick+Present >=33ms' if valid and rep['frameFailure'] else '612focused preparation failure',raw_signature=raw,evidence=dict(path=(out/'test.stderr.log').relative_to(r).as_posix(),sha256=sha(out/'test.stderr.log'),scope='Complete emitted diagnostic failure'),measurements=rep or {},manifests=[])
    save('failure-event.json',event)
    registered=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],capture_output=True)
    (out/'failure-registration.txt').write_bytes(registered.stdout+registered.stderr);assert registered.returncode==0
print(json.dumps(dict(status=status,functionalPreparation=valid,sourcePinsStable=source_stable,dependencyPinsStable=dependency_stable,protectedPinsStable=protected_stable,result=str(out/'Result/scenario-preparation612.json'))))
sys.exit(0 if p.returncode==0 and valid and source_stable and dependency_stable and protected_stable else 1)
