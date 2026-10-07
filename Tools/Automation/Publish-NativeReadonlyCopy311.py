from pathlib import Path
import hashlib,json,collections
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated';managed=artifact/'NativeReadonlyCopy311Physical';unity=artifact/'NativeReadonlyCopy311UnityCompatible';reports=[]
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
    path=directory/'native-readonly-loaded-copy311-tests.json';r=json.loads(path.read_text());assert r['status']=='PASS' and r['checks']==891 and r['pixels']==221 and r['renderedComparisons']==1 and r['warmFrames']==128 and r['frameMaxMs']<=16.67 and all(r[k]==0 for k in ['allocationBytes','activeUploadDelta','activeGridDelta']);reports.append(path)
for directory in [managed,unity]:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeScratchBootstrap310Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
gpu=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'];assert gpu==prior['developmentGpuDll']
inventory=artifact/'NativePrefixOwnership300Targets/repeat-0/native-prefix-ownership-inventory.json';assert fingerprint(inventory)['sha256']=='B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736'
kinds={};pairs=collections.Counter();fills=collections.Counter();direct=collections.Counter()
for e in json.loads(inventory.read_text())['events']:
    if e['boundary']!='before':continue
    op=e['opcode'];a=[v['integer'] for v in e['arguments']]
    if op==0x1f8:kinds[a[0]]=a[3]
    elif op in (0x1f9,0x249):kinds[a[1]]=0 if op==0x1f9 else 3
    elif op==0x1fa:kinds.pop(a[0],None)
    elif op==0x207:pairs[(a[0],a[1],kinds.get(a[0],-1),kinds.get(a[1],-1))]+=1
    elif op==0x20b:fills[(a[0],kinds.get(a[0],-1))]+=1
    elif op in (0x204,0x205):direct[(hex(op),a[0],kinds.get(a[0],-1))]+=1
assert pairs=={(64,67,0,0):3078,(64,68,0,0):216}
dependency=artifact/'NativeReadonlyCopy311Dependencies.json';dependency.write_text(json.dumps(dict(status='PASS_NUMERIC_REACHED_DEPENDENCY',inventory=fingerprint(inventory),copies=[dict(source=k[0],destination=k[1],sourceKind=k[2],destinationKind=k[3],count=v) for k,v in sorted(pairs.items())],fills=[dict(slot=k[0],kind=k[1],count=v) for k,v in sorted(fills.items())],directText=[dict(opcode=k[0],slot=k[1],kind=k[2],count=v) for k,v in sorted(direct.items())],scope='Resolved witnessed numeric source operations only; no native boundary/timestamps/pixels or proof of unobserved writers.'),indent=2)+'\n')
sources=[root/p for p in ['Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceWriter.cs','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Editor/PreparedNativeSurfaceCopyTests.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Automation/Test-NativeReadonlyCopy311.ps1']]
acceptance=dict(status='PASS_SCOPED_NATIVE_READONLY_INPUT_COPY',reports=[fingerprint(p) for p in reports],sources=[fingerprint(p) for p in sources],dependencies=fingerprint(dependency),protected=prior['protected'],developmentGpuDll=gpu,productionFactoryInstalled=False,backendAcceptance=prior['backendAcceptance'],retainedFailure='NativeReadonlyCopy311Unity: test-only Convert.ToHexString/SHA256.HashData unavailable in Unity framework; compatible SHA256.Create/ComputeHash corrected.',scope='Actual1F9 immutable ordinary input and207 private output, source epoch/pixels/full frame/warm cost. Unchanged GPU uses309 regression. Full source-font-clock bootstrap/save/factory/video/gameplay remain gates.')
(artifact/'NativeReadonlyCopy311Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 cached ordinary read-only copy311 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Pinned300 numeric history contains3,294 source copies: ordinary64→67(3,078),64→68(216). Fill destinations3/66 and direct-text destinations71/42/140 are ordinary. No kind1/2/3 copy is witnessed in that inventory; unobserved writers and future scopes remain separate. Previous copier incorrectly required a private mutable writer for input, rejecting immutable loaded images. Copy now validates current same-table physical input epoch without write permission; destination still requires exact private writer. One-child ordinary cached images accepted; divided/render-target input remains rejected. Source pixels/version stay unchanged and stale/retired epoch rejects before physical copy.

Agent test: PASS two fresh host .NET/fresh Unity891 checks/221 exact source pixels and complete rendered comparison each, actual1F9 cached ordinary load→actual207 private copy. Hidden RGB/alpha, immutable source/version, retired epoch and RNG preservation verified.128 warm copy/full-frame samples zero allocation/upload/grid and within16.67ms; scoped workload only. Existing full bootstrap/physical/font/movie/raw/save/frame suites PASS. Initial Unity compile failure retained: test-only modern SHA256 APIs replaced with compatible calls. GPU unchanged from309, pinned6,356,992-pixel regression reused. Protected hashes unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeReadonlyCopy311Acceptance.json and NativeReadonlyCopy311Dependencies.json.

Next: replay reached source/private pixel and font preparation history through same canonical producer, then native-clock/versioned save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Native resource bootstrap remains partial; no legacy elapsed state transplant. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 cached ordinary read-only copy311' not in text;text=text.replace('### Current C3 shared native scratch/window bootstrap310','### Historical C3 shared native scratch/window bootstrap310',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS311 strict physical/Unity reports, reached numeric dependencies, protected identities, acceptance and eight current docs.')
