"""Publish reviewed shared Sound query contract with independent proof scopes."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def pin(path):
    return {'path': path.relative_to(root).as_posix(),
            'sha256': hashlib.sha256(path.read_bytes()).hexdigest().upper()}


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


prior = read(art / 'NativeTitle362Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder, checks in [('NativeSound363Measured/repeat-0', 1217),
                       ('NativeSound363Measured/repeat-1', 1217),
                       ('NativeSound363Recorded', 1218), ('NativeSound363Unity', 1218)]:
    path = art / folder / 'native-sound-playing363-tests.json'
    assert read(path)['status'] == 'PASS' and read(path)['checks'] == checks
    reports.append(pin(path))
regressions = []
for folder in ['NativeSound363Measured', 'NativeSound363Unity']:
    path = art / folder / 'identity.json'
    assert read(path)['status'] == 'PASS'
    regressions.append(pin(path))
scope = ('Native Sound0048ABF0 readiness/13-channel/raw backend2460 query, PCM0046DE00 '
         'shared slot11 and explicit recorded native VM1BE binding. 1217 checks/full .NET twice; '
         'then tightened recorded-owner guard: 1218 focused .NET and full pinned Unity. '
         'Typed channel/result codec/replay preserves raw values/order, malformed pairs reject '
         'read/write, queries do not sample/synthesize time. Complete Sound producer saves '
         'reject before output. No physical PCM provider, native title audio, factory, full '
         'producer persistence/fresh checkpoint/native C3 gameplay acceptance.')
sources = [
    'Ported Game/Assets/Scripts/Sys4NativeSoundPlayingQuery.cs',
    'Ported Game/Assets/Scripts/Sys4AudioState.cs',
    'Ported Game/Assets/Scripts/Sys4Vm.cs',
    'Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs',
    'Ported Game/Assets/Scripts/GameSession.cs',
    'Ported Game/Assets/Editor/NativeSoundPlayingQueryTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieLifecycleTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieCallbackTests.cs',
    'Tools/Probes/CombatBoundaryProbe/Program.cs',
    'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',
    'Tools/Automation/Test-PreparedType0QueueHost.ps1',
    'Tools/Automation/Test-UnityPreparedType0Queue.ps1',
    'Tools/Automation/Test-PreparedRecordRaster.ps1',
]
manifest = art / 'NativeSound363Acceptance.json'
assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_SOUND_QUERY', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'protected': prior['protected'],
    'sources': [pin(root / name) for name in sources],
    'static': [pin(root / name) for name in [
        'Tools/Artifacts/OpcodeBatch/native-title-audit/opcode-1BE.txt',
        'Tools/Artifacts/OpcodeBatch/native-title-audit/helper-48abf0.txt',
        'Tools/Artifacts/CombatC3Animated/BgmPcmFadeContract/function-0046de00.txt']],
    'retainedFailures': [pin(art / name) for name in [
        'NativeSound363Full/repeat-0/native-movie-callback-warm-failure.json',
        'native-sound363-build.log']],
    'limitations': 'One20.4168ms isolated unpaced4096-sample warmed callback stall retained, '
                   'zero allocation/upload/grid, cause unproved. Allocation-free failure phase '
                   'telemetry added; later full .NET/Unity pass does not establish its cause '
                   'or representative gameplay60FPS. Original compile failures retained.',
    'productionFactoryInstalled': False}, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
meta = read(path)
meta['boundaries'].append({'id': 'Shared native Sound / recorded playback query',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'historical scoped pass', 'oracle': 'scoped field/order matrix',
        'managed': '1217 full / 1218 focused scoped pass', 'unity': '1218/full scoped pass',
        'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Physical shared PCM/channel producer/readiness/timing and persistence, '
                'native B9 forced-start/order, title graphics/cache/interaction and C3 acceptance open.'})
meta['delegation'] += (' Focused gpt-6-luna read-only360/363 and native title audio reviews '
    'completed; primary verified referenced native exports. Review found sound pair codec gap, '
    'corrected and tested; no agent tests/edits or independent physical audio acceptance.')
path.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
content = path.read_text(encoding='utf-8-sig')
assert 'Progress363:' not in content
note = ('Progress363: native Sound readiness/bank/raw-playing query and PCM shared channel11 '
        'contract recovered. Canonical1BE now requires explicit recorded shared owner; no SFX-only '
        'fallback. Typed channel/result journal validates paired input/order and preserves raw '
        'backend state without clocks/audio during replay; full unpersisted Sound producer saves '
        'reject before writes.1217 checks/full .NET twice; strengthened recorded-owner guard1218 '
        'focused .NET/full pinned Unity PASS. No physical PCM provider/factory installed. '
        'Isolated callback20.4168ms failure retained, zero allocation, cause unproved; failure '
        'phase telemetry added, no gameplay performance closure. Next native audio gate: B9 '
        'forced restart versus B7 reuse, plus progress/fade-before-operand ordering. Evidence: '
        'Tools/Artifacts/CombatC3Animated/NativeSound363Acceptance.json.\n\n')
path.write_text(content.replace('Remaining gates, in dependency order:',
    note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Sound363 published; C3 remains open.')
