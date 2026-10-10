"""Publish bounded owner preamble proof without native-init/gameplay promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
def refs(q):return [q] if isinstance(q,dict) else q
ip=a/'NativeOggDecode472QualifiedCompared/identity.json';i=read(ip);b=read(r/i['build']['path']);mp=a/'NativeOggDecode472Acceptance.json';assert not mp.exists()
assert i['status']=='PASS_SCOPED_NATIVE_OGG_DECODE_ORACLE'
for q in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+refs(b['generatedIncludes'])+b['audits']+refs(b['acceptances'])+b['responseFiles']+i['baselines']:verify(q)
reports=[]
for n in range(2):
 p=ip.parent/f'repeat-{n}.json';q=read(p);assert q==i['reports'][n]['result'] and q['cases']==16 and q['streams']==32 and q['decodedBooks']==1344 and q['audioPackets']==2160 and q['frames']==336896 and q['preflights']==4224 and q['publications']==2128 and q['integerBytes']==1198080 and q['reads']==112 and q['retirements']==18528 and q['comparedBytes']==183778928 and q['outputSha256']=='0ADFBA86DC6483E98D01C5925DCB17485BF7BF09180CE19659806FBE6BBAC9E8';reports.append(pin(p))
failed=[]
for folder,log in (('NativeOggDecode472Build','x86/build.stdout.log'),('NativeOggDecode472Compared','repeat-0.stdout.log')):
 for name in ('failure.json',log):failed.append(pin(a/folder/name))
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(ip),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Tools/Automation/Prepare-NativeOggDecode472QualifiedRunner.py'),i['runner'],pin(r/'Doc/NativeOggOwnerDecode.md'),pin(Path(__file__))],static=b['audits'],dependencies=refs(b['acceptances'])+i['baselines'],protected=i['protected'],retainedFailures=failed,productionFactoryInstalled=False,limitations=['Complete owned mono/stereo384 fixtures; current typed state only,retired/untyped scratch history excluded','Explicit nearest24/53,conversion0/1,book/residue math0-policy0-conversion1; synthetic cursor/start0 and empty diagnostics','No live context/physical audio/portable managed/persistence/Unity/production/C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native Ogg complete actual owner page packet codec integer EOF rewind';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='47211functions/825instructions/70direct/29indirect; full owner/resource raw PE/Ghidra audit',oracle='16cases/32streams/2160packets/336896frames/1198080S16bytes/183778928compared bytes twice; actual page/packet/arena/codec/integer/refill/EOF/rewind; all467/468 hashes match',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Live init/worker/rewind CPU/FPU/math context,portable managed codec,physical audio/canonical source,persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress472:' not in s
note='Progress472: complete actual native Ogg constructor/resource/header/embedded DSP-block/page-packet/persistent arena/synthesis-overlap/S16/refill/EOF/rewind/destructor PASS16cases/32streams/2160packets/336896frames/2128publications/1198080S16bytes/183778928compared bytes twice. Raw11functions/825instructions/70direct/29indirect; all467 float/468 integer hashes unchanged by explicit tuple mapping. No prepared owner/graph/block transplant; post-EOF poll/unknown storage/retirement checked. Compile metadata collision and runner ordering rejection retained. Explicit math/FPU profiles and synthetic resource/empty diagnostics only. Evidence:Tools/Artifacts/CombatC3Animated/NativeOggDecode472Acceptance.json; Doc/NativeOggOwnerDecode.md. Next licensed codec managed binding and actual live init/worker/rewind context provenance,then canonical physical audio/persistence/Unity. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published complete actual Ogg owner explicit fixture proof only; C3 remains open')
