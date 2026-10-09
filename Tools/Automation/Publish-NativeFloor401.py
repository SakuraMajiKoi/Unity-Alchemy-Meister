"""Publish controlled coefficient arithmetic without promoting integration."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())


prior = read(art / 'NativeMdctCoefficients398Acceptance.json')
identity_path = art / 'NativeFloor401Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_FLOOR_POINT_LINE_ORACLE'
for ref in identity['protected'] + [identity['binary'], identity['build'], identity['audit']]:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
build = read(root / identity['build']['path'])
for ref in build['ownedIncludes'] + build['auxiliaryAudits'] + build['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeFloor401Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == identity['status'] and report['pointCases'] == 10752 and report['lineCases'] == 2744 and report['comparedBytes'] == 22874112
    reports.append(pin(path))
audit = read(root / identity['audit']['path'])
assert audit['status'] == 'PASS_STATIC_FLOOR_POINT_LINE_AUDIT'
assert audit['instructionCount'] == 167
scope = identity['scope']
static_refs = [identity['audit']]
for folder in ['NativeSynthesis399Functions', 'NativeSynthesis399Dependencies']:
    path = art / folder / 'identity.json'
    export = read(path)
    assert export['status'] == 'PASS_STATIC_EXPORT'
    assert export['originalSha256'] == audit['originalSha256']
    static_refs.append(pin(path))
    for ref in export['files']:
        target = Path(ref['path'])
        if not target.is_absolute():
            target = root / target
        assert pin(target)['sha256'] == ref['sha256']
        static_refs.append(pin(target))
sources = [root / path for path in [
    'Tools/Automation/Audit-NativeFloor400.py',
    'Tools/Automation/Generate-NativeFloor401Headers.py',
    'Tools/Automation/Build-NativeFloor401.ps1',
    'Tools/Automation/Test-NativeFloor401.ps1',
    'Tools/Native/CodecOverlapOracle/public_floor_fixture.c',
    'Tools/Native/CodecOverlapOracle/codec_floor_oracle.cpp',
    'Doc/NativeCodecFloorSynthesis.md']]
assert pin(sources[-2])['sha256'] == identity['sourceSha256']
manifest = art / 'NativeFloor401Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
manifest.write_text(json.dumps(dict(status=identity['status'], scope=scope, reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']], static=static_refs,
    sources=[pin(path) for path in sources], protected=identity['protected'],
    retainedFailures=prior['retainedFailures'] + [pin(art / 'NativeFloor400StaticRejected/result.json')], productionFactoryInstalled=False,
    limitations=['Pure bounded floor leaves and file snapshots, not complete inverse floor/residue or live initialization',
                 'No complete synthesis/PCM/audio/persistence/Unity/gameplay/C3 acceptance']), indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native floor point and line arithmetic with exact file LUT',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete167-instruction pure point/line audit, all256 file/public LUT entries',
                oracle='10752point/2744line cases twice, complete guarded arrays and caller context',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Original live initialization, full synthesis/PCM/audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress401:' not in text
note = ('Progress401: static floor/residue dispatch399 recovered; complete pure floor point/line400 '
        '(167instructions/412bytes) and all256 file/public LUT entries audited. Exact x86helper401 PASS '
        '10752point/2744line cases twice/22874112bytes each at explicit24/53/MXCSR1F80; flags, endpoints, '
        'slopes, unrolled/tail widths and complete guarded buffers/caller controls covered. Initial static '
        '7-vs6 relocation-count assumption retained, corrected before execution. No complete inverse '
        'floor/residue/codebook/synthesis/live init/PCM/audio/persistence/Unity/production/C3 acceptance. '
        'Protected identities unchanged. Next recover floor memo and codebook/residue dependencies. '
        'Evidence:Tools/Artifacts/CombatC3Animated/NativeFloor401Acceptance.json; Doc/NativeCodecFloorSynthesis.md.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: floor401 arithmetic evidence published; C3 remains open.')
