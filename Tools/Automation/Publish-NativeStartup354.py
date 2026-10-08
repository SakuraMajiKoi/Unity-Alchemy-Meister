from pathlib import Path
import json, hashlib

root = Path.cwd(); art = root / 'Tools/Artifacts/CombatC3Animated'
def pin(p):
    return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = json.loads((art / 'NativeStartup353Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for repeat in range(2):
    p = art / f'NativeStartup354ManagerX8Final/repeat-{repeat}/native-opening354-manager.json'
    r = json.loads(p.read_text(encoding='utf-8'))
    assert r['status'] == 'PASS_SCOPED_CANONICAL_OPENING_MANAGER' and r['comparedPixels'] == 5898240
    assert r['activeUploadDelta'] == 0 and r['rngUnchanged']
    assert [x['elapsed'] for x in r['samples']] == [0, 1, 250, 499, 500, 4499, 4500, 4750, 4999, 5000]
    assert [x['pending'] for x in r['samples']] == [1]*9 + [0]
    reports.append(pin(p))
assert reports[0]['sha256'] == reports[1]['sha256']
value = {'status': 'PASS_SCOPED_CANONICAL_OPENING_MANAGER', 'reports': reports,
         'probe': pin(root / 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll'),
         'sources': [pin(root / p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs', 'Tools/Probes/CombatBoundaryProbe/Program.cs', 'Tools/Automation/Test-NativeStartupImages337.ps1']],
         'protected': prior['protected'], 'productionFactoryInstalled': False,
         'retainedFailures': [pin(art / p) for p in ['NativeStartup354ManagerFirst/stderr-0.log', 'NativeStartup354ManagerPixels/stderr-0.log', 'NativeStartup354ManagerPixelTelemetry/repeat-0/native-opening354-pixel-failure.json', 'native-startup354-build6.log', 'NativeStartup354ManagerX8Oracle/stderr-0.log']],
         'scope': 'Tools-only same authored startup records/sources/canonical manager, actual hidden device/scratch/backbuffer Begin/End/Present, ten complete pixel comparisons against independent direct-raster authored arithmetic. Explicit synthetic clock1000/outer1/unit-window/shader0, not native gameplay acceptance. Default-device geometry and A8-vs-X8 oracle failures corrected; failed build6 and accidental stale run retained/excluded. No runtime/source/plugin/shipping/checkpoint change. No full window/private background/live dispatch/audio/movie/factory/persistence/fresh native save/video/gameplay acceptance.'}
p = art / 'NativeStartup354Acceptance.json'; assert not p.exists()
p.write_text(json.dumps(value, indent=2) + '\n', encoding='utf-8')
progress = 'Progress354: same actual SYSTEM4/LOGO-produced records/source/image/font owners joined to canonical range/queue manager and real hidden native device/backbuffer/scratch bootstrap, Begin/End/Present. Ten authored boundary/intermediate clocks compare5898240 pixels exactly against independent direct-raster fade arithmetic, twice. Lazy origins initialize at first captured manager clock1000; pending remains through complete4500+500ms sequence and clears exactly at5000ms. No extra source preparation/RNG. Default hidden-device geometry mismatch corrected via existing native device parameters. Independent oracle A8 alpha mismatch corrected to proven native X8 format; all channels remain exact. Failures, failed compile and excluded stale run retained. Tools-only, explicit synthetic clock/unit-window/outer1/shader0 profile; no physical/live C3 timing acceptance. Shipping/checkpoints/GPU unchanged, factory off. Complete window/private background/live VM dispatch/audio/movie/persistence/fresh native checkpoint/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup354Acceptance.json.\n\n'
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md', 'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md', 'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    p = root / name; s = p.read_text(encoding='utf-8-sig')
    assert 'Progress354:' not in s and 'Remaining gates, in dependency order:' in s
    p.write_text(s.replace('Remaining gates, in dependency order:', progress + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
for name in ['Doc/NativeOpcodeEvidence.md', 'Doc/ReadableBinReference.md']:
    with (root / name).open('a', encoding='utf-8') as f:
        f.write('\n### Canonical authored opening manager354 — 2026-10-08\n\n' + progress)
print('PASS354 canonical authored opening manager; C3 remains open.')
