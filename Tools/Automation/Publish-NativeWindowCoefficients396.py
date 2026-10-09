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


prior = read(art / 'NativeCrtContext394Acceptance.json')
identity_path = art / 'NativeWindowCoefficients396Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_CONTROLLED_WINDOW_COEFFICIENT_ORACLE'
for ref in identity['protected'] + [identity['binary'], identity['build'], identity['audit']]:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
build = read(root / identity['build']['path'])
for ref in build.get('ownedIncludes', []):
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeWindowCoefficients396Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == identity['status'] and report['cases'] == 12 and report['comparedBytes'] == 9216
    reports.append(pin(path))
audit = read(root / identity['audit']['path'])
assert audit['status'] == 'PASS_STATIC_WINDOW_CONSTRUCTION_DEPENDENCIES'
assert audit['instructionCount'] == 60 and audit['span']['length'] == 148
scope = identity['scope']
sources = [root / path for path in [
    'Tools/Automation/Audit-NativeWindowConstruction395.py',
    'Tools/Automation/Generate-NativeWindow396Headers.py',
    'Tools/Automation/Build-NativeWindowCoefficients396.ps1',
    'Tools/Automation/Test-NativeWindowCoefficients396.ps1',
    'Tools/Native/CodecOverlapOracle/codec_window_coefficients.cpp',
    'Doc/NativeCodecWindowConstruction.md']]
assert pin(sources[-2])['sha256'] == identity['sourceSha256']
manifest = art / 'NativeWindowCoefficients396Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
manifest.write_text(json.dumps(dict(status=identity['status'], scope=scope, reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']], static=[identity['audit']],
    sources=[pin(path) for path in sources], protected=identity['protected'],
    retainedFailures=prior['retainedFailures'], productionFactoryInstalled=False,
    limitations=['Controlled allocator/free/SSE2 dependencies, not original heap/CRT/live initialization',
                 'No complete synthesis/PCM/audio/persistence/Unity/gameplay/C3 acceptance']), indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native window coefficient construction with controlled dependencies',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete60-instruction constructor dependency audit and exact file constants',
                oracle='12 controlled x86 cases twice, full coefficient arrays and lifecycle guards',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Original live initialization, full synthesis/PCM/audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress396:' not in text
note = ('Progress396: complete native window constructor395 (60instructions/148bytes) audited; controlled '
        'calloc/free and finite-domain SSE2 sine callbacks preserve recovered call ABI and sequence. '
        'Full128/1024 coefficient arrays, unsupported-type allocation/retirement, guards and caller context '
        'PASS12cases twice/9216bytes each at explicit24/53 precision/MXCSR1F80. Exact file constants; '
        'original live globals/allocator/CRT not executed. No full PCM/audio/persistence/Unity/production/C3 '
        'acceptance. Protected identities unchanged. Next complete MDCT coefficient construction and remaining '
        'synthesis. Evidence:Tools/Artifacts/CombatC3Animated/NativeWindowCoefficients396Acceptance.json; '
        'Doc/NativeCodecWindowConstruction.md.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: controlled window396 evidence published; C3 remains open.')
