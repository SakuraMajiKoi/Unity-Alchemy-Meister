"""Publish managed context matrix without promoting live CPU or Unity ownership."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'ManagedOggContexts475Compared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_MANAGED_WORKER_CONTEXT_MATRIX'
for q in i['reports']+i['sourcePins']+i['binaries']+i['dependencies']+i['fixtures']+i['protected']+[i['runner']]:verify(q)
for n in range(2):
 q=read(ip.parent/f'repeat-{n}/contexts475.json');assert q['cases']==16 and q['streams']==32 and q['checks']==4448 and q['publications']==2128 and q['totalFrames']==336896 and q['totalBytes']==1198080
mp=a/'ManagedOggContexts475Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=i['reports'],regressions=[pin(ip)]+i['binaries'],sources=i['sourcePins']+[i['runner'],pin(Path(__file__)),pin(r/'Doc/ManagedOggContextMatrix.md')],dependencies=i['dependencies'],fixtures=i['fixtures'],protected=i['protected'],retainedFailures=[],productionFactoryInstalled=False),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Managed64 Ogg complete initial decode reconstruction context matrix';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Reused native473 whole float/S16 owner context matrix',oracle='All32 float and32 S16 streams equal native473 by explicit tuple',managed='Fresh64-bit host/x86 public worker;16cases/32streams/4448checks/336896frames/1198080S16bytes twice',unity='not exercised',production='not integrated',acceptance='open'),blockers='Explicit fixture contexts;live CPU/FPU/math/startup/worker/Sound ownership,full producer persistence,Unity/gameplay timing/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress475:' not in s
note='Progress475: managed64-bit host/publicx86 worker full initialization/decode/reconstruction context matrix PASS16cases/32streams/4448checks/336896frames/1198080S16bytes twice;all32 complete float/S16 outputs equal actual native473. Native24→53 first float353994... differs rewind53→53 B03EB... despite identical final S16;native53→24 also changes both float/S16 after rewind24. Cache/persistence must preserve contexts even when final integer output matches. Post-EOF retained-HasPCM no-read poll and complete retirement PASS;no475 failure. Evidence:Tools/Artifacts/CombatC3Animated/ManagedOggContexts475Acceptance.json;Doc/ManagedOggContextMatrix.md. Next actual native startup/device/prefill/refill/worker context provenance and canonical Sound ownership. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published scoped managed arithmetic context matrix; C3 remains open')
