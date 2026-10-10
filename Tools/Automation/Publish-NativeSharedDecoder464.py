"""One-shot scoped decoder retirement proof; no production/C3 promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeSharedDecoder464TypedCompared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeSharedDecoder464Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_SHARED_DECODER_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+b['generatedIncludes']+b['audits']+b['acceptances']+b['responseFiles']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==36 and q['comparedBytes']==2994552 and q['outputSha256']=='121460E045C6D1374C488F4DF2449FD9CD0D156721A4CDCACFC39CCC73275D10';reports.append(pin(p))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Doc/NativeCodecSharedDecoderOwnership.md'),pin(Path(__file__))],static=b['audits'],dependencies=b['acceptances'],protected=i['protected'],retainedFailures=[],productionFactoryInstalled=False,limitations=['Actual first shared decode construction from synthetic parsed floor1/single-entry books; outer headers/real streams/encoding/floor0/fullbooks reuse excluded','Full headers/floor0/live context/audio/persistence/Unity/production/C3 open']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native genuine shared decoder construction and populated retirement';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Frozen461shared root/wrapper plus460setup/398MDCT/396window/440books/446floor/448residue/462clear; inert registry descriptor look/free identities',oracle='36cases/2994552bytes twice; complete graph/public bytes and independent allocation/free/scalar/binding models nearest24,53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Outer identification/comment/header dispatch and real-stream composition/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress464:' not in s
note='Progress464: actual native460parsed setup→547C10/547630shared decode→5479D0populated DSP/548410setup teardown PASS36cases/2994552bytes twice. Genuine MDCT/windows/decoded books/floor1-residue0-2 looks/PCM/backend; full normalized records/arrays plus independent allocation/free/scalar/binding models. Unknown pcmret entries preserve labelled allocator poison, never compared to undefined public bytes. No464build/probe failures. Evidence:Tools/Artifacts/CombatC3Animated/NativeSharedDecoder464Acceptance.json; Doc/NativeCodecSharedDecoderOwnership.md. Next outer identification/comment/header dispatch then real-stream packet/overlap/PCM composition and live audio owner integration. Shipping/checkpoints/originals unchanged; factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS scoped shared decoder464 proof published; C3 remains open')
