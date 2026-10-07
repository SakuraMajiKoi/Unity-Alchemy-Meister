from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeReachedCache313Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
gpu=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'];assert gpu==prior['developmentGpuDll']
managed=artifact/'NativeFreshPartial314Physical';unity=artifact/'NativeFreshPartial314Unity';reports=[]
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
 path=directory/'native-fresh-partial-copy314-tests.json';r=json.loads(path.read_text());assert r['status']=='PASS' and (r['cases'],r['checks'],r['pixels'])==(16,14195,3536) and r['activeUploadDelta']==r['activeGridDelta']==0;reports.append(fingerprint(path))
for directory in [managed,unity]:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
acceptance=dict(status='PASS_SCOPED_NATIVE_UNDEFINED_DESTINATION_COPY',reports=reports,protected=prior['protected'],developmentGpuDll=gpu,backendAcceptance=prior['backend'],productionFactoryInstalled=False,
 sources=[fingerprint(root/p) for p in ['Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Editor/PreparedNativeSurfaceCopyTests.cs','Tools/Automation/Test-NativeFreshPartial314.ps1']],scope='Native ordinary copy writes clipped bytes without requiring untouched destination contents. No initial pixels invented; complete read/glyph/movie restrictions remain. Full source/font/clock bootstrap/save/factory/video/gameplay open.')
(artifact/'NativeFreshPartial314Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 native fresh partial destination copy314 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Reached history creates gauge textures66/67/68 then fills/copies small fragments, without full initial fill. Existing207 copier incorrectly required a fully defined destination even though native4975D8 writes only clipped rectangle and leaves all outside bytes untouched. Removed that destination precondition; source read still requires defined input, successful copy publishes one content version, and only complete copy marks full destination defined. Diagnostic inactive allocation snapshots verify preservation without declaring unknown initial bytes initialized or saving them. No implicit clear or manufactured blank pixels.

Agent test: PASS two fresh host .NET/fresh Unity16 actual1F9/1F8/207 cases,14,195 assertions/3,536 pixels each. Partial writes match input RGBA and preserve every untouched allocation byte; ordinary full read rejects until complete copy; immutable input/RNG unchanged and no active upload/grid preparation. Existing full source-copy/render/bootstrap/font/movie/raw/save/frame regressions PASS. GPU unchanged from313; pinned6,356,992-pixel backend regression reused. Protected originals/checkpoints/shipping unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeFreshPartial314Acceptance.json.

Next: complete reached source history, recover initial queried718 metadata ownership, then joined font/clock/save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Prototype source replay correctly rejects first unowned718 query at slot5/SC0000:8400C; no legacy default adopted. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
assert 540684==0x8400c
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 native fresh partial destination copy314' not in text;text=text.replace('### Current C3 reached physical image cache313','### Historical C3 reached physical image cache313',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS314 scoped partial copy, strict physical/Unity evidence, protected identities, acceptance and eight current docs.')
