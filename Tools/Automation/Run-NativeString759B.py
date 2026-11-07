"""Frozen759 independent CP932 reference and full prepared string-owner lifetimes."""
from pathlib import Path
import hashlib,json,subprocess,time
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save759/HeadlessB';SDK='C:/Program Files/dotnet/dotnet.exe'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
sources=sorted(set([*(ROOT/'Ported Game/Assets/Scripts').rglob('*.cs'),*(ROOT/'Ported Game/Assets/Editor').glob('*.cs'),*(ROOT/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__),ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll',ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll',ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.dll',ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.CJK.dll']))
pins=[]
for p in sources:
    rel=p.relative_to(ROOT);dest=OUT/'Sources'/rel;dest.parent.mkdir(parents=True,exist_ok=True)
    with dest.open('xb') as f:f.write(p.read_bytes())
    pins.append(dict(path=rel.as_posix(),sha256=sha(p)))
create('intent.json',dict(sources=pins,scope='759actualPreparedSlot733stringowners compared with independent.NETCodePagesCP932unicodehashes and actualI18Nruntime bytes;inputbufferszeroed/otherownermutated/GC/guard verification. No decoded strings orprotectedsource output. ActualUnityplayerverification separate. No protectedsource/text/CG/voiceinspection or adoption. Primarydirect;no subagent.'))
stages=[]
def run(name,args,timeout):
    began=time.perf_counter()
    try:r=subprocess.run(args,cwd=ROOT,capture_output=True,timeout=timeout)
    except subprocess.TimeoutExpired as e:
        (OUT/(name+'.stdout.log')).write_bytes(e.stdout or b'');(OUT/(name+'.stderr.log')).write_bytes(e.stderr or b'');create('execution.json',dict(status='FAIL_TIMEOUT',stage=name,stages=stages));raise
    (OUT/(name+'.stdout.log')).write_bytes(r.stdout);(OUT/(name+'.stderr.log')).write_bytes(r.stderr)
    stages.append(dict(stage=name,command=args,exit=r.returncode,seconds=time.perf_counter()-began))
    if r.returncode:create('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError('Full failure retained:'+name)
    return r.stdout.decode('utf-8').strip()
assert run('sdk',[SDK,'--version'],30)=='8.0.403'
run('build',[SDK,'build',str(ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(OUT/'Build'),'-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
assembly=OUT/'Build/CombatBoundaryProbe.dll';identity=sha(assembly)
for name,mode in [('reference759','--native-string-reference759'),('boundary737','--native-boundary737'),('observed750','--native-observed-audio750'),('preparation733','--native-load-preparation733'),('guard','--canonical-guard567')]:
    dest=OUT/name;dest.mkdir();print(run(name,[SDK,str(assembly),str(ROOT),str(dest),mode],180),flush=True);assert sha(assembly)==identity
assert all(sha(ROOT/r['path'])==r['sha256'] for r in pins)
create('execution.json',dict(status='PASS_SCOPED',assemblySha256=identity,sourcePinsStable=True,stages=stages,scope='Numericbufferadmission/corpus and preparation/observedbinding/privateprefix/guard regressions only;not nativeheapownership/RNGdomain/nativepreservation/B7/adoption/gameplay/performance.'))
print('PASS_SCOPED frozen759headless source/binary unchanged.',flush=True)
