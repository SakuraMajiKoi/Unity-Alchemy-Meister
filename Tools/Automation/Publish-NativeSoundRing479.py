"""Publish full static Sound ring family; no execution-stage promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
q=read(a/'NativeSoundRing479Audit.json');assert q['status']=='PASS_STATIC_NATIVE_SOUND_RING_FAMILY_AUDIT' and q['functionCount']==6 and q['instructionCount']==707 and len(q['directCalls'])==38 and len(q['indirectCalls'])==36 and len(q['branches'])==50
for ref in q['evidence']:assert pin(r/ref['path'])['sha256']==ref['sha256'].upper()
mp=a/'NativeSoundRing479StaticAcceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=q['status'],scope=q['scope'],reports=[],static=[pin(a/'NativeSoundRing479Audit.json')],sources=q['evidence']+[pin(r/'Doc/NativeSoundRingFamily.md'),pin(Path(__file__))],retainedFailures=['16188014188b2c3c1f19c7e4','11bd54cf944b9ba461712a72','b87d305362683321637bdf7e','6ca9c5b3da29344c856effdf'],productionFactoryInstalled=False),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native Sound buffer constructor stop start and ring refill complete static family';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=q['scope'],stages=dict(native='Static raw/Ghidra six-function707instruction/38direct/36indirect/50branch audit only',oracle='not exercised',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Actual constructor/start/Stop/ring/virtual buffer/decoder/counter/error/lost-buffer/lifetime execution;genuine codec/worker/physical Sound/canonical bootstrap/persistence/Unity/C3 open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress479:' not in s
note='Progress479: complete nativeSound buffer/base constructor48B400/48C070/4034C0,Stop48B500,Start48BD20,ringRefill48B5D0 raw/Ghidra audit PASS6functions/707instructions/38direct/36indirect/50branches. Static only,no native/managed/Unity execution. Native synchronous prefill1/2/3 precedesPlay;decoder virtual/current-context rewind/leftover/drain and unusual retained nonnegative counter decrement remain real ownership gates. Four audit rejections retained;SETE alias,indexedLEA arithmetic/sixFS operands,base-vtable instruction4034C2 corrected against actual operands. Evidence:Tools/Artifacts/CombatC3Animated/NativeSoundRing479StaticAcceptance.json;Doc/NativeSoundRingFamily.md. Next actual native family with owned buffer/scripted decoder versus existingC# services,before genuine codec/worker/physical Sound/canonical persistence integration. Shipping/checkpoints/originals unchanged;factory off/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8')
print('PASS published full static native Sound ring family only; execution remains unassessed')
