"""Publish isolated managed transport proof; no Unity/production promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'ManagedOggWorker474OwnedCompared/identity.json';i=read(ip)
assert i['status']=='PASS_SCOPED_64_TO_32_PUBLIC_CODEC_TRANSPORT'
for q in i['reports']+i['sourcePins']+i['binaries']+i['dependencies']+i['protected']+[i['runner']]:verify(q)
for n in range(2):
 q=read(ip.parent/f'repeat-{n}/transport474.json');assert q['hostPointerBytes']==8 and q['workerPointerBytes']==4 and q['safetyChecks']==90 and q['signalChecks']==34 and q['transportChecks']==2
mp=a/'ManagedOggWorker474Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=i['reports'],regressions=[pin(ip)]+i['binaries'],sources=i['sourcePins']+[i['runner'],pin(Path(__file__)),pin(r/'Doc/ManagedOggWorkerBinding.md')],dependencies=i['dependencies'],protected=i['protected'],retainedFailures=['fec7fcebf082127c996c964d','8027e14fb2c535632e070ec7'],productionFactoryInstalled=False),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Managed64 public x86 Ogg codec isolated transport';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Reused pinned native473 explicit initialization/decode mixed-context whole-owner hashes',oracle='Reused pinned public384 source/DLL and native473 arithmetic contexts',managed='Fresh64-bit host/x86 public codec;90 lifecycle,34 stereo,2 transport checks twice on same build',unity='not exercised',production='not integrated',acceptance='open'),blockers='Tools-only synchronous transport; live FPU/math/startup/Sound ownership,producer persistence,Unity/audio/gameplay performance/C3 remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress474:' not in s
note='Progress474: isolated64-bit managed host→owned x86 public Vorbis1.0 worker PASS90 lifecycle/34 stereo/2 transport safety checks twice on same fresh build. Existing C# native init/decode/resource/quantizer unchanged; pointer-free transfers preserve all native473/managed384 mixed-context hashes. Two harness failures retained:duplicate interfaces fec7fcebf082127c996c964d,reservedPowerShellHost8027e14fb2c535632e070ec7. Tools-only synchronous RPC is not Unity/audio/performance/persistence acceptance. Evidence:Tools/Artifacts/CombatC3Animated/ManagedOggWorker474Acceptance.json;Doc/ManagedOggWorkerBinding.md. Next managed full init/decode/reconstruction context matrix and actual live startup/worker context recovery. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published isolated managed codec transport only; C3 remains open')
