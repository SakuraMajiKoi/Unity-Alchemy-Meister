from pathlib import Path
import json
import hashlib

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'

def pin(path):
    return {'path': path.relative_to(root).as_posix(), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest().upper()}

prior = json.loads((art / 'NativeDirect358Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for folder in ['NativeModal359Full/repeat-0', 'NativeModal359Full/repeat-1', 'NativeModal359Unity']:
    path = art / folder / 'native-modal-movie-pass359-tests.json'
    r = json.loads(path.read_text(encoding='utf-8-sig'))
    assert r['status'] == 'PASS' and r['checks'] == 41
    reports.append(pin(path))
    path = art / folder / 'native-movie-modal359-physical-tests.json'
    r = json.loads(path.read_text(encoding='utf-8-sig'))
    assert r['status'] == 'PASS' and r['cases'] == r['RunCount'] == r['EofCount'] == r['modalCancellationCases'] == 2
    assert r['PublishedFrameCount'] >= 2 and r['renderedFrames'] >= 2
    assert r['activeUploadDelta'] == r['activeGridDelta'] == 0 and r['frameMaxMs'] <= 16.67
    reports.append(pin(path))
regressions = []
for folder in ['NativeModal359BackendFocused', 'NativeModal359Full', 'NativeModal359Unity']:
    path = art / folder / 'identity.json'
    assert json.loads(path.read_text(encoding='utf-8-sig'))['status'] == 'PASS'
    regressions.append(pin(path))
native = []
for folder, addresses in [('NativeModal359Controls', ['00468a80', '004689c0', '00469330']),
                          ('NativeModal359PauseStop', ['00468a10', '00468b60'])]:
    path = art / folder / 'identity.json'
    assert json.loads(path.read_text(encoding='utf-8-sig'))['status'] == 'PASS_STATIC_EXPORT'
    native.append(pin(path))
    native.extend(pin(art / folder / ('function-' + address + '.txt')) for address in addresses)
native.extend(pin(root / name) for name in [
    'Tools/Artifacts/CombatC3Animated/NativeForcedOwners208/function-00411a40.txt',
    'Tools/Artifacts/CombatC3Animated/NativeWaitInput117/function-004661c0.txt',
    'Tools/Artifacts/CombatC3Animated/NativeModal357EntryOwners/function-00407be0.txt',
    'Tools/Artifacts/CombatC3Animated/NativeStartup352FirstEntryOwner/function-00413e50.txt',
    'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/LOGO.BIN',
    'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/OP.BIN',
    'OpenMaidEngine/OpenMaidEngine-develop/docs/opcode-reference.md',
])
sources = [
    'Ported Game/Assets/Scripts/Sys4NativeModalMoviePass.cs',
    'Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs',
    'Ported Game/Assets/Editor/NativeModalMoviePassTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieRuntimeTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieLifecycleTests.cs',
    'Ported Game/Assets/Editor/PreparedRecordRasterTests.cs',
    'Tools/Probes/CombatBoundaryProbe/Program.cs',
    'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',
    'Tools/Automation/Test-PreparedRecordRaster.ps1',
    'Tools/Automation/Test-PreparedType0QueueHost.ps1',
    'Tools/Automation/Test-UnityPreparedType0Queue.ps1',
]
destination = art / 'NativeModal359Acceptance.json'
assert not destination.exists()
destination.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_MODAL_SERVICE', 'reports': reports,
    'regressions': regressions, 'native': native, 'protected': prior['protected'],
    'sources': [pin(root / name) for name in sources], 'productionFactoryInstalled': False,
    'scope': 'Constructor-empty legacy56E5C native modal branch. Forty-one input/state/transport checks and actual muted prepared MVB010 cancellation. Fresh stop query/exact double stop seek, no mute/Run/fabricated EOF. Native retained-bank scan clears/reasserts2000; captured pre-EOF pending/input10/ascending cancellation/Sleep0. VM20F, canonical replay, fresh native clock/save, complete boot/media/audio/window/factory/video/gameplay remain open. Native210 is69330 graph teardown plus surface clear, not69350 forced effects;211 is current-save/Stop/seek/Run toggle, not presentation Pause. Neither control installed.'}, indent=2) + '\n', encoding='utf-8')
progress = ('Progress359: constructor-empty legacy56E5C modal branch now has an internal owned service preserving captured pre-EOF local768, consuming-input poll, removal only of bit10, ascending0..999 cancellation and one native Sleep0. Partial cancellation acknowledgments retain flags/input/cursor until completion; final bank presence clears/reasserts2000 independently of9F6EC or playing state. Unknown legacy owner rejects before mutation. Backend cancellation tests scheduled/retained flags&5==4, queries fresh StopTime then seeks exact double stop, with no effect mute, stop-minus0.001, extra Run or invented EOF; retirement joins submitted work. Forty-one state/input checks and two real muted MVB010 cancellation/EOF cases PASS in fresh full .NET twice and pinned Unity, zero active uploads/grids. Modal host/render maxima1.9406/2.4391ms .NET,2.0567ms Unity; async acknowledgment gaps separately scoped. Static control batch confirms210 uses69330 graph teardown then surface clear, distinct from69350 forced effects;211 saves current, Stop, resumes through seek plus Run43C. Controls/VM20F/replay remain unsupported. Readable LOGO/OP and OpenMaid consulted; Kamidori numeric evidence authoritative, no Accept/Cancel approximation. Shipping/checkpoints/GPU unchanged; factory off, no native timing synthesis/save/video/gameplay acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeModal359Acceptance.json.\n\n')
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md',
             'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md',
             'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    path = root / name
    content = path.read_text(encoding='utf-8-sig')
    assert 'Progress359:' not in content and 'Remaining gates, in dependency order:' in content
    path.write_text(content.replace('Remaining gates, in dependency order:', progress + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
for name in ['Doc/NativeOpcodeEvidence.md', 'Doc/ReadableBinReference.md']:
    with (root / name).open('a', encoding='utf-8') as out:
        out.write('\n### Native modal bank/input/cancellation359 — 2026-10-08\n\n' + progress)
print('PASS359 scoped modal bank/input/cancellation; C3 remains open.')
