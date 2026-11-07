"""Fresh bounded headless build and canonical native-value candidate verification."""
from pathlib import Path
import hashlib
import json
import subprocess
import sys
import time

ROOT = Path.cwd()
STAGE = sys.argv[1] if len(sys.argv)==2 else 'PhysicalA'
if STAGE not in ('PhysicalA','PhysicalB'):
    raise ValueError('Only exclusive722 stages A/B are reviewed.')
OUT = ROOT / 'Tools/Artifacts/Save722' / STAGE
SDK = Path('C:/Program Files/dotnet/dotnet.exe')
PROJECT = ROOT / 'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def save(name, value):
    with (OUT / name).open('x', encoding='utf-8') as stream:
        json.dump(value, stream, indent=2)
        stream.write('\n')


def main():
    OUT.mkdir()  # Exclusive stage; never reuse failed evidence.
    sources = sorted(set([
        *(ROOT / 'Ported Game/Assets/Scripts').glob('*.cs'),
        *(ROOT / 'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs'),
        *(ROOT / 'Ported Game/Assets/Editor').glob('*.cs'),
        *(ROOT / 'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),
        PROJECT, Path(__file__).resolve(),
    ]))
    sources += [ROOT / 'Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll', ROOT / 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll', ROOT / 'Tools/Native/TargetRaster/sys4_target_raster.cpp']
    backend=ROOT / 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
    accepted=ROOT / 'Tools/Artifacts/Frontend576/CodexSave709C/Build/KamidoriPort_Data/Plugins/x86_64/sys4_target_raster.dll'
    if sha(backend)!=sha(accepted): raise RuntimeError('Native renderer differs from verified709C.')
    sources.append(accepted)
    for name in ('I18N.dll', 'I18N.CJK.dll'):
        current = ROOT / 'Ported Game/Build/KamidoriPort_Data/Managed' / name
        verified = ROOT / 'Tools/Artifacts/Frontend576/CodexSave709C/Build/KamidoriPort_Data/Managed' / name
        if sha(current) != sha(verified):
            raise RuntimeError('Runtime codec differs from verified709C: ' + name)
        sources.extend((current, verified))
    pins = []
    for source in sources:
        relative = source.relative_to(ROOT)
        snapshot = OUT / 'Sources' / relative
        snapshot.parent.mkdir(parents=True, exist_ok=True)
        with snapshot.open('xb') as stream:
            stream.write(source.read_bytes())
        pins.append(dict(path=relative.as_posix(), sha256=sha(source)))
    save('intent.json', dict(
        scope='Explicit development mode0 restore graphics: actual hidden owned backbuffer/shared D16, canonical target-owner selection/clear; no normal execution/adoption.',
        changed=['Canonical target owner admits backbuffer-only setup without fabricated record host; source-target operations remain refused.', 'Fresh blocked candidate owns actual native device/backbuffer/depth under explicit development window parameters, no inferred native INI display policy.', 'Optional722 initializer admits reached unsigned backbuffer20D and selected mode0 native20E; no implicit select/clear, undefined pixel readback, normal frame or service dispatch.'],
        reason='Physical graphics/source target ownership boundary: two representative original slots from distinct immutable corpora and one synthetic source-domain refusal graph. Same backend DLL equals accepted709C; readback only after explicit clear, RGB equation independent of unused alpha. Test actual mode0 API success, phase/thread/budget/operand/lifetime refusals, unchanged legacy target APIs and strict721/720/canonical input/frame/source guard regressions. No expensive full graph rerun: pinned720 methods/fixtures unchanged except appended stop enum and guarded target owner setup.',
        reusable='Pinned480020/477AC0 and477C20/476E80 native device/depth contracts; accepted709C identical backend, hidden-window ownership source reviewed. Actual D3D target primitive does not prove Unity input/frame/presentation, native INI display/reset/mode1 policy or complete2s readiness.',
        delegation='No new delegation:716 Luna usage-limited; primary source/native/test review and acceptance, no model fallback/new usage claim.',
        sources=pins))
    stages = []

    def run(name, command, timeout):
        start = time.perf_counter()
        try:
            process = subprocess.run(command, cwd=ROOT, stdout=subprocess.PIPE,
                                     stderr=subprocess.PIPE, timeout=timeout)
        except subprocess.TimeoutExpired as error:
            (OUT / (name + '.stdout.log')).write_bytes(error.stdout or b'')
            (OUT / (name + '.stderr.log')).write_bytes(error.stderr or b'')
            stages.append(dict(stage=name, status='TIMEOUT', seconds=time.perf_counter()-start,
                               command=command, timeoutSeconds=timeout))
            save('execution.json', dict(status='FAIL', stages=stages))
            raise
        (OUT / (name + '.stdout.log')).write_bytes(process.stdout)
        (OUT / (name + '.stderr.log')).write_bytes(process.stderr)
        stages.append(dict(stage=name, exit=process.returncode,
                           seconds=time.perf_counter()-start, command=command))
        if process.returncode:
            save('execution.json', dict(status='FAIL', stages=stages))
            raise RuntimeError('Stage failed: ' + name + '; full stdout/stderr retained.')
        return process.stdout.decode('utf-8').strip()

    if run('sdk', [str(SDK), '--version'], 30) != '8.0.403':
        raise RuntimeError('Unexpected SDK; no build/test accepted.')
    run('build', [str(SDK), 'build', str(PROJECT), '-c', 'Release', '-o', str(OUT/'Build'),
                  '-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+'/',
                  '-p:DefaultItemExcludes=**/obj/**', '-p:UseSharedCompilation=false',
                  '-nodeReuse:false'], 180)
    assembly = OUT / 'Build/CombatBoundaryProbe.dll'
    if not assembly.is_file():
        raise RuntimeError('Fresh build has no assembly.')
    assembly_sha = sha(assembly)
    for stage, mode, timeout in (
        ('graphics-initialization', '--native-graphics722', 180),
        ('control-initialization', '--native-control721', 240),
        ('configuration-regression', '--native-config720', 240),
        ('read-skip-regression', '--workshop678-skip', 120),
        ('state-initialization', '--native-state719', 240),
        ('frame-input-callback-regression', '--canonical-budget562-regression', 180),
        ('guard-regression', '--canonical-guard567', 120),
    ):
        destination = OUT / stage
        destination.mkdir()
        print(run(stage, [str(SDK), str(assembly), str(ROOT), str(destination), mode], timeout), flush=True)
        if sha(assembly) != assembly_sha:
            raise RuntimeError('Tested assembly changed.')
    if not all(sha(ROOT/pin['path']) == pin['sha256'] for pin in pins):
        raise RuntimeError('Frozen source/dependency changed.')
    save('execution.json', dict(status='PASS_SCOPED', stages=stages,
                               assemblySha256=assembly_sha, sourcePinsStable=True,
                               scope='Actual owned D3D backbuffer/shared-depth20D/20E in explicit development mode0; two original slots reach1F7. Source targets/native INI display policy/reset/mode1 remain unadmitted. No normal frames/services/adoption, Unity or full rendered2s readiness.'))
    print('PASS_SCOPED exact fresh binary and source/dependency pins unchanged.', flush=True)


if __name__ == '__main__':
    main()
