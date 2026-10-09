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


prior = read(art / 'NativeWindowCoefficients396Acceptance.json')
identity_path = art / 'NativeMdctCoefficients398IndexedCompared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_CONTROLLED_MDCT_COEFFICIENT_ORACLE'
for ref in identity['protected'] + [identity['binary'], identity['build'], identity['audit']]:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
build = read(root / identity['build']['path'])
for ref in build['ownedIncludes'] + build['auxiliaryAudits'] + build['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeMdctCoefficients398IndexedCompared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == identity['status'] and report['cases'] == 4 and report['comparedBytes'] == 27696
    reports.append(pin(path))
audit = read(root / identity['audit']['path'])
assert audit['status'] == 'PASS_STATIC_CONTROLLED_MDCT_CONSTRUCTION_AUDIT'
assert audit['instructionCount'] == 310
scope = identity['scope']
sources = [root / path for path in [
    'Tools/Automation/Audit-NativeMdctConstruction397.py',
    'Tools/Automation/Generate-NativeMdct398Headers.py',
    'Tools/Automation/Build-NativeMdctCoefficients398.ps1',
    'Tools/Automation/Test-NativeMdctCoefficients398.ps1',
    'Tools/Native/CodecOverlapOracle/codec_mdct_coefficients.cpp',
    'Doc/NativeCodecMdctConstruction.md']]
assert pin(sources[-2])['sha256'] == identity['sourceSha256']
manifest = art / 'NativeMdctCoefficients398Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
manifest.write_text(json.dumps(dict(status=identity['status'], scope=scope, reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']], static=[identity['audit']],
    sources=[pin(path) for path in sources], protected=identity['protected'],
    retainedFailures=prior['retainedFailures'] + [pin(art / 'NativeMdctCoefficients398Compared/result.json'), pin(art / 'NativeMdctConstruction397StaticRejected/result.json'), pin(art / 'NativeMdctCoefficients398Build/review.json')], productionFactoryInstalled=False,
    limitations=['Controlled allocator and selected SSE2 fragments, not original heap/CRT/live initialization',
                 'No complete synthesis/PCM/audio/persistence/Unity/gameplay/C3 acceptance']), indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native MDCT coefficient construction with controlled dependencies',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete constructor and selected finite math fragments, 310instructions, exact file constants',
                oracle='4 controlled x86 cases twice, full coefficient/bitrev arrays and lookup fields with guards',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Original live initialization, full synthesis/PCM/audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress398:' not in text
note = ('Progress398: complete MDCT constructor and selected finite SSE2 log/floor/trunc fragments397 '
        '(310instructions) with bounded owned allocations and trig393 callbacks PASS4cases twice/27696bytes each. '
        'Full coefficient/bitrev arrays and normalized lookup fields match public1.0 at explicit24/53/MXCSR1F80. '
        'Initial static classification failures retained; wrong callback-count build rejected unexecuted; '
        'first executed helper fault exit3 retained, sole cause unproved. Concrete three indexed log-table '
        'relocation omissions corrected in superseding indexed audit; fresh independently reviewed build '
        'passes. Original live dispatch/allocator/CRT/init remain unproved; no full PCM/audio/persistence/'
        'Unity/production/C3 acceptance. Protected identities unchanged. Next remaining synthesis then '
        'canonical resource/audio ownership. Evidence:Tools/Artifacts/CombatC3Animated/NativeMdctCoefficients398Acceptance.json; '
        'Doc/NativeCodecMdctConstruction.md.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: controlled MDCT398 evidence published; C3 remains open.')
