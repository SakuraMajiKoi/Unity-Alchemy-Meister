"""Publish actual native owner CPU capability plus static initial-policy provenance."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
def refs(q):return [q] if isinstance(q,dict) else q
ip=a/'NativeOggCpu477Compared/identity.json';i=read(ip);b=read(r/i['build']['path']);assert i['status']=='PASS_SCOPED_NATIVE_OGG_CPU_CONTEXT_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+refs(b['generatedIncludes'])+b['audits']+refs(b['acceptances'])+b['responseFiles']+i['baselines']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==32 and q['streams']==64 and q['decodedBooks']==2688 and q['audioPackets']==4320 and q['frames']==673792 and q['preflights']==8448 and q['publications']==4256 and q['integerBytes']==2396160 and q['reads']==224 and q['retirements']==37056 and q['comparedBytes']==367557856 and q['outputSha256']=='64A73C145AF8F3787FB2E3968D9051E89EA8576A9B3592E6E05A322C6F5CAEAE';reports.append(pin(p))
mp=a/'NativeOggCpu477Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[i['runner'],pin(r/'Doc/NativeOggCpuProfile.md'),pin(Path(__file__))],static=b['audits']+[pin(a/'NativeMathPolicy477Audit.json')],dependencies=refs(b['acceptances'])+i['baselines'],protected=i['protected'],retainedFailures=[],productionFactoryInstalled=False,limitations=['Raw host SSE2 flag1 and explicit PE-initial policy0;no actual live policy observation','Whole owned mono/stereo fixtures;no live worker/physical audio/canonical startup/persistence/Unity/production/C3']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native Ogg complete owner observed SSE2 initial CRT policy capability';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Inherited actual whole native owner audit;PE-origin CRT policy0 with17direct/raw executable CMP reads,observed host feature1',oracle='32cases/64streams/4320packets/673792frames/2396160S16bytes/367557856compared bytes twice;all float/S16 hashes equal native473/public',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Live canonical math policy/worker/physical audio/producer persistence/Unity/C3 remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress477:' not in s
note='Progress477: PE-origin CRT policy5CC960 initial0 independently audited;all17direct Ghidra/raw executable operands are CMP reads,no direct setter/address-taking literal found,live dynamic writes remain unproved. Actual whole native Ogg math with host-observed SSE2 rawflag1/explicit initial-policy0 PASS32cases/64streams/673792frames/2396160S16bytes/367557856compared bytes twice;all64float/S16 hashes equal473/public. No477 failure. Evidence:Tools/Artifacts/CombatC3Animated/NativeOggCpu477Acceptance.json;Doc/NativeOggCpuProfile.md. Next join genuine decoder and current-context rewind to actual native event worker476;canonical ownership/physical audio/persistence/Unity still open. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published actual native host SSE2/initial-policy arithmetic capability only; C3 remains open')
