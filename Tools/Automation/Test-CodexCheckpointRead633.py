"""633 shared read-only checkpoint admission and selected shared-owner regressions."""
from pathlib import Path
import subprocess,json,hashlib,time,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/sys.argv[1];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,obj):
    with (out/name).open('x',encoding='utf-8') as f:json.dump(obj,f,indent=2);f.write('\n')
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='633 shared read-only checkpoint admission and startup-prefix-only control fixture. No state transplant/save/load or Party acceptance; actual Unity frontier follows.',changed=['Factor existing checked checkpoint decoder from session mutation; preserve all restore/outcome/source/path guards. No new save format or writer.'],reason='Goal1Partyfirst user decision requires actual authored FIELDParty→FELLOW first view. Cheap source/geometry/refusal checks and startup-prefix controller regressions precede one meaningful Unity input/presentation frontier. Existing stock/recipe/equipment source families freshly rerun on same binary. No new host gameplay state/writer, arbitrary checkpoint work or default activation. Pure numeric stage cannot accept UI/native/performance.',sources=pins,timeoutSeconds=180))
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
status=run('test',[sdk,str(assembly),str(r),str(out/'Result'),'--checkpoint-read633'],120)
(out/'Interactive632Regression').mkdir()
run('interactive632-regression',[sdk,str(assembly),str(r),str(out/'Interactive632Regression'),'--interactive632'],120)
(out/'RestoreOnly631').mkdir()
run('restore-only631',[sdk,str(assembly),str(r),str(out/'RestoreOnly631'),'--saved-field631-restore'],120)
(out/'OwnerRegression').mkdir()
run('owner-regression',[sdk,str(assembly),str(r),str(out/'OwnerRegression'),'--canonical-budget562-regression'],120)
(out/'GuardRegression').mkdir()
run('guard-regression',[sdk,str(assembly),str(r),str(out/'GuardRegression'),'--canonical-guard567'],120)
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',sdk='8.0.403',stages=stages,assemblySha256=sha(assembly),sourcePinsStable=True))
print(status)
