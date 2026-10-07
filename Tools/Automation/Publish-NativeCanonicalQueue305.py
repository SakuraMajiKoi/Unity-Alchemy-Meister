from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2]
artifact=root/'Tools/Artifacts/CombatC3Animated'
managed=artifact/'NativeCanonicalQueue305OwnerVerified'
unity=artifact/'NativeCanonicalQueue305Unity'
reports=[]
for directory in [managed/'repeat-0',managed/'repeat-1',unity]:
    path=directory/'prepared-canonical-queue305-tests.json';report=json.loads(path.read_text())
    assert report['status']=='PASS' and report['checks']==590017 and report['pixels']==147456 and report['frames']==18
    assert report['warmFrames']==128 and report['allocationBytes']==report['activeUploadDelta']==report['activeGridDelta']==0 and report['frameMaxMs']<=16.67
    reports.append(path)
for directory in [managed,unity]:assert json.loads((directory/'identity.json').read_text())['status']=='PASS'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeSelectedTarget304Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
sources=[root/name for name in ['Ported Game/Assets/Scripts/Sys4NativeType0QueueWorker.cs','Ported Game/Assets/Scripts/Sys4NativeRecordMatrices.cs','Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs','Ported Game/Assets/Scripts/Sys4PreparedType0QueueHost.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeRenderTargets.cs','Ported Game/Assets/Scripts/Sys4PreparedRangeRenderHost.cs','Ported Game/Assets/Editor/PreparedCanonicalQueueTests.cs','Tools/Automation/Test-NativeCanonicalQueue305.ps1']]
acceptance=dict(status='PASS_SCOPED_CANONICAL_QUEUE_FRAME',reports=[fingerprint(p) for p in reports],sources=[fingerprint(p) for p in sources],protected=prior['protected'],developmentGpuDll=fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'],productionFactoryInstalled=False,scope='Canonical raw type0 queue/full range shared source/target selector and native depth clear, signed traversal/suppression, view flags and manager/device tail. Synthetic prepared bootstrap only; native scratch/window/backbuffer/capability/font/clock/bootstrap/save/factory/video/gameplay remain gates.',failuresRetained=['Initial fixture selected last candidate during projection capture, then attempted its native creation while bound. Guard correctly rejected; fixture now selects independent scratch before initialization.','Initial compile used nonexistent Draw.Dx/Dy; reference uses actual destination Left/Top fields.'])
(artifact/'NativeCanonicalQueue305Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
peak=json.loads(reports[-1].read_text())['frameMaxMs']
section=f'''### Current C3 canonical queue/full-frame ownership305 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Type0 queue worker now optionally traverses same canonical raw registry as full range. Signed underlay/range order, inactive range lookup and post-draw10000 suppression follow recovered48959C..489B1D; full range clears every stored suppression word. Queue physical targets validate current canonical source/target token and use same native selector/color-depth clear as actual20D/20E. Range/worker/queue/manager/physical target owners must match. Queued copied draw receives range-derived view flag; ordinary manager draw still forwards0. Legacy path remains accepted reference. Native source36/37/38 bootstrap/window/backbuffer/capability remain required; synthetic fixture does not establish authored initialization.

Agent test: PASS two fresh host .NET/fresh Unity18 full frames across3 shader levels/6 clocks,590,017 checks/147,456 pixels each against independent accepted legacy worker/direct physical draws. Signed keys, suppressed underlays, inactive range record, nonzero configured-view translation, queue target restoration and complete scene/manager/suppression tail verified. Foreign raw registry and same-size wrong canonical target reject before device mutation.128 warm complete queue/full-range frames zero allocation/upload/grid; Unity max{peak}ms, scoped workload only. Existing full302/303/304/source/font/movie/raw/save/frame suites PASS. Original/checkpoint/shipping/GPU hashes unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeCanonicalQueue305Acceptance.json.

Next: recover native internal scratch36/37/window38 creation and backbuffer/window selected-target ownership, then required reached source/divided/font/native-clock bootstrap, producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Retained bound recreation and capability remain separate gates. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 canonical queue/full-frame ownership305' not in text
    text=text.replace('### Current C3 actual selected-target VM/projection304','### Historical C3 actual selected-target VM/projection304',1);first=text.index('\n')+1
    path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
with (root/'Doc/CombatNativeTargetCommands.md').open('a',encoding='utf-8') as stream:stream.write('\n## Canonical queued-target integration305 — 2026-10-07\n\n'+section.split('\n\n',2)[2])
with (root/'Doc/ReadableBinReference.md').open('a',encoding='utf-8') as stream:stream.write('\n## Canonical queued ownership305 — 2026-10-07\n\nContinues effective/Readable223/224 type0 sites and OpenMaid crossfade primer referenced182/195. Kamidori48959C..489B1D raw-registry underlay/range/suppression now joins same canonical target/source selector as20D/20E and dynamic projection304. Existing accepted shader/fallback primitive retained. Three levels/six clocks/147,456 complete pixels versus independent physical reference PASS; native scratch36/37/window38 bootstrap remains open. No new opcode coverage claimed. See NativeCanonicalQueue305Acceptance.json.\n')
print('PASS305 managed/Unity strict reports, protected identities, acceptance and eight current docs.')
