"""Pin live managed codec/ring/bank proof without promoting C3 gates."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'ManagedSoundRing486QualifiedCompared/identity.json';i=read(ip)
assert i['status']=='PASS_SCOPED_LIVE_MANAGED_GENUINE_RING_BANK'
for key in ['sources','dependencies','fixtures','protected','reports','binaries']:
 for q in i[key]:verify(q)
verify(i['runner'])
expected=dict(cases=32,actions=96,notifications=48,decodeCalls=7544,positive=7344,totalBytes=4845568,rewinds=200,checks=15841)
reports=[read(r/q['path']) for q in i['reports']]
assert len(reports)==2 and reports[0]==reports[1]
assert all(reports[0][k]==v for k,v in expected.items())
mp=a/'ManagedSoundRing486Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=i['reports'],regressions=[pin(ip)]+i['binaries'],sources=i['sources']+[i['runner'],pin(r/'Doc/ManagedSoundRing.md'),pin(Path(__file__))],dependencies=i['dependencies'],fixtures=i['fixtures'],protected=i['protected'],retainedFailures=[pin(a/'ManagedSoundRing486Compared/failure-event.json')],productionFactoryInstalled=False,limitations=['Explicit main24/53/remote notification53 profiles;not live canonical policy or managed host FPU acceptance','Genuine PCM and full ring/state compare;memory buffers/synthetic notification actions,not physical cadence','Tools .NET8 RPC codec worker;not portable Unity transport or gameplay performance','No canonical load/device/gain owner,persistence,Unity,production or C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Live managed genuine Ogg resource ring playback and bank'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Pinned actual484 genuine setup/worker/refill/lifetime observations',oracle='32cases/7544decode calls/4845568S16bytes;every publication/full ring/state/callback exact twice',managed='Live unchanged C# resource/Ogg/quantizer/ring/playback/bank with genuine public x86 codec worker',unity='not exercised',production='not integrated',acceptance='open'),blockers='Tools worker/memory buffer/synthetic notifications;canonical load/device/gain ownership,portable Unity transport,physical managed timing,persistence and active gameplay/C3 remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress486:' not in s
note='Progress486: live unchanged C# resource/Ogg/exact quantizer/ring/playback/bank with genuine public x86 codec worker PASS twice32cases/96actions/48notifications/7544decode calls/7344positive publications/4845568S16bytes/200rewinds/15841checks. Every actual native484 PCM publication,complete ring,state/counter and callback order matches;reports byte-identical. No PCM replay injection. Explicit precision profiles,memory buffers and synthetic notification actions;tools .NET8 transport is not portable Unity or physical/gameplay timing acceptance. Retained CS0117 fixture class shadowing failure;System.Buffer qualification corrected. Evidence:Tools/Artifacts/CombatC3Animated/ManagedSoundRing486Acceptance.json;Doc/ManagedSoundRing.md. Next canonical load/replacement/format/gain channel ownership,portable physical worker/persistence and Unity gates. Factory off/Shipping/protected saves/originals unchanged/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published live managed genuine ring/bank proof;C3 remains open')
