"""One-shot scoped decoder retirement proof; no production/C3 promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeStreamSetup466BookCompared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeStreamSetup466Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_STREAM_SETUP_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+b['generatedIncludes']+b['audits']+b['acceptances']+b['responseFiles']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==8 and q['decodedBooks']==336 and q['comparedBytes']==2577208 and q['outputSha256']=='EC81422F1100025BEC4938BF5F3DD9A1AF16BD4568849261433526810E370A83';reports.append(pin(p))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,fixtures=i['fixtures'],fixtureProvenance=i['provenance'],regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Doc/NativeCodecEncodedStreamSetup.md'),pin(Path(__file__))],static=b['audits'],dependencies=b['acceptances'],protected=i['protected'],retainedFailures=[pin(a/'NativeStreamSetup466Compared/launch-failure.json'),pin(a/'NativeStreamSetup466NamedCompared/repeat-0.stderr.log'),pin(a/'NativeStreamSetup466DiagnosticCompared/repeat-0.stderr.log')],productionFactoryInstalled=False,limitations=['Actual encoded synthetic Ogg headers/shared graph; audio packets/live runtime/audio/encoding/floor0/zero-used books/fullbooks reuse excluded','Full headers/floor0/live context/audio/persistence/Unity/production/C3 open']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native encoded stream headers and genuine shared graph';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Frozen465dispatcher/header ABI and464 complete shared construction/retirement; bounded variable books and typed inline allocation ownership',oracle='8encoded fixture/profile cases/336decoded books/2577208bytes twice; complete graph bytes and independent allocation/sort/binding/radix/free models nearest24,53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Genuine audio packet synthesis/overlap/PCM/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress466:' not in s
note='Progress466: pinned synthetic384Ogg headers→native outer/shared variable graph→populated retirement PASS8fixture/profile cases/336decoded books/2577208bytes twice. Genuine encoded modes/maps/books/floor1/residue/MDCT/window/PCM/backend owners, complete public bytes and independent allocation/sort/binding/radix/free models. Observed6561entry/dim8book extends narrower440domain; earlier preflight failures retained. Setup-named launch rejection retained; fresh graph-named binary launches without elevation. Evidence:Tools/Artifacts/CombatC3Animated/NativeStreamSetup466Acceptance.json; Doc/NativeCodecEncodedStreamSetup.md. Next every fixture audio packet through actual graph/synthesis/overlap/PCM, no public-prepared graph replacement. Shipping/checkpoints/originals unchanged; factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS scoped encoded stream466 proof published; C3 remains open')
