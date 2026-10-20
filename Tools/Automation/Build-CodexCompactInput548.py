"""Compile current runtime and exact-input/observer548 tests once, no execution."""
from pathlib import Path
import subprocess,json,hashlib,time
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexCompactInput548A';out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,x):
    with (out/n).open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
sources=sorted(set([* (r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='Tier2 compilation of current movie bridge/runtime and focused native-control transport tests. Test only new owned helper with ordinary immutable muted MVB010. Existing full suites not executed; no latency/Unity/game acceptance.',sources=pins,reason='KMB5 crosses native wire/managed parser/prepared movie runtime. Full current runtime build catches integration errors; focused actual graph checks packet alignment, call counts and retirement.',timeoutSeconds=180))
dotnet='C:/Program Files/dotnet/dotnet.exe';cwd=r/'Tools/Probes/NativeMovieTimingProbe'
v=subprocess.run([dotnet,'--version'],cwd=cwd,capture_output=True,timeout=30);assert v.returncode==0 and v.stdout.decode().strip()=='8.0.403'
cmd=[dotnet,'build',str(r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(out/'Build'),'-p:BaseIntermediateOutputPath='+str(out/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**', '-p:UseSharedCompilation=false','-nodeReuse:false']
start=time.perf_counter();p=subprocess.run(cmd,cwd=cwd,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=180)
(out/'build.log').write_bytes(p.stdout)
stable=all(sha(r/x['path'])==x['sha256'] for x in pins)
assembly=out/'Build/CombatBoundaryProbe.dll'
save('execution.json',dict(status='PASS' if p.returncode==0 and stable else 'FAIL',exit=p.returncode,seconds=time.perf_counter()-start,command=cmd,sdk='8.0.403',sourcePinsStable=stable,assemblySha256=sha(assembly) if p.returncode==0 and assembly.exists() else None))
if p.returncode:raise RuntimeError(p.stdout.decode('utf-8',errors='replace'))
assert stable
print('PASS frozen current runtime/transport compilation; '+str(out.relative_to(r)))
