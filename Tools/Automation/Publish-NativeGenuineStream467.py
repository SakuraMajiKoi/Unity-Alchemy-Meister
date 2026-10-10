"""Publish scoped genuine stream proof; no production/C3 promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeGenuineStream467BaselineCompared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeGenuineStream467Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_GENUINE_STREAM_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+b['generatedIncludes']+b['audits']+b['acceptances']+b['responseFiles']+i['fixtures']+i['provenance']:verify(q)
# Explicitly review and pin transitive owned inverse sources used as includes.
accepted423=read(a/'NativeStream423Acceptance.json')
final423=next(q for q in accepted423['regressions'] if q['path'].replace('\\','/').endswith('Build/identity.json'))
verify(final423);ib=read(r/final423['path']);extra=ib['sourcePins']
for q in extra:verify(q)
reports=[]
baseline=read(a/'NativeStream423GranuleModelCompared/repeat-0.json')
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==8 and q['decodedBooks']==336 and q['audioPackets']==540 and q['preflights']==1056 and q['frames']==84224 and q['comparedBytes']==47747064 and q['pcmHashes']==baseline['pcmHashes'];reports.append(pin(p))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,fixtures=i['fixtures'],fixtureProvenance=i['provenance'],regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+extra+[pin(r/'Doc/NativeCodecGenuineStream.md'),pin(Path(__file__)),pin(r/'Tools/Automation/Prepare-NativeGenuineStream467Sources.py')],static=b['audits'],dependencies=b['acceptances']+[final423],protected=i['protected'],retainedFailures=[pin(a/'NativeGenuineStream467Compared/failure.json'),pin(a/'NativeGenuineStream467Compared/repeat-0.stderr.log'),pin(a/'NativeGenuineStream467Compared/failed-main467.cpp'),pin(a/'NativeGenuineStream467Compared/failed-bridge467.cpp'),pin(a/'NativeGenuineStream467Compared/failed-prepare467.py'),pin(a/'NativeGenuineStream467PublicationRejected/failure.json'),pin(a/'NativeGenuineStream467PublicationRejected/result.txt')],productionFactoryInstalled=False,limitations=['Complete genuine synthetic float streams only; native page/resource/live flags/FPU context/integer output remain separate','Historical untyped and retired scratch payload excluded; current full PCM/state/topology/lifetime compared','No portable managed decoder/live audio/persistence/Unity/production/C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native genuine encoded stream and persistent decoder block';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='46770-instruction block lifecycle census with frozen465headers/464graph/421synthesis/386overlap/422PCM',oracle='8streams/336book constructions/540packets/84224frames/47747064bytes twice; native/public full PCM and historical423 hashes, actual persistent arena and cleanup nearest24,53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Native page/resource/integer decode/live audio/portable integration/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress467:' not in s
note='Progress467: actual encoded headers/shared graph→native block init→persistent packet arena/synthesis/overlap/float PCM→complete native cleanup PASS8streams/336book constructions/540packets/84224frames/47747064bytes twice; historical423 PCM hashes unchanged. No public graph/prototype transplant; current full state/PCM/address topology and allocation/free lifetime checked. Retired/untyped scratch bytes excluded. Reintroduced erroneous count=granule oracle assertion retained and corrected against already-proven native branch. Evidence:Tools/Artifacts/CombatC3Animated/NativeGenuineStream467Acceptance.json; Doc/NativeCodecGenuineStream.md. Next genuine integer decode/resource ownership and portable/live audio integration. Shipping/checkpoints/originals unchanged; factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS scoped genuine stream467 published; C3 remains open')
