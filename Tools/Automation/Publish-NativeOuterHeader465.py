"""One-shot scoped decoder retirement proof; no production/C3 promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeOuterHeader465ErrorCompared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeOuterHeader465Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_OUTER_HEADER_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+b['generatedIncludes']+b['audits']+b['acceptances']+b['responseFiles']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==232 and q['validSharedGraphs']==36 and q['controlledInvalid']==32 and q['incompletePrefixes']==164 and q['comparedBytes']==5757288 and q['outputSha256']=='6271EF39DE115A49A00B559CC7F7DFC465FD0DF6394FDEDCB13A62240FAAF968';reports.append(pin(p))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Doc/NativeCodecOuterHeaders.md'),pin(Path(__file__))],static=b['audits'],dependencies=b['acceptances'],protected=i['protected'],retainedFailures=[pin(a/'NativeOuterHeader465GlobalRejected/result.json')],productionFactoryInstalled=False,limitations=['Actual synthetic outer headers and first shared construction; real streams/live runtime/audio/encoding/floor0/fullbooks reuse excluded','Full headers/floor0/live context/audio/persistence/Unity/production/C3 open']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native outer headers through shared decoder and populated retirement';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='465382instructions/38calls/34branches; actual dispatcher/info/comment/bytecopy/reader init with frozen464 complete graph',oracle='232cases/36valid/32controlledInvalid/164prefixes/5757288bytes twice; full public bytes and independent fields/allocation/free models nearest24,53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Genuine real-stream composition/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress465:' not in s
note='Progress465: actual native outer1/3/5dispatcher/identification/comment/setup→shared decode→populated DSP/setup/comment retirement PASS232cases/36valid/32controlledInvalid/164incompletePrefixes/5757288bytes twice. Identification now constructs genuine channels/rate/bitrate/block sizes; opaque numeric comments/allocation/error/free models independently checked. Native comment clear requires non-NULL context; no invented safety. Static absent-index assertion corrected and retained; no465build/probe failures. Evidence:Tools/Artifacts/CombatC3Animated/NativeOuterHeader465Acceptance.json; Doc/NativeCodecOuterHeaders.md. Next genuine real-stream headers/shared graph→packet synthesis/overlap/PCM and portable live audio ownership. Shipping/checkpoints/originals unchanged; factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS scoped outer header465 proof published; C3 remains open')
