"""Publish scoped actual native Ogg family; no gameplay promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
def refs(value):return [value] if isinstance(value,dict) else value
ip=a/'NativeOgg469Compared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeOgg469Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_OGG_FAMILY_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+refs(b['generatedIncludes'])+b['audits']+refs(b['acceptances'])+b['responseFiles']+i['fixtures']+i['provenance']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==8 and q['pages']==40 and q['packets']==564 and q['reads']==182 and q['retirements']==34 and q['comparedBytes']==4016352 and q['outputSha256']=='0E6C006EB3724C31C229610F343233FF80D505FF2F646F4BC17ACDE07BC3D06E';reports.append(pin(p))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,fixtures=i['fixtures'],fixtureProvenance=i['provenance'],regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Doc/NativeOggPageOwnership.md'),pin(Path(__file__)),pin(r/'Tools/Automation/Prepare-NativeOgg469Runner.py')],static=b['audits'],dependencies=refs(b['acceptances']),protected=i['protected'],retainedFailures=[pin(a/'NativeOgg469PublicationRejected/failure.json'),pin(a/'NativeOgg469PublicationRejected/result.txt')],productionFactoryInstalled=False,limitations=['Complete owned valid fixtures and allocator success only; uninitialized allocation tails excluded','No actual resource/Ogg owner/genuine codec composition/live context/audio/portable managed decoder/persistence/Unity/production/C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native Ogg sync stream page packet allocation lifecycle';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='46922functions/861instructions/34calls/67branches; independent CRC polynomial and native/public ABI',oracle='8cases/40pages/564packets/182reads/34retirements/4016352bytes twice; actual native constructors/page/packet/lifetime versus public1.0',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Actual resource/Ogg owner/genuine codec composition/live context/audio/portable integration/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress469:' not in s
note='Progress469: actual native Ogg sync/stream constructors/buffer allocation/reserve/commit/page CRC/lacing/packet/cleanup PASS8cases/40pages/564packets/182reads/34retirements/4016352bytes twice. Static22functions/861instructions/34calls/67branches; independent CRC polynomial, full defined native/public bytes and allocation lifetime. Four owned384 fixtures use4096/native resource size and labelled257fragmentation. No failure, no uninitialized tail comparison or runtime integration claim. Evidence:Tools/Artifacts/CombatC3Animated/NativeOgg469Acceptance.json; Doc/NativeOggPageOwnership.md. Next join actual page/resource owner to genuine codec, then portable/live audio integration. Shipping/checkpoints/originals unchanged; factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS scoped native Ogg469 published; C3 remains open')
