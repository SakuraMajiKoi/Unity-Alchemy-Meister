"""Publish reviewed scoped modal evidence; never modify permanent policy."""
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


prior = read(art / 'NativeModal359Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeModal360FullRepeat/repeat-0', 'NativeModal360FullRepeat/repeat-1',
               'NativeModal360Unity']:
    path = art / folder / 'native-modal-clock360-tests.json'
    assert read(path)['status'] == 'PASS' and read(path)['checks'] == 12
    reports.append(pin(path))
    for name in ['native-modal-movie-pass359-tests.json',
                 'native-movie-modal359-physical-tests.json']:
        path = art / folder / name
        assert read(path)['status'] == 'PASS'
        reports.append(pin(path))
for repeat in range(2):
    base = art / 'NativeModal360OpeningPhases' / f'repeat-{repeat}'
    path = base / 'native-opening360-modal.json'
    r = read(path)
    assert r['status'] == 'PASS_SCOPED_AUTHORED_LOGO_MODAL'
    assert (r['resource'], r['slot'], r['entryOffset'], r['resumeOffset']) == (17458, 42, 792, 820)
    assert r['LoadCount'] == r['RunCount'] == r['EofCount'] == 1
    assert r['PublishedFrameCount'] > 0 and r['frameMaxMs'] <= 16.67
    assert r['activeUploadDelta'] == 0 and r['rngUnchanged']
    reports.extend(pin(base / name) for name in ['native-opening360-modal.json',
        'native-opening360-frame-budget.json', 'native-opening360-movie-journal.bin'])
regressions = []
for folder in ['NativeModal360OpeningPhases', 'NativeModal360FullRepeat', 'NativeModal360Unity']:
    path = art / folder / 'identity.json'
    assert read(path)['status'] == 'PASS'
    regressions.append(pin(path))
sources = [
    'Ported Game/Assets/Scripts/Sys4Vm.NativeModalMovies.cs',
    'Ported Game/Assets/Scripts/Sys4Vm.cs',
    'Ported Game/Assets/Scripts/Sys4NativeModalMoviePass.cs',
    'Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs',
    'Ported Game/Assets/Scripts/WorkspaceMovieJournal.cs',
    'Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs',
    'Ported Game/Assets/Scripts/ISys4RecordedHostClock.cs',
    'Ported Game/Assets/Scripts/Sys4TimerState.cs',
    'Ported Game/Assets/Editor/NativeModalMoviePassTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieRuntimeTests.cs',
    'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
    'Tools/Probes/CombatBoundaryProbe/Program.cs',
    'Tools/Automation/Test-NativeModalStartup360.ps1',
    'Tools/Automation/Test-PreparedType0QueueHost.ps1',
    'Tools/Automation/Test-UnityPreparedType0Queue.ps1',
]
failure_paths = [
    'NativeModal360OpeningFirst/stderr-0.log',
    'NativeModal360OpeningRecorded/stderr-0.log',
    'NativeModal360OpeningRange/stderr-0.log',
    'NativeModal360OpeningMeasured/repeat-0/native-opening360-frame-budget.json',
    'NativeModal360OpeningPresent/stderr-0.log',
    'NativeModal360OpeningIdentity/repeat-0/native-opening360-frame-budget.json',
    'NativeModal360Full/repeat-1/native-movie-callback-warm-failure.json',
]
manifest = art / 'NativeModal360Acceptance.json'
assert not manifest.exists()
scope = ('Actual effective LOGO20F on explicitly attached fresh canonical research VM; '
         'real muted callbacks/EOF and caller barrier; typed zero-duration modal yield. '
         'Two managed startup samples; Unity covers shared modal/clock/backend regressions only, '
         'not the actual LOGO startup route. Synthetic origin/unit window and muted media '
         'are explicit fixture restrictions. No canonical movie replay/picture persistence, '
         'native acceptance timestamps/save, complete OP/title boot, audio/cadence, '
         'production factory or representative gameplay acceptance. Retained stalls have no proven cause.')
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_FRESH_MODAL_LOGO', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'native': prior['native'],
    'protected': prior['protected'], 'sources': [pin(root / name) for name in sources],
    'retainedFailures': [pin(art / name) for name in failure_paths],
    'productionFactoryInstalled': False}, indent=2) + '\n', encoding='utf-8')
metadata_path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(metadata_path)
metadata['boundaries'].append({
    'id': 'Fresh canonical modal LOGO / shared modal clock',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope,
    'stages': {'native': 'historical scoped pass', 'oracle': 'unknown',
               'managed': 'historical scoped pass', 'unity': 'shared regressions only',
               'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'OP/title/full boot, live window/clock/audio, canonical producer persistence, '
                'fresh checkpoint and same-build native gameplay/user comparison remain open.'})
metadata_path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
plan = root / 'Doc/Plan.md'
content = plan.read_text(encoding='utf-8-sig')
note = ('Progress360: explicitly attached fresh canonical research VM executes effective LOGO20F '
        'through actual muted Run/callback/EOF while caller remains parked. Typed modal Sleep0 '
        'preserves clocks; twelve codec/replay checks and shared backend/state regressions pass '
        'two fresh .NET processes and pinned Unity. Actual LOGO startup passes two managed runs '
        '(6.0526/15.0828ms complete measured passes); Unity did not execute this actual startup route. '
        'Failed samples retained, unexplained stalls not declared resolved. Synthetic origin/window '
        'fixture is not native save fidelity. Canonical movie replay rejects until full producer/picture '
        'persistence; production factory remains off. Next: authored LOGO cleanup, OP and title '
        'frontier. Evidence: Tools/Artifacts/CombatC3Animated/NativeModal360Acceptance.json.\n\n')
assert 'Progress360:' not in content
plan.write_text(content.replace('Remaining gates, in dependency order:',
    note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped360 evidence published; report regeneration required; C3 remains open.')
