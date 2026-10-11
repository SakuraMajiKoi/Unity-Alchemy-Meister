"""Publish the native 0x28 stripe transition (0041B150/0043CE80/0043D6B0/00411A40 bit0x10) and SC0000 target occurrences to the 0x223 frontier (509);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeStripe509Final2';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart509-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,66,2));DRAINED=list(range(1,64,2))
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart509-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SC0000_STRIPE_TRANSITION_TO_0x223_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop InvalidOperand@SC0000.BIN:85650:Native 0x223 surface-transition target preparation (004862B0 target kind/dimensions) remains unrecovered.'
 assert g['scenarioStop']['global4F6']==109 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['scenarioTextSummary']['refused']==10 and g['scenarioTextSummary']['packets']==148 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==60 and g['ref313E8']==23 and len(g['lineAt'])==58
 assert g['expectedMarks']==MARKS and g['drainedMarks']==DRAINED and g['clickPasses']==[40]+[2]*32 and len(g['msgWaits'])==33 and len(g['msgClicks'])==33 and g['caretFrame']==10 and g['caretFollow']==1
 assert any(w['a5198']&0x200 for w in g['msgWaits']) and all((w['a5198']&~0x4200)==0xC0000000 for w in g['msgWaits'])
 assert g['rubyMeasured']=={'Cx':4,'Cy':8} and [x['StopByteOffset'] for x in g['rubyAt']]==[0x3F68,0x4B44] and all(x['b0']==0 and x['bc']==3 and x['c8']==8 and x['cc']==0 for x in g['rubyAt'])
 v=g['adv'];assert v['ShowCount']==3 and v['TimedShowCount']==60 and v['LineEndCount']==58 and v['history']==119 and v['RevealedRecords']==2771 and v['DoubleByteGlyphs']==5 and v['configWrites']==6 and v['a5198']==0x4000 and v['Native59394']==0 and v['revealTimer']['Duration']==5
 assert v['ruby']['RubyCalls']==2 and v['ruby']['RubyGlyphs']==2 and v['ruby']['RubyBlankLocks']==2
 c=v['caret'];assert c['WaitIndicatorFrames63A04']==32 and c['WaitIndicatorDrawCount']==10 and c['WaitIndicatorEraseCount']==33 and c['NativeMessageWaitCompletions']==33 and c['NativeHostShortSleeps']==137
 t=v['readText'];assert t['sc0000']==DRAINED and t['Count464']==33 and t['Head460']==32 and t['High470']==32 and t['DrainedCount']==32
 s0,s1=g['stripeAt'];assert s0['Mode1FBC']==8 and s0['Count2020']==64 and s0['Stride2024']==16 and s0['timer']==15 and s1['StripeSteps']==80 and s1['LastStripeStep']==2 and s1['FrameCount']==76 and s1['presented']==s1['source'] and s1['diff']==[0,0,0,0] and t['ScriptCount']==1
 q=v['regions'];assert q['Count']==11 and q['ActiveRegionIndex']==-1 and q['LifecycleLatch'] is True and q['OwnerScriptName']=='SC0000.BIN'
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=37 and y['nodeOk'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost509Frame2/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost509Frame2/identity.json'),pin(a/'UnityQueueHost509Frame2/unity-type0-queue-host.json')]
adv=a/'Advance509';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeDbcs508Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeTargetTransition.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeStripe509.ps1','Doc/NativeOpcodeEvidence.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeStripe509Dev{n}/stderr.log') for n in range(1,21) if (a/f'NativeStripe509Dev{n}/stderr.log').exists()]+[pin(a/f'NativeStripe509Dev{n}/native-opening360-frame-budget.json') for n in (10,16)]+[pin(r/f'Tools/Artifacts/WorkflowHygiene/selection/{x}') for x in ('logo-budget-509dev10.json','logo-budget-509dev16.json','unity-advclear-509frame.json')]+[pin(a/'UnityQueueHost509Frame/unity.log'),pin(a/'UnityQueueHost509Frame/identity.json'),pin(a/'NativeStripe509Final/SUPERSEDED.txt'),pin(a/'NativeStripe509Final/identity.json')]
research=[pin(p) for n in sorted(x.name for x in a.iterdir() if x.is_dir() and x.name.startswith('Reviewer509-')) for p in sorted((a/n).glob('*.txt'))+[a/n/'identity.json'] if p.exists()]
research+=[pin(a/'NativeStripe509Dev3/native-gamestart506-scenario.json'),pin(a/'NativeStripe509Dev21/native-gamestart509-scenario.json'),pin(a/'Reviewer507-Tail-00412320-b/function-00411a40.txt')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeStripe509Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SYSTEM4 into SC0000:native 0x28 0041B150 (progress9,direction read twice 0..4,count<1/skip -> 0043A3D0(op1,0),else 0043CE80(op1,op3,op4+8),A5198|=0x10,0044C8C0(op2) on VM+63650,no input flush);0043CE80 D3D modes8/9 (2024=width/count,int[count] -i,present);00411A40 @004124CA bit0x10 pump (44C950,EffectSkipOnClick click forcing,0043D6B0(r) per-stripe r+1 advance,clear on completion,Sleep(0)). SC0000:51B0 (2,15,64,0) mode8 64x16px completes after 75 service passes (steps80>=79) with the final presented backbuffer byte-identical to source target2;cold fresh occurrences for 18 literal kind2 re-creations and helper kind1 slots51..58 (SYSTEM4 table12424 column2). Thirty-three waits (fall-through 0x200/0x4000),60 timed and 2 immediate SC0000 lines,to 0x223@85650 (surface-transition target preparation fails closed). 37 synthetics;RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS (one recorded ADV-clear outlier on the first Unity run).'
limitations=['0x223 surface-transition target preparation (004862B0 target kind/dimensions) not recovered (frontier SC0000:85650)', '0x28 modes10/11 (rows),12 (default failure),direction/division error logging and the 9D738!=1 branch fail closed;00477350 origin offset (B61C==0) not modelled', 'Stripe pixels compared only at completion (final frame equals source);intermediate frames not compared with native video', 'Helper kind1 re-creation beyond one occurrence per table slot fails closed', 'LOGO modal single-pass spikes recurred (d16de98d1263b1313f5d5675,68d4cf47ac3a54316271fc85;cause unproven);Unity ADV texture-clear single-sample outlier e2a0c83a474a480ebce9661a (17.42ms vs p50 0.08ms,no allocation;rerun passed)', 'Synthetic16ms manager clock;production timing host not exercised', 'GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']
delegation=dict(agent='native-reviewer',model='claude-haiku-5-5',question='0041B150/0043CE80/0043D6B0 contracts,00411A40 bit0x10 branch,timer 63650 semantics',
 outcome='verified findings (static);falsified legacy stripe geometry wording;primary re-checked the handler call list,0043D6B0 D3D modes8/9 and the 004124CA branch;unknowns:timer stop flag writers,0x2000 branch interplay,0047DAC0 clip internals',
 artifacts=sorted('Tools/Artifacts/CombatC3Animated/'+x.name for x in a.iterdir() if x.is_dir() and x.name.startswith('Reviewer509-')))
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC0000_STRIPE_TRANSITION_TO_0x223_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=['d16de98d1263b1313f5d5675','68d4cf47ac3a54316271fc85','e2a0c83a474a480ebce9661a'],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC0000 native 0x28 stripe transition and helper target occurrences to the 0x223 frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='0041B150,0043CE80,0043D6B0,0043A3D0,0044C8C0/0044C950,00411A40 @004124CA statically exported (reviewed);siblings 0041AF90/0041B070 noted',
 oracle='Operand/region-derived mode/stride/timer,completion rule steps>=count-1+stride,final presented frame equals source target pixels;state-aware history/immediate/timed oracles',
 managed='SC0000 33 waits and the 0x28 transition to 0x223 twice byte-identical;37 synthetics;--advance PASS',
 unity='Tier2 FrameQueue compile and queue-host suites PASS (rerun after one recorded ADV-clear outlier)',production='not integrated',acceptance='open'),
 blockers='0x223 surface-transition target preparation (004862B0);0x28 row modes;opener 313D8/8140 glyphs;region/auto/voice/backlog wait branches;GameSession and first battle not reached;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress509:' not in s
note='Progress509: the native 0x28 stripe transition (0041B150/0043CE80) now runs on the shared transition object;00411A40 bit0x10 pumps 0043D6B0 on timer VM+63650 and the final presented frame equals the source target. SC0000 target re-creations (18 literal kind2 and the background helper kind1 slots51..58) use cold fresh occurrences. The authentic route reaches 0x223@85650,whose surface-transition target preparation (004862B0) fails closed. Evidence:Tools/Artifacts/CombatC3Animated/NativeStripe509Acceptance.json;contracts:Doc/NativeOpcodeEvidence.md 0x28. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover the canonical native 0x28 striped image transition')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover native 0x223 (004862B0) surface-transition target preparation (target kind/dimensions/creation and failure policy) for the SC0000 background helper @0x85650 on the canonical queue/target owners,then continue SC0000 toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published native 0x28 stripe transition509;C3 open')
