from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
artifact = root / 'Tools/Artifacts/CombatC3Animated'
prior = json.loads((artifact / 'NativeReadonlyCopy311Acceptance.json').read_text())
def fingerprint(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
for item in prior['protected']:
    assert fingerprint(root / item['path'])['sha256'] == item['sha256']
assert fingerprint(root / 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'] == prior['developmentGpuDll']
reports = []
for repeat in range(2):
    path = artifact / f'NativeSourcePreparation312Division/repeat-{repeat}/native-reached-source-preparation312.json'
    report = json.loads(path.read_text())
    assert report['status'] == 'PASS_PREPARATION_DATA_ONLY'
    assert (report['loads'], report['variants'], report['images'], report['pixels'], report['createdVariants']) == (144, 51, 51, 18201324, 11)
    assert report['inputs'] == 142371 and report['rng'] == 2888055511 and not report['unsupported']
    assert report['inventorySha256'] == 'B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736'
    assert report['systemSha256'] == '5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF'
    assert report['divisions'] == [dict(offset=0x814, value=128, precedingEdge=256)]
    assert len(report['divisionRecipes']) == 11 and all(v['edge'] == 128 for v in report['divisionRecipes'])
    assert sum(v['columns'] * v['rows'] for v in report['divisionRecipes']) == 131
    reports.append(fingerprint(path))
assert reports[0]['sha256'] == reports[1]['sha256'] == '872A215BB29B00B3F948241762425FC75C1E55D45FC1AF1900E3ADF94DF8ECE5'
evidence = []
for directory in ['NativeSourceDivision312References', 'NativeSourceDivision312Writer']:
    manifest = json.loads((artifact / directory / 'identity.json').read_text())
    assert manifest['status'] == 'PASS_STATIC_EXPORT' and manifest['originalSha256'] == '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
    for item in manifest['files']:
        assert fingerprint(root / item['path'])['sha256'] == item['sha256']
    evidence.append(fingerprint(artifact / directory / 'identity.json'))
acceptance = dict(status='PASS_REACHED_SOURCE_RECIPES_ONLY', reports=reports, nativeEvidence=evidence,
                  sources=[fingerprint(root / p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeReachedSourcePreparation.cs', 'Tools/Probes/CombatBoundaryProbe/Program.cs', 'Tools/Automation/GhidraScripts/DumpNativeDataReferences.java', 'Tools/Automation/Export-NativeTargetBootstrap306.ps1']],
                  protected=prior['protected'], developmentGpuDll=prior['developmentGpuDll'], productionFactoryInstalled=False,
                  scope='Logical32-bit decode and witnessed ordered loads/division only. No physical allocation/upload, full private/font/clock replay, save/factory/native video/gameplay acceptance.')
(artifact / 'NativeSourcePreparation312Acceptance.json').write_text(json.dumps(acceptance, indent=2) + '\n')
section = '''### Current C3 reached image recipes/division312 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

All144 witnessed image loads now have51 immutable effective-VFS image/key/mode recipes,18,201,324 logical32-bit pixels and11 created variants. Two fresh numeric replays prove complete image-load order against pinned300, saved142371 inputs/RNG2888055511 and one authored248@SYSTEM4:814 setting division128 from initial256. Eleven divided recipes require131 native logical children. Static422910 proves setter writes global5B552C;433670 allocates row-major ordinary children with final-edge remainders;4321D0 uses same global for keyed upload. Existing Readable SYSTEM4 reference agrees. No texture edge inferred from final legacy state.

Agent test: PASS two fresh CPU processes, identical recipe hash872A215BB29B00B3F948241762425FC75C1E55D45FC1AF1900E3ADF94DF8ECE5, all51 formats supported. Original pixels decoded/hash-checked internally only; no media viewed. Protected original/checkpoint/shipping/GPU hashes unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeSourcePreparation312Acceptance.json. Native32-bit profile remains explicit; absent SYS4INI catalog values do not establish configuration defaults. No physical/native-video/performance acceptance claimed.

Next: bind these witnessed recipes to physical canonical cache, replay private source/font history, then native-clock/versioned save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md', 'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md', 'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']:
    path = root / name
    text = path.read_text(encoding='utf-8-sig')
    assert '### Current C3 reached image recipes/division312' not in text
    text = text.replace('### Current C3 cached ordinary read-only copy311', '### Historical C3 cached ordinary read-only copy311', 1)
    first = text.index('\n') + 1
    path.write_text(text[:first] + '\n' + section + text[first:], encoding='utf-8')
print('PASS312 reached recipes, authored division, native references, protected identities, eight current docs.')
