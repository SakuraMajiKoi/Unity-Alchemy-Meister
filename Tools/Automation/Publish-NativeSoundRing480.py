"""Publish native/C# healthy ring comparison and separate bounded negative proof."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeSoundRing480FiniteCompared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_NATIVE_MANAGED_RING_FAMILY'
for q in i['reports']+i['sourcePins']+i['binaries']+i['protected']:verify(q)
for n in range(2):
 q=read(ip.parent/f'repeat-{n}/comparison480.json');assert q['cases']==12 and q['actions']==204 and q['checks']==1428
negative=a/'NativeSoundRing480NoProgress/identity.json';z=read(negative);assert z['status']=='PASS_EXPECTED_BOUNDED_NATIVE_SCRIPTED_NOPROGRESS'
for q in z['reports']+z['pins']:verify(q)
mp=a/'NativeSoundRing480Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=i['reports'],regressions=[pin(ip)]+i['binaries']+[pin(negative)]+z['reports'],sources=i['sourcePins']+[pin(r/'Doc/NativeSoundRingExecution.md'),pin(Path(__file__))],dependencies=[pin(a/'NativeSoundRing479StaticAcceptance.json')],protected=i['protected'],retainedFailures=['c0b2f47a5258fb347101c0ea','a260c2c6b40e30f7a75ccf2d','ed20ecafb9125ac38d0fe37d'],productionFactoryInstalled=False),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Actual native Sound ring constructor stop start refill versus managed services';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Actual audited six-function native constructor/Stop/Start/refill;typed owned buffers/decoder/Windows gates/counters',oracle='12cases/204actions/1428field byte-state-call-order comparisons twice;separate same-binary negative scripted EOF no-progress proof twice',managed='Existing gate/playback/refill sources unchanged,fresh isolated comparison versus actual native family',unity='not exercised',production='not integrated',acceptance='open'),blockers='Healthy owned16-byte/scripted ring only;genuine codec/worker/physical buffer setup/error/loss paths/canonical bootstrap/full knownness/persistence/Unity/C3 remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress480:' not in s
note='Progress480: actual native six-function Sound buffer/base constructor/Stop/Start/ringRefill versus unchanged C# gate/playback/refill PASS12cases/204actions/1428field comparisons twice. Healthy owned16-byte8/16bit/scripted decoder;initial/repeated synchronous prefill,loop/EOF/leftover/drain/Resume/seek/retained positive counter,virtualcall ordering/ringbytes/SEH/guards/lock release verified. Three failures retained:C++rewind-overload ambiguity,unbounded/bounded scripted sole-status0-positive-data loop. Same accepted native binary independently reproduces bad-fixture10000-call guard twice;finite sole loop PCM uses genuine-Ogg-style status1,emptyEOF0,no runtime change. Evidence:Tools/Artifacts/CombatC3Animated/NativeSoundRing480Acceptance.json;Doc/NativeSoundRingExecution.md. Next genuine Ogg/actual worker joined to native ring/prefill,then physicalSound/canonical bootstrap/persistence/Unity. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published actual native/managed healthy ring and separate negative producer proof; C3 remains open')
