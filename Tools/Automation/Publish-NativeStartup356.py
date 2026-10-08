from pathlib import Path
import json, hashlib

root = Path.cwd(); art = root / 'Tools/Artifacts/CombatC3Animated'
def pin(p):
    return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = json.loads((art / 'NativeSession355Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for repeat in range(2):
    p = art / f'NativeStartup356WaitResumeFinal/repeat-{repeat}/native-opening356-resume.json'
    r = json.loads(p.read_text(encoding='utf-8'))
    assert (r['status'], r['executed'], r['stopReason'], r['stopOpcode'], r['stopOffset'], r['created'], r['clockObservations']) == ('PASS_SCOPED_AUTHORED_OPENING_RESUME', 4, 'UnsupportedOpcode', 527, 792, 11, 23)
    assert r['activeUploadDelta'] == 0 and r['rngUnchanged']; reports.append(pin(p))
    p = p.parent / 'native-opening354-manager.json'; r = json.loads(p.read_text(encoding='utf-8'))
    assert r['comparedPixels'] == 5898240 and [x['pending'] for x in r['samples']] == [1]*9+[0]
    reports.append(pin(p))
assert reports[0]['sha256'] == reports[2]['sha256'] and reports[1]['sha256'] == reports[3]['sha256']
value = {'status': 'PASS_SCOPED_AUTHORED_OPENING_RESUME', 'reports': reports,
         'protected': prior['protected'], 'productionFactoryInstalled': False,
         'sources': [pin(root / p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs', 'Tools/Probes/CombatBoundaryProbe/Program.cs', 'Tools/Automation/Test-NativeStartupImages337.ps1']],
         'scope': 'Tools-only actual canonical manager attached to native VM from root. Explicit synthetic1000 host/VM clock origin. All ten finite manager samples use recorded VM observation, wait polls execute zero instructions, completed wait clears400 and yields native zero-instruction completion pass. Four authored cleanup/free/create/draw operations reach unsupported20F@792. Fresh source42 created lifetime/pixels undefined, no retained image disguise. Full boot/window/private background/movie/audio/live producer persistence/fresh native save/video/gameplay remain open. Existing355 runtime regressions remain applicable.'}
p = art / 'NativeStartup356Acceptance.json'; assert not p.exists(); p.write_text(json.dumps(value, indent=2)+'\n', encoding='utf-8')
progress = 'Progress356: actual canonical physical range/wait/queue now attached to same native startup VM before authored execution. Ten recorded fixture manager clocks and wait polls preserve complete5000ms authored sequence, execute zero premature instructions, clear400 only at completion and retain native zero-instruction completion pass. Four subsequent authored cleanup/free/create/draw commands reach unsupported modal20F@792. Source42 is distinct fresh ordinary lifetime with undefined pixels, not retained opening image; no invented movie. Exact5898240 intermediate pixels/replay reports PASS twice,23 clock observations, no extra source preparation/RNG. Research host/VM clock origin explicitly1000; earlier0-relative mismatch retained and corrected in fixture. This is not captured native timing, checkpoint compatibility migration or C3 acceptance. Tools-only;355 runtime regressions remain applicable. Shipping/checkpoints/GPU unchanged, factory off. Full startup/window/private background/modal movie/audio/live producer persistence/fresh native checkpoint/video/gameplay acceptance remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup356Acceptance.json.\n\n'
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md', 'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md', 'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    p = root / name; s = p.read_text(encoding='utf-8-sig'); assert 'Progress356:' not in s
    p.write_text(s.replace('Remaining gates, in dependency order:', progress+'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS356 actual authored opening wait/resume; C3 remains open.')
