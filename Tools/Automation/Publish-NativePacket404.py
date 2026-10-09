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


prior = read(art / 'NativeFloor401Acceptance.json')
identity_path = art / 'NativePacket404Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_PACKET_INTEGER_ORACLE'
for ref in identity['protected'] + [identity['binary'], identity['build'], identity['audit']]:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
build = read(root / identity['build']['path'])
for ref in build['ownedIncludes'] + build['auxiliaryAudits'] + build['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativePacket404Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == identity['status'] and report['packetCases'] == 278784 and report['bitwidthCases'] == 65584 and report['comparedBytes'] == 42265924
    reports.append(pin(path))
audit = read(root / identity['audit']['path'])
assert audit['status'] == 'PASS_STATIC_PACKET_INTEGER_AUDIT'
assert audit['instructionCount'] == 170
scope = identity['scope']
static_refs = [identity['audit']]
for folder in ['NativePacket402Functions']:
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
    'Tools/Automation/Audit-NativePacket403.py',
    'Tools/Automation/Generate-NativePacket404Headers.py',
    'Tools/Automation/Build-NativePacket404.ps1',
    'Tools/Automation/Test-NativePacket404.ps1',
    'Tools/Native/CodecOverlapOracle/public_packet_fixture.c',
    'Tools/Native/CodecOverlapOracle/codec_packet_oracle.cpp',
    'Doc/NativeCodecPacketInput.md']]
assert pin(sources[-2])['sha256'] == identity['sourceSha256']
manifest = art / 'NativePacket404Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
manifest.write_text(json.dumps(dict(status=identity['status'], scope=scope, reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']], static=static_refs,
    sources=[pin(path) for path in sources], protected=identity['protected'],
    retainedFailures=prior['retainedFailures'], productionFactoryInstalled=False,
    limitations=['Pure packet integer fragments/file snapshots, not complete framing/codebook/floor/residue or live initialization',
                 'No complete synthesis/PCM/audio/persistence/Unity/gameplay/C3 acceptance']), indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native packet integer input with exact file masks',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete170-instruction pure packet/bitwidth audit,33 file/public mask entries',
                oracle='278784packet/65584bitwidth cases twice, guarded state/input, public and independent bit/cursor oracles',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Original live initialization, full synthesis/PCM/audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress404:' not in text
note = ('Progress404: packet input402/403 look/read/advance/bitwidth complete170instructions/405bytes '
        'audited,33 file/public masks identical. Fresh x86helper404 PASS278784packet/65584bitwidth cases '
        'twice/42265924bytes each; complete guarded20byte states/immutable inputs, publicOgg1.0 and '
        'independent individual-bit/cursor references. Covers0..32widths, alignment, exact-end zero-bit '
        'padding and EOF-still-advance. Wrapper boundendbyte128 proven; matrixendbyte65 explicit. '
        'No complete framing/codebook/floor/residue/synthesis/live init/PCM/audio/persistence/Unity/'
        'production/C3 acceptance. Protected unchanged. Next Huffman packed/original entry and vector '
        'dependencies. Evidence:Tools/Artifacts/CombatC3Animated/NativePacket404Acceptance.json; '
        'Doc/NativeCodecPacketInput.md.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: packet404 integer evidence published; C3 remains open.')
