"""Publish canonical native 0x22/0x24 fade owners and the GAMESTART Start hover to the native 0x71 frontier (501);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeStart501Final2';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
assert binaries[0]['sha256']==WORKER and binaries[1]['sha256']==DLL
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
IDLE='6C4350618EFB143785266C8B47E75548496EFB6A4A21E3FBB007C0334D721A8A';T2='777248EBE7BF1EC6789558AB5450AA1726BE53D24A3FBF56936F046EC30318F4'
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart501-start.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
for k in (0,1):
 d=run/f'repeat-{k}';s=read(d/'native-title499-selection.json');t=read(d/'native-gamestart500-transition.json');g=read(d/'native-gamestart501-start.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert s['status']=='PASS_SCOPED_TITLE_NEW_GAME_TO_GAMESTART_0x25_SETUP' and s['target1Sha']==IDLE and s['target2Sha']==T2 and s['rngUnchanged'] is True
 assert t['status']=='PASS_SCOPED_GAMESTART_TRANSITION_TO_IDLE' and t['finalPresented']==T2 and t['drawnAlphas']==list(range(1,226,16))
 assert g['status']=='PASS_SCOPED_GAMESTART_START_HOVER_TO_0x71_FRONTIER' and (g['gsX'],g['gsY'])==(734,401)
 assert g['hoverLocals']=={'l3F5':0,'l3ED':734,'l3EE':401,'l3F4':0,'l3F3':16} and g['gsLastDepth']==2
 assert g['reset71']=={'FreshBlockOwnership':True,'ReadTextSkipEnabled':False,'NativeHostCallbackActive':False,'BlockResetCount':9}
 assert g['gsError']=='InvalidOperationException:GAMESTART stop UnsupportedOpcode@GAMESTART.BIN:6244:op_71' and g['gsTrace'][-2:]==[[0x6230,0x1F7],[0x6244,0x71]]
 assert g['fadeMode']==4 and g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24 and b['evidenceReadMaxMs']>0
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost501Frame/identity.json');assert u['status']=='PASS'
for q in u['sources']:verify(q)
reports.append(pin(a/'UnityQueueHost501Frame/identity.json'))
adv=a/'Advance501';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json')]
prior=read(a/'NativeTransition500Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeTargetTransition.cs','Ported Game/Assets/Scripts/Sys4PreparedTargetTransitionHost.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4NativeAdvLayouts.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeTargetTransitionTests.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeStart501.ps1']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/'NativeStart501/stderr-0.log'),pin(a/'NativeStart501/failure-event.json'),pin(a/'NativeStart501Final/stderr-1.log'),pin(a/'NativeStart501Final/failure-event.json'),pin(a/'NativeStart501BudgetDiag3/repeat-1/native-title364-frame-budget.json'),pin(a/'NativeStart501BudgetDiag3/failure-event.json')]
research=[pin(a/'NativeStart501Dev1/run/native-gamestart501-start.json'),pin(a/'NativeStart501BudgetDiag2/repeat-0/native-title364-frame-budget.json'),pin(a/'NativeStart501BudgetDiag/repeat-0/native-title364-frame-budget.json')]
mp=a/'NativeStart501Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute):canonical native 0x22/0x24 (0041AB80/0041AD80 mode1/3:flag8,0044C8C0 interval/step,0043A780 cases1/3 opaque source frame then source0x20 create 00481FB0->0047D980 and 0047F960 fill black/white,0043B180 blend and 0047B6B0 release,inline flush) on the shared device/raster owners,synthetic only (1092 transcription checks);canonical 0x21/0x28 fail closed instead of legacy. Authentic GAMESTART Start path authors 0x1F8(1,1024,576,2) then 0x24(1,80)@0x67AC. In-player Sys4InputSnapshot hover at the authored item0 centre (734,401) makes the 50ms mouse callback 0x12E hit-test select item0 (3F5=0) and enter hover routine word0x187D,which executes 0x1F7(200,1) then reaches native 0x71(1)@0x6244 inside the nested GAMESTART call-script (external depth2,no host-callback frame,fresh blocks,ReadTextSkip off);the canonical 0x71 owner models only the root-context pristine reset so the VM fails closed. TITLE idle budget now excludes the probe-owned evidence readback (timed separately):max 1.72ms. BGM ch11 playing,RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS.'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_GAMESTART_START_HOVER_TO_0x71_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['0x22/0x24 authentic call site (GAMESTART 0x24(1,80)@0x67AC) not yet reached;fade proof is synthetic only','0043A3D0 skip to window target,source0x20 create/fill failure logging and B61C==0/software-device branches fail closed','Native per-context script records (VM+57FA0 stride0x78:57FB4/57FB8/5800C/58014) and nested/ReadTextSkip 0x71 unrecovered','GSMES description text (0x6E/0x6F/0x72 glyph/reset/read-text ownership) unrecovered','Synthetic16ms manager clock and synchronous short-sleep fixture;production timing host not exercised','Budget excludes probe evidence readback (2.36MB raster.Read per present,up to ~15ms);Unity presentation cost measured separately by Unity suites','Earlier TITLE passes ran ungated manager frames','GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Canonical native 0x22/0x24 fade owners and GAMESTART Start hover to native 0x71 frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='0041AB80/0041AD80,0043A780 cases1/3,0043B180 cases1/3,0047D980/0047F960/0047B6B0 statically transcribed;0041C620 0x71 root path only',oracle='Synthetic per-frame blend against black/white fill;authentic hit arrays recomputed independently for the hover point',managed='1092 synthetic checks;GAMESTART hover twice byte-identical;--advance regression PASS',unity='Tier2 FrameQueue compile and queue-host suites PASS',production='not integrated',acceptance='open'),blockers='Nested-context native 0x71 (57FA0 per-context records,ReadTextSkip) and GSMES text opcodes 0x6E/0x6F/0x72 unrecovered;authentic 0x24 fade,GameSession and first battle not reached;persistence,voice manager and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress501:' not in s
note='Progress501: canonical native 0x22/0x24 (0041AB80/0041AD80;0043A780/0043B180 cases1/3 through source0x20 create/fill/release on the shared owners) proven synthetically (1092 checks);canonical 0x21/0x28 fail closed. GAMESTART Start hover via Sys4InputSnapshot at authored item0 (734,401) selects item0 in the 50ms callback and reaches hover routine 0x187D:0x1F7 then native 0x71@0x6244 inside the nested call-script (depth2),where the root-only 0x71 owner fails closed. TITLE idle budget corrected to exclude the probe-owned evidence readback (max 1.72ms;readback timed separately). Retained 6601bce6bf039307e571d62b (oracle assumption),50d4f750f246445fe5a4712f and 42aa89b79e312bec9e379285 (budget breach;cause proven for the latter only). Evidence:Tools/Artifacts/CombatC3Animated/NativeStart501Acceptance.json. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: continue GAMESTART from its idle sleep(1)@0xC34 loop')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover native script-context records (VM+57FA0 stride0x78;call-script/callback switching) and nested native 0x71 (0041C620 with 00454A80/0046FB90/0046E410/0046EBA0,ReadTextSkip branch),then the GSMES description text path (0x6E/0x6F/0x72),so the GAMESTART Start hover completes;then press/release Start through Sys4InputSnapshot to the authentic 0x24(1,80) fade and onward to UNITECH,prologue,GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published 0x22/0x24 owners and GAMESTART hover 0x71 frontier501;C3 open')
