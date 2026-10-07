from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
managed=artifact/'NativeWindowPublication308Physical';unity=artifact/'NativeWindowPublication308Unity';reports=[]
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
    path=directory/'prepared-window-publication308-tests.json';report=json.loads(path.read_text())
    assert report['status']=='PASS' and report['checks']==16400 and report['pixels']==4096 and report['comparisons']==4 and report['warmFrames']==128
    assert all(report[key]==0 for key in ['allocationBytes','activeUploadDelta','activeGridDelta']) and report['frameMaxMs']<=16.67
    reports.append(path)
for directory in [managed,unity,artifact/'NativeWindowPublication308Backend']:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
backend=artifact/'NativeWindowPublication308Backend/prepared-target-raster.json';assert json.loads(backend.read_text())['pixels']==6356992;reports.append(backend)
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeBackbuffer307Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
sources=[root/p for p in ['Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Scripts/Sys4PreparedSpriteRasterHost.cs','Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs','Ported Game/Assets/Scripts/Sys4PreparedWindowPublication.cs','Ported Game/Assets/Editor/PreparedWindowPublicationTests.cs','Tools/Automation/Test-NativeWindowPublication308.ps1']]
native=[artifact/'NativeWindowPublish307Evidence/function-00483390.txt',artifact/'NativeWindowPublish307Workers/function-00481fd0.txt',artifact/'NativeRangeRaster175/function-0047dac0.txt',artifact/'NativeRecordMatrices222/function-004864e0.txt']
acceptance=dict(status='PASS_SCOPED_NATIVE_WINDOW_PUBLICATION',reports=[fingerprint(p) for p in reports],sources=[fingerprint(p) for p in sources],nativeEvidence=[fingerprint(p) for p in native],protected=prior['protected'],developmentGpuDll=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'],productionFactoryInstalled=False,scope='Recovered direct source38 window publication and native ONE/ZERO override, matrix/crop and full-range Present. Explicit synthetic geometry/capability fallback. Native bootstrap/reset/source-font-clock/save/factory/video/gameplay remain gates.')
(artifact/'NativeWindowPublication308Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 direct native window publication308 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Recovered483390 selects actual backbuffer, clears color/depth, begins shared scene, directly draws current source38 rectangle(0,0,470,474) through481FD0/47DAC0 and ends. Native outer0/mode1/backbuffer overrides blend to ONE/ZERO; prepared selector2 represents that override only, not arbitrary native blend2/3. Current source epoch/geometry and same target/raster/record owner required. Native copied-record4864E0 clears B58C before return: window publication starts from identity/outer/window matrices, never inherits last record/view transform. No invented retained draw record.

Agent test: PASS two fresh host .NET/fresh Unity16,400 assertions/4,096 exact pixels/four independent comparisons each. Full range redirects38, draws, publishes actual backbuffer and Presents; nonopaque alpha copy, scaling/translation, cropped/empty source bounds and nonzero preceding record matrix verified.128 complete warm frames zero allocation/upload/grid; Unity max0.3883ms, scoped synthetic workload only. Full prior physical/font/movie/raw/save/frame suites PASS. Updated backend6,356,992 exact pixels PASS,max8.1101ms. Original/checkpoint/shipping hashes unchanged; development DLL7AA324E7D410E58110A89BE0D064E08D0D41CA901B341DB08DDCEB20FE8B81EC. Evidence:Tools/Artifacts/CombatC3Animated/NativeWindowPublication308Acceptance.json. No native12-phase video or representative gameplay60FPS acceptance claimed.

Next: join recovered native window initialization and actual device/backbuffer parameters, then reached source/divided/font/native-clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Geometry/capability in308 are explicit fixtures, not original settings. Still-bound recreate/reset remains gate. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 direct native window publication308' not in text;text=text.replace('### Current C3 actual backbuffer/Present ownership307','### Historical C3 actual backbuffer/Present ownership307',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
with (root/'Doc/CombatNativeTargetCommands.md').open('a',encoding='utf-8') as stream:stream.write('\n## Direct window publication308 — 2026-10-07\n\n'+section.split('\n\n',2)[2])
with (root/'Doc/ReadableBinReference.md').open('a',encoding='utf-8') as stream:stream.write('\n## Native window publication308 — 2026-10-07\n\nExisting actual20D/20E/20C opcode catalog and Readable_BIN cross-reference retained. Static483390/481FD0/47DAC0/4864E0 establish direct source38 publication, ONE/ZERO window override and cleared copied-record transform; no new opcode coverage claimed. OpenMaidEngine retained-window/sprite implementation remains primer, not native authority. Acceptance:Tools/Artifacts/CombatC3Animated/NativeWindowPublication308Acceptance.json.\n')
print('PASS308 strict reports/native evidence/protected identities, acceptance and eight current docs.')
