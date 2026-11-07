"""Freeze/build once and test actual canonical shared-map boundary transfer."""
from pathlib import Path
import hashlib,json,subprocess,time,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save762/HeadlessA';SDK='C:/Program Files/dotnet/dotnet.exe'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
for name in ('Sys4NativeSharedSnapshot762.cs','Sys4Vm.NativeSavedShared762.cs'):
    p=ROOT/'Ported Game/Assets/Scripts'/(name+'.meta')
    with p.open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
OUT.mkdir(exist_ok=False)
sources=sorted(set([*(ROOT/'Ported Game/Assets/Scripts').rglob('*.cs'),*(ROOT/'Ported Game/Assets/Editor').glob('*.cs'),*(ROOT/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__),ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll',ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll',ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.dll',ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.CJK.dll']))
pins=[]
for p in sources:
    dest=OUT/'Sources'/p.relative_to(ROOT);dest.parent.mkdir(parents=True,exist_ok=True)
    with dest.open('xb') as f:f.write(p.read_bytes())
    pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
create('intent.json',dict(sources=pins,scope='762boundedactualcanonicalcurrent-data maps captured beforeVFS andcopiedintofreshcandidate same dictionaryfields;actualauthored1A2/1A9syntheticstores,interveningVFSmapmutation/refusal,nonalias/logicalbudgets andexistingboundary/observed/preparation/guard regressions. No protectedtext/source/CG/voiceinspection or adoption. Primarydirect,no subagent.'))
stages=[]
def run(name,args,timeout):
    began=time.perf_counter()
    try:r=subprocess.run(args,cwd=ROOT,capture_output=True,timeout=timeout)
    except subprocess.TimeoutExpired as e:
        (OUT/(name+'.stdout.log')).write_bytes(e.stdout or b'');(OUT/(name+'.stderr.log')).write_bytes(e.stderr or b'');create('execution.json',dict(status='FAIL_TIMEOUT',stage=name,stages=stages));raise
    (OUT/(name+'.stdout.log')).write_bytes(r.stdout);(OUT/(name+'.stderr.log')).write_bytes(r.stderr);stages.append(dict(stage=name,command=args,exit=r.returncode,seconds=time.perf_counter()-began))
    if r.returncode:create('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError('Full failure retained:'+name)
    return r.stdout.decode('utf-8').strip()
assert run('sdk',[SDK,'--version'],30)=='8.0.403'
run('build',[SDK,'build',str(ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(OUT/'Build'),'-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
assembly=OUT/'Build/CombatBoundaryProbe.dll';identity=sha(assembly)
for name,mode in [('shared762','--native-shared762'),('boundary737','--native-boundary737'),('observed750','--native-observed-audio750'),('preparation733','--native-load-preparation733'),('guard','--canonical-guard567')]:
    dest=OUT/name;dest.mkdir();print(run(name,[SDK,str(assembly),str(ROOT),str(dest),mode],180),flush=True);assert sha(assembly)==identity
assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
create('execution.json',dict(status='PASS_SCOPED_SHARED_CALLER_TRANSFER',assemblySha256=identity,sourcePinsStable=True,stages=stages,
    scope='Observedmanagedshared-map transfer/noninterference/budget/isolation only;notnativefullcaller/INI/profile-file/read-text/CRT/physicalbackend/B7/adoption/gameplay/performanceacceptance.'))
print('PASS_SCOPED frozen762headless source/binary unchanged.',flush=True)
