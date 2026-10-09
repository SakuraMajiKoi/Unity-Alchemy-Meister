"""Publish only the audited original window application comparison."""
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


prior = read(art / 'NativeOverlap386ClarifiedAcceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
audit_path = art / 'NativeWindow388StringAudit/audit.json'
audit = read(audit_path)
assert audit['status'] == 'PASS_SCOPED_STATIC_LEAF_AUDIT'
assert audit['instructionCount'] == 191 and audit['rawByteCoverage'] == 493
identity_path = art / 'NativeWindow389Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_ORIGINAL_WINDOW_ORACLE'
assert pin(root / identity['binary']['path'])['sha256'] == identity['binary']['sha256']
assert pin(root / identity['audit']['path'])['sha256'] == identity['audit']['sha256']
source_path = root / 'Tools/Native/CodecOverlapOracle/codec_window_oracle.cpp'
assert pin(source_path)['sha256'] == identity['sourceSha256']
assert pin(root / identity['build']['path'])['sha256'] == identity['build']['sha256']
build = read(root / identity['build']['path'])
for ref in build['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeWindow389Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == 'PASS_SCOPED_ORIGINAL_WINDOW_ORACLE'
    assert report['cases'] == 512 and report['comparedBytes'] == 4259840
    assert report['leafBytes'] == 493
    reports.append(pin(path))
registry = art / 'NativeMapping387Numeric/registry.json'
assert read(registry)['status'] == 'PASS_STATIC_NUMERIC_REGISTRY'
assert read(registry)['inverseAddress'] == 0x5524C0
scope = ('Only separately audited original0054F920 window application executes:191 instructions/493 pinned bytes. '
         '512 bounded synthetic native32 cases twice match public1.0 raw float bytes,4259840 bytes per repeat. '
         'REP STOSD destinations/counts bounded, matching DS/ES and clear DF; explicit24/53 contexts restored, '
         'inputs/canaries/protected files unchanged. Original PE read as inert bytes, never loaded or started. '
         'No original globals/imports/game process/audio/window/input/AppData/save access. '
         'No coefficient construction/MDCT/full synthesis/PCM/physical audio/persistence/Unity/production/C3 acceptance.')
sources = [source_path] + [root / path for path in [
    'Tools/Native/CodecOverlapOracle/codec_overlap_oracle.cpp',
    'Tools/Automation/Audit-NativeWindow388.py',
    'Tools/Automation/Build-NativeWindow389.ps1',
    'Tools/Automation/Test-NativeWindow389.ps1',
    'Doc/NativeCodecWindowOracle.md']]
static = [pin(audit_path), pin(registry)] + audit['evidence'] + build['publicSources']
for folder in ['NativeMapping387Functions', 'NativeMath387Roots']:
    static.append(pin(art / folder / 'identity.json'))
failure = art / 'NativeWindow388Rejected/result.json'
assert read(failure)['status'] == 'FAIL_UNASSESSED_STRING_WRITE'
manifest = art / 'NativeWindow389Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
manifest.write_text(json.dumps(dict(status='PASS_SCOPED_ORIGINAL_WINDOW_ORACLE', scope=scope,
    reports=reports, regressions=[pin(identity_path), identity['build']], static=static,
    sources=[pin(path) for path in sources], protected=prior['protected'],
    retainedFailures=prior['retainedFailures'] + [pin(failure)], productionFactoryInstalled=False,
    limitations=['Synthetic coefficients do not establish native coefficient construction',
                 'Only one application leaf, not full original synthesis or stream PCM',
                 'No managed/Unity integration, physical audio, producer persistence or C3 acceptance']),
    indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Original allocation-free codec window application oracle',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete191-instruction/493-byte leaf and raw-byte/REP STOSD audit',
                oracle='original application vs public1.0 raw floats,512 cases twice',
                managed='not exercised; native numeric probe only', unity='not exercised',
                production='not integrated', acceptance='open'),
    blockers='Native coefficients/MDCT/full synthesis and live context/PCM/audio/persistence/canonical Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
assert 'Progress387/Progress388/Progress389:' not in text
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1
note = ('Progress387/Progress388/Progress389: numeric mapping registry identifies inverse5524C0, MDCT550620 '
        'and window application54F920. Complete window leaf191 instructions/493 bytes audited with independent '
        'raw decoding; two REP STOSD fills require bounded owned destinations/counts, matching DS/ES and clear DF. '
        'Initial unassessed-string-write rejection retained. Reviewed exact hidden helper passes512 cases twice '
        'against public1.0,4259840 float bytes per repeat, explicit24/53 contexts restored, inputs/canaries/protected '
        'files unchanged. No PE loader/game process/globals/imports/AppData/audio/window/save access; executable '
        'file read as inert bytes only. Synthetic coefficients are not native coefficient construction. No managed/'
        'Unity/production/full PCM or C3 acceptance. Next recover complete MDCT helper/constant dependencies before '
        'any expansion, then full native decoding and canonical audio/persistence integration. '
        'Evidence: Tools/Artifacts/CombatC3Animated/NativeWindow389Acceptance.json; Doc/NativeCodecWindowOracle.md.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: scoped original window389 evidence published; C3 remains open.')
