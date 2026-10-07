from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
managed=artifact/'NativeTargetBootstrap306Physical';unity=artifact/'NativeTargetBootstrap306Unity';reports=[]
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
    path=directory/'prepared-native-target-bootstrap306-tests.json';report=json.loads(path.read_text())
    assert report['status']=='PASS' and report['checks']==87762 and report['pixels']==21888 and report['profiles']==9
    reports.append(path)
for directory in [managed,unity,artifact/'NativeTargetBootstrap306Backend']:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
backend=artifact/'NativeTargetBootstrap306Backend/prepared-target-raster.json';assert json.loads(backend.read_text())['pixels']==6356992;reports.append(backend)
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeCanonicalQueue305Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
sources=[root/p for p in ['Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Scripts/Sys4NativeTargetBootstrap.cs','Ported Game/Assets/Editor/PreparedNativeTargetBootstrapTests.cs','Tools/Automation/Test-NativeTargetBootstrap306.ps1','Tools/Automation/Export-NativeTargetBootstrap306.ps1']]
native=artifact/'NativeTargetBootstrap306RelativePaths';assert json.loads((native/'identity.json').read_text())['status']=='PASS_STATIC_EXPORT'
acceptance=dict(status='PASS_SCOPED_NATIVE_TARGET_BOOTSTRAP_PROFILE',reports=[fingerprint(p) for p in reports],sources=[fingerprint(p) for p in sources],nativeEvidence=[fingerprint(p) for p in sorted(native.glob('function-*.txt'))],protected=prior['protected'],developmentGpuDll=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'],productionFactoryInstalled=False,scope='481D70/481C60 native shader selection/scratch/window kind and dimensions;477C20 exact owned capability query. Prepared physical profiles only; native full context startup/backbuffer/window publication/reset/save/factory/video/gameplay remain gates.',failuresRetained=['Static exporter originally passed absolute workspace argument paths through Windows batch; relative argv fixed quoting.','Initial relative-path edit had extra foreach parenthesis; corrected before execution.'])
(artifact/'NativeTargetBootstrap306Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 native scratch/window/device profile306 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Static481D70/481C60 prove scratch36/37 use logical device44C/450 dimensions and kind2 below shader level2, kind1 at level2. Mode1 creates window38 from independent470/474 dimensions, kind2, selects/clears it then selects backbuffer. Requested shader0..2 overrides caps; other signed requests select native unsigned PixelShaderVersion thresholdsFFFF0100/FFFF0200. Native477C20 computes464 by CheckDeviceFormat(adapter0,device454,adapterFormat41C,usage0,TEXTURE3,X8R8G8B8=22), accepting all nonnegative HRESULTs. Existing default kind/capability guesses are forbidden.

Owned setup API now captures actual device shader/type and exact supplied adapter-format capability result; no active-frame device query permitted. Display-format query is explicit owned-device fact, not inferred original configuration. Native bootstrap value plan retains requested policy and separate logical/window geometry. Nine physical scratch/window profiles follow this captured capability and clear sampling alpha correctly. This does not install full native initialization or window/backbuffer publication.

Agent test: PASS two fresh host .NET/fresh Unity87,762 assertions/21,888 clear pixels each; shader threshold/override/mode/geometry/SETNS boundaries, repeat actual query and active-frame rejection. Existing canonical queue18 frames/147,456 pixels/128 zero-allocation warm frames plus full302/303/304/font/movie/raw/save/frame suites PASS. Updated backend6,356,992 exact pixels PASS,max8.2397ms. Original/checkpoint/shipping hashes unchanged; development DLL111EA5389EFD03E66C9434687C85008560A9DE099BB2DDD1C1942B2EC9DD6219. Evidence:Tools/Artifacts/CombatC3Animated/NativeTargetBootstrap306Acceptance.json. No representative gameplay60FPS or native video acceptance claimed.

Next: actual backbuffer/window38 selected-target ownership and recovered483390 publication/477A00 Present, then complete native source/divided/font/clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Still-bound recreation/reset remains separate gate. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 native scratch/window/device profile306' not in text
    text=text.replace('### Current C3 canonical queue/full-frame ownership305','### Historical C3 canonical queue/full-frame ownership305',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
with (root/'Doc/CombatNativeTargetCommands.md').open('a',encoding='utf-8') as stream:stream.write('\n## Native scratch/window initialization306 — 2026-10-07\n\n'+section.split('\n\n',2)[2])
with (root/'Doc/ReadableBinReference.md').open('a',encoding='utf-8') as stream:stream.write('\n## Native context target bootstrap306 — 2026-10-07\n\nReadable Docs numeric20D/20E catalog and OpenMaid engine-re retained lifecycle/create-surface/type0 sections reviewed. Kamidori481D70/481C60 and477C20 determine internal36/37/38 bootstrap; these are native startup helpers, not invented script opcodes. Shader-version selection, kind2 capability usage0 and independent window/logical geometry recovered from exact native instructions. OpenMaid revisions remain primer only. No opcode coverage increment. Evidence:NativeTargetBootstrap306Acceptance.json.\n')
print('PASS306 strict reports/native evidence/protected identities, acceptance and eight current docs.')
