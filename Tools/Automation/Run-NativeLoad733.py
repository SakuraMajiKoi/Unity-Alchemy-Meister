"""Build one frozen733 binary and run bounded load preparation integration checks."""
from pathlib import Path
import hashlib
import json
import subprocess
import sys
import time

ROOT = Path(__file__).resolve().parents[2]
STAGE = sys.argv[1] if len(sys.argv)==2 else 'HeadlessA'
if STAGE not in ('HeadlessA','HeadlessB'): raise ValueError('Unreviewed stage')
OUT = ROOT / 'Tools/Artifacts/Save733' / STAGE
SDK = Path('C:/Program Files/dotnet/dotnet.exe')


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    OUT.mkdir(exist_ok=False)
    sources = sorted(set([
        *(ROOT / 'Ported Game/Assets/Scripts').glob('*.cs'),
        *(ROOT / 'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),
        *(ROOT / 'Ported Game/Assets/Editor').glob('*.cs'),
        *(ROOT / 'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),
        ROOT / 'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',
        ROOT / 'Doc/Game Systems/OpcodeInventory.json', Path(__file__).resolve(),
        ROOT / 'Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll',
        ROOT / 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll',
        ROOT / 'Ported Game/Build/KamidoriPort_Data/Managed/I18N.dll',
        ROOT / 'Ported Game/Build/KamidoriPort_Data/Managed/I18N.CJK.dll',
    ]))
    pins=[]
    for source in sources:
        relative=source.relative_to(ROOT); snapshot=OUT/'Sources'/relative
        snapshot.parent.mkdir(parents=True,exist_ok=True)
        with snapshot.open('xb') as stream: stream.write(source.read_bytes())
        pins.append(dict(path=relative.as_posix(),sha256=sha(source)))
    (OUT/'intent.json').write_text(json.dumps(dict(
        reason='New unified read-only load preparation orchestrator: test331original DAT+INI/effective source closures, canonical owner identity/isolation, snapshots, budgets, malformed inputs and pre-effect service refusal. Existing scalar/audio/callback implementations unchanged; no physical device or player change.',
        delegation='Primary-owned cross-subsystem integration/review; no new delegated session.', sources=pins),indent=2)+'\n')
    stages=[]
    def run(name,command,timeout):
        start=time.perf_counter()
        try:
            p=subprocess.run(command,cwd=ROOT,stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=timeout)
        except subprocess.TimeoutExpired as e:
            (OUT/(name+'.stdout.log')).write_bytes(e.stdout or b'');(OUT/(name+'.stderr.log')).write_bytes(e.stderr or b'')
            stages.append(dict(stage=name,status='TIMEOUT',command=command,seconds=time.perf_counter()-start))
            (OUT/'execution.json').write_text(json.dumps(dict(status='FAIL',stages=stages),indent=2)+'\n');raise
        (OUT/(name+'.stdout.log')).write_bytes(p.stdout);(OUT/(name+'.stderr.log')).write_bytes(p.stderr)
        stages.append(dict(stage=name,exit=p.returncode,seconds=time.perf_counter()-start,command=command))
        if p.returncode:
            (OUT/'execution.json').write_text(json.dumps(dict(status='FAIL',stages=stages),indent=2)+'\n')
            raise RuntimeError('Stage failed; full logs retained: '+name)
        return p.stdout.decode('utf-8').strip()
    assert run('sdk',[str(SDK),'--version'],30)=='8.0.403'
    run('build',[str(SDK),'build',str(ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),
        '-c','Release','-o',str(OUT/'Build'),'-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+'/',
        '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
    assembly=OUT/'Build/CombatBoundaryProbe.dll'; identity=sha(assembly)
    for name,mode in [('preparation','--native-load-preparation733'),('guard','--canonical-guard567')]:
        destination=OUT/name;destination.mkdir()
        print(run(name,[str(SDK),str(assembly),str(ROOT),str(destination),mode],180),flush=True)
        assert sha(assembly)==identity
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    (OUT/'execution.json').write_text(json.dumps(dict(status='PASS_SCOPED',assemblySha256=identity,
        sourcePinsStable=True,stages=stages,scope='Preparation and guard only; no initialized Title caller, complete callback, resources, adoption, gameplay, Unity or performance acceptance.'),indent=2)+'\n')
    print('PASS_SCOPED frozen733A binary/source pins unchanged.',flush=True)


if __name__=='__main__': main()
