from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fp(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeJoinedDigits327Acceptance.json').read_text())
for x in prior['protected']:assert fp(root/x['path'])['sha256']==x['sha256']
assert fp(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
handler=artifact/'NativeStartup328HostLoad/function-0040faa0.txt';s=handler.read_text(encoding='utf-8-sig')
for line in ['0040fafa  TEST AL,0x2','0040fb14  TEST AL,0x2','0040fb27  CALL 0x0047b6b0','0040fb2d  CMP EDI,0x3e8']:assert line in s
assert 's_set_CreateObject_00574fc4' in s and 's_set_AutoFreeTex_00575e80' in s
reports=[]
for n in range(2):
 d=artifact/f'NativeHostLoad328/repeat-{n}';p=d/'native-host-load-source328.json';r=json.loads(p.read_text())
 assert r['status']=='PASS_EXPLICIT_HOST_LOAD_SOURCE_PROFILE' and (r['released'],r['queries'],r['unknownQueries'],r['sourceCommands'],r['occurrences'],r['draws'])==(1000,184,0,7547,294,345)
 assert r['activeUploadDelta']==r['activeGridDelta']==0 and r['rngUnchanged'];reports.append(fp(p))
 old=artifact/'NativeJoinedDigits327Compatible/repeat-0';a=json.loads((d/'native-reached-source-history315.json').read_text());b=json.loads((old/'native-reached-source-history315.json').read_text());assert all(a[k]==b[k] for k in ['masks','commands']) and not a['unknownResourceQueries']
 for name in ['native-joined-raw327.json','native-joined-explicit-target325.json']:assert json.loads((d/name).read_text())==json.loads((old/name).read_text())
 a=json.loads((d/'native-joined-source-text323.json').read_text());b=json.loads((old/'native-joined-source-text323.json').read_text());a.pop('unknownQueries');b.pop('unknownQueries');assert a==b
assert reports[0]['sha256']==reports[1]['sha256']
acceptance=dict(status='PASS_SCOPED_EXPLICIT_NATIVE_HOST_LOAD_PROFILE',reports=reports,nativeHandler=fp(handler),protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,sources=[fp(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Automation/Test-NativeHostLoad328.ps1']],scope='Opt-in native0040FAA0 load source release under real compiled flags, all184 queries known. Does not infer old-prefix route or general boot heap metadata. Full font/startup/manager-clock/producer save/factory/video/gameplay remain open.')
(artifact/'NativeHostLoad328Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section="""### Current C3 explicit native host-load source profile328 — 2026-10-08

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Native0040FAA0 load entry first checks compiledCreateObject bit2 and AutoFreeTex bit2, then calls47B6B0 for slots0..999. Compiled2/3 enables actual release sequence. Opt-in research host-load profile executes these canonical releases before reconstruction: every initial718 becomes known-1 through real release ownership, no heap default or opcode9 injected. Two fresh joined replays pass all184 resource queries with zero unknown metadata;7,547 source commands/294 allocations/345 text draws/18,503 cold raw-digit commands/295 records/144 targets/72 clears unchanged. Written-channel masks/raw hashes/text allocation comparisons and zero active upload/grid/RNG changes preserved.

This establishes explicit load-boundary semantics, not evidence that old v4 reconstructed prefix executed native load/reset. General fresh boot leaves718 unknown. Font root/profile remains fixture; manager clock/aging, whole load callbacks/movie/device ownership, producer save/live factory/video/gameplay still open. Static wrong-address0044FAA0 export retained as research-only unrelated renderer; correct full address0040FAA0 pinned and asserted. No original execution, installed save access, Assets/GPU/shipping change. Evidence:Tools/Artifacts/CombatC3Animated/NativeHostLoad328Acceptance.json.

Next: join native configured-view commands with same producer and authentic manager-clock chronology, then complete load/startup/versioned producer/save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

"""
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig');assert '### Current C3 explicit native host-load source profile328' not in s;s=s.replace('### Current C3 joined native sprite digits327','### Historical C3 joined native sprite digits327',1);i=s.index('\n')+1;p.write_text(s[:i]+'\n'+section+s[i:],encoding='utf-8')
print('PASS328 explicit native host-load source cleanup; all184 queries known; full startup/clock/save/factory/video/gameplay open.')
