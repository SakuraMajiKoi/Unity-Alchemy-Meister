"""Frozen complete Party cohort proof; read-only metadata, no decode/device/saves."""
from pathlib import Path
import subprocess,json,hashlib,time,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/sys.argv[1];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,obj):
    with (out/name).open('x',encoding='utf-8') as f:json.dump(obj,f,indent=2);f.write('\n')
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='626 complete direct FELLOWimage source cohorts: roster column4, item2000bank, skill1000bank plus625UI/portrait variants, matched independent213script numeric oracle and guarded headers. No state transplant/save/load or Party acceptance; actual Unity frontier follows.',changed=['Expanded source-derived cold Party image cohorts and explicit append uncertainty; same guarded owners, no active decode/state writes.'],reason='Goal1Partyfirst user decision requires actual authored FIELDParty→FELLOW first view. Cheap source/geometry/refusal checks and startup-prefix controller regressions precede one meaningful Unity input/presentation frontier. Existing stock/recipe/equipment source families freshly rerun on same binary. No new host gameplay state/writer, arbitrary checkpoint work or default activation. Pure numeric stage cannot accept UI/native/performance.',sources=pins,timeoutSeconds=180))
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
status=run('test',[sdk,str(assembly),str(r),str(out/'Result'),'--party-entry-images626'],120)
(out/'BaseImagesRegression').mkdir()
run('base-images-regression',[sdk,str(assembly),str(r),str(out/'BaseImagesRegression'),'--party-images625'],120)
(out/'EntryRegression').mkdir()
run('entry-regression',[sdk,str(assembly),str(r),str(out/'EntryRegression'),'--party-entry623'],120)
(out/'PrefixRegression').mkdir()
run('prefix-regression',[sdk,str(assembly),str(r),str(out/'PrefixRegression'),'--firstbattle587'],120)
(out/'AssignmentsRegression').mkdir()
run('assignments-regression',[sdk,str(assembly),str(r),str(out/'AssignmentsRegression'),'--gameplay-assignments621'],120)
(out/'RecipeRegression').mkdir()
run('recipe-regression',[sdk,str(assembly),str(r),str(out/'RecipeRegression'),'--gameplay-recipe620'],120)
(out/'InventoryRegression').mkdir()
run('inventory-regression',[sdk,str(assembly),str(r),str(out/'InventoryRegression'),'--gameplay-inventory619'],120)
(out/'Regression').mkdir()
run('regression',[sdk,str(assembly),str(r),str(out/'Regression'),'--canonical-budget562-regression'],120)
(out/'GuardRegression').mkdir()
run('guard-regression',[sdk,str(assembly),str(r),str(out/'GuardRegression'),'--canonical-guard567'],120)
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',sdk='8.0.403',stages=stages,assemblySha256=sha(assembly),sourcePinsStable=True))
print(status)
