from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeFreshGlyph317Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
gpu=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'];assert gpu==prior['developmentGpuDll']
reports=[]
managed=artifact/'NativeFreshSampling320Physical';unity=artifact/'NativeFreshSampling320Unity'
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
 path=directory/'native-fresh-sampling320-tests.json';r=json.loads(path.read_text())
 assert r['status']=='PASS' and (r['renderedComparisons'],r['checks'],r['pixels'])==(96,1179744,294912)
 assert r['activeUploadDelta']==r['activeGridDelta']==0;reports.append(fingerprint(path))
 g=json.loads((directory/'native-fresh-glyph317-tests.json').read_text());assert g['checks']==42722 and g['status']=='PASS'
assert len({r['sha256'] for r in reports})==1
for directory in [managed,unity]:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
for repeat in range(2):
 path=artifact/f'NativeReachedFont319/repeat-{repeat}/native-reached-font319.json';r=json.loads(path.read_text());assert r['status']=='PASS_EXPLICIT_ROOT_FONT_REPLAY_ONLY' and len(r['profiles'])==2
 for p in r['profiles']:assert (p['commands'],p['nodes'],p['rebuilds'],p['checks'],p['activeGdiCalls'],p['finalSize'],p['finalWeight'])==(1049,1050,1049,22030,0,16,0)
 reports.append(fingerprint(path))
assert reports[3]['sha256']==reports[4]['sha256']
acceptance=dict(status='PASS_SCOPED_FRESH_NATIVE_SAMPLING_AND_EXPLICIT_FONT_REPLAY',reports=reports,protected=prior['protected'],developmentGpuDll=gpu,backendAcceptance=prior['backendAcceptance'],productionFactoryInstalled=False,
 sources=[fingerprint(root/p) for p in ['Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Editor/PreparedNativeSurfaceCopyTests.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedFontPreparation.cs','Tools/Automation/Test-NativeReachedFont319.ps1']],scope='Native sprite sampling accepts actual current partially written allocations; full reads/save knownness still gated. Font replay uses two explicit fixture roots. Full native startup/text/pixel/cache/clock/save/factory/video/gameplay remain open.')
(artifact/'NativeFreshSampling320Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 reached font replay and partial texture sampling320 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

319 compiles all1,049 witnessed font callbacks into sealed graphs, then replays same VM/source/shared reference ownership with zero active GDI. Two explicit Gothic/Mincho fixture roots preserve differing exact family histories (3 versus5); roots/catalog filters/scales/zero face tail are explicit fixtures, not complete native startup adoption. Each profile22,030 checks, final16/weight0, family/history/epoch/RNG preserved.

Reached text/gauge textures remain partially written. Native sprite sampling has no whole-content initialization predicate; removed that extra RenderSpriteVertices guard while retaining exact source/target token ownership and held-write rejection. Actual allocation bytes are sampled without clear/seed or content-version/knownness changes; full read/save guards remain explicit. Agent test PASS two fresh .NET/fresh Unity96 before-/after-glyph complete range comparisons,1,179,744 assertions/294,912 pixels each, against separately uploaded CPU expected bytes seeded from inactive actual allocation snapshots. Existing317 glyph counts unchanged; full source/font/movie/raw/save/frame suites PASS. No preparation during actual draws. GPU unchanged313; pinned backend reused. Protected originals/checkpoints/shipping unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeFreshSampling320Acceptance.json. No native video/gameplay60FPS acceptance claimed.

Next: bind actual reached direct text/glyph/cache recipes and private source history in same producer; native startup/initial718/clock/versioned producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS remain. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 reached font replay and partial texture sampling320' not in text
 text=text.replace('### Current C3 native startup numeric configuration318','### Historical C3 native startup numeric configuration318',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS320 fresh .NET/Unity full rendered sampling and explicit319 font replay; strict protected identities.')
