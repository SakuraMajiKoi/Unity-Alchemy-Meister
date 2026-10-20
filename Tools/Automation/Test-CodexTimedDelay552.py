"""Run only after timing workload completion; reference exact frozen551 assembly."""
from pathlib import Path
import subprocess,hashlib,json,time
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexTimedDelay552A';out.mkdir()
sdk='C:/Program Files/dotnet/dotnet.exe';cwd=r/'Tools/Probes/NativeMovieTimingProbe'
assembly=r/'Tools/Artifacts/CombatC3Animated/CodexColdMusic551A/Build/CombatBoundaryProbe.dll'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,x):
    with (out/n).open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
sources=[r/'Tools/Probes/TimedDelay552/Program.cs',r/'Tools/Probes/TimedDelay552/TimedDelay552.csproj',assembly,Path(__file__).resolve()]
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(sources=pins,scope='Actual existing551VM assembly with numeric synthetic bodies and explicit synthetic host time; source-derived native comparison only. No real sleep, game process, media/device/Ghidra execution.',timeoutSeconds=180))
stages=[]
def run(name,args,timeout):
    began=time.perf_counter();p=subprocess.run(args,cwd=cwd,capture_output=True,timeout=timeout)
    (out/(name+'.stdout.log')).write_bytes(p.stdout);(out/(name+'.stderr.log')).write_bytes(p.stderr)
    stages.append(dict(name=name,exit=p.returncode,seconds=time.perf_counter()-began,command=args))
    if p.returncode:
        save('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError(p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace'))
    return p.stdout.decode().strip()
assert run('sdk',[sdk,'--version'],30)=='8.0.403'
run('build',[sdk,'build',str(r/'Tools/Probes/TimedDelay552/TimedDelay552.csproj'),'-c','Release','-o',str(out/'Build'),'-p:BaseIntermediateOutputPath='+str(out/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
message=run('test',[sdk,str(out/'Build/TimedDelay552.dll'),str(r),str(out/'Result')],60)
assert all(sha(r/p['path'])==p['sha256'] for p in pins)
save('execution.json',dict(status='PASS',stages=stages,sourcePinsStable=True))
print(message)
