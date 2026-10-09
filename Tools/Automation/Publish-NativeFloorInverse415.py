"""One-shot scoped floor1 evidence publication; never promotes C3."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())


manifest = art / 'NativeFloorInverse415Acceptance.json'
assert not manifest.exists(), 'Fresh one-shot manifest required'
identity_path = art / 'NativeFloorInverse415EndpointCompared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_FLOOR1_INVERSE_ORACLE'
build = read(root / identity['build']['path'])
for ref in identity['protected'] + identity['fixtures'] + identity['provenance'] + [identity['binary'], identity['build'], identity['runner']] + build['sourcePins'] + build['publicSources'] + build['generatedIncludes'] + build['audits'] + build['acceptances'] + build['responseFiles']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = identity_path.parent / f'repeat-{repeat}.json'
    report = read(path)
    assert report == identity['reports'][repeat]['result']
    assert report['inverse1Cases'] == 6368 and report['inverse2Cases'] == 6352
    assert report['applicationIneligible'] == 16 and report['syntheticEndpointCases'] == 32
    assert report['presentMemos'] == 1308 and report['absentMemos'] == 5060
    assert report['audioPackets'] == 540 and report['comparedBytes'] == 29490112
    assert report['auditedInstructions'] == 337
    reports.append(pin(path))
audit_path = root / build['floorInverseAudit']['path']
audit = read(audit_path)
assert audit['status'] == 'PASS_STATIC_FLOOR1_INVERSE_AUDIT'
assert audit['instructionCount'] == 337 and len(audit['calls']) == 11 and len(audit['reads']) == 5
assert sum(s['length'] for s in audit['spans']) == 1006
for ref in audit['evidence']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
sources = [root / path for path in [
    'Tools/Automation/Audit-NativeFloorInverse414.py',
    'Tools/Automation/Generate-NativeFloorInverse415Headers.py',
    'Tools/Automation/Build-NativeFloorInverse415.ps1',
    'Tools/Automation/Test-NativeFloorInverse415.ps1',
    'Tools/Native/CodecOverlapOracle/floor_inverse_fixture.h',
    'Tools/Native/CodecOverlapOracle/public_floor_inverse_fixture.c',
    'Tools/Native/CodecOverlapOracle/public_floor_arena_fixture.c',
    'Tools/Native/CodecOverlapOracle/codec_floor_inverse_oracle.cpp',
    'Doc/NativeCodecFloorInverse.md']]
failures = [pin(art / folder / 'result.json') for folder in ['NativeFloorInverse414StaticRejected', 'NativeFloorInverse415Build']]
manifest.write_text(json.dumps(dict(status=identity['status'], scope=identity['scope'], reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']],
    static=[pin(audit_path)]+audit['evidence'], sources=[pin(path) for path in sources],
    fixtures=identity['fixtures'], provenance=identity['provenance'], protected=identity['protected'],
    dependencies=build['acceptances'], retainedFailures=failures, productionFactoryInstalled=False,
    limitations=['Public-owned guarded setup/books/looks, not native constructors/live initialization',
                 'Native/public boundary equality plus independent synthetic endpoint EOF expectations; not full PCM',
                 'No residue/physical audio/persistence/Unity/performance/production/C3 acceptance']), indent=2)+'\n')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native floor1 memo and application',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=identity['scope'],
    stages=dict(native='complete337-instruction floor1 inverse audit; public-owned guarded setup domain',
                oracle='6368memo/6352application cases twice;16 unsafe endpoint-EOF memos retained without application',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Native setup/residue/full PCM/live audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2)+'\n')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress415:' not in text
note = ('Progress415: floor1 inverse414 complete337instructions/1006bytes,11 calls/5 LUT operands. '
        'Owned384 packet/setup plus separate endpoint-EOF matrix415 PASS6368memo/6352application '
        'cases twice/29490112bytes each;16 invalid nonnull memos retained and application blocked '
        'without repair. Full guarded cursor/state/arena/payload/output, explicit24/53, unchanged '
        'protected identities. Fragment static failure and truncated public extraction build '
        'failure retained; corrected fresh exact build verified. Public-owned initialization '
        'does not establish native setup. No managed/Unity/shipping changes; factory off/C3 open. '
        'Evidence:Tools/Artifacts/CombatC3Animated/NativeFloorInverse415Acceptance.json; '
        'Doc/NativeCodecFloorInverse.md. Next residue class/cascade ownership on owned packets.\n\n')
path.write_text(text.replace(marker, note+marker, 1), encoding='utf-8')
print('PASS: floor1 inverse415 scoped evidence published; C3 remains open.')
