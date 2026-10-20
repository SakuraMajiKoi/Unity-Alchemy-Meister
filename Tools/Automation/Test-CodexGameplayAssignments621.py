"""One frozen build, pure authored recipe/production-owner proofs; no device or saves."""
from pathlib import Path
import subprocess,json,hashlib,time,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/sys.argv[1];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,obj):
    with (out/name).open('x',encoding='utf-8') as f:json.dump(obj,f,indent=2);f.write('\n')
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='621 whole effective SETEQUIP assignment-count rebuild on canonical VM, separate available stock and assignment counts; no checkpoint expansion.',changed=['Canonical assignment-count reader reuses existing VM/shared publication guard. Full SETEQUIP remains sole rebuild writer.'],reason='Bounded FELLOW/MENU/SHOP/STUDIO audit identifies SETEQUIP shared assignment bank. Test exact2000clear, roster/status masks,3slots, acquired category2fourlinks, duplicates/mass fan-in/idempotent in-domain and outside-reference clear boundary; explicit synthetic tables. Recheck619inventory/620recipe and shared owner/save guards. No actual menu mutation/recruitment/derived stats assumed. Reuse unchanged graphics/audio/render/native evidence within its scope: this change adds no presentation/input/clock behavior. Pure CPU fixture cannot close Unity/native/gameplay acceptance. No fullroute/device/audio/capture/originalprocess/Ghidra/save writes.',sources=pins,timeoutSeconds=180))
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
status=run('test',[sdk,str(assembly),str(r),str(out/'Result'),'--gameplay-assignments621'],120)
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
