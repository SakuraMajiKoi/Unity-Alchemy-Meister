"""Resolve current BTL through exact compiled VFS; never execute its VM."""
from pathlib import Path
import subprocess,json,time,hashlib
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexCompactTiming547G';out.mkdir()
project=r/'Tools/Probes/CompactTimingSourceProbe';runtime=r/'Tools/Artifacts/CombatC3Animated/CodexMovieTiming547E/Build/CombatBoundaryProbe.dll'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,x):
    with (out/n).open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
identity=json.loads((runtime.parent.parent/'execution.json').read_text(encoding='utf-8'));assert sha(runtime)==identity['assemblySha256']
sources=[p for p in project.iterdir() if p.is_file()]+[runtime,Path(__file__).resolve()]
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='Current VFS and numeric script metadata, no VM/asset rendering/audio/native execution; no retroactive identity claim.',sources=pins,timeoutSeconds=90))
sdk='C:/Program Files/dotnet/dotnet.exe';stages=[]
def run(n,cmd):
    start=time.perf_counter();p=subprocess.run(cmd,cwd=project,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=90)
    (out/(n+'.log')).write_bytes(p.stdout);stages.append(dict(stage=n,command=cmd,exit=p.returncode,seconds=time.perf_counter()-start))
    if p.returncode:save('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError(p.stdout.decode('utf-8',errors='replace'))
    return p.stdout.decode('utf-8').strip()
assert run('sdk',[sdk,'--version'])=='8.0.403'
run('build',[sdk,'build','CompactTimingSourceProbe.csproj','-c','Release','-o',str(out/'Build'),'-p:BaseIntermediateOutputPath='+str(out/'Obj')+'/', '-p:VerifiedRuntimeAssembly='+str(runtime),'-p:UseSharedCompilation=false','-nodeReuse:false'])
(out/'Result').mkdir();status=run('test',[sdk,str(out/'Build/CompactTimingSourceProbe.dll'),str(r),str(out/'Result')])
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',stages=stages,sourcePinsStable=True))
print(status)
