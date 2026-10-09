"""Publish the scoped original MDCT snapshot arithmetic comparison only."""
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


prior = read(art / 'NativeWindow389Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
audit_path = art / 'NativeMdct390ExplicitSnapshotAudit/audit.json'
audit = read(audit_path)
assert audit['status'] == 'PASS_SCOPED_STATIC_MDCT_CLOSURE'
assert audit['instructionCount'] == 1062 and audit['rawByteCoverage'] == 2810
assert len(audit['functions']) == 8 and len(audit['spans']) == 10
assert len(audit['constants']) == 4 and len(audit['constantReads']) == 5
assert all(c['originalSectionWritable'] and not c['liveNativeValueKnown'] for c in audit['constants'])
identity_path = art / 'NativeMdct391Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_ORIGINAL_MDCT_SNAPSHOT_ORACLE'
assert pin(root / identity['binary']['path'])['sha256'] == identity['binary']['sha256']
assert pin(root / identity['audit']['path'])['sha256'] == identity['audit']['sha256']
source_path = root / 'Tools/Native/CodecOverlapOracle/codec_mdct_oracle.cpp'
assert pin(source_path)['sha256'] == identity['sourceSha256']
assert pin(root / identity['build']['path'])['sha256'] == identity['build']['sha256']
build = read(root / identity['build']['path'])
for ref in build['publicSources'] + build['ownedIncludes'] + audit['evidence']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeMdct391Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == 'PASS_SCOPED_ORIGINAL_MDCT_SNAPSHOT_ORACLE'
    assert report['cases'] == 256 and report['comparedBytes'] == 2129920 and report['auditedBytes'] == 2810
    reports.append(pin(path))
scope = ('Complete audited original MDCT backward arithmetic closure:8 functions/1062 instructions/2810 bytes. '
         'Only audited spans copied; unaudited gaps trap; relative control flow preserved. Five absolute read '
         'operands redirected to four exact read-only FILE snapshots; original sections writable/live values unknown. '
         '256 owned synthetic cases twice match public1.0 raw output,2129920 bytes per repeat, n256/2048, '
         'separate/in-place buffers, explicit24/53 contexts restored. Public-generated lookup tables are explicit fixtures, '
         'not native construction proof. Inputs/lookup/tables/canaries/protected files unchanged. Original PE read '
         'as inert bytes, never loaded/started; no original globals/imports/audio/window/input/AppData/save access. '
         'No full synthesis/PCM/live constants/compiler/CRT/physical audio/persistence/Unity/production/C3 acceptance.')
source_paths = [source_path] + [root / path for path in [
    'Tools/Native/CodecOverlapOracle/codec_overlap_oracle.cpp',
    'Tools/Automation/Audit-NativeMdct390.py', 'Tools/Automation/Generate-NativeMdct391Header.py',
    'Tools/Automation/Build-NativeMdct391.ps1', 'Tools/Automation/Test-NativeMdct391.ps1',
    'Doc/NativeCodecMdctOracle.md']]
refs_folder = art / 'NativeMdct390ConstantRefs'
static = [pin(audit_path)] + audit['evidence'] + build['publicSources']
static += [pin(refs_folder / 'identity.json')]
static += [pin(refs_folder / f'data-{c["address"]:08X}.txt') for c in audit['constants']]
failure = art / 'NativeMdct390Rejected/result.json'
assert read(failure)['status'] == 'FAIL_ORIGINAL_CONSTANT_SECTION_ASSUMPTION'
manifest = art / 'NativeMdct391Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
manifest.write_text(json.dumps(dict(status='PASS_SCOPED_ORIGINAL_MDCT_SNAPSHOT_ORACLE', scope=scope,
    reports=reports, regressions=[pin(identity_path), identity['build']] + build['ownedIncludes'], static=static,
    sources=[pin(path) for path in source_paths], protected=prior['protected'],
    retainedFailures=prior['retainedFailures'] + [pin(failure), pin(art / 'NativeMdct391Build/x86/build.stdout.log')],
    historicalEvidence=[pin(art / 'NativeMdct390SnapshotAudit/audit.json')],
    productionFactoryInstalled=False, limitations=['Original writable-data live values remain unknown',
        'Public-generated tables do not establish native coefficient construction',
        'Only audited arithmetic closure, not full original synthesis/PCM or compiler/CRT/thread context',
        'No managed/Unity integration, physical audio, producer persistence, gameplay performance or C3 acceptance']),
    indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Original codec MDCT arithmetic with explicit file snapshots',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete8-function/1062-instruction/2810-byte call closure, four file snapshots/live values unknown',
                oracle='original arithmetic vs public1.0 raw floats,256 cases twice',
                managed='not exercised; native numeric probe only', unity='not exercised',
                production='not integrated', acceptance='open'),
    blockers='Native coefficient construction/live contexts/full synthesis/PCM/audio/persistence/canonical Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress390/Progress391:' not in text
note = ('Progress390/Progress391: full MDCT backward closure8 functions/1062 instructions/2810 bytes independently '
        'decoded and audited. Four double file snapshots are in writable PE sections; known refs read only but '
        'live values remain unknown. First immutable-section assumption failure retained. Reviewed hidden helper '
        'copies only audited spans, traps gaps, preserves rel32, redirects five constant-read operands to exact '
        'read-only owned snapshots.256 cases twice PASS,2129920 raw float bytes per repeat, sizes256/2048, '
        'separate/in-place buffers, explicit24/53 contexts restored; inputs/tables/canaries/protected files unchanged. '
        'Public-generated tables are fixtures, not native construction. C++ linkage build failure retained/corrected '
        'before execution. No full PCM/live constants/CRT/physical audio/persistence/Unity/production or C3 acceptance. '
        'Next recover coefficient initialization/CRT dependencies and remaining synthesis, then canonical audio/'
        'persistence integration. Evidence:Tools/Artifacts/CombatC3Animated/NativeMdct391Acceptance.json; '
        'Doc/NativeCodecMdctOracle.md.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: scoped original MDCT391 snapshot evidence published; C3 remains open.')
