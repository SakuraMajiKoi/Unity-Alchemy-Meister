"""Publish actual native API context observations, not codec or canonical startup acceptance."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeAudioContexts476HostCompared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_NATIVE_DEVICE_WORKER_CONTEXT'
for q in i['reports']+i['sourcePins']+i['protected']+[i['binary']]:verify(q)
for n in range(2):
 q=read(ip.parent/f'repeat-{n}.stdout.txt');assert q['device']==[dict(initialCW=127,afterCW=127),dict(initialCW=639,afterCW=127)] and q['worker']==[dict(creatorCW=127,workerCW=639,workerMxcsr=8064,callbacks=52),dict(creatorCW=639,workerCW=639,workerMxcsr=8064,callbacks=52)]
failed=['82620b8b9c8dc32060ce366f','e513988753553547dd6e2d48','bfc9729fb4feeb2c4478947e','af66c775bca09255c249222e']
mp=a/'NativeAudioContexts476Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=i['reports'],regressions=[pin(ip),i['binary']],sources=i['sourcePins']+[pin(Path(__file__)),pin(r/'Doc/NativeAudioThreadContexts.md')],protected=i['protected'],retainedFailures=failed,productionFactoryInstalled=False),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Actual native D3D device and audio event worker FPU contexts';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Raw/Ghidra95instruction two-leaf audit;actual private native device/worker execute with typed owned APIs',oracle='Real hidden D3D HAL/software CW53→24;actual worker53 callbacks from both creators24/53,104callbacks/run twice;creator/counter/event/retirement checks',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Refill context spy,not native codec/physical audio/full startup/math globals;canonical producer/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress476:' not in s
note='Progress476: actual native476E80 hidden HAL/software D3D creation and48A570 real Windows event-worker PASS twice on same binary;95instructions independently raw/Ghidra audited. Native device53→24;actual worker52callbacks observes53/MXCSR1F80 from creators24/53,creator unchanged;all event/channel/quarter/counter/stop/retirement checks pass104callbacks/run. Refill remains explicit ABI/context spy;full Sound/codec/startup/math globals unjoined. Two compiler-launch/syntax failures and two sandbox graphics failures retained;diagnostic HRESULT8876086A,samebinary host-scope pass. Evidence:Tools/Artifacts/CombatC3Animated/NativeAudioContexts476Acceptance.json;Doc/NativeAudioThreadContexts.md. Next join actual native worker decoder/refill context and recover native math globals before managed adoption. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published actual native device/worker contexts only; C3 remains open')
