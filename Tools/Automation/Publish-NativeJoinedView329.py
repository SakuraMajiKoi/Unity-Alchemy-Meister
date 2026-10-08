from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fp(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeHostLoad328Acceptance.json').read_text())
for x in prior['protected']:assert fp(root/x['path'])['sha256']==x['sha256']
assert fp(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for n in range(2):
 d=artifact/f'NativeJoinedView329/repeat-{n}';p=d/'native-joined-view329.json';r=json.loads(p.read_text())
 assert r['status']=='PASS_JOINED_COLD_VIEW_ONLY' and (r['commands'],r['viewCommands'],r['records'],r['unknownQueries'])==(18584,81,295,0)
 assert r['viewSha256']=='46E4DF6F5334CE45E9CED2CFE378555F8CAB3FDDF00F78D13ADB51CBBB5D7F19' and r['rawSha256']=='D45AF5891F3BD8B4A6FAC4B35C4301560A308F43EDD7D48DAD3AC43A6C7E5377'
 assert (r['sourceCommands'],r['draws'],r['occurrences'])==(7547,345,294) and r['activeUploadDelta']==r['activeGridDelta']==0 and r['rngUnchanged'];reports.append(fp(p))
 old=artifact/'NativeHostLoad328/repeat-0'
 for name in ['native-host-load-source328.json','native-joined-explicit-target325.json','native-joined-source-text323.json']:assert json.loads((d/name).read_text())==json.loads((old/name).read_text())
 a=json.loads((d/'native-reached-source-history315.json').read_text());b=json.loads((old/'native-reached-source-history315.json').read_text());assert all(a[k]==b[k] for k in ['masks','commands','unknownResourceQueries'])
assert reports[0]['sha256']==reports[1]['sha256']
acceptance=dict(status='PASS_SCOPED_JOINED_COLD_CONFIGURED_VIEW',reports=reports,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,sources=[fp(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Automation/Test-NativeJoinedView329.ps1']],scope='Native81 configured-view setters/185 words/range join same producer and match separate full VM dispatch. Cold finite channels unaged; actual manager/clock/window/startup/producer save/factory/video/gameplay remain open.')
(artifact/'NativeJoinedView329Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section="""### Current C3 joined native configured view329 — 2026-10-08

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Join all81 configured-view operations (25 setup229/25 scale22A/25 translation22C/6 timed translation22F) into328 chronological producer. Same VM/manager/view owner, real canonical setters, no legacy elapsed state transplant. Full18,584-command raw/digit/view sequence passes two fresh processes. Every embedded view185-word record and signed range equals separate full VM dispatch, SHA46E4DF6F5334CE45E9CED2CFE378555F8CAB3FDDF00F78D13ADB51CBBB5D7F19. Ordinary295-record cold hash remainsD45AF5891F3BD8B4A6FAC4B35C4301560A308F43EDD7D48DAD3AC43A6C7E5377.

Native view/record finite start timestamps remain0; actual20C/222 manager passes and native clocks have not run. All source/resource/physical clear/text proofs unchanged328, zero active upload/grid/RNG change. Explicit host-load entry still an opt-in profile, not proof of old-prefix route. No original text/imagery exposure, Assets/GPU/shipping change or native video/gameplay60FPS acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeJoinedView329Acceptance.json.

Next: inventory supplemental presentation/wait/queue operations omitted from300 before joining actual manager passes and lazy finite starts; then authentic startup/load/native clocks/versioned producer/save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

"""
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig');assert '### Current C3 joined native configured view329' not in s;s=s.replace('### Current C3 explicit native host-load source profile328','### Historical C3 explicit native host-load source profile328',1);i=s.index('\n')+1;p.write_text(s[:i]+'\n'+section+s[i:],encoding='utf-8')
print('PASS329 cold configured-view join; native manager/clock/startup/save/factory/video/gameplay open.')
