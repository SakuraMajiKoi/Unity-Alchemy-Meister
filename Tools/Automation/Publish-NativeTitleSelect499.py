"""Publish canonical TITLE New Game selection to GAMESTART fail-closed 0x25 frontier (499);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeTitleSelect499';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
assert binaries[0]['sha256']==WORKER and binaries[1]['sha256']==DLL
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
IDLE='6C4350618EFB143785266C8B47E75548496EFB6A4A21E3FBB007C0334D721A8A';T2='777248EBE7BF1EC6789558AB5450AA1726BE53D24A3FBF56936F046EC30318F4'
reports=[pin(run/'identity.json')]
names=['native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title364-menu.json','native-title364-frame-budget.json','native-title362-prefix.json']
for n in ('native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json'):assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
for k in (0,1):
 d=run/f'repeat-{k}';s=read(d/'native-title499-selection.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert s['status']=='PASS_SCOPED_TITLE_NEW_GAME_TO_GAMESTART_0x25' and (s['selectX'],s['selectY'])==(776,313)
 assert s['selection'][0]['phase']=='hover' and s['selection'][-1]['local35']==1
 assert s['releaseStop']=='InvalidOperand' and s['StopOpcode']==0x25 and s['StopByteOffset']==0xAC8 and len(s['gsOps'])==14
 assert s['target1Sha']==IDLE==s['presentedSha']==s['titleIdleSha'] and s['target2Sha']==T2
 assert s['se1']==17648 and s['se2']==0x3443 and s['bgm11']==1 and s['attenuations']==[[1,0],[11,0],[2,0],[1,0]] and s['diagnostics']==[] and s['rngUnchanged'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==7 and b['status']=='PASS' and b['frameMaxMs']<=16.67
 reports+=[pin(d/n) for n in names]
u=read(a/'UnityQueueHost499/identity.json');assert u['status']=='PASS'
for q in u['sources']:verify(q)
reports.append(pin(a/'UnityQueueHost499/identity.json'))
reports.append(pin(a/'InputProgress499Advance/stdout.log'))
prior=read(a/'NativeSoundRoutes496Acceptance.json')
for q in prior['protected']:verify(q)
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Probes/CombatBoundaryProbe/NativeStartupSound.cs','Tools/Automation/Test-NativeTitleSelect499.ps1','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4PreparedType0QueueHost.cs']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[]
for d in ('NativeTitleSelect499Dev6','NativeTitleSelect499Dev7'):failures+=[pin(a/d/'stderr.log'),pin(a/d/'failure-event.json')]
failures+=[pin(a/'InputProgress499Contracts/stderr.log'),pin(a/'InputProgress499Contracts/failure-event.json'),pin(a/'NativeTitleSelect499Dev10/INVALID.txt')]
research=[pin(a/f'NativeTitleSelect499Dev{n}/native-title364-menu.json') for n in (1,2,3,4,5,8,9,11,12)]
mp=a/'NativeTitleSelect499Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from the accepted TITLE idle loop:authored New Game point (item0 centre 776,313 from TITLE hit arrays,inside only item0;protected item2 never selected) injected solely through in-player Sys4InputSnapshot hover/press/release;authored callbacks hit-test,latch local35 bit0 and run the release branch:SE17648 loads ch1,TITLE hands off to GAMESTART.BIN whose prologue creates targets1/2,0x20D/0x20E/0x20C captures (target1 equals presented TITLE exactly,target2 distinct prepared image17651 scene) and stops fail-closed at canonical native 0x25@0xAC8 (not modelled). BGM ch11 playing,RNG unchanged,no diagnostics. Twice byte-identical;--advance regression and Unity Tier2 queue-host suites PASS.'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_TITLE_NEW_GAME_TO_GAMESTART_0x25',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Synthetic16ms manager clock and synchronous short-sleep fixture;production timing host not exercised','Diagnostic mute and owned hidden window;no audible/visual user acceptance','0x109 cursor transform not modelled;selection point derived from authored hit arrays','GAMESTART image17651 prepared as a setup fixture through the canonical cached-image owner','Canonical native 0x25 transition not modelled:the VM fails closed at GAMESTART@0xAC8','0x21/0x22/0x24 canonical behaviour on this path not independently assessed','Test-NativeTitleMenu498.ps1 superseded (TITLE path now prepares 7 images)']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Canonical TITLE New Game selection to GAMESTART 0x25 frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='Authored TITLE callbacks/release branch and GAMESTART prologue bytecode;0x25 handler 0041AE80 statically identified',oracle='target1 equals independently captured presented TITLE pixels;authored hit arrays bound the selection point',managed='Twice byte-identical;--advance regression PASS',unity='Tier2 compile and queue-host suites PASS',production='not integrated',acceptance='open'),blockers='Canonical native 0x25 (0041AE80/0043A780 case4/00411A40 pump/0043B180) not modelled;GAMESTART input loop,GameSession and first battle not reached;persistence,voice manager and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress499:' not in s
note='Progress499: authentic TITLE New Game selection (authored item0 centre 776,313;never protected item2) injected only through the in-player Sys4InputSnapshot;authored hover/press/release callbacks latch local35 and run the release branch:SE17648 ch1,GAMESTART.BIN prologue creates targets1/2 and captures (target1 equals presented TITLE exactly),then fails closed at canonical native 0x25@0xAC8. BGM playing,RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 PASS. Retained e4e12752bb318707ad6baf6a,20da5a42dcf1cad1b24f6161,1990a70f57aa486a86bb1379;Dev10 INVALID (stale binary). Evidence:Tools/Artifacts/CombatC3Animated/NativeTitleSelect499Acceptance.json. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: inject an authentic in-player TITLE menu selection (New Game)')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: implement canonical native 0x25 (handler 0041AE80:flag8,timer 0044C8C0/0044C950 interval arg3<=64?arg3:arg3/16,0043A780 case4 src/dst crossfade,00411A40 pump with EffectSkipOnClick 0x10 skip,0043B180 alpha step16 frames,0043A3D0 skip path,004050F0 input flush) on the canonical device/raster owners,then continue GAMESTART past @0xAC8 to its input loop and menu toward the first GameSession/battle;separately characterize label_FE attract-OP restart. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published TITLE New Game selection499;C3 open')
