"""Bounded exact-linked parser test, isolated build/output and source pins."""
from pathlib import Path
import subprocess, json, hashlib, time
r=Path.cwd(); out=r/'Tools/Artifacts/CombatC3Animated/CodexMovieTiming547A';out.mkdir()
project=r/'Tools/Probes/NativeMovieTimingProbe'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
sources=[*project.iterdir(),r/'Ported Game/Assets/Scripts/Sys4MovieControlTiming.cs',Path(__file__).resolve()]
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources if p.is_file()]
def save(name,data):
    with (out/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
save('intent.json',dict(scope='Tier1 exact diagnostic payload parser only; knownness, legacy no-read, packet alignment and rejection. No native/Unity/latency proof.',sources=pins,timeoutSeconds=90))
sdk='C:/Program Files/dotnet/dotnet.exe';stages=[]
def run(stage,args,timeout):
    start=time.perf_counter()
    try:
        p=subprocess.run(args,cwd=project,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=timeout)
        (out/(stage+'.log')).write_bytes(p.stdout);code=p.returncode
    except subprocess.TimeoutExpired as e:
        (out/(stage+'.log')).write_bytes(e.stdout or b'');raise
    stages.append(dict(stage=stage,exit=code,seconds=time.perf_counter()-start,command=args))
    if code: save('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError((out/(stage+'.log')).read_text(encoding='utf-8',errors='replace'))
    return p.stdout.decode('utf-8').strip()
version=run('sdk',[sdk,'--version'],30);assert version=='8.0.403',version
run('build',[sdk,'build','NativeMovieTimingProbe.csproj','-c','Release','-o',str(out/'Build'),'-p:BaseIntermediateOutputPath='+str(out/'Obj')+'/', '-p:UseSharedCompilation=false','-nodeReuse:false'],90)
assembly=out/'Build/NativeMovieTimingProbe.dll';assert assembly.is_file()
(out/'Result').mkdir()
status=run('test',[sdk,str(assembly),str(out/'Result')],90)
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',sdk=version,stages=stages,sourcePinsStable=True,assemblySha256=sha(assembly)))
print(status)
