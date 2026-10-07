from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeFreshPartial314Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
gpu=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'];assert gpu==prior['developmentGpuDll']
reports=[]
managed=artifact/'NativeFreshGlyph317Physical';unity=artifact/'NativeFreshGlyph317Unity'
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
 path=directory/'native-fresh-glyph317-tests.json';r=json.loads(path.read_text())
 assert r['status']=='PASS' and (r['cases'],r['formats'],r['checks'],r['pixels'])==(48,3,42722,10608)
 assert r['activeUploadDelta']==r['activeGridDelta']==0;reports.append(fingerprint(path))
assert len({r['sha256'] for r in reports})==1
for directory in [managed,unity]:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
assert json.loads((unity/'unity-type0-queue-host.json').read_text())['status']=='PASS'
acceptance=dict(status='PASS_SCOPED_NATIVE_UNDEFINED_DESTINATION_GLYPHS',reports=reports,protected=prior['protected'],developmentGpuDll=gpu,backendAcceptance=prior['backendAcceptance'],productionFactoryInstalled=False,
 sources=[fingerprint(root/p) for p in ['Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Editor/PreparedNativeSurfaceCopyTests.cs','Tools/Automation/Test-NativeFreshGlyph317.ps1']],scope='Native glyph kernels operate on existing allocation bytes in clipped footprint. No initial pixels fabricated or declared fully defined; startup/font/history/clock/save/factory/video/gameplay remain open.')
(artifact/'NativeFreshGlyph317Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 native fresh glyph destination317 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Reached direct-text sources71/42/140 are created without a witnessed whole-surface fill. Glyph writer incorrectly required fully defined destination despite native blend reading actual allocation bytes only within clipped footprint. Removed that precondition; private current ownership/B610 locking and exact native mono/gray4/gray8 kernels remain. Partial glyphs publish one content version at unlock, preserve outside bytes and leave PixelsDefined false; full-content reads remain gated. No clear, seed or guessed initial pixels.

Agent test: PASS two fresh host .NET/fresh Unity48 actual1F8/B610 cases,42,722 assertions/10,608 pixels each. Independent accepted CPU kernel verifies overlap/clipping/RGBA/alpha and untouched allocation bytes across all three formats; no active upload/grid preparation, RNG unchanged, stale ownership rejected. Complete source/font/movie/raw/save/frame suites PASS. GPU unchanged313; pinned6,356,992-pixel backend regression reused. Protected originals/checkpoints/shipping unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeFreshGlyph317Acceptance.json. No native video/gameplay60FPS acceptance claimed.

Next: native configuration/font startup and reached font/text history, initial718 ownership, native-clock/versioned producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 native fresh glyph destination317' not in text
 text=text.replace('### Current C3 initial resource hint sensitivity316','### Historical C3 initial resource hint sensitivity316',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS317 strict physical/Unity evidence, protected identities, acceptance and eight current docs; full presentation integration remains open.')
