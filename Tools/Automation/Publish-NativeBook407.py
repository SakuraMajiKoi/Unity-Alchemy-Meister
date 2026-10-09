"""Publish bounded Huffman evidence once; never promote runtime acceptance."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def pin(path):
    return dict(path=path.relative_to(root).as_posix(),
                sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())


manifest = art / 'NativeBook407Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
identity_path = art / 'NativeBook407Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_HUFFMAN_ENTRY_ORACLE'
for ref in identity['protected'] + [identity['binary'], identity['build'], identity['audit']]:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
build = read(root / identity['build']['path'])
for ref in build['ownedIncludes'] + build['auxiliaryAudits'] + build['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeBook407Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == identity['status']
    assert report['entryCases'] == 20080 and report['reverseCases'] == 65584
    assert report['comparedBytes'] == 3314496 and report['validEncodedRejected'] == 16
    reports.append(pin(path))
audit = read(root / identity['audit']['path'])
assert audit['status'] == 'PASS_STATIC_CODEBOOK_ENTRY_AUDIT'
assert audit['instructionCount'] == 172 and len(audit['calls']) == 8
static_refs = [identity['audit']]
for folder in ['NativeCodebook405Reverse', 'NativePacket402Functions', 'NativeSynthesis399Dependencies']:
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
    'Tools/Automation/Audit-NativeBook406.py',
    'Tools/Automation/Generate-NativeBook407Headers.py',
    'Tools/Automation/Build-NativeBook407.ps1',
    'Tools/Automation/Test-NativeBook407.ps1',
    'Tools/Native/CodecOverlapOracle/public_book_fixture.c',
    'Tools/Native/CodecOverlapOracle/codec_book_oracle.cpp',
    'Doc/NativeCodecCodebookEntry.md']]
assert pin(sources[-2])['sha256'] == identity['sourceSha256']
scope = identity['scope']
prior = read(art / 'NativePacket404Acceptance.json')
manifest.write_text(json.dumps(dict(status=identity['status'], scope=scope, reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']], static=static_refs,
    sources=[pin(path) for path in sources], protected=identity['protected'],
    dependencies=[pin(art / 'NativePacket404Acceptance.json')],
    retainedFailures=prior['retainedFailures'], productionFactoryInstalled=False,
    limitations=['Public-owned bounded setup tables, not original setup or live initialization',
                 '16 encoded cases rejected by both implementations; exact case attribution unrecorded',
                 'No vector/floor/residue/full PCM/audio/persistence/Unity/gameplay/C3 acceptance']),
    indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native bounded Huffman packed/original entry and reversal',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete172-instruction entry/reversal audit, pinned packet dependencies',
                oracle='20080entry/65584reversal cases twice, guarded public-owned tables/state and independent encoded checks;16 rejected encoded cases retained',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Original setup, vectors/floor/residue/full PCM, live audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress407:' not in text
note = ('Progress407: complete172-instruction/417-byte packed/original Huffman entry and reversal '
        'audit406 with eight reviewed calls to entry/reversal and pinned packet404 leaves. '
        'Fresh guarded x86helper407 PASS20080entry/65584reversal cases twice/3314496bytes each. '
        'Seven public-owned setup books cover sparse/uneven/uniform/long codes and EOF; complete '
        'cursor state, immutable tables/fields/input and independent accepted encoded-entry/length '
        'checks match. Both implementations reject16 encoded cases; exact input attribution remains '
        'unrecorded, no synthesized success. No original setup/vector/floor/residue/full PCM/audio/'
        'persistence/Unity/production/C3 acceptance. Protected unchanged. '
        'Evidence:Tools/Artifacts/CombatC3Animated/NativeBook407Acceptance.json; '
        'Doc/NativeCodecCodebookEntry.md. Next vector-add indexing/rounding/EOF and stack dependencies.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: bounded Huffman407 evidence published; C3 remains open.')
