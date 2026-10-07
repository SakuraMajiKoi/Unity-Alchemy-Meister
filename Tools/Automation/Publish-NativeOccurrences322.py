from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeFreshSampling320Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
assert fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for directory in [artifact/'NativeFreshOccurrence322Timing/repeat-0',artifact/'NativeFreshOccurrence322Timing/repeat-1',artifact/'NativeFreshOccurrence322Unity']:
 path=directory/'native-fresh-occurrence322-tests.json';r=json.loads(path.read_text());assert (r['status'],r['occurrences'],r['checks'],r['pixels'])==('PASS',2,1775,442) and r['activeUploadDelta']==r['activeGridDelta']==0;reports.append(fingerprint(path))
 r=json.loads((directory/'native-direct-text-tests.json').read_text());assert r['status']=='PASS' and r['samples']==16384 and r['frameMaxMs']<=16.67
for directory in [artifact/'NativeFreshOccurrence322Timing',artifact/'NativeFreshOccurrence322Unity']:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
for repeat in range(2):
 directory=artifact/f'NativeSourceOccurrences322/repeat-{repeat}'
 path=directory/'native-reached-occurrences322.json';r=json.loads(path.read_text());assert r['status']=='PASS_FRESH_WRITER_HISTORY_METADATA_GAPS'
 assert (r['prepared'],r['consumed'],r['checks'],r['knownChannels'],r['commandCount'],r['unknownQueries'])==(294,294,2901281,2880000,7547,10)
 assert r['activeUploadDelta']==r['activeGridDelta']==0;reports.append(fingerprint(path))
 previous=json.loads((artifact/'NativeSourceWriterHistory315/repeat-0/native-reached-source-history315.json').read_text());current=json.loads((directory/'native-reached-source-history315.json').read_text())
 assert current['masks']==previous['masks'] and current['unknownResourceQueries']==previous['unknownResourceQueries'] and current['commands']==previous['commands']
 path=artifact/f'NativeReachedText321/repeat-{repeat}/native-reached-text-recipes321.json';r=json.loads(path.read_text())
 assert r['status']=='PASS_REACHED_COLD_TEXT_RECIPES_ONLY' and (r['ordinary'],r['numeric'],r['checks'],r['rawQueryProfiles'],r['glyphPackets'],r['bitmapBytes'])==(289,56,690,4,72,8240)
 assert r['inputs']==142371 and r['rng']==2888055511 and r['corpusSha256']=='E461D71D09758827C3BA1578228ED041DB6912E81CFCB5C616BEC9012ABFC317' and r['glyphSha256']=='32F0C5FE03F8267E3249D1F6424AA87DEB110DE81E83E36DDB0A3D66D4AC95A2';reports.append(fingerprint(path))
failed=artifact/'NativeFreshOccurrence322Physical/repeat-1.stderr.log';assert 'all native bytes/rendered cases and warm frame budgets covered' in failed.read_text()
acceptance=dict(status='PASS_SCOPED_EXACT_OCCURRENCES_AND_COLD_TEXT_RECIPES',reports=reports,retainedInitialSuiteFailure=fingerprint(failed),protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,
 sources=[fingerprint(root/p) for p in ['Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Ported Game/Assets/Editor/PreparedNativeSurfaceCopyTests.cs','Ported Game/Assets/Editor/PreparedNativeDirectTextTests.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedTextRecipes.cs','Tools/Automation/Test-NativeSourceOccurrences322.ps1']],scope='All294 witnessed creations consume separate cold allocations. Full writer known masks unchanged; cold345 text recipes complete. Initial suite failed existing final direct-text budget composite check without numeric telemetry; diagnostic code retains future failures, two fresh reruns/Unity strict gates passed. Full startup/718/text/cache/clock/save/factory/video/gameplay remain open.')
(artifact/'NativeOccurrences322Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 fresh native allocation history322 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Native recreations now have explicit one-shot FIFO pools: distinct cold-created physical textures per witnessed creation, exact current geometry/token binding, no reusable fallback on exhaustion. No clear or guessed pixel baseline. All294 ordinary/kind1/kind2 creations consume their own allocation in full7,547-command writer replay; two fresh processes2,901,281 checks/2,880,000 known channels, masks/commands unchanged315, zero active upload/grid. Ten initial718 queries still unresolved. Ordinary fixture proves separate payloads, previous writes cannot contaminate next allocation, retirement/exhaustion guards; .NET/Unity1,775 checks/442 pixels each.

321 cold preparation also passes two fresh captures:345 actual direct draws (289 text/56 numeric),690 pinned hash/metadata checks,4 raw/query profiles,72 glyph packets/8,240 bitmap bytes,2 extents/1 ellipse. Excluded1,021 sprite-digit events carrying stale LastDrawCommand. Unknown original strings/bitmaps remain internal; hash/count-only artifacts. Joined active text/cache/native startup not yet proved.

Full .NET initial second process failed existing final direct-text budget composite check; original failure retained without exact timing telemetry. Added failure-only count/timing journal, strict threshold unchanged. Two fresh full reruns and fresh Unity PASS, direct-text maxima6.4116/1.2189/3.1831ms; complete source/font/movie/raw/save/frame regressions pass. This is scoped synthetic timing, not gameplay60FPS acceptance. Protected originals/checkpoints/shipping/GPU unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeOccurrences322Acceptance.json.

Next: join source/font/direct-text/cache replay using exact occurrence pools; recover native startup/initial718/clock, versioned allocation cursors/producer save/live factory, then corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 fresh native allocation history322' not in text
 text=text.replace('### Current C3 reached font replay and partial texture sampling320','### Historical C3 reached font replay and partial texture sampling320',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS322 exact294 native allocations/full writer masks and321 cold recipes; initial failure retained, fresh strict .NET/Unity suites passed.')
