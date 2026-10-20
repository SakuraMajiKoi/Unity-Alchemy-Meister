"""Build once and run bounded shared runtime Sound and preparation ownership fixtures."""
from pathlib import Path
import subprocess,json,hashlib,time,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/sys.argv[1];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,obj):
    with (out/name).open('x',encoding='utf-8') as f:json.dump(obj,f,indent=2);f.write('\n')
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='Shared existing first-run Sound owner with explicit window/mute/precision, native muted BGM32 and SE020, owned/borrowed hidden-window retirement and selected preparation task regressions. No audible output, protected voices or original execution.',changed=['Lift existing Editor Sound orchestration to runtime; thin Editor fixture wrapper preserves one graph','Explicit borrowed game window versus owned hidden fixture profile, mute/precision inputs and conservative retained failure ownership'],reason='Production bootstrap cannot depend on Editor-only Sound orchestration. Reuse existing backend/resources rather than add another audio stack. Focused ownership/readiness checks instead of full battle replay.',sources=pins,timeoutSeconds=180))
sdk='C:/Program Files/dotnet/dotnet.exe';cwd=r/'Tools/Probes/NativeMovieTimingProbe';stages=[]
def run(name,cmd,timeout):
    start=time.perf_counter();p=subprocess.run(cmd,cwd=cwd,stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=timeout)
    (out/(name+'.stdout.log')).write_bytes(p.stdout);(out/(name+'.stderr.log')).write_bytes(p.stderr)
    stages.append(dict(stage=name,exit=p.returncode,seconds=time.perf_counter()-start,command=cmd))
    if p.returncode:save('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError(p.stdout.decode('utf-8',errors='replace')+p.stderr.decode('utf-8',errors='replace'))
    return p.stdout.decode('utf-8').strip()
assert run('sdk',[sdk,'--version'],30)=='8.0.403'
run('build',[sdk,'build',str(r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(out/'Build'),'-p:BaseIntermediateOutputPath='+str(out/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
assembly=out/'Build/CombatBoundaryProbe.dll';assert assembly.is_file();(out/'Result').mkdir()
status=run('test',[sdk,str(assembly),str(r),str(out/'Result'),'--canonical-sound561'],60)
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',sdk='8.0.403',stages=stages,assemblySha256=sha(assembly),sourcePinsStable=True))
print(status)
