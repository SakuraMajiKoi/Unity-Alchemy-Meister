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


manifest = art / 'NativeArena413Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
identity_path = art / 'NativeArena413Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_BLOCK_ARENA_ORACLE'
for ref in identity['protected'] + [identity['binary'], identity['build'], identity['audit']]:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
build = read(root / identity['build']['path'])
for ref in build['ownedIncludes'] + build['auxiliaryAudits'] + build['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeArena413Compared/repeat-{repeat}.json'
    report = read(path)
    assert report['status'] == identity['status']
    assert report['allocationCases'] == 768 and report['retirementCases'] == 96
    assert report['comparedBytes'] == 4622992 and report['auditedInstructions'] == 84
    reports.append(pin(path))
audit = read(root / identity['audit']['path'])
assert audit['status'] == 'PASS_STATIC_BLOCK_ARENA_AUDIT'
assert audit['instructionCount'] == 84 and len(audit['calls']) == 5
assert sum(s['length'] for s in audit['spans']) == 201
static_refs = [identity['audit']] + audit['evidence']
for ref in audit['evidence']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
sources = [root / path for path in [
    'Tools/Automation/Audit-NativeArena412.py',
    'Tools/Automation/Generate-NativeArena413Headers.py',
    'Tools/Automation/Build-NativeArena413.ps1',
    'Tools/Automation/Test-NativeArena413.ps1',
    'Tools/Native/CodecOverlapOracle/public_arena_fixture.c','Tools/Native/CodecOverlapOracle/codec_arena_oracle.cpp',
    'Doc/NativeCodecBlockArena.md']]
assert pin(sources[-2])['sha256'] == identity['sourceSha256']
prior = read(art / 'NativeStrided411Acceptance.json')
prior['retainedFailures'] += [pin(art / folder / 'result.json') for folder in ['NativeArena412StaticRejected','NativeArena413Build','NativeArena413ReviewedBuild']]
scope = identity['scope']
manifest.write_text(json.dumps(dict(status=identity['status'], scope=scope, reports=reports,
    regressions=[pin(identity_path), identity['build'], identity['binary']], static=static_refs,
    sources=[pin(path) for path in sources], protected=identity['protected'],
    dependencies=[pin(art / 'NativeStrided411Acceptance.json')],
    retainedFailures=prior['retainedFailures'], productionFactoryInstalled=False,
    limitations=['Owned successful callbacks and fixture fill, not original heap/failure/live block initialization',
                 'Independent bookkeeping restates recovered semantics; not wholly independent native specification',
                 'No native heap/live block init/setup/floor/residue/full PCM/audio/persistence/Unity/gameplay/C3']),
    indent=2)+'\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native block arena allocation and ripcord ownership',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='complete84-instruction arena allocation/retirement audit with5 owned callback sites',
                oracle='768allocation/96retirement cases twice, normalized state/chain/return/payload/callback order and independent bookkeeping',
                managed='not exercised', unity='not exercised', production='not integrated', acceptance='open'),
    blockers='Original heap/init/setup/floor/residue/full PCM/live audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2)+'\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress413:' not in text
note = ('Progress413: block arena allocate/ripcord412 complete84instructions/201bytes, five owned '
        'successful allocator callbacks. Fresh macro-corrected helper413 PASS768allocation/'
        '96retirement cases twice/4622992bytes each, normalized guarded state/retained chain/'
        'payload/return offsets/callback order and independent bookkeeping. Zero/nonalignedtop/'
        'unused retention/consolidation cases covered; fixture fill and deferred physical frees '
        'do not establish original heap/undefined bytes. Static LEA and two macro build failures '
        'retained; no stale binary or original CRT executed. Original heap/live init/setup/'
        'floor/residue/full PCM/audio/persistence/Unity/production/C3 remain open. Protected '
        'unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeArena413Acceptance.json; '
        'Doc/NativeCodecBlockArena.md. Next floor1 and residue with real owned packets.\n\n')
path.write_text(text.replace(marker, note+marker, 1), encoding='utf-8')
print('PASS: arena413 evidence published; C3 remains open.')


