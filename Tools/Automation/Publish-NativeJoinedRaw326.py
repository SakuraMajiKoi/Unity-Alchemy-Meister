from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fp(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeJoinedTargets325Acceptance.json').read_text())
for x in prior['protected']:assert fp(root/x['path'])['sha256']==x['sha256']
assert fp(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for n in range(2):
 d=artifact/f'NativeJoinedRaw326Dispatch/repeat-{n}';p=d/'native-joined-raw326.json';r=json.loads(p.read_text())
 assert r['status']=='PASS_JOINED_COLD_RAW_ONLY' and (r['commands'],r['checks'],r['records'],r['words'])==(17482,156905,279,51615)
 assert r['sha256']=='72D41DEB652FCFC5606CE2E74413B36199FC14839FC5BA3397DB9BCA61E22701'
 assert (r['sourceCommands'],r['draws'],r['selectedCount'],r['clearCount'],r['occurrences'])==(7547,345,144,72,294)
 assert r['activeUploadDelta']==r['activeGridDelta']==0 and r['rngUnchanged'];reports.append(fp(p))
 old=artifact/'NativeJoinedTargets325Readback/repeat-0'
 for name in ['native-joined-source-text323.json','native-joined-explicit-target325.json']:assert json.loads((d/name).read_text())==json.loads((old/name).read_text())
 a=json.loads((d/'native-reached-source-history315.json').read_text());b=json.loads((old/'native-reached-source-history315.json').read_text());assert all(a[k]==b[k] for k in ['masks','commands','unknownResourceQueries'])
assert reports[0]['sha256']==reports[1]['sha256']
acceptance=dict(status='PASS_SCOPED_FULL_COLD_RAW_JOIN',reports=reports,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,retainedFailures=[fp(artifact/d/'stderr-0.log') for d in ['NativeJoinedRaw326','NativeJoinedRaw326Counts','NativeJoinedRaw326Census']],sources=[fp(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Automation/Test-NativeJoinedRaw326.ps1']],scope='Full cold raw setter/source/font/text/target chronological join and separate VM dispatch equivalence. No native manager clock/finite aging/startup718/original game query destinations/producer save/factory/video/gameplay acceptance.')
(artifact/'NativeJoinedRaw326Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section="""### Current C3 full cold raw producer join326 — 2026-10-08

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Fresh capture aligns all15,897 pinned300 instruction boundaries, then joins17,482 numeric raw operations chronologically with source/font/text/explicit targets. Earlier299 fixture covered10,563 only: omitted4 resets1F6,3,153 erases1F7,1,483 color203,67 copies21D,230 color202,1,970 active-source215 queries and12 timed-atlas239 commands. Earlier390-record cold result is a narrower fixture, not full saved-prefix record ownership. Full unaged replay leaves279 records/51,615 words, SHA72D41DEB652FCFC5606CE2E74413B36199FC14839FC5BA3397DB9BCA61E22701. Two fresh processes156,905 checks each; complete words equal separate full canonical VM dispatch; exact narrower subset still independently matches pinned299 command packet.

Queries write an isolated synthetic scratch global, not original game destinations. Captured resolved operands establish reached numeric setter scope; this is not complete game control-flow/state reconstruction. Finite start timestamps remain0 because20C manager passes do not run. Source masks/unknown718/7,547 commands,345 text draws,144 selections/72 clears,294 separate allocations and zero active upload/grid/RNG changes remain unchanged325. Initial narrower-count failures retained. No Assets/GPU/shipping changes. Evidence:Tools/Artifacts/CombatC3Animated/NativeJoinedRaw326Acceptance.json.

Next: reconstruct authentic20C manager/queue/configured-view/window/native-clock chronology and lazy finite starts, then startup718/versioned producer/allocation-cursor save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

"""
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig');assert '### Current C3 full cold raw producer join326' not in s;s=s.replace('### Current C3 joined explicit targets325','### Historical C3 joined explicit targets325',1);i=s.index('\n')+1;p.write_text(s[:i]+'\n'+section+s[i:],encoding='utf-8')
print('PASS326 full17482 cold raw/source/font/text/target join; native manager/clock/startup/save/factory/video/gameplay open.')
