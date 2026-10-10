"""Publish bounded owner preamble proof without native-init/gameplay promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
def refs(q):return [q] if isinstance(q,dict) else q
ip=a/'NativeOggInitialization471LifetimeCompared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeOggInitialization471Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_OGG_INITIALIZATION_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+refs(b['generatedIncludes'])+b['audits']+refs(b['acceptances'])+b['responseFiles']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==8 and q['initializations']==16 and q['decodedBooks']==672 and q['reads']==40 and q['retirements']==9264 and q['comparedBytes']==3706840 and q['outputSha256']=='DDA3C9D4342E36618C7F621B1E8551FBC2F2AC02BADAA74F361302C8FAB20773';reports.append(pin(p))
failed=[]
for folder,log in (('NativeOggInitialization471Build','x86/build.stdout.log'),('NativeOggInitialization471Compared','repeat-0.stderr.log')):
 for name in ('failure.json',log):failed.append(pin(a/folder/name))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[i['runner'],pin(r/'Doc/NativeOggOwnerInitialization.md'),pin(Path(__file__))],static=b['audits'],dependencies=refs(b['acceptances']),protected=i['protected'],retainedFailures=failed,productionFactoryInstalled=False,limitations=['Valid complete owned fixtures and unfilled decode block only; audio packets/EOF remain open','Owned critical sections/synthetic cursor, explicit nearest24/53 context and opaque empty diagnostics only','No live audio/portable managed/persistence/Unity/production/C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native Ogg actual resource header shared graph block initialization';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='47110functions/616instructions/53direct/25indirect; raw PE/Ghidra initialization ABI and write census',oracle='8cases/16initializations/672books/40reads/9264retirements/3706840bytes twice; actual resource/page/header/shared DSP/embedded block/format/readiness/rewind/populated destruction',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Actual owner packet decode/arena/PCM/refill/EOF/live context/audio/portable integration/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress471:' not in s
note='Progress471: actual native46D350 resource/page/header initialization constructs embedded info/comment/DSP/block from genuine owned encoded bytes; format/readiness/release order/native-vtable rewind/populated destruction PASS8cases/16initializations/672books/40reads/9264retirements/3706840bytes twice. Raw10functions/616instructions/53direct/25indirect; independent public1.0 refill/graph/allocation model,complete free order/unknown write footprint. No prepared graph/block transplant. Compiler macro and repeated-construction fixture counter failures retained. Evidence:Tools/Artifacts/CombatC3Animated/NativeOggInitialization471Acceptance.json; Doc/NativeOggOwnerInitialization.md. Next actual owner46D9F0 packet arena/synthesis/overlap/S16/refill/EOF,then portable/live audio integration. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published actual native owner initialization/rewind/retirement only; C3 remains open')
