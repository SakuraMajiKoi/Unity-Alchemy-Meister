"""Publish SC0000 cold scenario images/glyph packets and the timed 0x6E reveal (0041C410/004070A0/44C8C0/44C9C0) to the 0x72 frontier (505);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeScenario505Final2';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart505-scenario.json','native-adv-text505-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart505-scenario.json');y=read(d/'native-adv-text505-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SC0000_TIMED_TEXT_TO_WAIT_FOR_INPUT_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop UnsupportedOpcode@SC0000.BIN:3518:wait-for-input'
 assert g['scenarioStop']['global4F6']==109 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['timedPasses']==g['timedLengths']==[63,18]
 v=g['adv'];assert v['TimedShowCount']==2 and v['RevealedRecords']==122 and v['a5198']==0 and v['Native59394']==0 and v['revealTimer']['Duration']==5
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=21 and y['nodeOk'] is True and len(y['preflight'])==3
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost505Frame/identity.json');assert u['status']=='PASS'
for q in u['sources']:verify(q)
reports.append(pin(a/'UnityQueueHost505Frame/identity.json'))
adv=a/'Advance505';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json')]
prior=read(a/'NativeFont504Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Scripts/Sys4NativeInputCallbacks.cs','Ported Game/Assets/Scripts/Sys4TimerState.cs','Ported Game/Assets/Scripts/Sys4NativeDeadlineTimer.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeScenario505.ps1','Doc/NativeAdvText.md','Doc/NativeOpcodeEvidence.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeScenario505Dev{n}/stderr.log') for n in (1,2,3,4,5,6,8,9,10,11)]+[pin(a/'NativeScenario505Dev10/native-opening360-frame-budget.json'),pin(a/'NativeScenario505Final/INVALID-TEST-EXPECTATION.txt')]
research=[pin(p) for n in ('NativeReveal505Fields','NativeReveal505Fields2','NativeReveal505Funcs','NativeReveal505Funcs2','NativeReveal505Driver','NativeReveal505Frame','NativeWait505Op72') for p in sorted((a/n).glob('*.txt'))+[a/n/'identity.json']]
research+=[pin(a/'NativeAdv502Context/function-0041c410.txt')]+[pin(a/f'NativeScenario505Dev{n}/stdout.log') for n in (12,13,14)]+[pin(a/f'NativeScenario505Dev{n}/native-scenario505-preparation-timing.json') for n in (13,14)]+[pin(run/f'repeat-{k}/native-scenario505-preparation-timing.json') for k in (0,1)]
mp=a/'NativeScenario505Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through the SYSTEM4 ADV loop into SC0000:cold setup-time preparation of the SC0000 picture vocabulary (125 literal FD41B images through 0x1F9 FD41B/FD437/local0=-1 at 0x84074/0x853F0;opaque hashes only) and single-byte glyph packets for its 1474 0x6E literals (DBCS lines fail closed);timed 0x6E 0041C410 (speed5:45B710 draw,A5198 0x20000000,71F2C,44C8C0 on 6390C) routes the next instruction to wait;00411A40 pass driver 004070A0 (9D738==1) reveals one 450AC0 record per due 44C9C0 period (63/18 passes equal literal byte lengths at the 16ms manager clock),click edge 0x10 completes with the 59394 latch,held skip 0x40/71F1C;then 0x6F and the 0x72 wait-for-input frontier (0041C780 caret/auto/voice owners) fails closed. 21 synthetics;RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS.'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SYSTEM4_ADV_LOOP_TO_SC0000_IMAGE_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,failureIds=['25c7084482d4fe4a40deaf13'],productionFactoryInstalled=False,limitations=['Scenario images prepared cold (125 images,57.7 Mpx,about 2s setup,~231MB RGBA resident);native loads synchronously at 0x1F9;memory policy for the full scenario corpus undecided','DBCS glyph ownership (44C ascent/45C560) unrecovered:1586 node x literal refusals in SC0000','Sleep(14E98) per-pass path (9D738!=1),AdvanceMesOnWheel=1 wheel branch and ReadTextSkip fail closed','0x72 wait-for-input (0041C780) and caret/auto/voice owners not implemented (frontier)','LOGO modal single-pass budget spike recurred once (25c7084482d4fe4a40deaf13,cause unproven;same family as 503 dev7)','Synthetic16ms manager clock;production timing host not exercised','GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC0000 scenario image vocabulary and timed text reveal to the 0x72 wait frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='0041C410 timed branch,004070A0 pass driver,0044C8C0/0044C9C0 timer,00411A40 @004127BE dispatch,0041C780 (0x72) statically exported;A5198/6390C/71F2C/9D738/71F1C/59394/1C34 field scans;imports Sleep/timeGetTime and wheel keys resolved read-only',oracle='Independent pass/length oracle (one 450AC0 record per due 5ms period at 16ms passes);SC0000 picture routine site checks',managed='SC0000 timed dialogue to 0x72 twice byte-identical;21 synthetics (per-pass reveal,click completion,59394 latch);--advance regression PASS',unity='Tier2 FrameQueue compile and queue-host suites PASS',production='not integrated',acceptance='open'),blockers='0x72 wait-for-input (0041C780:caret 452730,0x80000000/0x40000000 timers,auto 63784,voice 7209C);DBCS glyph ownership;scenario image memory policy;GameSession and first battle not reached;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress505:' not in s
note='Progress505: SC0000 picture vocabulary (125 literal FD41B images through the 0x1F9 routine) and single-byte 0x6E glyph packets are prepared cold;the timed 0x6E (0041C410 speed5) draws via 45B710,sets A5198 0x20000000 and arms the 44C8C0 timer,and the 00411A40 pass driver 004070A0 reveals one 450AC0 record per due 44C9C0 period (click edge completes;59394 latch) on the same VM/text/layout/font owners. The authentic route now runs SC0000 timed dialogue 0x6E/0x6F/0x6E to 0x72 wait-for-input,which fails closed. Evidence:Tools/Artifacts/CombatC3Animated/NativeScenario505Acceptance.json;contracts:Doc/NativeAdvText.md. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: establish evidence-backed SC0000 scenario image preparation')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover native 0x72 wait-for-input (0041C780) on the canonical owners:466200/13DC skip input,7209C voice dispatch,452730 caret record (63A04,0x2BC/0x1B1 indicator),A5198 0x80000000 click wait and the 0x40000000 caret timer (63928,44C8F0),the 59390 auto-mode timer (63784) and the 00411A40 pass branches that service them,then continue SC0000 dialogue toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published SC0000 scenario images and timed text reveal505;C3 open')
