from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeSourcePreparation312Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
reports=[]
for repeat in range(2):
 path=artifact/f'NativeReachedCache313Physical/repeat-{repeat}/native-reached-source-physical313.json';r=json.loads(path.read_text())
 assert r['status']=='PASS_SCOPED_PHYSICAL_RECIPES' and (r['checks'],r['pixels'],r['variants'],r['children'],r['loads'])==(72805758,18201324,51,171,51)
 assert r['activeUploadDelta']==r['activeGridDelta']==0 and r['recipeSha256']==prior['reports'][0]['sha256'];reports.append(fingerprint(path))
assert reports[0]['sha256']==reports[1]['sha256']
backend=artifact/'NativeReachedCache313Backend';unity=artifact/'NativeReachedCache313Unity'
b=json.loads((backend/'prepared-target-raster.json').read_text());assert b['status']=='PASS' and b['pixels']==6356992 and b['repeats']==2
gpu=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']
bi=json.loads((backend/'identity.json').read_text());assert bi['status']=='PASS' and bi['librarySha256']==gpu
ui=json.loads((unity/'identity.json').read_text());assert ui['status']=='PASS'
assert next(v['sha256'] for v in ui['sources'] if v['path']=='Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')==gpu
assert gpu=='FE118FC54F0955F3323FACDE4DC6FF27A7DD753F8D85C9BA5090737BFFC76D27'
acceptance=dict(status='PASS_SCOPED_REACHED_PHYSICAL_IMAGE_CACHE',reports=reports,backend=fingerprint(backend/'identity.json'),unity=fingerprint(unity/'identity.json'),protected=prior['protected'],developmentGpuDll=gpu,productionFactoryInstalled=False,
 sources=[fingerprint(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeReachedSourcePhysicalPreparation.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Native/TargetRaster/sys4_target_raster.cpp','Tools/Automation/Test-NativeReachedCache313.ps1']],
 scope='All51 witnessed logical32-bit image/key/mode payloads physically verified; canonical slot900 load/replacement fixture. No full private/font/clock replay/save/factory/native video/gameplay acceptance.')
(artifact/'NativeReachedCache313Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 reached physical image cache313 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

All51 witnessed image/key/mode recipes now pass real owned D3D9 upload and internal logical RGBA readback:18,201,324 pixels,171 children (40 ordinary plus131 divided). Existing preparer receives explicit32-bit profile and witnessed128 division; unsupported device padding still rejects. Diagnostic source readback now validates full retained child grid before read-only locks and gathers row-major logical pixels; draw path unchanged. Canonical loader fixture binds/replaces51 variants in owned slot900, verifies metrics/kind/resource718/key71C/created728/current payload and retired epochs, then rejects retired access. Native load has zero additional texture upload or child-grid preparation.

Agent test: PASS two fresh host processes72,805,758 checks/18,201,324 exact pixels each; identical reports. Complete backend6,356,992-pixel rendering regression PASS,max9.274ms; fresh Unity full physical/source/font/movie/raw/save/frame suites PASS. No original image/text/audio viewed. Protected originals/checkpoints/shipping unchanged; development DLLFE118FC54F0955F3323FACDE4DC6FF27A7DD753F8D85C9BA5090737BFFC76D27. Evidence:Tools/Artifacts/CombatC3Animated/NativeReachedCache313Acceptance.json. Setup/readback work is not representative gameplay60FPS acceptance.

Next: replay reached private source and font history in same canonical producer; native-clock/versioned save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS remain. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 reached physical image cache313' not in text;text=text.replace('### Current C3 reached image recipes/division312','### Historical C3 reached image recipes/division312',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS313 strict physical/cache/backend/Unity evidence, protected identities, acceptance and eight current docs.')
