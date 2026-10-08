from pathlib import Path
import json, hashlib, csv

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def pin(p):
    return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = json.loads((art / 'NativeStartup352Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for repeat in range(2):
    p = art / f'NativeStartup353FinalWait/repeat-{repeat}/native-startup-canvas350.json'
    r = json.loads(p.read_text(encoding='utf-8'))
    assert (r['status'], r['executed'], r['stopReason'], r['stopOpcode'], r['stopOffset'], r['resumeOffset']) == ('PASS_SCOPED_NATIVE_OPENING_WAIT', 89236, 'Waiting', 540, 652, 656)
    assert r['loaded'] == 4 and r['created'] == 10 and r['rebuilds'] == 10 and r['epochCurrent'] and r['rngUnchanged']
    assert r['activeUploadDelta'] == r['activeGdiCallDelta'] == 0
    reports.append(pin(p))
    p = p.parent / 'native-opening353-state.json'
    r = json.loads(p.read_text(encoding='utf-8'))
    assert r['scriptResource'] == 17731 and r['pending'] == 1 and r['managerDraws'] == 0
    assert [x['id'] for x in r['records']] == [90000, 90001, 90002]
    assert all(len(x['words']) == 185 for x in r['records']) and len(r['images']) == 4
    reports.append(pin(p))
assert reports[0]['sha256'] == reports[2]['sha256'] and reports[1]['sha256'] == reports[3]['sha256']
value = {'status': 'PASS_SCOPED_NATIVE_OPENING_WAIT', 'reports': reports,
         'probe': pin(root / 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll'),
         'sources': [pin(root / p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs', 'Tools/Automation/Test-NativeStartupImages337.ps1']],
         'protected': prior['protected'], 'productionFactoryInstalled': False,
         'scope': 'Tools-only authentic SYSTEM4/LOGO prefix reaches authored21C after89236 operations. Three complete185-word ordinary records independently match canonical native setters; lazy finite origins zero before first manager pass. Image17710/source42 exact prepared pixels and native key0, four closed leases. No native physical manager, live clock, movie/audio, checkpoint or gameplay acceptance. Existing352 runtime regressions remain applicable; shipping unchanged.'}
p = art / 'NativeStartup353Acceptance.json'
assert not p.exists()
p.write_text(json.dumps(value, indent=2) + '\n', encoding='utf-8')
progress = 'Progress353: same canonical startup VM now executes actual SYSTEM4 call3@2596 into LOGO17731 and reaches genuine authored21C@652/resume656 after89236 operations, twice. All immediate pre-wait image/layer/color/fade commands complete atomically; no StepLimit boundary used. Three ordinary records90000..90002 match all185 words against independent native setter recipe. Both lazy fade origins remain0 before first manager pass:500ms fade-out and4500ms delay+500ms fade-in. Image17710/source42 exact prepared1024x576 pixels/key0; all four image leases close. Pending/host wait ownership established; zero active GDI/upload/draw and unchanged RNG. Tools-only scope; accepted352 runtime regressions remain applicable. Physical manager/live clock/media/audio/window/full producer persistence/fresh native checkpoint/video/gameplay acceptance still open. Shipping/checkpoints/GPU unchanged; factory off. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup353Acceptance.json.\n\n'
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md', 'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md', 'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    p = root / name
    s = p.read_text(encoding='utf-8-sig')
    assert 'Progress353:' not in s and 'Remaining gates, in dependency order:' in s
    p.write_text(s.replace('Remaining gates, in dependency order:', progress + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
for name in ['Doc/OpcodeCensus.md', 'Doc/NativeOpcodeEvidence.md', 'Doc/ReadableBinReference.md']:
    with (root / name).open('a', encoding='utf-8') as f:
        f.write('\n### Native opening pre-wait353 — 2026-10-08\n\n' + progress)
p = root / 'Tools/Artifacts/OpcodeCensus/opcode-ledger.csv'
with p.open(encoding='utf-8-sig', newline='') as f:
    reader = csv.DictReader(f); fields = reader.fieldnames; rows = list(reader)
for row in rows:
    op = int(row['Opcode'], 16)
    if op in [0x1fb, 0x202, 0x203, 0x21c]:
        row['AuthenticTest'] += '; LOGO353 actual pre-wait185-word/finite-pending proof; manager/live-clock-open'
with p.open('w', encoding='utf-8', newline='') as f:
    writer = csv.DictWriter(f, fields); writer.writeheader(); writer.writerows(rows)
print('PASS353 authored opening pre-wait; C3 remains open.')
