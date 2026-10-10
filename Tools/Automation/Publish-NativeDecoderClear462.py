"""One-shot scoped decoder retirement proof; no production/C3 promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeDecoderClear462Compared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeDecoderClear462Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_DECODER_CLEAR_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+b['generatedIncludes']+b['audits']+b['acceptances']+b['responseFiles']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==1056 and q['comparedBytes']==214560 and q['outputSha256']=='0E83F08A3F6C1B921AD04A1822F487D0AA8F6E028AE3417739DEF8AE31C70501';reports.append(pin(p))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Doc/NativeCodecDecoderRetirement.md'),pin(Path(__file__))],static=b['audits'],dependencies=b['acceptances'],protected=i['protected'],retainedFailures=[pin(a/'NativeSharedDecoder462ArgumentRejected/result.json')],productionFactoryInstalled=False,limitations=['Prepared leaf/packet/bitrate and empty DSP/backend graphs only; actual shared construction/populated DSP teardown and encode allocation provenance excluded','Full headers/floor0/live context/audio/persistence/Unity/production/C3 open']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native decoder retirement leaves and empty DSP ownership';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='462366instructions/42direct+2indirect/48branches; native MDCT/FFT/bitwriter/bitrate/DSP clear',oracle='1056cases/214560bytes twice; full public and independent zero/retirement/NULL/idempotence models nearest24,53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Actual shared DSP construction/populated retirement/full headers/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress462:' not in s
note='Progress462: native decoder46D7C0 calls DSPclear5479D0; full366instruction/42direct+2indirect/48branch retirement census, actualMDCT20/FFT12/bitwriter20/bitrate104 and emptyDSP112/backend184 clear PASS1056cases/214560bytes twice nearest24/53. Full public bytes and independent zero/allocation-index/free-order/NULL/idempotence models. Populated DSP/floor-residue/transform/window/PCM/shared books remain separate. Export argument-binding rejection retained; no462build/native failures. Evidence:Tools/Artifacts/CombatC3Animated/NativeDecoderClear462Acceptance.json; Doc/NativeCodecDecoderRetirement.md. Next actual460parsed setup→547630/547C10 shared DSP→complete populated retirement, plus outer header dispatch and live owner integration. Shipping/checkpoints/originals unchanged; factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS scoped decoder retirement462 published; C3 remains open')
