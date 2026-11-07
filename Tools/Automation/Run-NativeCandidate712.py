"""Fresh bounded headless build and canonical native-value candidate verification."""
from pathlib import Path
import hashlib
import json
import subprocess
import sys
import time

ROOT = Path.cwd()
STAGE = sys.argv[1] if len(sys.argv) == 2 else 'HeadlessA'
if STAGE not in ('HeadlessA', 'HeadlessB'):
    raise ValueError('Only exclusive reviewed712 stages A/B are accepted.')
OUT = ROOT / 'Tools/Artifacts/Save712' / STAGE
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
    sources += [ROOT / 'Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll']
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
        scope='Actual canonical VM global integer/float/string owner join and actual709C I18N codec; incomplete VM execution refusal before all StepFrame work.',
        changed=['New private fresh-candidate constructor/factory; readonly incomplete flag blocks StepFrame before owner lease/frame/events. Existing constructor/default execution unchanged.', 'HeadlessB: native0xAE always publishes progress1 before pending-load test, matching complete416F10 numeric evidence. AE restoration remains unimplemented/refused when pending.'],
        reason='711 isolated owners were not joined to canonical VM and used host CP932. Full331-slot corpus and independent raw payload/public VM getters plus existing integer/value owner and normal frame/input/callback/guard regressions are required for this cross-owner change.',
        reusable='711G transport/layout/framing/native projection evidence retained. New all-owner session/frame installation, rendering/native execution/2s acceptance are not claimed.',
        delegation='Fresh recorded Luna Medium bounded native resume audit only; primary owns the constructor/factory/guard/test implementation and acceptance.',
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
        ('candidate', '--native-candidate712', 240),
        ('integer-owner', '--integer-owner-checkpoint616', 120),
        ('value-owner', '--value-owner-checkpoint617', 120),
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
                               scope='Canonical global value candidate join and execution refusal; no full session adoption/rendered load.'))
    print('PASS_SCOPED exact fresh binary and source/dependency pins unchanged.', flush=True)


if __name__ == '__main__':
    main()
