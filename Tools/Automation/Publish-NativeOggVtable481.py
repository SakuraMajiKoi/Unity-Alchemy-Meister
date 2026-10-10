"""Publish actual native worker/current decoder data length rewind vtable only."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
def refs(q):return [q] if isinstance(q,dict) else q
ip=a/'NativeOggVtable481Compared/identity.json';i=read(ip);b=read(r/i['build']['path']);assert i['status']=='PASS_SCOPED_NATIVE_OGG_WORKER_VTABLE_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+refs(b['generatedIncludes'])+b['audits']+refs(b['acceptances'])+b['responseFiles']+i['baselines']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==16 and q['streams']==32 and q['decodedBooks']==1344 and q['audioPackets']==2160 and q['frames']==336896 and q['preflights']==4224 and q['publications']==2128 and q['integerBytes']==1198080 and q['reads']==112 and q['retirements']==18528 and q['comparedBytes']==183778928 and q['outputSha256']=='8A661E24438E53A8411CB6055FCC6702A2B5FB7852C3B7829C8FAF23C892C90C';reports.append(pin(p))
mp=a/'NativeOggVtable481Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[i['runner'],pin(r/'Doc/NativeOggWorkerVtable.md'),pin(Path(__file__))],static=b['audits'],dependencies=refs(b['acceptances'])+i['baselines'],protected=i['protected'],retainedFailures=[],productionFactoryInstalled=False,limitations=['Actual native event dispatch and genuine Ogg;whole-stream task replaces native ring refill','Explicit main24/53,unforced real worker53,host feature1/PE-initial policy0;not full canonical startup/live globals','No physical Sound/persistence/Unity/production/C3']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Genuine native Ogg current data length decode rewind vtable on actual native worker';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Actual audited worker476/genuine owner477 with actual data/length/decode/rewind vtable;13functions/829instructions,unforced worker53',oracle='16cases/32streams/2160packets/336896frames/1198080S16bytes/183778928compared bytes twice;all float/S16 hashes equal477/public,real worker counter/stop/retirement',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Whole-stream task,not actual ring refill/Sound cadence/bootstrap;live policy,physical audio,producer persistence,Unity/C3 remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress481:' not in s
note='Progress481: actual native Ogg data/length getter leaves46CCC0/46CCD0 plus current private decode/rewind vtable on actual native worker PASS16cases/32streams/336896frames/1198080S16bytes/183778928compared bytes twice. Raw/Ghidra owner/resource audit now13functions/829instructions/70direct/29indirect. Native pointer owner+408/raw signed length26DC verified every return includingEOF;all float/S16/graph/state/lifetime hashes retain478. No481 failure. Evidence:Tools/Artifacts/CombatC3Animated/NativeOggVtable481Acceptance.json;Doc/NativeOggWorkerVtable.md. Next actual native buffer synchronous prefill/worker ring joined to genuine Ogg/current-context rewind,before physicalSound/canonical startup/persistence/Unity. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published genuine Ogg on actual native worker and worker rewind; C3 remains open')
