"""Publish bounded native input-binding evidence; never claim live C3 acceptance."""
from pathlib import Path
import csv, hashlib, json

root = Path(__file__).resolve().parents[2]
art = root / 'Tools/Artifacts/CombatC3Animated'
def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior = json.loads((art / 'NativeStartup346Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for repeat in range(2):
    path = art / f'NativeStartup347Verified/repeat-{repeat}/native-startup-bindings347.json'
    value = json.loads(path.read_text(encoding='utf-8'))
    assert (value['checks'], value['executed'], value['stopOpcode'], value['stopOffset'], value['rebuilds']) == (305, 12151, 602, 2056, 4)
    assert value['stopReason'] == 'UnsupportedOpcode' and value['rngUnchanged'] and value['activeUploadDelta'] == 0
    reports.append(pin(path))
assert reports[0]['sha256'] == reports[1]['sha256']
regressions = []
for folder in ['NativeStartup347Full', 'NativeStartup347UnityMeasured']:
    path = art / folder / 'identity.json'
    assert json.loads(path.read_text(encoding='utf-8'))['status'] == 'PASS'
    regressions.append(pin(path))
value = dict(status='PASS_SCOPED_NATIVE_STARTUP_DEVICE_BINDINGS', reports=reports, regressions=regressions,
    native=[pin(art / folder / f'function-{address}.txt') for folder, address in [
        ('NativeStartup347ConfigurationCalls', '0041f740'), ('NativeStartup347ConfigurationCalls', '0041f780'),
        ('NativeInputMessageEdges141', '00465540')]],
    sources=[pin(root / name) for name in ['Ported Game/Assets/Scripts/Sys4NativeInputBindings.cs',
        'Ported Game/Assets/Scripts/Sys4NativeDeviceInput.cs', 'Ported Game/Assets/Scripts/Sys4Vm.cs',
        'Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs', 'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
        'Tools/Automation/Test-NativeStartupImages337.ps1', 'Ported Game/Assets/Editor/PreparedNativeMoviePictureTests.cs']],
    map=pin(art / 'NativeScanCode347.json'), protected=prior['protected'], productionFactoryInstalled=False,
    retainedFailure=pin(art / 'NativeStartup347Unity/unity.log'),
    scope='Actual startup bindings through same recorded-input device owner.93 proven scan-table writes; unknown slots remain unavailable. Explicit replay binding owner required; deterministic setters add no clock observations. Cold synthetic clock fixture only. Full boot/window/live manager/factory/fresh timing checkpoint/native video/gameplay acceptance open. Initial Unity warm movie gate failure retained; measured unchanged-threshold rerun passes, initial cause unproved.')
path = art / 'NativeStartup347Acceptance.json'
assert not path.exists()
path.write_text(json.dumps(value, indent=2) + '\n', encoding='utf-8')
progress = '''Progress347: actual eight10C keyboard and one10B mouse bindings now execute through recorded input proxy into same native device owner.93 scan/VK entries match native465540;163 unwritten entries stay unavailable. Native reverse operand order, keyboard unsigned error guard, mouse invalid-action ignore and unrecovered bank overflow verified. Explicit replay owner receives deterministic setters without synthesized clock observations; foreign recording owner rejected. Two fresh305-check fixtures reach exact25A@2056 after12151 instructions, four font rebuilds, unchanged RNG and zero active upload. Full .NET twice and measured fresh Unity regressions PASS. Initial Unity warm movie-frame gate failure retained without sufficient telemetry; failure-only telemetry added, threshold unchanged, measured rerun max0.6164ms, cause unproved. Cold profile remains scoped; factory off, shipping/protected checkpoints unchanged, fresh native-timing save and native rendered/gameplay acceptance open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup347Acceptance.json.

'''
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md', 'Doc/CombatRequirements.md',
             'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md', 'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    path = root / name
    text = path.read_text(encoding='utf-8-sig')
    assert 'Progress347:' not in text
    path.write_text(text.replace('Remaining gates, in dependency order:', progress + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
for name in ['Doc/OpcodeCensus.md', 'Doc/NativeOpcodeEvidence.md']:
    with (root / name).open('a', encoding='utf-8') as stream:
        stream.write('\n### Native startup device bindings347 - 2026-10-08\n\n' + progress)
path = root / 'Tools/Artifacts/OpcodeCensus/opcode-ledger.csv'
with path.open(encoding='utf-8-sig', newline='') as stream:
    reader = csv.DictReader(stream)
    fields, rows = reader.fieldnames, list(reader)
contracts = {0x10b: 'native-device-mouse-binding-347', 0x10c: 'native-device-scan-VK-binding-347',
             0x1c1: 'native-ADV-current-slot-overflow-bounds-343', 0x212: 'native-ADV-direct-slot-indicator-handle-344',
             0x213: 'native-ADV-direct-slot-glyph-range-344'}
for row in rows:
    op = int(row['Opcode'], 16)
    if op in contracts:
        row.update(ManagedContract=contracts[op], SyntheticTest='PASS-focused-full-VM-two-fresh-NET-Unity-regressions',
                   AuthenticTest='effective-SYSTEM4-called-init12151-stop25A@2056; live-factory-open',
                   Confidence='native-static-scoped-runtime; complete-live-owner-save-open')
    if op == 0x2de:
        row.update(ManagedContract='native-constructor-empty-catalog-find-minus1-346; prepared-query-adapter-existing',
                   SyntheticTest='PASS-constructor-empty-distinct-from-prepared-empty-NET-Unity346',
                   AuthenticTest='actual-called-initialization-font-query; enumeration-open',
                   Confidence='native-empty-lookup-scoped; unprepared-enumeration-remains-unsupported')
with path.open('w', encoding='utf-8', newline='') as stream:
    writer = csv.DictWriter(stream, fields)
    writer.writeheader()
    writer.writerows(rows)
print('PASS347 scoped native startup device bindings; C3 live acceptance remains open.')
