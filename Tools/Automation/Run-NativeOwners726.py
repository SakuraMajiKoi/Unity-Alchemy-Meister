"""Fresh bounded headless build and canonical native-value candidate verification."""
from pathlib import Path
import hashlib
import json
import subprocess
import sys
import time

ROOT = Path.cwd()
STAGE = sys.argv[1] if len(sys.argv)==2 else 'HeadlessA'
if STAGE not in ('HeadlessA','HeadlessB'):
    raise ValueError('Only exclusive726 stages A/B are reviewed.')
OUT = ROOT / 'Tools/Artifacts/Save726' / STAGE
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
    sources.extend([ROOT / 'Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe', ROOT / 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll'])
    pins = []
    for source in sources:
        relative = source.relative_to(ROOT)
        snapshot = OUT / 'Sources' / relative
        snapshot.parent.mkdir(parents=True, exist_ok=True)
        with snapshot.open('xb') as stream:
            stream.write(source.read_bytes())
        pins.append(dict(path=relative.as_posix(), sha256=sha(source)))
    save('intent.json', dict(
        scope='Explicit original four-present Sound boot preferences consumed by canonical native device owner plus725gains/two saved-track starts. Native startup setting order audited,partial/unsupported profiles refused. No full config/fade/load/adoption acceptance.',
        changed=['Three native boot preference keys join strict sound input projection;four-present preference factory has no implicit fallback.', 'CanonicalSoundHost accepts explicit stored boot input and passes its exacttuple to existing native Sound boot;only observed enabled profile admitted before allocations.', 'Existing725 physical Sound test reuses native owners with explicit original boot input for726;legacy default profile remains distinct.'],
        reason='Canonical physicalSound constructor changed: complete/unsupported profile refusal before allocation,24raw signed tuple cases and two actual original-input native boot/PCM starts plus full725startup,724audio and save-owner regressions on one exactbinary. Native default/authored/persisted precedence separately audited from pinned native wrappers/vtable. No full configuration/fade/clock/VMadoption/readiness acceptance.',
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
        ('stored-boot-preferences', '--native-preferences726', 240),
        ('stored-sound', '--native-stored-sound725', 240),
        ('saved-music', '--native-music724', 240),
        ('audio-regression', '--native-audio724', 120),
        ('sound-settings', '--sound-settings662', 120),
        ('saved-record-initialization', '--native-records723', 240),
        ('graphics-regression', '--native-graphics722', 180),
        ('local-regression', '--native-local714', 240),
        ('source-regression', '--native-source716', 240),
        ('transition-regression', '--native-transitions717', 240),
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
                               scope='Observed all-present original Sound boot tuple plus physical saved-track/gain component verified. Other settings/missing preferences/unsupported boot/native host200/fade/clock/load/adoption and rendered2s remain open. Full retained725/724/723/save-owner regressions same binary.'))
    print('PASS_SCOPED exact fresh binary and source/dependency pins unchanged.', flush=True)


if __name__ == '__main__':
    main()
