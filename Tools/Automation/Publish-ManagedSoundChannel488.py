"""Publish portable channel logic;retain blocked actual Unity execution."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'ManagedSoundChannel488Compared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_PORTABLE_MANAGED_SOUND_CHANNEL'
for key in ['sources','dependencies','fixtures','protected','reports','binaries']:
 for q in i[key]:verify(q)
verify(i['runner'])
reports=[read(r/q['path']) for q in i['reports']];assert len(reports)==2 and reports[0]==reports[1]
expected=dict(cases=32,actions=96,notifications=48,decodeCalls=7544,positive=7344,totalBytes=4845568,rewinds=200,checks=16033)
assert all(reports[0][k]==v for k,v in expected.items())
bp=a/'ManagedSoundChannel488Portable/identity.json';b=read(bp);assert b['status']=='PASS_SCOPED_NETSTANDARD21_SOUND_CHANNEL_BUILD'
for q in b['sources']+b['protected']+[b['binary'],b['runner']]:verify(q)
up=a/'ManagedSoundChannel488Unity';assert read(up/'process.json')['exitCode']==198 and 'No valid Unity Editor license found.' in (up/'unity.log').read_text(encoding='utf-8-sig')
mp=a/'ManagedSoundChannel488Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=i['reports'],regressions=[pin(ip)]+i['binaries']+[pin(bp),b['binary']],sources=i['sources']+[i['runner'],b['runner'],pin(r/'Doc/NativeSoundOwnedChannel.md'),pin(Path(__file__))],dependencies=i['dependencies'],fixtures=i['fixtures'],protected=i['protected'],retainedFailures=[pin(up/'failure-event.json'),pin(up/'unity.log')],pendingUnitySources=[pin(r/'Ported Game/Assets/Editor/NativeSoundOwnedChannelProbe.cs'),pin(r/'Tools/Automation/Test-UnitySoundChannel488.ps1')],productionFactoryInstalled=False,limitations=['Healthy fresh Ogg channel only;reprepare,seek,RIFF/AOGG and device error outputs unassessed','Typed memory device callbacks;physical buffer/notification and portable codec transport remain unbound','netstandard2.1 compiler proof only;actual Unity editor exit198/license failure before execution','No producer persistence,canonical GameSession factory,rendered gameplay or C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Portable C# genuine Sound channel preparation and retirement';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Pinned actual484 setup/refill/lifetime and375 load contract',oracle='32actual484 ring traces;native retirement callback order twice per case',managed='New portable C# channel,genuine codec/load/replacement/unload16033checks twice;ten-file netstandard2.1 compile',unity='blocked:editor exit198/no valid license before compilation or probe execution',production='not integrated',acceptance='open'),blockers='Refresh Unity6000.5.8f1 license;physical device/notification and codec transport,13-channel/bootstrap/persistence/canonical GameSession/rendered gameplay gates remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress488:' not in s
note='Progress488: new portable C# Sys4NativeSoundOwnedChannel joins fresh proven Ogg format/preparation,existing playback/refill and native physical/decoder retirement through explicit capabilities. PASS twice32actual484 traces/7544decode calls/4845568S16bytes/16033checks,including literal Stop/buffer/notify/decoder order twice per case. Ten-file netstandard2.1 build PASS. Actual Unity6000.5.8f1 attempt exits198 before compilation/execution:No valid Unity Editor license found,zero matching entitlements. Retained failure23c8d548e376a9e07dd85425;prepared Unity probe remains unexecuted,license refresh requested. No physical/device-error/reprepare/seek/RIFF/AOGG/codec transport/persistence/canonical factory or gameplay acceptance. Evidence:Tools/Artifacts/CombatC3Animated/ManagedSoundChannel488Acceptance.json;Doc/NativeSoundOwnedChannel.md. Next fresh scoped Unity proof after license refresh,then physical device/notification/portable codec ownership and persistence/canonical activation. Factory off/Shipping/protected saves/originals unchanged/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS published portable owned-channel logic;Unity blocked,C3 open')
