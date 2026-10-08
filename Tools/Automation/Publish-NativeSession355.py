from pathlib import Path
import json, hashlib

root = Path.cwd(); art = root / 'Tools/Artifacts/CombatC3Animated'
def pin(p):
    return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = json.loads((art / 'NativeStartup354Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for folder in ['NativeSession355FocusedReturn', 'NativeSession355FocusedRepeat', 'NativeSession355Unity']:
    p = art / folder / 'native-session-bindings355-tests.json'; r = json.loads(p.read_text(encoding='utf-8'))
    assert r['status'] == 'PASS' and r['checks'] == 12; reports.append(pin(p))
assert reports[0]['sha256'] == reports[1]['sha256'] == reports[2]['sha256']
regressions = []
for folder in ['NativeSession355Full', 'NativeSession355Unity']:
    p = art / folder / 'identity.json'; assert json.loads(p.read_text(encoding='utf-8'))['status'] == 'PASS'; regressions.append(pin(p))
value = {'status': 'PASS_SCOPED_STABLE_NATIVE_INPUT_BINDINGS', 'reports': reports, 'regressions': regressions,
         'protected': prior['protected'], 'productionFactoryInstalled': False,
         'sources': [pin(root / p) for p in ['Ported Game/Assets/Scripts/WorkspaceNativePresentationPolicy.cs', 'Ported Game/Assets/Editor/NativeSessionSaveTests.cs', 'Tools/Probes/CombatBoundaryProbe/Program.cs']],
         'scope': 'Stable session proxy forwards native10B mouse/10C scan binding interface, with explicit fresh replay binding owner. Twelve fresh fixture checks twice/.NET and Unity, including reconstructed keyboard/mouse maps, no physical replay polling, strict journal consumption, resume/rebase, separate live owner, unknown scan rejection and retired mutation guard. Full .NET GPU twice and pinned Unity rendering/state/save/timing PASS. Synthetic clock1000 fixture and existing idle-save regression are not C3 native-timing compatibility acceptance. No timestamp synthesis or production factory installed; fresh complete root/producer/live timing/checkpoint/video/audio gates remain.'}
p = art / 'NativeSession355Acceptance.json'; assert not p.exists(); p.write_text(json.dumps(value, indent=2)+'\n', encoding='utf-8')
progress = 'Progress355: repaired stable native session input proxy, which previously hid10B mouse/10C scan binding interface. Live and replay now forward to same canonical reconstructed device owner; replay binding mutations add no physical input/clock/audio polling or invented journal observations. Twelve fresh binding-only fixture checks PASS twice/.NET and pinned Unity: keyboard/mouse maps, strict replay consumption, resume/rebase, separate original live owner, unknown scan rejection and retired-owner mutation guard. Repeated full .NET GPU and pinned Unity rendering/state/save/timing suites PASS;1932288 Unity worker pixels+768 composition pixels. Initial fixture reversed opcode labels and lacked explicit return; both failures retained and corrected without runtime semantic changes. Synthetic clock1000 fixture and existing version5 idle-save tests remain research/regression, not fresh C3 native save fidelity. No compatibility timestamp synthesis. Shipping/checkpoints/GPU unchanged; production factory off. Full startup/live manager/media/audio/producer persistence/fresh native checkpoint/video/gameplay acceptance still open. Evidence:Tools/Artifacts/CombatC3Animated/NativeSession355Acceptance.json.\n\n'
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md', 'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md', 'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    p = root / name; s = p.read_text(encoding='utf-8-sig'); assert 'Progress355:' not in s
    p.write_text(s.replace('Remaining gates, in dependency order:', progress+'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS355 stable native input binding ownership; C3 remains open.')
