"""Publish bounded owner preamble proof without native-init/gameplay promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
def refs(q):return [q] if isinstance(q,dict) else q
ip=a/'NativeOggPreamble470Compared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeOggPreamble470Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_OGG_PREAMBLE_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+refs(b['generatedIncludes'])+b['audits']+refs(b['acceptances'])+b['responseFiles']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==8 and q['acquires']==q['releases']==20 and q['rewinds']==q['retirements']==8 and q['comparedBytes']==240128 and q['outputSha256']=='093E10FBF4B489B3FDD6C6535516E6AACC6622DD11644D2F8F3766E4784FB84C';reports.append(pin(p))
failed=[]
for folder in ('NativeOggPreamble470Build','NativeOggPreamble470RunnerRejected'):
 for name in ('failure.json','failure.txt'):failed.append(pin(a/folder/name))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[i['runner'],pin(r/'Doc/NativeOggOwnerPreamble.md'),pin(Path(__file__))],static=b['audits'],dependencies=refs(b['acceptances']),protected=i['protected'],retainedFailures=failed,productionFactoryInstalled=False,limitations=['Unknown prior storage is preserved; fixture poison is not native initialization','Rewind initializer is an ABI/order spy; actual native initialization/populated cleanup remain open','Owned critical sections/synthetic cursor only; no original resource/live audio/portable managed/persistence/Unity/C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native Ogg owner preamble resource cursor rewind destructor';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='4709functions/299instructions/26direct/11indirect; raw PE/Ghidra ABI and write census',oracle='8cases/20acquires/20releases/8rewinds/8retirements/240128bytes twice; actual constructor/resource/destructor and labelled initializer spy',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Actual native initialization/populated codec cleanup/live resource/audio/portable integration/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress470:' not in s
note='Progress470: actual native Ogg constructor preserves unknown caller bytes; uninitialized cleanup/resource acquire-release-close/rewind current-vtable ABI/destructor sync retirement PASS8cases/20acquires/20releases/8rewinds/8retirements/240128bytes twice. Raw9functions/299instructions/26direct/11indirect; real owned Windows critical sections,synthetic memory cursor,private safe imports/SEH identities and exact FS restoration. Labelled initializer spy is not native codec initialization. Two setup failures retained; fresh build verified. Evidence:Tools/Artifacts/CombatC3Animated/NativeOggPreamble470Acceptance.json; Doc/NativeOggOwnerPreamble.md. Next actual native46D350 initialization with genuine page/header/shared graph and embedded block,then populated cleanup. Shipping/checkpoints/originals unchanged; factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published native preamble/resource lifetime only; C3 remains open')
