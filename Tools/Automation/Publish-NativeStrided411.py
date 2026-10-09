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


manifest = art / 'NativeStrided411Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
identity_path = art / 'NativeStrided411Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_STRIDED_STACK_ORACLE'
for ref in identity['protected'] + [identity['binary'], identity['build'], identity['audit']]:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
build = read(root / identity['build']['path'])
for ref in build['ownedIncludes'] + build['auxiliaryAudits'] + build['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeStrided411Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == identity['status']
    assert report['cases'] == 13824
    assert report['comparedBytes'] == 10948608 and report['auditedInstructions'] == 267
    reports.append(pin(path))
audit = read(root / identity['audit']['path'])
assert audit['status'] == 'PASS_STATIC_STRIDED_STACK_AUDIT'
assert audit['instructionCount'] == 267 and len(audit['calls']) == 11
assert len(audit['reads']) == 2 and len(audit['externalBranches']) == 2
static_refs = [identity['audit']] + audit['evidence']
for ref in audit['evidence']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
sources = [root / path for path in [
    'Tools/Automation/Audit-NativeStrided410.py',
    'Tools/Automation/Generate-NativeStrided411Headers.py',
    'Tools/Automation/Build-NativeStrided411.ps1',
    'Tools/Automation/Test-NativeStrided411.ps1',
    'Tools/Native/CodecOverlapOracle/codec_strided_oracle.cpp',
    'Doc/NativeCodecStridedAdds.md']]
assert pin(sources[-2])['sha256'] == identity['sourceSha256']
prior = read(art / 'NativeVectors409Acceptance.json')
prior['retainedFailures'] += [pin(art / folder / 'result.json') for folder in ['NativeStrided410StaticRejected', 'NativeStrided410PrefixRejected']]
scope = identity['scope']
manifest.write_text(json.dumps(dict(status=identity['status'], scope=scope, reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']], static=static_refs,
    sources=[pin(path) for path in sources], protected=identity['protected'],
    dependencies=[pin(art / 'NativeVectors409Acceptance.json')],
    retainedFailures=prior['retainedFailures'], productionFactoryInstalled=False,
    limitations=['Guarded public-owned scalar/value tables, not original setup/live initialization',
                 'Independent indexing path shares packed-entry helper; not independent Huffman decoding',
                 'No native cookie initializer/live cookie/floor/residue/full PCM/audio/persistence/Unity/gameplay/C3']),
    indent=2)+'\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native strided codebook add and bounded stack/security',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete267-instruction strided/stack/security audit, private cookie/failure isolation',
                oracle='13824strided cases twice, complete output/state and independent component-major indexing, x8724/53, committed same-thread stack checks',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Native cookie initializer, block allocator, original setup/floor/residue/full PCM/live audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2)+'\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress411:' not in text
note = ('Progress411: native strided add/stack/security410 complete267instructions/721bytes, '
        'eleven calls/two cookie reads audited; both cookie reads same private exact file snapshot, '
        'failure reporting trapped. Per-call8KB committed writable same-thread stack checks. '
        'Fresh helper411 PASS13824cases twice/10948608bytes each; complete guarded output/state, '
        'public1.0 and independent strided indexing,24/53 precision, atomic EOF output/nonmultiples. '
        'Two static auditor omissions retained, corrected before execution. Original cookie init/'
        'block allocator/setup/floor/residue/full PCM/audio/persistence/Unity/production/C3 remain '
        'open. Protected unchanged. Evidence:Tools/Artifacts/CombatC3Animated/'
        'NativeStrided411Acceptance.json; Doc/NativeCodecStridedAdds.md. Next block arena/floor/residue.\n\n')
path.write_text(text.replace(marker, note+marker, 1), encoding='utf-8')
print('PASS: strided411 evidence published; C3 remains open.')

