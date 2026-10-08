from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fp(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeJoinedRaw326Acceptance.json').read_text())
for x in prior['protected']:assert fp(root/x['path'])['sha256']==x['sha256']
assert fp(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for n in range(2):
 d=artifact/f'NativeJoinedDigits327Compatible/repeat-{n}';p=d/'native-joined-raw327.json';r=json.loads(p.read_text())
 assert r['status']=='PASS_JOINED_COLD_RAW_ONLY' and (r['commands'],r['checks'],r['records'],r['words'])==(18503,158963,295,54575)
 assert r['sha256']=='D45AF5891F3BD8B4A6FAC4B35C4301560A308F43EDD7D48DAD3AC43A6C7E5377'
 assert (r['sourceCommands'],r['draws'],r['selectedCount'],r['clearCount'],r['occurrences'])==(7547,345,144,72,294)
 assert r['activeUploadDelta']==r['activeGridDelta']==0 and r['rngUnchanged'];reports.append(fp(p))
 old=artifact/'NativeJoinedTargets325Readback/repeat-0'
 for name in ['native-joined-source-text323.json','native-joined-explicit-target325.json']:assert json.loads((d/name).read_text())==json.loads((old/name).read_text())
 a=json.loads((d/'native-reached-source-history315.json').read_text());b=json.loads((old/'native-reached-source-history315.json').read_text());assert all(a[k]==b[k] for k in ['masks','commands','unknownResourceQueries'])
assert reports[0]['sha256']==reports[1]['sha256']
acceptance=dict(status='PASS_SCOPED_FULL_COLD_RAW_JOIN',reports=reports,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,retainedFailures=prior['retainedFailures'],sources=[fp(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Automation/Test-NativeJoinedDigits327.ps1']],scope='Full cold raw setter/source/font/text/target chronological join and separate VM dispatch equivalence. No native manager clock/finite aging/startup718/original game query destinations/producer save/factory/video/gameplay acceptance.')
(artifact/'NativeJoinedDigits327Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section="""### Current C3 joined native sprite digits327 — 2026-10-08

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Add all1,021 witnessed sprite-digit operations (4482DA configuration/57323B draws) to326 chronological source/font/text/target/raw replay. Native digit producer erases ranges and creates authored glyph-atlas records; never treats stale LastDrawCommand as another direct text draw. Full18,503-command cold registry now295 records/54,575 words, SHAD45AF5891F3BD8B4A6FAC4B35C4301560A308F43EDD7D48DAD3AC43A6C7E5377. Two fresh processes158,963 checks each, complete raw words equal separate full canonical VM dispatch. Historical326 remains reproducible as its narrower17,482-command mode. Earlier279/390 counts are explicit narrower scopes, not current complete cold digit ownership.

Source masks/unknown718/7,547 commands,345 direct text draws,144 selections/72 clears,294 separate allocations and zero active upload/grid/RNG changes remain unchanged325. Native finite start timestamps remain0; full20C manager/clock/view/window aging does not run. Active-source queries still use isolated scratch global instead of original game destinations. No original text/imagery exposure, Assets/GPU/shipping change or native video/gameplay60FPS acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeJoinedDigits327Acceptance.json.

Next: recover omitted native host load/startup boundaries and authentic manager-clock/view/window chronology, then versioned producer/save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

"""
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig');assert '### Current C3 joined native sprite digits327' not in s;s=s.replace('### Current C3 full cold raw producer join326','### Historical C3 full cold raw producer join326',1);i=s.index('\n')+1;p.write_text(s[:i]+'\n'+section+s[i:],encoding='utf-8')
print('PASS327 full18503 cold digit/raw/source/font/text/target join; native manager/clock/startup/save/factory/video/gameplay open.')
