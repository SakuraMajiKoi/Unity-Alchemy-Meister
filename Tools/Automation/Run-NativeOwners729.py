"""Fresh bounded headless build and canonical native-value candidate verification."""
from pathlib import Path
import hashlib
import json
import subprocess
import sys
import time

ROOT = Path.cwd()
STAGE = sys.argv[1] if len(sys.argv)==2 else 'HeadlessA'
if STAGE not in ('HeadlessA','HeadlessB','HeadlessC'):
    raise ValueError('Only exclusive729 stages A/B/C are reviewed.')
OUT = ROOT / 'Tools/Artifacts/Save729' / STAGE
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
        scope='Saved SE identity owner joins actual blocked VM AudioState; canonical Sound reuses exact unbound owner with explicit original preferences. Isolated resource application before callback only; caller-buffer/audio graph/adoption still incomplete.',
        changed=['Candidate729 creates one saved SE owner in AudioState; immutable expected IDs guard later mutation.', 'Sound host optionally binds same unbound manager, refusing existing/partial bindings and missing original preferences before allocation.', 'VM resource application refuses wrong/retired/changed/repeated/ordinary owners; marks attempt before effects; normal execution and B7 guards remain.'],
        reason='Canonical AudioState/VM/Sound constructor owner integration changed:331original candidates plus3actual hidden muted Sound owners;preflight/refusal/failure checks;full728SE,726original-preference and725gain physical regressions plus724music/callback/shared Sound/savebindings/ownership/input/clock/guard tests on one exact binary.',
        delegation='Primary owns architecture/native/cross-owner integration and acceptance;no new subagent or unverified model routing.',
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
        ('se-owner', '--native-se-owner729', 240),
        ('saved-se', '--native-se728', 240),
        ('physical-se', '--native-se728-physical', 240),
        ('stored-preferences', '--native-preferences726', 240),
        ('stored-gains', '--native-stored-sound725', 240),
        ('saved-music', '--native-music724', 240),
        ('fade-candidate', '--native-fade-candidate727', 120),
        ('audio-regression', '--native-audio724', 120),
        ('sound-settings', '--sound-settings662', 120),
        ('pcm-owner', '--native-pcm-owner365', 120),
        ('sound-bank', '--native-sound-bank372', 120),
        ('local-regression', '--native-local714', 240),
        ('source-regression', '--native-source716', 240),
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
                               scope='Same canonical blocked VM/AudioState/SE/Sound component integration with explicit original preferences;controlled nonprotected resource fixture only. All original resources/caller-buffer/fade/flags/clock and full callback/adoption/gameplay/readiness remain open.'))
    print('PASS_SCOPED exact fresh binary and source/dependency pins unchanged.', flush=True)


if __name__ == '__main__':
    main()
