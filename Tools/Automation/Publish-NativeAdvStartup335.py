from pathlib import Path
import hashlib, json, csv

root = Path(__file__).resolve().parents[2]
artifacts = root / 'Tools/Artifacts/CombatC3Animated'

def pin(path):
    return {'path': path.relative_to(root).as_posix(), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest().upper()}

prior = json.loads((artifacts / 'NativeStartupParser333Acceptance.json').read_text())
for item in prior['protected']:
    assert pin(root / item['path'])['sha256'] == item['sha256']
reports = []
for repeat in range(2):
    path = artifacts / f'NativeAdvStartup335Settings/repeat-{repeat}/native-adv-startup334.json'
    report = json.loads(path.read_text())
    assert report['status'] == 'PASS_NATIVE_ADV_STARTUP_LAYOUT_SCOPE'
    assert (report['checks'], report['executed'], report['stopOpcode'], report['stopOffset']) == (140, 14, 0x71, 508)
    assert report['rngUnchanged'] and report['activeUploadDelta'] == 0
    reports.append(pin(path))
    path = artifacts / f'NativeStartupParser335Exact/repeat-{repeat}/native-startup-parser333.json'
    assert json.loads(path.read_text())['status'].startswith('PASS')
    reports.append(pin(path))
regressions = []
for folder in ['NativeAdv335FullIsolated', 'NativeAdv335Unity']:
    path = artifacts / folder / 'identity.json'
    assert json.loads(path.read_text())['status'] == 'PASS'
    regressions.append(pin(path))
source_paths = ['Ported Game/Assets/Scripts/Sys4NativeAdvLayouts.cs', 'Ported Game/Assets/Scripts/Sys4Vm.cs',
                'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
                'Tools/Probes/CombatBoundaryProbe/NativeStartupParserRecovery.cs',
                'Tools/Automation/Test-NativeAdvStartup334.ps1']
acceptance = dict(status='PASS_SCOPED_NATIVE_ADV_STARTUP', reports=reports, regressions=regressions,
    protected=prior['protected'], sources=[pin(root / name) for name in source_paths], productionFactoryInstalled=False,
    erratum333='Original333 parser proof checked UnsupportedOpcode but not actual StopOpcode. Runtime stopped at1CA@100, not70@112. Structural505/496 instructions and exact operand proof remain valid.335 implements bounded native1CA; exact separate333 reruns now assert70@112. Original evidence retained.',
    retainedFailure=pin(artifacts / 'NativeAdv335Full/repeat-1/native-movie-runtime-frame-max.log'),
    scope='First14 SYSTEM4 operations/nine canonical ordinary allocations/native numeric ADV layout and empty retained-history startup scope. Native clock1000 is explicitly synthetic. Native71 reset/snapshots/read-text remain unsupported. Full isolated .NET twice/fresh Unity PASS strict existing thresholds; no factory/new save/native video/gameplay acceptance.')
path = artifacts / 'NativeAdvStartup335Acceptance.json'
assert not path.exists()
path.write_text(json.dumps(acceptance, indent=2) + '\n', encoding='utf-8')
progress = '''Progress334/335: actual first14 SYSTEM4 operations now execute through native1CA boolean read-skip and nine70 layout definitions. Same-VM canonical ordinary source21..29 allocations retain undefined pixels; ten native layout defaults/current slot1, numeric history boundaries and79 deferred cursor pair recovered. Two fresh fixtures140 checks each, exact333 parser/frontier reruns, isolated full .NET twice and fresh Unity rendering/state/save regressions PASS. Native71@508 remains unsupported pending layout reset, legacy/source descriptor snapshots and read-text ownership. Synthetic clock fixture is not native acceptance. Original333 runtime-frontier claim corrected: actual first stop was1CA@100; original structural framing proof remains valid. One23.2218ms movie-update failure retained; isolated reruns pass unchanged thresholds, without proving cause. Production factory remains off. Evidence:Tools/Artifacts/CombatC3Animated/NativeAdvStartup335Acceptance.json.

'''
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md', 'Doc/CombatRequirements.md',
             'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md', 'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    path = root / name
    text = path.read_text(encoding='utf-8-sig')
    text = text.replace('Runtime still stops at native70@112 until canonical ADV initialization owner exists;',
                        'Historical333 runtime-frontier assertion was incomplete: first stop was1CA@100, corrected by335;')
    assert 'Progress334/335:' not in text
    text = text.replace('Remaining gates, in dependency order:', progress + 'Remaining gates, in dependency order:', 1)
    path.write_text(text, encoding='utf-8')
for name in ['Doc/OpcodeCensus.md', 'Doc/NativeOpcodeEvidence.md']:
    path = root / name
    with path.open('a', encoding='utf-8') as stream:
        stream.write('\n### Scoped native ADV startup334/335 — 2026-10-08\n\n' + progress)
path = root / 'Tools/Artifacts/OpcodeCensus/opcode-ledger.csv'
with path.open(encoding='utf-8-sig', newline='') as stream:
    reader = csv.DictReader(stream); fields = reader.fieldnames; rows = list(reader)
for row in rows:
    op = int(row['Opcode'], 16)
    if op in [0x70, 0x79, 0x1ca]:
        row['ManagedContract'] = {0x70:'native-D3D-unit-scale-layout-empty-history-startup-335', 0x79:'native-deferred-cursor-pair-only-335', 0x1ca:'native-boolean-read-skip-setting-335'}[op]
        row['SyntheticTest'] = 'PASS140-full-VM-two-fresh-processes-335'
        row['AuthenticTest'] = 'SYSTEM4-first14-operations-stop71@508; live-factory-open'
        row['Confidence'] = 'native-static-bounded-startup-scope; not-full-ADV-timing-or-gameplay'
with path.open('w', encoding='utf-8', newline='') as stream:
    writer = csv.DictWriter(stream, fields); writer.writeheader(); writer.writerows(rows)
print('PASS335 scoped startup; native71/clock/factory/save/video/gameplay open.')
