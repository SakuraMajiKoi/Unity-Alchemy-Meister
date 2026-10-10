"""Publish portable codec transport489;retain runner/preparation failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'OggCodecWorker489Final/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_PORTABLE_CODEC_TRANSPORT'
for key in ['reports','binaries','sources','dependencies','fixtures','protected']:
 for q in i[key]:verify(q)
for q in [i['unity']['report'],i['unity']['log']]:verify(q)
assert len(i['reports'])==10 and i['unity']['checks']==2290
u=read(r/i['unity']['report']['path']);assert u['status']=='PASS_SCOPED_UNITY_PORTABLE_CODEC_TRANSPORT' and u['cases']==16 and u['streams']==32 and u['editorVersion']=='6000.5.8f1' and u['hostPointerBytes']==8
failures=[]
for d,f in [('OggCodecWorker489Dev1','prepare-failure.txt'),('OggCodecWorker489Compared','runner-failure.txt')]:
 failures+=[pin(a/d/f),pin(a/d/'failure-event.json')]
doc=r/'Doc/NativeOggCodecTransport.md'
mp=a/'OggCodecWorker489Acceptance.json';assert not mp.exists()
scope='Owned native x86 worker489 serves protocol v1 for pinned public codec DLL;accepted474/475/488 reports byte-identical twice through portable client;Unity editor Mono production-mode 16 cases/32 S16 streams versus native473,2290 checks. Not physical audio,refill scheduling,player deployment,canonical Sound,persistence,gameplay timing,production or C3.'
mp.write_text(json.dumps(dict(status=i['status'],scope=scope,reports=i['reports']+[i['unity']['report'],i['unity']['log']],regressions=[pin(ip)]+i['binaries'],sources=i['sources']+[pin(doc),pin(Path(__file__))],dependencies=i['dependencies'],fixtures=i['fixtures'],protected=i['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Synchronous per-call RPC;no audio-refill scheduling or active gameplay timing','Worker and codec DLL deployment in player build unassessed','Physical DirectSound owner,canonical Sound bootstrap and persistence remain open']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Portable owned native x86 Ogg codec transport';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=scope,stages=dict(native='Inherited pinned public codec/native473 contexts and actual484 ring traces',oracle='Accepted474/475/488 reports byte-identical twice',managed='Portable client with native worker;.NET8 hosts twice',unity='2290checks editor Mono production-mode 16cases/32 S16 streams',production='not integrated',acceptance='open'),blockers='Physical DirectSound owner/worker,player deployment,canonical Sound bootstrap,persistence and rendered gameplay gates remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress489:' not in s
note='Progress489: portable codec transport. Owned native x86 worker489 serves frozen474 protocol v1 for the same pinned public codec DLL;Unity-portable Sys4NativeOggCodecWorker pins worker/DLL identity and verifies caller CW0x027F. Accepted474/475/488 reports byte-identical twice through new transport;Unity6000.5.8f1 editor Mono production-mode 16cases/32 S16 streams equal native473,2290checks. Retained failures5a80d39aeec5c4f68f09156a(prepare rebinding) and dac78d03a84ff1af28cd503b(unity.log pinned while held). Evidence:Tools/Artifacts/CombatC3Animated/OggCodecWorker489Acceptance.json;Doc/NativeOggCodecTransport.md. No physical audio/refill scheduling/player deployment/canonical Sound/persistence/gameplay acceptance. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: bind the Unity-verified portable owned channel')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: implement the managed physical DirectSound owner — System32 DSOUND.DLL/DirectSoundCreate per0048A710 and device/cooperative/primary/53-event/worker bootstrap per0048A7B0 — as ISys4NativeSoundChannelDevice plus real DispatchNotification worker, verified against scoped367/371/485 physical evidence; then join channel488/codec489 owners, version them and join canonical startup. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published portable codec transport489;C3 open')
