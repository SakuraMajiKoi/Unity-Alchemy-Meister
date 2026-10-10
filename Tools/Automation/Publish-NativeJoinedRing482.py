"""Publish only scoped joined native ring/decoder/event-worker evidence."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(p):assert pin(r/p['path'])['sha256']==p['sha256'].upper(),p['path']
ip=a/'NativeJoinedRing482StackCompared/identity.json';i=read(ip);b=read(r/i['build']['path']);assert i['status']=='PASS_SCOPED_NATIVE_MANAGED_JOINED_RING'
for p in i['reports']+i['binaries']+i['sources']+i['fixtures']+i['provenance']+i['protected']+[i['build']]+b['sourcePins']+b['publicSources']+b['generatedIncludes']+b['audits']+b['acceptances']+b['responseFiles']:verify(p)
for n in range(2):
 q=read(ip.parent/f'repeat-{n}/comparison482.json')
 expected=dict(cases=32,actions=232,workerCalls=184,decodeCalls=4848,checks=928,epochs=216,publications=4664,integerBytes=3490816,comparedBytes=361703312)
 assert q==i['results'][n] and all(q[k]==v for k,v in expected.items())
failures=[]
for name in ['NativeJoinedRing482Compared','NativeJoinedRing482QualifiedCompared','NativeJoinedRing482DiagnosticCompared','NativeJoinedRing482DecodeDiagnosticCompared']:
 failures += [pin(a/name/'failure-event.json')]
mp=a/'NativeJoinedRing482Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=i['reports'],regressions=[pin(ip),i['build']]+i['binaries'],sources=b['sourcePins']+i['sources']+[pin(r/'Doc/NativeJoinedSoundRing.md'),pin(Path(__file__))],static=b['audits'],dependencies=b['acceptances']+i['provenance'],protected=i['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Owned memory65536-byte buffer and typed completion observer;not physical Sound/cadence or complete buffer destruction','Existing C# protocol replay uses observed genuine publication bytes;not live portable managed codec/worker','Explicit main24/53,unforced worker53,host feature1/PE-initial policy0;not canonical live policy','No persistence,Unity,production,C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Actual native ring prefill refill and genuine Ogg on actual event worker';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Audited native479 ring and481 genuine Ogg with476 actual event-worker direct refill;explicit main24/53,unforced worker53',oracle='32cases/232actions/184notifications/4664PCM publications/3490816S16bytes/361703312compared bytes twice;owned buffer and actual resource/codec retirement',managed='928field comparisons twice;unchanged C# ring/gate/playback replay of genuine observed publications only',unity='not exercised',production='not integrated',acceptance='open'),blockers='Physical Sound buffer/notifications/cadence/deleting-destructor ownership,canonical bootstrap/live math policy,portable live managed worker,persistence,Unity/C3 remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress482:' not in s
note='Progress482: actual native buffer constructor/Start synchronous prefill/real event-worker direct48B5D0 refill joined to genuine native481 Ogg/current-context EOF rewind PASS32cases/232actions/184notifications/4664publications/3490816S16bytes/361703312native-public compared bytes plus928unchanged C# ring/gate/state/order comparisons twice. No whole-stream task replacement;owned65536-byte memory buffer and typed Windows completion observer remain explicit fixture boundaries. Retained CS0136 and worker stack-guard failures;precise diagnostic shows frozen oracle stack preparation happened on main,corrected with same16384-byte owned touch on decode caller,not native timing/state change. Evidence:Tools/Artifacts/CombatC3Animated/NativeJoinedRing482Acceptance.json;Doc/NativeJoinedSoundRing.md. Next native unload/deleting-destructor and physical buffer/notification ownership before canonical Sound/persistence/live Unity. Shipping/protected saves/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published joined native ring/genuine Ogg/actual worker; C3 remains open')
