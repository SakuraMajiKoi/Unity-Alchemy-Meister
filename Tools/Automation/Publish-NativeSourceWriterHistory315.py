from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeFreshPartial314Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
gpu=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'];assert gpu==prior['developmentGpuDll']
reports=[]
for repeat in range(2):
 path=artifact/f'NativeSourceWriterHistory315/repeat-{repeat}/native-reached-source-history315.json';r=json.loads(path.read_text())
 assert r['status']=='PASS_WRITER_HISTORY_METADATA_GAPS' and (r['checks'],r['knownChannels'],r['commandCount'])==(2901280,2880000,7547)
 assert r['activeUploadDelta']==r['activeGridDelta']==0 and len(r['unknownResourceQueries'])==10
 assert sorted(v['slot'] for v in r['unknownResourceQueries'])==[4,5,6,69,143,152,153,154,155,501]
 assert r['commands']=={'504':294,'505':78,'506':140,'519':3294,'520':157,'523':3334,'534':184,'585':66};reports.append(fingerprint(path))
assert reports[0]['sha256']==reports[1]['sha256']
native=[]
for name in ['NativeSourceIdentity315OwnedHandler','NativeSourceIdentity315ConstructorCaller','NativeSourceIdentity315Allocator','NativeSourceIdentity315ReleaseOwners']:
 manifest=artifact/name/'identity.json';m=json.loads(manifest.read_text());assert m['status']=='PASS_STATIC_EXPORT'
 for item in m['files']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
 native.append(fingerprint(manifest))
acceptance=dict(status='PASS_SCOPED_SOURCE_WRITES_WITH_TEN_METADATA_GAPS',reports=reports,nativeEvidence=native,protected=prior['protected'],developmentGpuDll=gpu,productionFactoryInstalled=False,
 sources=[fingerprint(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Export-NativeTargetBootstrap306.ps1']],
 scope='All witnessed source operations visited; actual writes/known metadata validated, ten initial718 queries intentionally unresolved. No complete native prefix/clock/font/save/factory/video/gameplay acceptance.')
(artifact/'NativeSourceWriterHistory315Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 reached source writer history315 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Same canonical source/loader/creator/writer/target owners now replay every witnessed source operation:294 creates,144 image loads,140 retires,3,334 fills,3,294 copies,157 dimension queries and184 resource queries (7,547 visited). Independent CPU known-channel masks verify every written fill/copy footprint, including partially initialized66/67/68; unknown initial allocation bytes never adopted. Real native32-bit textures prepared once from312/313 recipes and captured owned-device464 capability; replay adds no texture upload or child-grid preparation. Font/text and manager operations are separate and not synthesized.

Agent test: PASS two fresh host processes2,901,280 assertions/2,880,000 exact written channels each, identical reports; no replay upload/grid/RNG mutation. Ten initial718 queries remain unresolved:slots4/5/6/69/143/152/153/154/155/501. Those queries recorded without supplying values or writing VM destinations. Native42B010 reads718 directly; engine48F110 malloc→413E50 and existing constructor exports do not prove a default. AutoFreeTex-dependent release paths identified but activation not inferred. Initial fail-fast replay evidence retained. Thus this closes witnessed writer replay, not complete native source bootstrap/prefix.

Read-only Ghidra launcher now uses workspace-owned APPDATA/JVM user.home and rejects launcher errors; owned exports verify all new native evidence. Protected originals/checkpoints/shipping/GPU unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeSourceWriterHistory315Acceptance.json. No native video/gameplay60FPS acceptance claimed.

Next: explicit native configuration/font startup and initial resource-query ownership, then joined font/native-clock/versioned producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 reached source writer history315' not in text;text=text.replace('### Current C3 native fresh partial destination copy314','### Historical C3 native fresh partial destination copy314',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS315 scoped writer replay and exact ten unresolved queries, native evidence, protected identities, eight current docs.')
