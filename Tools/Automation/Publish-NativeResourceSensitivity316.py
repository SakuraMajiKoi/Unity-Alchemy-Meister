from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeSourceWriterHistory315Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
assert fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for repeat in range(2):
 path=artifact/f'NativeInitialResourceSensitivity316/repeat-{repeat}/native-initial-resource-sensitivity316.json';r=json.loads(path.read_text());assert r['status']=='PASS_SELECTED_HINT_SENSITIVITY' and r['invariant'] and len(r['profiles'])==6
 assert [v['hint'] for v in r['profiles']]==[None,0,-1,-2147483648,2147483647,42]
 for p in r['profiles']:
  assert p['writes']==7206 and p['inputs']==142371 and p['rng']==2888055511
  assert p['unknownQueries']==[5,6,4,501,143,152,153,154,155,69]
  assert p['sourceHash']=='0ADE2FC20656704DFC80337441386C83E1BCEBDE27E416E50C9110689CB4BC47'
  assert p['stateHash']=='373767F71D84E8531A92A42D48D274BEA20AA6CAF566DBAEC30F3868DE1B95B1'
 reports.append(fingerprint(path))
assert reports[0]['sha256']==reports[1]['sha256']
acceptance=dict(status='PASS_SELECTED_COLD_HINT_SENSITIVITY_ONLY',reports=reports,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,
 sources=[fingerprint(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeInitialResourceSensitivity.cs','Tools/Probes/CombatBoundaryProbe/Program.cs']],
 scope='Twelve fresh reconstructed saved-prefix profiles show selected cache-miss hints leave source-write stream and final globals/source/font/RNG/input state unchanged. Does not recover native initial718 words or prove arbitrary/colliding values; no production hint policy installed.')
(artifact/'NativeInitialResourceSensitivity316Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 initial resource hint sensitivity316 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Two fresh processes each replay six reconstructed saved-prefix profiles: existing baseline and substituted0/−1/INT_MIN/INT_MAX/42 only at ten initially unowned216 queries. All profiles produce identical7,206 source-write commands and final global integer/float/string/source/font hashes,142371 inputs/RNG2888055511. Internal string processing remains hash-only; no media shown. This proves selected cache-miss hints have no observed effect at this boundary, not native initial values or arbitrary/colliding-hint behavior. Native718 stays unknown; no production fallback installed.

Agent test: PASS twelve reconstructed profiles, exact source hash0ADE2FC20656704DFC80337441386C83E1BCEBDE27E416E50C9110689CB4BC47/state hash373767F71D84E8531A92A42D48D274BEA20AA6CAF566DBAEC30F3868DE1B95B1. Protected originals/checkpoints/shipping/GPU unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeInitialResourceSensitivity316Acceptance.json. Readable SC0000/READICON/DRAWCH/DRAWCHP show these queries feed resource equality cache guards; effective/native authorities still required for startup ownership. No native video/gameplay60FPS acceptance claimed.

Next: explicit native configuration/font startup and initial resource-query ownership, then joined font/native-clock/versioned producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 initial resource hint sensitivity316' not in text;text=text.replace('### Current C3 reached source writer history315','### Historical C3 reached source writer history315',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS316 twelve selected-hint profiles, strict hashes, protected identities, acceptance and eight current docs; native718 ownership remains open.')
