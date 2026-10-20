"""Bounded current-runtime compile and per-source completion fixture, no graph launch."""
from pathlib import Path
import subprocess,json,hashlib,time
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/__import__('sys').argv[1];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,x):
    with (out/n).open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='Compile current runtime and selected-source completion; fixture uses supplied factories/managed owners only, no codec/audio/native process. Editor integration remains uncompiled by .NET.',sources=pins,reason='551 extracts only actual FIELD literal candidates and tests exact owned task reuse metadata; prewarming happens before live clock. Replay/fallback bytes/ownership retained;548cause remains unknown. Fixture tests independent held tasks before any actual Unity route.',timeoutSeconds=180))
sdk='C:/Program Files/dotnet/dotnet.exe';cwd=r/'Tools/Probes/NativeMovieTimingProbe';stages=[]
def run(n,cmd,timeout):
    start=time.perf_counter();p=subprocess.run(cmd,cwd=cwd,stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=timeout)
    (out/(n+'.stdout.log')).write_bytes(p.stdout);(out/(n+'.stderr.log')).write_bytes(p.stderr);stages.append(dict(stage=n,exit=p.returncode,seconds=time.perf_counter()-start,command=cmd))
    if p.returncode:save('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError(p.stdout.decode('utf-8',errors='replace')+p.stderr.decode('utf-8',errors='replace'))
    return p.stdout.decode('utf-8').strip()
assert run('sdk',[sdk,'--version'],30)=='8.0.403'
run('build',[sdk,'build',str(r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(out/'Build'),'-p:BaseIntermediateOutputPath='+str(out/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
assembly=out/'Build/CombatBoundaryProbe.dll';assert assembly.is_file();(out/'Result').mkdir()
status=run('test',[sdk,str(assembly),str(r),str(out/'Result'),'--timed-manager553-regression'],60)
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',sdk='8.0.403',stages=stages,assemblySha256=sha(assembly),sourcePinsStable=True))
print(status)
