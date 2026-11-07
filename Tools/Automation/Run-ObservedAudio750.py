"""One frozen736 build: observed audio binding and affected audio/prepared/prefix/guard regressions."""
from pathlib import Path
import hashlib,json,subprocess,time,sys

ROOT=Path(__file__).resolve().parents[2]
STAGE=sys.argv[1] if len(sys.argv)==2 else 'HeadlessA'
if STAGE not in ('HeadlessA','HeadlessB'):raise ValueError('Unreviewed750stage')
OUT=ROOT/'Tools/Artifacts/Save750'/STAGE
SDK=Path('C:/Program Files/dotnet/dotnet.exe')


def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,d):
    with (OUT/name).open('x',encoding='utf-8') as stream:json.dump(d,stream,indent=2);stream.write('\n')


def main():
    OUT.mkdir(exist_ok=False)
    sources=sorted(set([
        *(ROOT/'Ported Game/Assets/Scripts').glob('*.cs'),
        *(ROOT/'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),
        *(ROOT/'Ported Game/Assets/Editor').glob('*.cs'),
        *(ROOT/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),
        ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__).resolve(),
        ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll',
        ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll',
        ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.dll',
        ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.CJK.dll',
    ]))
    pins=[]
    for p in sources:
        relative=p.relative_to(ROOT);snapshot=OUT/'Sources'/relative;snapshot.parent.mkdir(parents=True,exist_ok=True)
        with snapshot.open('xb') as stream:stream.write(p.read_bytes())
        pins.append(dict(path=relative.as_posix(),sha256=sha(p)))
    save('intent.json',dict(sources=pins,reason='Observed caller binding into existing candidate audio/flags, saved track retained; no native preservation or playback permission. Actual muted private Sound tests plus737boundary/733preparation/726boot/guard regressions;fresh Unity integration required. Native B7/adoption remains blocked.',delegation='Primary native/cross-owner implementation and acceptance;no delegated session.'))
    stages=[]
    def run(name,args,timeout):
        start=time.perf_counter()
        try:p=subprocess.run(args,cwd=ROOT,stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=timeout)
        except subprocess.TimeoutExpired as e:
            (OUT/(name+'.stdout.log')).write_bytes(e.stdout or b'');(OUT/(name+'.stderr.log')).write_bytes(e.stderr or b'')
            stages.append(dict(stage=name,status='TIMEOUT',command=args,seconds=time.perf_counter()-start));save('execution.json',dict(status='FAIL',stages=stages));raise
        (OUT/(name+'.stdout.log')).write_bytes(p.stdout);(OUT/(name+'.stderr.log')).write_bytes(p.stderr)
        stages.append(dict(stage=name,exit=p.returncode,command=args,seconds=time.perf_counter()-start))
        if p.returncode:
            save('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError('Full failure retained: '+name)
        return p.stdout.decode('utf-8').strip()
    assert run('sdk',[str(SDK),'--version'],30)=='8.0.403'
    run('build',[str(SDK),'build',str(ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(OUT/'Build'),
        '-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
    assembly=OUT/'Build/CombatBoundaryProbe.dll';identity=sha(assembly)
    for name,mode in [('observed750','--native-observed-audio750'),('caller730','--native-caller730'),('fade727','--native-fade-candidate727'),('audio724','--native-audio724'),('sort746','--timed-sort746'),('manager745','--timed-manager745'),('input744','--timed-input744'),('origin742','--timed-origin742'),('timed553','--timed-manager553'),('timingRegression','--timed-manager553-regression'),('prepared740','--native-prepared-sound740'),('boundary737','--native-boundary737'),('guard','--canonical-guard567')]:
        destination=OUT/name;destination.mkdir()
        print(run(name,[str(SDK),str(assembly),str(ROOT),str(destination),mode],180),flush=True)
        assert sha(assembly)==identity
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    save('execution.json',dict(status='PASS_SCOPED',assemblySha256=identity,sourcePinsStable=True,stages=stages,
        scope='D5initial input flush/suppression/ordering;742origin/553timed/journal/callback plus preparedSound/boundary/guard regressions. B7/full load/adoption/gameplay remain blocked.'))
    print('PASS_SCOPED frozen750'+STAGE+' binary/source pins unchanged.',flush=True)


if __name__=='__main__':main()
