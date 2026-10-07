from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated';managed=artifact/'NativeScratchBootstrap310Physical';unity=artifact/'NativeScratchBootstrap310Unity';reports=[]
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
    for level in range(3):
        path=directory/f'prepared-native-scratch-bootstrap310-level{level}-tests.json';r=json.loads(path.read_text());assert r['status']=='PASS' and r['checks']==9437210 and r['pixels']==2359296 and r['comparisons']==4 and r['warmFrames']==128 and r['frameMaxMs']<=16.67 and all(r[k]==0 for k in ['allocationBytes','activeUploadDelta','activeGridDelta']);reports.append(path)
for directory in [managed,unity]:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeDeviceParameters309Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
gpu=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'];assert gpu==prior['developmentGpuDll']
sources=[root/p for p in ['Ported Game/Assets/Scripts/Sys4PreparedNativeScratchBootstrap.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Ported Game/Assets/Editor/PreparedWindowPublicationTests.cs','Ported Game/Assets/Editor/PreparedNativeDeviceParametersTests.cs','Tools/Automation/Test-NativeScratchBootstrap310.ps1']]
native=[p for p in sorted((artifact/'NativeStartupOwnership310Evidence').glob('function-*.txt'))]
acceptance=dict(status='PASS_SCOPED_CANONICAL_NATIVE_SCRATCH_BOOTSTRAP',reports=[fingerprint(p) for p in reports],sources=[fingerprint(p) for p in sources],nativeEvidence=[fingerprint(p) for p in native],protected=prior['protected'],developmentGpuDll=gpu,productionFactoryInstalled=False,backendAcceptance=fingerprint(artifact/'NativeDeviceParameters309Acceptance.json'),scope='Resource branch481D70 through same canonical source/creator/target owner, three shader levels and full-size window publication. Native sprite/material/light/full startup, source-font-clock history/save/factory/video/gameplay remain gates. Unchanged GPU uses309 regression.')
(artifact/'NativeScratchBootstrap310Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 shared native scratch/window bootstrap310 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Native481D70 resource branch now shares exact source table, copied-record host, physical raster, target owner and creator. Cold preparation requires absent36/37/38 and rejects foreign owners. Initialization creates36 then37 with native shader-derived kind/logical dimensions, publishes B6C8/B6CC1, optionally creates38 with window dimensions/kind2, selects/clears38/restores actual backbuffer, then publishes B6D0=1. Canonical created/resource metadata and retained source epochs follow existing creator. Scratch textures remain undefined; only window38 gains defined clear contents. Cold stage cannot overwrite retained epochs. Sprite/material/light and reset remain separate owners; resource branch is not full startup acceptance.

Agent test: PASS two fresh host .NET/fresh Unity across all three shader levels,9,437,210 assertions/2,359,296 exact full-size publication pixels per level/run. Kind/geometry/created728/resource718/startup flags, undefined scratch versus cleared window, selected backbuffer and repeated cold-stage rejection verified.128 complete warm publications per level zero allocation/upload/grid and within16.67ms; explicit scoped workload. Existing309/308/307/306/305/304/full font/movie/raw/save/frame suites PASS. GPU unchanged from309; accepted6,356,992-pixel backend regression reused by pinned hash. Protected hashes unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeScratchBootstrap310Acceptance.json. No native video or representative gameplay60FPS acceptance claimed.

Next: reached private source/divided/font/native-clock history, versioned producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Static reset77890/lost-owner4789B0/restored-owner4832B0 recovered for later device lifecycle; reset stays unsupported, no guessed success. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 shared native scratch/window bootstrap310' not in text;text=text.replace('### Current C3 native device parameters/full-size publication309','### Historical C3 native device parameters/full-size publication309',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
with (root/'Doc/CombatNativeTargetCommands.md').open('a',encoding='utf-8') as stream:stream.write('\n## Shared native scratch/window resource branch310 — 2026-10-07\n\n'+section.split('\n\n',2)[2])
print('PASS310 three-level shared bootstrap reports/native evidence/protected identities, acceptance and eight current docs.')
