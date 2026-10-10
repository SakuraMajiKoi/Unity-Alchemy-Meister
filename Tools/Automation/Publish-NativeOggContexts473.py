"""Publish bounded owner preamble proof without native-init/gameplay promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
def refs(q):return [q] if isinstance(q,dict) else q
ip=a/'NativeOggContexts473Compared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeOggContexts473Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_OGG_CONTEXT_MATRIX_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+refs(b['generatedIncludes'])+b['audits']+refs(b['acceptances'])+b['responseFiles']+i['baselines']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==32 and q['streams']==64 and q['decodedBooks']==2688 and q['audioPackets']==4320 and q['frames']==673792 and q['preflights']==8448 and q['publications']==4256 and q['integerBytes']==2396160 and q['reads']==224 and q['retirements']==37056 and q['comparedBytes']==367557856 and q['outputSha256']=='64A73C145AF8F3787FB2E3968D9051E89EA8576A9B3592E6E05A322C6F5CAEAE';reports.append(pin(p))
failed=[]
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Tools/Automation/Prepare-NativeOggContexts473Runner.py'),i['runner'],pin(r/'Doc/NativeOggContextMatrix.md'),pin(Path(__file__))],static=b['audits'],dependencies=refs(b['acceptances'])+i['baselines'],protected=i['protected'],retainedFailures=failed,productionFactoryInstalled=False,limitations=['Complete owned mono/stereo384 fixtures; current typed state only,retired/untyped scratch history excluded','Explicit nearest24/53,conversion0/1,book/residue math0-policy0-conversion1; synthetic cursor/start0 and empty diagnostics','No live context/physical audio/portable managed/persistence/Unity/production/C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native Ogg complete owner mixed initial decode worker-rewind contexts';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Inherited47211function/825instruction/70direct/29indirect owner/resource audit; explicit initialization/decode context sequence',oracle='32cases/64streams/4320packets/673792frames/2396160S16bytes/367557856compared bytes twice; all initial/decode24,53/rewind context combinations match native/public plus managed384 mixed hashes',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Live init/worker/rewind CPU/FPU/math context,portable managed codec,physical audio/canonical source,persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress473:' not in s
note='Progress473: actual native whole Ogg owner initialization24/53→decode24/53 plus explicit reconstruction at decode context on rewind PASS32cases/64streams/4320packets/673792frames/2396160S16bytes/367557856compared bytes twice. Same-context/rewind hashes match467/468; mixed first-epoch stereo matches historical managed384. Native53→24 produces distinct61BA... S16 then rewind24→24 restores8105...: cache must preserve initial/decode/reconstruction context. No live worker policy inferred,no new failure,no source/graph transplantation. Evidence:Tools/Artifacts/CombatC3Animated/NativeOggContexts473Acceptance.json; Doc/NativeOggContextMatrix.md. Next managed compatible codec/context binding and real startup/prefill/worker context provenance before canonical activation. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published explicit original owner arithmetic context matrix only; C3 remains open')
