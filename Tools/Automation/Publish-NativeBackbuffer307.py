from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
managed=artifact/'NativeBackbuffer307StrictFinal';unity=artifact/'NativeBackbuffer307Unity';reports=[]
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
    path=directory/'prepared-native-backbuffer307-tests.json';report=json.loads(path.read_text());assert report['status']=='PASS' and report['checks']==10267 and report['pixels']==4096 and report['presents']==2;reports.append(path)
for directory in [managed,unity,artifact/'NativeBackbuffer307Backend']:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
backend=artifact/'NativeBackbuffer307Backend/prepared-target-raster.json';assert json.loads(backend.read_text())['pixels']==6356992;reports.append(backend)
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeTargetBootstrap306Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
sources=[root/p for p in ['Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeRenderTargets.cs','Ported Game/Assets/Scripts/Sys4NativeDevicePresent.cs','Ported Game/Assets/Editor/PreparedNativeBackbufferTests.cs','Tools/Automation/Test-NativeBackbuffer307.ps1']]
native=[p for folder in ['NativeWindowPublish307Evidence','NativeWindowPublish307Workers'] for p in sorted((artifact/folder).glob('function-*.txt'))]
acceptance=dict(status='PASS_SCOPED_NATIVE_BACKBUFFER_PRESENT',reports=[fingerprint(p) for p in reports],sources=[fingerprint(p) for p in sources],nativeEvidence=[fingerprint(p) for p in native],protected=prior['protected'],developmentGpuDll=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'],productionFactoryInstalled=False,scope='Actual owned backbuffer COM surface and canonical20D/20E/full20C/Present, before-discard pixels and native scene/lost-device retry contract. Synthetic outer1 fixture; native window38 direct draw/blend/matrix/geometry, reset/bootstrap/save/factory/video/gameplay remain gates.')
(artifact/'NativeBackbuffer307Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 actual backbuffer/Present ownership307 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Prepared backbuffer now retains actual GetBackBuffer0 COM surface/description/readback; it is not a source texture or replacement render target. Native selection re-queries current device backbuffer and rejects changed surface identity before binding. Canonical target owner reports-1 only while actual surface remains selected; alias targets still validate current source epoch. Actual20D unsigned backbuffer operands, mode1 actual20E window38 clear/restore/backbuffer clear and full20C render/Present share this owner. Texture sampling/replacement of backbuffer rejects before destination/selection mutation. Diagnostic pixels captured before discard Present.

Native478160/477A00 recovered: active458==1 or ended460==0 skips physical Present; only literal S_OK succeeds. Non-device-lost results use explicit failure callback, including positive nonzero HRESULT. Device-lost88760868 calls recovered reset owner, nonzero reset result aborts; zero retries at most10 times. Ended460 retained after success. Actual device-reset implementation remains unsupported and throws if reached; no guessed recovery or silent retry policy.

Agent test: PASS two fresh host .NET/fresh Unity10,267 checks/4,096 window-clear/before-discard pixels and2 actual Presents each. Native scene guards, success/positive failure/lost retry order/10-attempt bound/reset abort and unchanged RNG/legacy publication tested. Existing306 profiles/305 canonical queue/304 target routing/302-303 source epochs plus full font/movie/raw/save/frame suites PASS. Updated backend6,356,992 exact pixels PASS,max8.2812ms. Original/checkpoint/shipping hashes unchanged; development DLL977D78CF181AA2D430828A6CEE7BFED34545AC63718A2F6A75B9731516880A7A. Evidence:Tools/Artifacts/CombatC3Animated/NativeBackbuffer307Acceptance.json. No production native video/gameplay60FPS acceptance claimed.

Next: recovered483390 direct source38 window publication, native window ONE/ZERO override and matrix/geometry ownership, then complete source/divided/font/native-clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current physical backbuffer belongs to explicit owned diagnostic context; original geometry not inferred from it. Still-bound recreate/reset remains gate. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 actual backbuffer/Present ownership307' not in text;text=text.replace('### Current C3 native scratch/window/device profile306','### Historical C3 native scratch/window/device profile306',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
with (root/'Doc/CombatNativeTargetCommands.md').open('a',encoding='utf-8') as stream:stream.write('\n## Backbuffer/Present ownership307 — 2026-10-07\n\n'+section.split('\n\n',2)[2])
print('PASS307 strict reports/native evidence/protected identities, acceptance and eight current docs.')
