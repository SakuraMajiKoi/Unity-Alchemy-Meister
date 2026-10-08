"""Publish reviewed B9 forced-start contracts; never promote physical audio."""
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


prior = read(art / 'NativeSound363Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeBgm364Full/repeat-0', 'NativeBgm364Full/repeat-1',
               'NativeBgm364Unity']:
    for name, checks in [('native-bgm-forced364-tests.json', 79),
                         ('native-sound-playing363-tests.json', 1218)]:
        path = art / folder / name
        data = read(path)
        assert data['status'] == 'PASS' and data['checks'] == checks
        reports.append(pin(path))
regressions = []
for folder in ['NativeBgm364Full', 'NativeBgm364Unity']:
    path = art / folder / 'identity.json'
    assert read(path)['status'] == 'PASS'
    regressions.append(pin(path))
sources = [
    'Ported Game/Assets/Scripts/Sys4NativeBgmFade.cs',
    'Ported Game/Assets/Scripts/Sys4AudioState.cs',
    'Ported Game/Assets/Scripts/Sys4Vm.cs',
    'Ported Game/Assets/Scripts/Sys4NativeSoundPlayingQuery.cs',
    'Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs',
    'Ported Game/Assets/Scripts/GameSession.cs',
    'Ported Game/Assets/Editor/NativeBgmForcedStartTests.cs',
    'Ported Game/Assets/Editor/NativeSoundPlayingQueryTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieLifecycleTests.cs',
    'Tools/Probes/CombatBoundaryProbe/Program.cs',
    'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',
    'Tools/Automation/Test-PreparedType0QueueHost.ps1',
    'Tools/Automation/Test-UnityPreparedType0Queue.ps1',
    'Tools/Automation/Test-PreparedRecordRaster.ps1',
]
scope = ('B9 forced helper0046A1F0 versus B7/BF reuse00469E90, retained zero-track '
         'behavior and canonical progress/fade-before-operand order.79 focused checks, '
         'two full managed regressions and full pinned Unity PASS; explicit legacy fixture '
         'behavior preserved. Shared recorded Sound query1218 checks also refreshed in '
         'each full run. Pure fake-backend contracts; no physical PCM/readiness/audio '
         'timing, authentic complete TITLE, producer persistence, production factory '
         'or C3 gameplay acceptance.')
manifest = art / 'NativeBgm364Acceptance.json'
assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_BGM_FORCED_START',
    'scope': scope, 'reports': reports, 'regressions': regressions,
    'protected': prior['protected'], 'sources': [pin(root / p) for p in sources],
    'static': [pin(root / p) for p in [
        'Tools/Artifacts/OpcodeBatch/native-title-audit/opcode-0B9.txt',
        'Tools/Artifacts/OpcodeBatch/native-title-audit/helper-46a1f0.txt',
        'Tools/Artifacts/CombatC3Animated/BgmFadeOwnerContract/function-0041e410.txt',
        'Tools/Artifacts/CombatC3Animated/BgmVolumeDetails/function-00469e90.txt',
        'Tools/Artifacts/CombatC3Animated/AudioInitialization/function-00469c00.txt']],
    'retainedFailures': prior['retainedFailures'],
    'limitations': 'Sound363 isolated callback failure remains retained; later passes '
                   'do not prove its cause or representative active-gameplay performance.',
    'productionFactoryInstalled': False}, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
meta = read(path)
for boundary in meta['boundaries']:
    if boundary['id'] == 'Shared native Sound / recorded playback query':
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] = scope
        boundary['stages']['managed'] = '1218/two full scoped passes'
        boundary['stages']['unity'] = '1218/full scoped pass'
        boundary['blockers'] = ('Physical shared PCM/channel producer/readiness/timing '
            'and persistence, title graphics/cache/interaction and C3 acceptance open.')
meta['boundaries'].append({'id': 'Native B9 forced start and fade ordering',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped static contract',
        'oracle': 'scoped field/order cases', 'managed': '79/two full scoped passes',
        'unity': '79/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Physical shared Sound/PCM producer, title/full boot, complete persistence '
                'and fresh C3/native gameplay comparison remain open.'})
path.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
content = path.read_text(encoding='utf-8-sig')
assert 'Progress364:' not in content
note = ('Progress364: canonical B9 forced restart0046A1F0 recovered, distinct from '
        'B7/BF equal-track reuse00469E90. Progress3/fade completion now precede operand '
        'errors on canonical attached audio route; accepted legacy fixtures remain separate. '
        'Native factor resets preserve fade progress/step; no invented gain command.79 '
        'focused checks, two full managed regressions/full pinned Unity PASS; shared '
        'Sound1218 checks refreshed in all three. Physical PCM/readiness/timing, full '
        'TITLE/producer persistence/factory and C3 acceptance remain open. Next: native '
        'Sound initialization/bank/PCM producer ownership. Evidence: '
        'Tools/Artifacts/CombatC3Animated/NativeBgm364Acceptance.json.\n\n')
path.write_text(content.replace('Remaining gates, in dependency order:',
    note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Bgm364 published; C3 remains open.')
