"""Publish managed physical Sound owner490;retain test-oracle failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'PhysicalSound490Compared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_MANAGED_PHYSICAL_SOUND'
for key in ['reports','binaries','sources','nativeExports','dependencies','protected']:
 for q in i[key]:verify(q)
for q in [i['nativeIid'],i['unity']['report'],i['unity']['log']]:verify(q)
reports=[read(r/q['path']) for q in i['reports']];assert len(reports)==2 and all(x['cases']==4 and x['notifications']==20 for x in reports)
u=read(r/i['unity']['report']['path']);assert u['status']=='PASS_SCOPED_UNITY_MANAGED_PHYSICAL_SOUND' and u['cases']==4 and u['notifications']==20 and u['hostPointerBytes']==8 and i['unity']['checks']==87
failures=[]
for d in ['PhysicalSound490Dev1','PhysicalSound490Dev2','PhysicalSound490Dev3']:failures+=[pin(a/d/'failure.txt'),pin(a/d/'failure-event.json')]
doc=r/'Doc/ManagedPhysicalSound.md';mp=a/'PhysicalSound490Acceptance.json';assert not mp.exists()
scope='Managed0048A710/0048A7B0 bootstrap,0048A570 worker,0048BB00 physical channel with codec489 on owned silence:4 cases/20 actual DirectSound notifications twice on .NET8 and once in Unity editor Mono;sequences,gate counters(incl. drain-stop -1),ring hash and mask equal native485. Diagnostic prezero,gain fixture,owned window,owned retirement order. Not audible audio,canonical startup,persistence,player deployment,gameplay timing,production or C3.'
mp.write_text(json.dumps(dict(status=i['status'],scope=scope,reports=i['reports']+[i['unity']['report'],i['unity']['log'],i['nativeIid']],regressions=[pin(ip)]+i['binaries'],sources=i['sources']+[pin(doc),pin(Path(__file__))],static=i['nativeExports'],dependencies=i['dependencies'],protected=i['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Diagnostic whole-ring prezero and gain fixture;0048B2F0 physical volume mapping unassessed','Owned hidden window and owned bank retirement order;canonical window/startup and native bank destructor not recovered','No persistence,player deployment,audible content or gameplay timing']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Managed physical DirectSound Sound owner';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=scope,stages=dict(native='Pinned0048A710/A7B0/A570/BB00/AF80 exports;IID0059DF70 raw recheck',oracle='Actual native485 physical rows:sequence,counters,ring,mask',managed='4cases/20 physical notifications twice,deterministic equal',unity='87checks editor Mono 4cases/20 notifications',production='not integrated',acceptance='open'),blockers='Gain mapping,canonical window/startup,Sound producer persistence,player deployment and rendered/audible gameplay gates remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress490:' not in s
note='Progress490: managed physical Sound owner. Sys4NativeDirectSoundBank implements0048A710 library load,0048A7B0 device/cooperative/primary/silence/53-event/highest-priority worker and0048A570 wait loop;Sys4NativeDirectSoundChannel implements0048BB00 buffer/notify(IID0059DF70 raw recheck)/quarter positions;Sys4NativeOggSoundFactory wires0048AF80 callbacks. 4cases/20 actual DirectSound notifications twice: every sequence,gate counter(incl. retained drain-stop -1),settled ring hash and mask equal native485;Unity editor Mono same4 cases,87checks. System32-only DSOUND search,fail-closed uncaptured paths and owned bank retirement are documented divergences. Retained test-oracle failures c42baad6800d31af006f8af7,3db3ee0cb79fa7f89a0224e7,5fba1a1821ad2cbba7de3985. Evidence:Tools/Artifacts/CombatC3Animated/PhysicalSound490Acceptance.json;Doc/ManagedPhysicalSound.md. No gain mapping/canonical startup/persistence/audible/gameplay acceptance. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: implement the managed physical DirectSound owner')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover 0048B2F0 physical gain mapping, then version the Sound producer state (bank/channel/ring/codec/worker epochs) for fresh native-timing persistence and join canonical startup (00415A20/00406980→0048A710/0048A7B0) through the game window. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published managed physical Sound490;C3 open')
