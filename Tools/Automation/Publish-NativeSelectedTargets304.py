from pathlib import Path
import hashlib
import json

root = Path(__file__).resolve().parents[2]
artifact = root / 'Tools/Artifacts/CombatC3Animated'
managed = artifact / 'NativeSelectedTarget304VmClockVerified'
unity = artifact / 'NativeSelectedTarget304Unity'
reports = []
for directory in [managed / 'managed-0', managed / 'managed-1', unity]:
    for name, checks, pixels in [('prepared-selected-target-sprite304-tests.json',2555967,638976),('prepared-selected-target-vm304-tests.json',3194919,1277952)]:
        path = directory / name
        report = json.loads(path.read_text())
        assert report['status'] == 'PASS' and report['checks'] == checks and report['pixels'] == pixels
        assert report['activeUploadDelta'] == 0
        if 'frameMaxMs' in report:
            assert report['frameMaxMs'] <= 16.67 and report['allocationBytes'] == 0
        reports.append(path)
backend = artifact / 'NativeSelectedTarget304Backend/prepared-target-raster.json'
assert json.loads(backend.read_text())['pixels'] == 6356992
reports.append(backend)
for directory in [managed, unity, artifact / 'NativeSelectedTarget304Backend']:
    assert json.loads((directory / 'identity.json').read_text())['status'] == 'PASS'
def fingerprint(path):
    return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
sources = [root / p for p in ['Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeRenderTargets.cs','Ported Game/Assets/Scripts/Sys4PreparedSpriteRasterHost.cs','Ported Game/Assets/Editor/PreparedSelectedTargetSpriteTests.cs','Ported Game/Assets/Editor/PreparedSelectedTargetVmTests.cs','Tools/Automation/Test-NativeSelectedTargets304.ps1']]
prior = json.loads((artifact / 'NativeCreatedTargetOwner303Acceptance.json').read_text())
for item in prior['protected']:
    assert fingerprint(root / item['path'])['sha256'] == item['sha256']
acceptance = dict(status='PASS_SCOPED_SELECTED_TARGET_VM_PROJECTION',reports=[fingerprint(p) for p in reports],sources=[fingerprint(p) for p in sources],protected=prior['protected'],developmentGpuDll=fingerprint(root / 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'],productionFactoryInstalled=False,scope='Actual canonical1F8/20B/1FB/20D/20E/full20C physical target/source, native selected viewport/projection and atomic clock. Empty queue/disabled outer matrix fixture only; canonical queued work/window/backbuffer/capability/bootstrap/save/factory/video/gameplay remain gates.',failuresRetained=['VM fixture clock origin17 did not initially match idle VM0; corrected explicit VM origin','Fixture initially rejected Manager clock operation at StepFrame boundary; now accepts Manager without sampling graphics clock'])
(artifact / 'NativeSelectedTarget304Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section = '''### Current C3 actual selected-target VM/projection304 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Native selection now issues SetRenderTarget alone; actual GetViewport during inactive preparation confirms its reset to each destination. Existing230 exact single24/half-pixel projection is cached per physical target/token. Dynamic sprite begin/draw retains same selected destination and rejects target switch inside active batch. Fixed-destination path remains unchanged. Actual canonical1F8/20B/1FB/20D/20E/full20C sequence shares current source geometry, sampled GPU texture and selected destination; native clear defines contents, full present draws correct source rectangle/destination pixels, atomic present retains raw native clock and unheld present samples once. Explicit fixture has empty queue and disabled outer matrix; window/backbuffer/queued transitions are not substituted.

Agent test: PASS two fresh host .NET/fresh Unity3 selected destinations/6 actual full frames,3,194,919 checks/1,277,952 pixels each; dynamic versus accepted fixed sprite2,555,967 checks/638,976 pixels.4,096 warm select/clear/draw publications zero allocation/upload, within16.67ms; scoped cost only. Existing302/303 source-target/depth/epoch and full font/movie/raw/save/frame suites PASS. Updated backend6,356,992 exact pixels PASS,max8.5489ms. Fixture origin/Manager-clock failures retained and corrected without runtime timing change. Original/checkpoint/shipping hashes unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeSelectedTarget304Acceptance.json.

Next: canonical raw-record queue traversal/suppression and shared selected-target ownership, then backbuffer/window, required source/divided/font/native-clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Queue worker currently traverses legacy records; canonical raw range alone does not close queued draw ownership. Still-bound recreation/capability remain separate gates. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
docs = ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']
for name in docs:
    path=root/name
    text=path.read_text(encoding='utf-8-sig')
    assert '### Current C3 actual selected-target VM/projection304' not in text
    text=text.replace('### Current C3 canonical created-target source epochs303','### Historical C3 canonical created-target source epochs303',1)
    first_end=text.index('\n')+1
    path.write_text(text[:first_end]+'\n'+section+text[first_end:],encoding='utf-8')
path=root/'Doc/CombatNativeTargetCommands.md'
with path.open('a',encoding='utf-8') as stream:
    stream.write('\n## Actual physical selected-target commands304 — 2026-10-07\n\n'+section.split('\n\n',2)[2])
print('PASS304 strict managed/Unity/backend reports, protected hashes, acceptance and eight current docs.')
