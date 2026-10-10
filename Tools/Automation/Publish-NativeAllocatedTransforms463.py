"""One-shot scoped decoder retirement proof; no production/C3 promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeAllocatedTransforms463Compared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeAllocatedTransforms463Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_ALLOCATED_TRANSFORMS_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+b['generatedIncludes']+b['audits']+b['acceptances']+b['responseFiles']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==36 and q['comparedBytes']==2275920 and q['outputSha256']=='D9B2752D644F870F8E86F3327DA6DAF9327B42657AFC9119E38E87E18E8DE363';reports.append(pin(p))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Doc/NativeCodecAllocatedTransforms.md'),pin(Path(__file__))],static=b['audits'],dependencies=b['acceptances'],protected=i['protected'],retainedFailures=[pin(a/(name+'/x86/failure.json')) for name in ('NativeAllocatedTransforms463Build','NativeAllocatedTransforms463MetadataBuild','NativeAllocatedTransforms463IdentityBuild')]+[pin(a/'NativeAllocatedTransforms463PublicationRejected/result.json')],productionFactoryInstalled=False,limitations=['Actual allocating transform/window leaves with parsed setup; shared root, decoded books, floor-residue looks, PCM and populated DSP remain unverified','Full headers/floor0/live context/audio/persistence/Unity/production/C3 open']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native parsed setup and allocated transform ownership';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Frozen native460setup/398MDCT/396window/462clear fragments with newly owned allocating callbacks',oracle='36cases/2275920bytes twice; full coefficient/permutation bytes and independent scalar/allocation/free models nearest24,53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Actual shared DSP construction/populated retirement/full headers/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress463:' not in s
note='Progress463: actual native460setup→allocating398MDCT/396window→462MDCTclear/setupclear PASS36cases/2275920bytes twice; channels1/2/3, residue0/1/2, object counts1/2, explicit identification sizes256/2048 and nearest24/53. Full coefficient/permutation bytes plus independent scalar/allocation/free models. Three build failures and publisher-template encoding failure retained; no executed probe failures. Evidence:Tools/Artifacts/CombatC3Animated/NativeAllocatedTransforms463Acceptance.json; Doc/NativeCodecAllocatedTransforms.md. Shared547630/547C10, decoded books/floor-residue looks/PCM/backend and complete populated retirement remain next. Shipping/checkpoints/originals unchanged; factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS scoped allocated transform463 proof published; C3 remains open')
