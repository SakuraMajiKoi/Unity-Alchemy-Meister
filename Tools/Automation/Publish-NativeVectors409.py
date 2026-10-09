"""One-shot scoped vector evidence publication; no acceptance promotion."""
from pathlib import Path
import hashlib
import json
root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())


manifest = art / 'NativeVectors409Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
identity_path = art / 'NativeVectors409Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_CODEBOOK_VECTOR_ORACLE'
for ref in identity['protected'] + [identity['binary'], identity['build'], identity['audit']]:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
build = read(root / identity['build']['path'])
for ref in build['ownedIncludes'] + build['auxiliaryAudits'] + build['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeVectors409Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == identity['status']
    assert report['contiguousCases'] == 13824 and report['interleavedCases'] == 165888
    assert report['comparedBytes'] == 487378944 and report['auditedInstructions'] == 282
    reports.append(pin(path))
audit = read(root / identity['audit']['path'])
assert audit['status'] == 'PASS_STATIC_CODEBOOK_VECTOR_AUDIT'
assert audit['instructionCount'] == 282 and len(audit['calls']) == 9
assert len(audit['jumpTable']['targets']) == 8
static_refs = [identity['audit']] + audit['evidence']
for ref in audit['evidence']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
sources = [root / path for path in [
    'Tools/Automation/Audit-NativeVectors408.py',
    'Tools/Automation/Generate-NativeVectors409Headers.py',
    'Tools/Automation/Build-NativeVectors409.ps1',
    'Tools/Automation/Test-NativeVectors409.ps1',
    'Tools/Native/CodecOverlapOracle/codec_vectors_oracle.cpp',
    'Doc/NativeCodecVectorAdds.md']]
assert pin(sources[-2])['sha256'] == identity['sourceSha256']
prior = read(art / 'NativeBook407Acceptance.json')
scope = identity['scope']
manifest.write_text(json.dumps(dict(status=identity['status'], scope=scope, reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']], static=static_refs,
    sources=[pin(path) for path in sources], protected=identity['protected'],
    dependencies=[pin(art / 'NativeBook407Acceptance.json')],
    retainedFailures=prior['retainedFailures'], productionFactoryInstalled=False,
    limitations=['Guarded public-owned scalar/value tables, not original setup/live initialization',
                 'Independent indexing path shares packed-entry helper; not independent Huffman decoding',
                 'No strided add/stack/floor/residue/full PCM/audio/persistence/Unity/gameplay/C3']),
    indent=2)+'\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native contiguous/interleaved codebook vector adds',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete282-instruction vector audit, eight exact relocated switch targets',
                oracle='13824contiguous/165888interleaved cases twice, guarded output/state and independent flattened indexing, x8724/53',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Strided allocation/security, original setup/floor/residue/full PCM/live audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2)+'\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress409:' not in text
note = ('Progress409: native contiguous/interleaved adds408 complete282instructions/696bytes, '
        'nine calls and eight switch targets audited. Fresh helper409 PASS13824contiguous/'
        '165888interleaved cases twice/487378944bytes each: full guarded buffers/cursors, '
        'public1.0 and independent flattened indexing,24/53 precision, sparse/EOF/misaligned/'
        'whole-vector overshoot. Independent indexing shares packed-entry helper. Original '
        'setup, strided allocation/security, floor/residue/full PCM/audio/persistence/Unity/'
        'production/C3 still open. Protected unchanged. '
        'Evidence:Tools/Artifacts/CombatC3Animated/NativeVectors409Acceptance.json; '
        'Doc/NativeCodecVectorAdds.md. Next strided stack/security and floor/residue.\n\n')
path.write_text(text.replace(marker, note+marker, 1), encoding='utf-8')
print('PASS: vector409 evidence published; C3 remains open.')
