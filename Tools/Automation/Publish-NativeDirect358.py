from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'

def pin(path):
    return {'path': path.relative_to(root).as_posix(), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest().upper()}

prior = json.loads((art / 'NativeDirect357Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for folder in ['NativeDirect358Measured/repeat-0', 'NativeDirect358Measured/repeat-1', 'NativeDirect358Unity']:
    path = art / folder / 'native-movie-direct358-physical-tests.json'
    report = json.loads(path.read_text(encoding='utf-8-sig'))
    assert report['status'] == 'PASS' and report['cases'] == report['RunCount'] == report['EofCount'] == 2
    assert report['PublishedFrameCount'] >= 4 and report['renderedFrames'] >= 4
    assert report['activeUploadDelta'] == report['activeGridDelta'] == 0 and report['frameMaxMs'] <= 16.67
    reports.append(pin(path))
regressions = []
for folder in ['NativeDirect358Focused', 'NativeDirect358Measured', 'NativeDirect358Unity']:
    path = art / folder / 'identity.json'
    assert json.loads(path.read_text(encoding='utf-8-sig'))['status'] == 'PASS'
    regressions.append(pin(path))
failure = art / 'NativeDirect358Full/repeat-1/native-direct-text-budget-failure322.json'
failed = json.loads(failure.read_text(encoding='utf-8-sig'))
assert failed['rows'] == failed['rendered'] == 2048 and failed['frameMaxMs'] == 23.447
assert len([value for value in failed['sortedFrameMs'] if value > 16.67]) == 1
sources = [
    'Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieRuntimeTests.cs',
    'Ported Game/Assets/Editor/PreparedRecordRasterTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeDirectTextTests.cs',
    'Tools/Automation/Test-PreparedRecordRaster.ps1',
    'Tools/Automation/Test-PreparedType0QueueHost.ps1',
    'Tools/Automation/Test-UnityPreparedType0Queue.ps1',
]
value = {'status': 'PASS_SCOPED_NATIVE_DIRECT_BACKEND', 'reports': reports, 'regressions': regressions,
         'protected': prior['protected'], 'sources': [pin(root / path) for path in sources],
         'retainedFailures': [pin(failure), pin(art / 'NativeDirect358Full/repeat-1.stderr.log')],
         'productionFactoryInstalled': False,
         'scope': 'Prepared direct Run/backend acknowledgment, native presence after completion, no delayed scheduling origin or fabricated preroll, real muted MVB010 callbacks and native retained/cleared EOF. No VM20F/modal routing, LOGO/OP cadence, production audio, fresh native checkpoint or gameplay acceptance. Initial strict text gate failed one sample; allocation-free phase timing added, measured fresh full runs and Unity pass without threshold changes; stall cause unproved.'}
destination = art / 'NativeDirect358Acceptance.json'
assert not destination.exists()
destination.write_text(json.dumps(value, indent=2) + '\n', encoding='utf-8')
progress = ('Progress358: prepared canonical backend now exposes direct689C0 Run with explicit asynchronous acknowledgment barrier; native presence publishes only after completion, scheduling origin/delay remain0, and manager/frame queries reject partial acknowledgment. Real muted MVB010 callbacks, no fabricated preroll, flags4/6 EOF transparent clear/retained pixels, source epochs and no active upload/grid work PASS in two fresh focused processes, two measured full .NET processes and pinned Unity. Direct movie frame maxima1.6386/2.0209ms .NET and1.9325ms Unity. Initial full second process failed one23.447ms text sample among16384 with2048 exact rendered cases; retained. Added allocation-free text/numeric/composition phase telemetry before rerun; measured text maxima4.8288/8.0536ms .NET and2.6078ms Unity, strict16.67ms unchanged, cause unproved. Modal20F/210/211 VM routing, authentic LOGO/OP/media/audio/cadence and canonical replay remain open. Shipping/checkpoints/GPU unchanged; factory off; no compatibility timestamp synthesis or native save/gameplay acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeDirect358Acceptance.json.\n\n')
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md',
             'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md',
             'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    path = root / name
    content = path.read_text(encoding='utf-8-sig')
    assert 'Progress358:' not in content and 'Remaining gates, in dependency order:' in content
    path.write_text(content.replace('Remaining gates, in dependency order:', progress + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
for name in ['Doc/NativeOpcodeEvidence.md', 'Doc/ReadableBinReference.md']:
    with (root / name).open('a', encoding='utf-8') as out:
        out.write('\n### Native direct movie backend358 — 2026-10-08\n\n' + progress)
print('PASS358 scoped direct Run/backend; C3 remains open.')
