"""Publish canonical GAMESTART native 0x25 transition to the GAMESTART idle loop (500);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeTransition500Final';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
assert binaries[0]['sha256']==WORKER and binaries[1]['sha256']==DLL
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
IDLE='6C4350618EFB143785266C8B47E75548496EFB6A4A21E3FBB007C0334D721A8A';T2='777248EBE7BF1EC6789558AB5450AA1726BE53D24A3FBF56936F046EC30318F4'
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=54
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
for k in (0,1):
 d=run/f'repeat-{k}';s=read(d/'native-title499-selection.json');t=read(d/'native-gamestart500-transition.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert s['status']=='PASS_SCOPED_TITLE_NEW_GAME_TO_GAMESTART_0x25_SETUP' and (s['selectX'],s['selectY'])==(776,313)
 assert s['releaseStop']=='Waiting' and s['releaseLabel']=='native-transition-requested' and s['StopOpcode']==0x25 and s['StopByteOffset']==0xAC8 and len(s['gsOps'])==14
 assert s['target1Sha']==IDLE==s['presentedSha']==s['titleIdleSha'] and s['target2Sha']==T2 and s['diagnostics']==[] and s['rngUnchanged'] is True
 assert t['status']=='PASS_SCOPED_GAMESTART_TRANSITION_TO_IDLE' and t['drawnAlphas']==list(range(1,226,16)) and t['deviationMax']==[1,1,1,0]
 assert t['finalPresented']==T2==t['target2Sha'] and t['view9D73C']==0 and t['contError'] is None and t['reports']==[] and t['diagnostics']==[] and t['rngUnchanged'] is True
 assert t['idleCallbacks']==list(range(0,64,4)) and len(t['continuation'])==64
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and b['status']=='PASS' and b['frameMaxMs']<=16.67
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost500Frame/identity.json');assert u['status']=='PASS'
for q in u['sources']:verify(q)
reports.append(pin(a/'UnityQueueHost500Frame/identity.json'))
adv=a/'Advance500';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json')]
prior=read(a/'NativeTitleSelect499Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeTargetTransition.cs','Ported Game/Assets/Scripts/Sys4PreparedTargetTransitionHost.cs','Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs','Ported Game/Assets/Scripts/Sys4NativeRangeRenderPass.cs','Ported Game/Assets/Scripts/Sys4TimerState.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeTargetTransitionTests.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeTransition500.ps1']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/'NativeTransition500Dev1/stderr.log'),pin(a/'NativeTransition500Dev1/failure-event.json'),pin(a/'UnityQueueHost500/INVALID.txt'),pin(a/'UnityQueueHost500/identity.json')]
research=[pin(a/f'NativeTransition500Dev{n}/native-gamestart500-transition.json') for n in (2,3,4)]+[pin(a/'NativeTransition500/identity.json')]
mp=a/'NativeTransition500Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from accepted TITLE New Game selection into GAMESTART.BIN:canonical native 0x25(1,2,30)@0xAC8 transcribed from 0041AE80 (flag8,0044C8C0 interval/step16,0043A780 case4 setup,004050F0 flush),the 00411A40@00412445 pump (0044C950 ticks,EffectSkipOnClick) and 0043B180 frames on the shared device/raster owners:18 presents,drawn alphas 1..225 step16 within 1/255 of the ideal blend,final present equals target2 exactly;manager frames gated by 00411E7C (9D73C=0 so none draw);GAMESTART then reaches its idle sleep(1)@0xC34 loop with the 50ms callback every 4th pass. BGM ch11 playing,RNG unchanged,no diagnostics. 54 synthetic transcription checks;twice byte-identical;--advance regression and Unity Tier2 FrameQueue suites PASS.'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_GAMESTART_TRANSITION_TO_IDLE',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Synthetic16ms manager clock and synchronous short-sleep fixture;production timing host not exercised','Copy interlock 9F6E8 and new-picture inputs are false fixtures in the 00411E7C gate','Earlier accepted TITLE passes (362-499) ran ungated manager frames;to be re-run through Sys4NativeFrameRenderGate','Diagnostic mute and owned hidden window;no audible/visual user acceptance','0043A3D0 skip path,window target0x20,B61C==0 and software-device (9D738!=1) branches only synthetic or fail-closed','0x109 cursor transform not modelled','GAMESTART input loop/menu,GameSession and first battle not reached']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Canonical GAMESTART native 0x25 transition to GAMESTART idle loop'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='0041AE80/0043A780 case4/00411A40@00412445 pump/0043B180/0043A3D0 statically transcribed',oracle='Per-frame ideal blend of independently captured target1/target2 pixels;final present equals target2 exactly',managed='54 synthetic checks;twice byte-identical;--advance regression PASS',unity='Tier2 FrameQueue compile and queue-host suites PASS',production='not integrated',acceptance='open'),blockers='GAMESTART input loop/menu,GameSession and first battle not reached;TITLE manager frames not yet gated;persistence,voice manager and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress500:' not in s
note='Progress500: canonical native 0x25 (0041AE80 flag8/timer/step,0043A780 case4 setup,00411A40@00412445 pump with EffectSkipOnClick,0043B180 frames,0043A3D0 skip) on the shared device/raster owners cross-fades GAMESTART target1->target2 in 18 presents (alphas 1..225 step16,within 1/255 of the ideal blend,final equals target2 exactly) under the 00411E7C frame gate (9D73C=0) and reaches the GAMESTART idle sleep(1)@0xC34 loop with its 50ms callback. BGM playing,RNG unchanged,no diagnostics;54 synthetic checks;twice byte-identical;--advance and Unity Tier2 PASS. Retained 31b6149c95226bd7fb479ca6;UnityQueueHost500 INVALID (runner flag). Evidence:Tools/Artifacts/CombatC3Animated/NativeTransition500Acceptance.json. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: implement canonical native 0x25 (handler 0041AE80')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: continue GAMESTART from its idle sleep(1)@0xC34 loop:recover its authored callback/hit arrays and menu (never protected content),inject the authentic New Game/route choice only through Sys4InputSnapshot toward the first GameSession and battle;re-run the TITLE path through Sys4NativeFrameRenderGate instead of ungated manager frames;separately characterize label_FE attract-OP restart. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published GAMESTART native 0x25 transition500;C3 open')
