"""Publish scoped Unity owned-channel proof after license refresh;retain exit198 failure."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
prior=a/'ManagedSoundChannel488Acceptance.json';pm=read(prior)
for key in ['sources','protected','pendingUnitySources','retainedFailures']:
 for q in pm[key]:
  if q['path']!='Doc/NativeSoundOwnedChannel.md':verify(q)  # revised and repinned by this publication
u=a/'ManagedSoundChannel488UnityRetry1';ip=u/'identity.json';i=read(ip)
assert read(u/'process.json')['exitCode']==0 and not read(u/'process.json')['timedOut']
rep=read(r/i['report']['path']);verify(i['report'])
assert rep['status']=='PASS_SCOPED_UNITY_OWNED_SOUND_CHANNEL' and rep['cases']==2 and rep['checks']==16 and rep['editorVersion']=='6000.5.8f1'
assert {q['sha256'] for q in pm['pendingUnitySources']}=={i['probe']['sha256'],i['runner']['sha256']}
for q in i['sources']+i['protected']+[i['probe'],i['runner']]:verify(q)
log=(u/'unity.log').read_text(encoding='utf-8-sig',errors='replace');assert 'error CS' not in log and 'No valid Unity Editor license found' not in log
scope=rep['scope']
mp=a/'ManagedSoundChannel488UnityAcceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=rep['status'],scope=scope,editorVersion=rep['editorVersion'],reports=[i['report'],pin(u/'process.json'),pin(u/'unity.log'),pin(ip)],assembly=i['assembly'],sources=i['sources']+[i['probe'],i['runner'],pin(r/'Doc/NativeSoundOwnedChannel.md'),pin(Path(__file__))],dependencies=[pin(prior)],protected=i['protected'],retainedFailures=pm['retainedFailures'],productionFactoryInstalled=False,limitations=['Unity editor host batch execution only;synthetic EOF decoder and memory device callbacks','No physical DirectSound/notification,portable codec transport,rendered or audible output','Exit198 license occurrence retained unresolved;later pass does not establish cause','No persistence,canonical GameSession factory,gameplay or C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Unity host owned Sound channel setup and retirement';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=scope,stages=dict(native='Inherited pinned actual484 setup/lifetime via488',oracle='Inherited488 native retirement order;probe-local checks',managed='Inherited488 portable channel16033checks twice',unity='2cases/16checks scoped editor-host pass after license refresh;prior exit198 retained',production='not integrated',acceptance='open'),blockers='Physical device/notification and portable codec transport,13-channel bootstrap,persistence,canonical GameSession and rendered gameplay gates remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress488U:' not in s
note='Progress488U: after Unity Personal entitlement refresh the unchanged pinned488 runner/probe ran once in fresh ManagedSoundChannel488UnityRetry1:exit0,PASS_SCOPED_UNITY_OWNED_SOUND_CHANNEL 2cases/16checks on6000.5.8f1. Scope Unity editor-host channel setup/native destructor ownership with synthetic decoder/memory device only. Exit198 occurrence23c8d548e376a9e07dd85425 retained unresolved. Raw age.exe48BB39..45 independently rechecked:ring=(avg&0x3fffffff)<<1 via add/add/shr. Evidence:Tools/Artifacts/CombatC3Animated/ManagedSoundChannel488UnityAcceptance.json;Doc/NativeSoundOwnedChannel.md. No physical/codec transport/persistence/canonical/gameplay acceptance. C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: after Unity6000.5.8f1 license refresh')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: bind the Unity-verified portable owned channel to real managed physical device/notification owners and portable codec transport, version those owners, and join canonical startup. Genuine synthesis/ring/load/lifetime have scoped proofs486–488 and488U Unity editor-host execution; full physical/canonical/save/gameplay acceptance remains open. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published scoped Unity owned-channel proof;C3 open')
