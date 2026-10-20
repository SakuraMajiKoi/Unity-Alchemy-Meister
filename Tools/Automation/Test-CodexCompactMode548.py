"""Build once/test exact numeric authored fragment with frozen owned runtime."""
from pathlib import Path
import subprocess,json,time,hashlib
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexCompactMode548D';out.mkdir()
project=r/'Tools/Probes/CompactModeSelectionProbe';runtime=r/'Tools/Artifacts/CombatC3Animated/CodexCompactInput548A/Build/CombatBoundaryProbe.dll'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,x):
    with (out/n).open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
identity=json.loads((runtime.parent.parent/'execution.json').read_text(encoding='utf-8'));assert identity['status']=='PASS' and sha(runtime)==identity['assemblySha256']
sources=[p for p in project.iterdir() if p.is_file()]+[runtime,runtime.parent/'sys4_integer_kernel.dll',Path(__file__).resolve()]
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='Actual authored numeric mode-selection fragment; no graph, original executable, rendered/native timing or whole control-flow acceptance.',sources=pins,timeoutSeconds=90))
sdk='C:/Program Files/dotnet/dotnet.exe';stages=[]
def run(n,cmd):
    start=time.perf_counter();p=subprocess.run(cmd,cwd=project,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=90)
    (out/(n+'.log')).write_bytes(p.stdout);stages.append(dict(stage=n,command=cmd,exit=p.returncode,seconds=time.perf_counter()-start))
    if p.returncode:save('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError(p.stdout.decode('utf-8',errors='replace'))
    return p.stdout.decode('utf-8').strip()
assert run('sdk',[sdk,'--version'])=='8.0.403'
run('build',[sdk,'build','CompactModeSelectionProbe.csproj','-c','Release','-o',str(out/'Build'),'-p:BaseIntermediateOutputPath='+str(out/'Obj')+'/', '-p:VerifiedRuntimeAssembly='+str(runtime),'-p:VerifiedRuntimeDirectory='+str(runtime.parent),'-p:UseSharedCompilation=false','-nodeReuse:false'])
(out/'Result').mkdir();status=run('test',[sdk,str(out/'Build/CompactModeSelectionProbe.dll'),str(r),str(out/'Result')])
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',stages=stages,sourcePinsStable=True))
print(status)
