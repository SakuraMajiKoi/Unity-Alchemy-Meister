"""Build once and run bounded shared bootstrap preflight and canonical save rejection fixtures."""
from pathlib import Path
import subprocess,json,hashlib,time,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/sys.argv[1];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,obj):
    with (out/name).open('x',encoding='utf-8') as f:json.dump(obj,f,indent=2);f.write('\n')
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),*(r/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),r/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve()]))
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources]
save('intent.json',dict(scope='582shared pure route helpers, deferred vs immediate pointer move/press/release, actual numeric rectangle and mouse-read VM instructions with GameSession input journal, FIELD tutorial sink forwarding, wrong hit rejection and existing570route classifier plus selected562regressions. No assets/native device/process/Unity/rendered/real-route acceptance.',changed=['Three pure route helpers centralized in runtime DevelopmentFixtures namespace, oldEditor files forward-only','Optional pointer snapshot sink replaces10directFieldwrites and forwards all3nestedTableClickdrivers; Editor default preserved','Editor consumers/tests import runtime fixture types, csproj compiles sharedsource'],reason='Actual standalone route needs helpers without Editor assembly or input writes outside GameSession journal. Before snapshot/source review pin exact extraction and unchanged keyedge/tick/present/clock behavior. Focused managed tests precede actualUnity compile/lifecycle regression. Full battle/default/native/manual acceptance open,581all raw failures retained; no heavy replay justified by source-only extraction.',sources=pins,timeoutSeconds=180))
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
status=run('test',[sdk,str(assembly),str(r),str(out/'Result'),'--route-input582'],120)
(out/'Regression').mkdir()
run('regression',[sdk,str(assembly),str(r),str(out/'Regression'),'--canonical-budget562-regression'],120)
assert all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS',sdk='8.0.403',stages=stages,assemblySha256=sha(assembly),sourcePinsStable=True))
print(status)
