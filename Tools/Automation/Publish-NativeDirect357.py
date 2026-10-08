from pathlib import Path
import json, hashlib

root = Path.cwd(); art = root / 'Tools/Artifacts/CombatC3Animated'
def pin(p):
    return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = json.loads((art / 'NativeStartup356Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for folder in ['NativeDirect357Full/repeat-0', 'NativeDirect357Full/repeat-1', 'NativeDirect357UnityRepeat']:
    p = art / folder / 'native-direct-movie-run357-tests.json'; r = json.loads(p.read_text(encoding='utf-8'))
    assert r['status'] == 'PASS' and r['checks'] == 48; reports.append(pin(p))
assert reports[0]['sha256'] == reports[1]['sha256'] == reports[2]['sha256']
regressions = []
for folder in ['NativeDirect357Full', 'NativeDirect357UnityRepeat']:
    p = art / folder / 'identity.json'; assert json.loads(p.read_text(encoding='utf-8'))['status'] == 'PASS'; regressions.append(pin(p))
failure = art / 'NativeDirect357Unity/native-direct-text-budget-failure322.json'
f = json.loads(failure.read_text(encoding='utf-8'))
assert f['rows'] == f['rendered'] == 2048 and f['frameMaxMs'] == 21.8454
assert len([t for t in f['sortedFrameMs'] if t > 16.67]) == 1
value = {'status': 'PASS_SCOPED_NATIVE_DIRECT_RUN', 'reports': reports, 'regressions': regressions,
         'protected': prior['protected'], 'productionFactoryInstalled': False,
         'sources': [pin(root / p) for p in ['Ported Game/Assets/Scripts/Sys4PreparedMovieLifecycle.cs', 'Ported Game/Assets/Editor/PreparedNativeMovieLifecycleTests.cs', 'Tools/Probes/CombatBoundaryProbe/Program.cs']],
         'native': [pin(art / 'NativeModal357EntryOwners' / f'function-{address}.txt') for address in ['00420e80', '00421030', '004210a0', '00404e90', '00404ec0', '00404ef0', '00407be0']],
         'retainedFailures': [pin(failure), pin(art / 'NativeDirect357Unity/unity.log')],
         'scope': 'Native689C0 direct Run primitive only, distinct68AF0 delayed start. Forty-eight checks across six flags, pending fields preserved, no pre-ack Run state publication, ignored HRESULT native assignment, captured owner/epoch/retirement. Same shared .NET twice/Unity. Full regressions PASS; initial Unity one21.8454ms text sample of16384 failed strict gate, exact pixels/case count retained. Unchanged-source repeat PASS; cause unproved, no gameplay FPS acceptance inferred. Modal20F VM/audio/media/backend and routing still unsupported;210/211 structural only. Fresh complete producer/live native clock/save/video/gameplay still open.'}
p = art / 'NativeDirect357Acceptance.json'; assert not p.exists(); p.write_text(json.dumps(value, indent=2)+'\n', encoding='utf-8')
progress = 'Progress357: batched native modal20F/210/211 and movie ready/pending/interlock/cancellation exports corroborate existing manager ownership. Native20F directly calls689C0 Run, unlike236 delayed68AF0 scheduling. New internal direct Run primitive preserves424/428/42C/430, publishes440/playing only after asynchronous acknowledgment, and retains native ignored HRESULT behavior. Forty-eight checks across six flags PASS twice/.NET and Unity, with captured source/epoch/retirement and overlapping transport guards. Repeated full .NET and fresh pinned Unity suites PASS. Initial Unity had one21.8454ms text-composition sample of16384 (p950.4271ms), exact2048 rendered cases/state; failure retained. Unchanged-source repeat PASS, cause unproved,16.67ms gate unchanged; no full gameplay performance acceptance inferred. Modal20F VM/backend/audio/routing remains unsupported,210/211 framing only. Shipping/checkpoints/GPU unchanged; factory off, no compatibility timestamp synthesis. Complete boot/window/live manager/modal/media/audio/producer persistence/fresh native save/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeDirect357Acceptance.json.\n\n'
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md', 'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md', 'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    p = root / name; s = p.read_text(encoding='utf-8-sig'); assert 'Progress357:' not in s
    p.write_text(s.replace('Remaining gates, in dependency order:', progress+'Remaining gates, in dependency order:', 1), encoding='utf-8')
for name in ['Doc/NativeOpcodeEvidence.md', 'Doc/ReadableBinReference.md']:
    with (root / name).open('a', encoding='utf-8') as out:
        out.write('\n### Native modal/direct movie ownership357 — 2026-10-08\n\n'+progress)
print('PASS357 scoped native direct Run ownership; C3 remains open.')
