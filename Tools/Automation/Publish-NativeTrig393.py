"""Publish only the bounded SSE2 coefficient-domain numeric comparison."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())


prior = read(art / 'NativeMdct391Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
audit_path = art / 'NativeSseTrig392FloatPiAudit/audit.json'
audit = read(audit_path)
assert audit['status'] == 'PASS_SCOPED_STATIC_SSE_TRIG_DOMAIN_AUDIT'
assert audit['instructionCount'] == 201 and audit['rawByteCoverage'] == 868
assert len(audit['spans']) == 4 and len(audit['snapshots']) == 2 and len(audit['dataRelocations']) == 24
assert len(audit['externalExits']) == 2
assert all(s['originalSectionWritable'] and not s['liveNativeValueKnown'] for s in audit['snapshots'])
identity_path = art / 'NativeTrig393Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_SSE_TRIG_FLOAT_SNAPSHOT_ORACLE'
assert pin(root / identity['binary']['path'])['sha256'] == identity['binary']['sha256']
assert pin(root / identity['audit']['path'])['sha256'] == identity['audit']['sha256']
source = root / 'Tools/Native/CodecOverlapOracle/codec_trig_oracle.cpp'
assert pin(source)['sha256'] == identity['sourceSha256']
assert pin(root / identity['build']['path'])['sha256'] == identity['build']['sha256']
build = read(root / identity['build']['path'])
for ref in build['publicSources'] + build['ownedIncludes'] + audit['evidence']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeTrig393Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == 'PASS_SCOPED_SSE_TRIG_FLOAT_SNAPSHOT_ORACLE'
    assert report['cases'] == 62732 and report['inputCount'] == 15683 and report['auditedInstructions'] == 201
    assert report['doubleDifferences'] == 0
    reports.append(pin(path))
scope = ('Only audited finite-domain SSE2 sine/cosine cores and x87 argument wrappers:201 instructions/868 bytes. '
         'Two exact read-only file data snapshots; original sections writable/live values unknown. '
         '24 absolute operands redirected to owned aligned snapshots; two guarded external large-input exits trap. '
         'Named native pi is public single-precision pi promoted to double.62732 cases twice PASS,15683 inputs, '
         'rounded floats exact and zero raw double differences on this dataset only. Explicit nearest x8724/53 '
         'and MXCSR1F80/DAZ-FTZ off, full caller context restored; protected files unchanged. '
         'No live wrapper selection/x87 fallback/full coefficient construction/PCM/audio/persistence/Unity/production/C3 acceptance.')
sources = [source] + [root / path for path in [
    'Tools/Native/CodecOverlapOracle/codec_overlap_oracle.cpp', 'Tools/Automation/Audit-NativeSseTrig392.py',
    'Tools/Automation/Generate-NativeTrig393Header.py', 'Tools/Automation/Build-NativeTrig393.ps1',
    'Tools/Automation/Test-NativeTrig393.ps1', 'Doc/NativeCodecCoefficientMath.md']]
static = [pin(audit_path)] + audit['evidence'] + build['publicSources']
for folder in ['NativeCoefficient392Crt', 'NativeCoefficient392MathPaths', 'NativeCoefficient392MathCore']:
    directory = art / folder
    static += [pin(directory / 'identity.json')]
    static += [pin(path) for path in sorted(directory.glob('function-*.txt'))]
failure = art / 'NativeSseTrig392PiRejected/result.json'
assert read(failure)['status'] == 'FAIL_DOUBLE_PI_ASSUMPTION'
manifest = art / 'NativeTrig393Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
manifest.write_text(json.dumps(dict(status='PASS_SCOPED_SSE_TRIG_FLOAT_SNAPSHOT_ORACLE', scope=scope,
    reports=reports, regressions=[pin(identity_path), identity['build']] + build['ownedIncludes'], static=static,
    sources=[pin(path) for path in sources], protected=prior['protected'],
    retainedFailures=prior['retainedFailures'] + [pin(failure)],
    historicalEvidence=[pin(art / 'NativeSseTrig392Audit/audit.json')],
    productionFactoryInstalled=False, limitations=['File snapshots do not establish live native constants',
        'Explicit SSE2 profile does not establish original runtime wrapper selection or x87 fallback',
        'No complete coefficient construction/full synthesis/PCM, physical audio, producer persistence or C3 acceptance']),
    indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Original finite SSE2 coefficient math with explicit file snapshots',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete201-instruction/868-byte finite-domain core and snapshot/exit audit',
                oracle='62732 cases twice, exact rounded floats/zero observed raw double differences',
                managed='not exercised; native numeric probe only', unity='not exercised',
                production='not integrated', acceptance='open'),
    blockers='Live CRT dispatch/constant/FPU contexts, full coefficients/synthesis/PCM/audio/persistence/canonical Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress392/Progress393:' not in text
note = ('Progress392/Progress393: recovered CRT SSE2/x87 dispatch predicate and complete finite sine/cosine cores '
        '/argument wrappers201 instructions/868 bytes. Live SSE flag/constant values remain unknown. Named native pi '
        'is public single-precision pi promoted to double; wrong double-pi assertion retained/corrected. Reviewed '
        'hidden helper uses exact aligned read-only file snapshots, explicit x8724/53/MXCSR1F80(noDAZFTZ), '
        'finite-domain guard and local traps for two unreachable large-input exits.62732 cases twice PASS:15683 '
        'signed-zero/dyadic/MDCT-window formula inputs, rounded floats exact, zero raw double differences on this '
        'dataset, caller/protected files unchanged. No native live dispatch/x87 fallback/full coefficients/PCM/audio/'
        'persistence/Unity/production or C3 acceptance. Next recover dispatch initialization and full coefficient/'
        'synthesis contracts before canonical audio activation. Evidence:Tools/Artifacts/CombatC3Animated/'
        'NativeTrig393Acceptance.json; Doc/NativeCodecCoefficientMath.md.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: scoped original SSE2 trig393 evidence published; C3 remains open.')
