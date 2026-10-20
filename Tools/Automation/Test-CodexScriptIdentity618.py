"""Build once and run focused synthetic scenario-stage diagnostics and guard regression."""
from pathlib import Path
import subprocess,json,hashlib,time,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/sys.argv[1];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,obj):
    with (out/name).open('x',encoding='utf-8') as f:json.dump(obj,f,indent=2);f.write('\n')
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
sources.extend(sorted((r/'Ported Game/Assets/Plugins/x86_64').glob('sys4_*.dll')))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='618exact successful parse buffer -> Sys4Script reference provenance for shared bootstrap and executable closure/scenario sources. No script payload retained or serialized. Prep-only recipe coverage intentionally incomplete; no VM restoration/save activation.',changed=['Bootstrap input catalog plus closure read and guarded dynamic ADV parse recording, forwarded through the same BootstrapClient/Session seams. Record before mutable diagnostic observer, cache lookup never re-resolves.'],reason='617value graph cannot support later script/PC adoption without exact immutable source identity. Own sliced-byte/hash/callback/override/conflict/failure tests, actual same-owner606dynamic provenance/guard fixture, bootstrap563read-only metadata,564preflight/saveguard,613literal and selected562/567regressions. One hidden owned D3D fixture, no audio/capture/physical input/Unity/fullbattle/save writes/originalprocess/restricted operations.',sources=pins,timeoutSeconds=180))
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
status=run('test',[sdk,str(assembly),str(r),str(out/'Result'),'--script-identity618'],120)
run('literal-regression',[sdk,str(assembly),str(r),str(out/'Result'),'--literal-call-writes613'],120)
run('inputs-regression',[sdk,str(assembly),str(r),str(out/'Result'),'--bootstrap-inputs563'],120)
run('bootstrap-regression',[sdk,str(assembly),str(r),str(out/'Result'),'--bootstrap-client564'],120)
run('scenario-test',[sdk,str(assembly),str(r),str(out/'Result'),'--scenario-stages606'],120)
(out/'Regression').mkdir()
run('regression',[sdk,str(assembly),str(r),str(out/'Regression'),'--canonical-budget562-regression'],120)
(out/'GuardRegression').mkdir()
run('guard-regression',[sdk,str(assembly),str(r),str(out/'GuardRegression'),'--canonical-guard567'],120)
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',sdk='8.0.403',stages=stages,assemblySha256=sha(assembly),sourcePinsStable=True))
print(status)




