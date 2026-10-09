"""Publish reviewed, isolated x86 shared managed/public-codec candidate proof."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}

prior = read(art / 'NativeCodec381Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    p = art / f'ManagedOgg382Guards/repeat-{repeat}/candidate-ogg382-tests.json'
    result = read(p)
    assert result['status'] == 'PASS_SCOPED_MANAGED_REAL_CODEC_CANDIDATE' and result['checks'] == 90
    assert [r['precision'] for r in result['rows']] == [24, 53]
    assert all(r['frames'] == 4672 and r['blocks'] == [5, 5] for r in result['rows'])
    reports.append(pin(p))
identity = art / 'ManagedOgg382Guards/identity.json'
obj = read(identity)
assert obj['status'] == 'PASS_SCOPED_MANAGED_REAL_CODEC_CANDIDATE'
for ref in obj['publicSources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
for key in ['binary', 'assembly']:
    assert pin(root / obj[key]['path'])['sha256'] == obj[key]['sha256']
regressions = [pin(identity)]
p = art / 'ManagedOgg382Full64/identity.json'
assert read(p)['status'] == 'PASS'
regressions.append(pin(p))
for repeat in range(2):
    for name, count in [('native-ogg-decode377-tests.json', 30), ('native-ogg-init376-tests.json', 36)]:
        p = art / f'ManagedOgg382Full64/repeat-{repeat}' / name
        result = read(p)
        assert result['status'] == 'PASS' and result['checks'] == count
        regressions.append(pin(p))
sources = [root / p for p in [
    'Tools/Native/OggCodecBridge/ogg_codec_bridge.cpp',
    'Tools/Native/OggCodecBridge/ogg_codec_bridge.def',
    'Tools/Native/VorbisCandidateProbe/vorbis_candidate_probe.cpp',
    'Tools/Probes/CombatBoundaryProbe/CandidateOggCodec382.cs',
    'Tools/Probes/CombatBoundaryProbe/CandidateOggCodecTests382.cs',
    'Tools/Probes/CombatBoundaryProbe/Program.cs',
    'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',
    'Tools/Automation/Test-ManagedOggCandidate382.ps1',
    'Ported Game/Assets/Scripts/Sys4NativeOggInitialization.cs',
    'Ported Game/Assets/Scripts/Sys4NativeOggDecode.cs',
    'Ported Game/Assets/Scripts/Sys4NativeResourceCursor.cs',
    'Ported Game/Assets/Scripts/Sys4NativePcmQuantization.cs']]
scope = ('Actual public1.0 x86 codec through shared managed initialization/decode/resource owners:90 checks twice, '
    'owned mono silence, literal PCM9344 bytes/4672 old-granule frames, rewind/EOF/cleanup, caller CW restoration, '
    'invalid input/packet/PCM/disposed guards. Explicit owned nearest24/53 precision is not original FPU inference. '
    'Separate full64 shared regression twice passed before bridge guard additions; candidate is tested only on x86. '
    'No fresh Unity, original PCM/full codec/compiler math, physical audio, persistence, production or C3 acceptance.')
manifest = art / 'ManagedOgg382Acceptance.json'
assert not manifest.exists()
manifest.write_text(json.dumps(dict(status='PASS_SCOPED_MANAGED_REAL_CODEC_CANDIDATE', scope=scope,
    reports=reports, regressions=regressions, sources=[pin(p) for p in sources],
    static=prior['static'] + obj['publicSources'], protected=prior['protected'],
    retainedFailures=prior['retainedFailures'], productionFactoryInstalled=False,
    limitations=['Owned x86 candidate only; no production install or new Unity execution',
        'Silence cannot establish non-silent/native stream PCM/compiler math equivalence',
        'Nearest24/53 owned guards restore caller CW; original audio-thread context remains unproved',
        'Invalid-sequence safety guards do not define original malformed/OOM behavior',
        'Canonical physical audio, persistence and C3 native comparison remain open']), indent=2)+'\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'
meta = read(p)
meta['boundaries'].append(dict(id='Shared managed genuine public codec candidate',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='inherited scoped old codec/header/EOF contracts',
        oracle='literal silence and independent381 packet/granule integer oracle; read-only guard review',
        managed='90 real x86 candidate checks twice; separate full64 shared regressions twice',
        unity='not exercised for candidate; prior377 shared protocol proof remains separate',
        production='not integrated', acceptance='open'),
    blockers='Non-silent/native PCM/compiler/FPU-thread context, real VFS/physical audio/producer persistence and canonical C3 comparison remain open.'))
p.write_text(json.dumps(meta, indent=2)+'\n', encoding='utf-8')
p = root / 'Doc/Plan.md'
content = p.read_text(encoding='utf-8-sig')
assert 'Progress382:' not in content
note = ('Progress382: genuine public1.0 x86 codec now drives shared managed native initialization/decode/resource '
    'owners.90 focused checks twice PASS: owned silence PCM9344 bytes/4672 old-granule frames, rewind/EOF/retirement '
    'and stale input/packet/PCM/disposed guards. Separate full64 shared regressions twice PASS before guard additions; '
    'no candidate Unity/physical audio/production proof. Explicit nearest24/53 context is owned, not native inference. '
    'Initial50 checks retained. C3 open. Next recover original audio-thread FPU setup, then validate non-silent '
    'producer math and bind canonical audio/lifetime/persistence. Evidence: Tools/Artifacts/CombatC3Animated/ManagedOgg382Acceptance.json.\n\n')
assert 'Remaining gates, in dependency order:' in content
p.write_text(content.replace('Remaining gates, in dependency order:', note+'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: reviewed scoped managed real codec382 published; C3 remains open.')
