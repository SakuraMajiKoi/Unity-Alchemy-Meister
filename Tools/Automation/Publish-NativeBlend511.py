"""Publish the native 47DAC0 blend selection, created queue destinations and the first queued type0 transition to the SC0000 wrap frontier (511);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeBlend511Final';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart511-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,70,2));DRAINED=list(range(1,70,2))
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart511-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SC0000_QUEUED_TRANSITION_TO_WRAP_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop InvalidOperand@SC0000.BIN:6184:Native ADV auto line-feed wrap path remains unrecovered.'
 w=g['q21c'];assert w['at']==0x82F1C and w['diff37']==[0,0,0,0] and w['hash51']==w['hash37'] and any(w['diff36'][:3]) and g['scenarioStop']['fd41b']==117
 q=g['q223'];assert q['at']==0x85650 and q['kind36']==2 and q['slot51']==[1024,576,2] and q['created51']==1 and q['resource51']==-1 and q['dirty']==1 and q['commands']==[[52002,0,0,890,51,52001,52000,1,1]]
 assert g['scenarioStop']['global4F6']==109 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['scenarioTextSummary']['refused']==10 and g['scenarioTextSummary']['packets']==148 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==69 and g['ref313E8']==23 and len(g['lineAt'])==63 and len(g['rubyAt'])==6
 assert g['expectedMarks']==MARKS and g['drainedMarks']==DRAINED and g['clickPasses']==[40]+[2]*34 and len(g['msgWaits'])==35 and len(g['msgClicks'])==35 and g['caretFrame']==10 and g['caretFollow']==1
 assert any(w['a5198']&0x200 for w in g['msgWaits']) and all((w['a5198']&~0x4200)==0xC0000000 for w in g['msgWaits'])
 assert g['rubyMeasured']=={'Cx':4,'Cy':8} and [x['StopByteOffset'] for x in g['rubyAt']]==[0x3F68,0x4B44,0x6114,0x6130,0x614C,0x6168] and all(x['b0']==0 and x['bc']==3 and x['c8']==8 and x['cc']==0 for x in g['rubyAt'])
 v=g['adv'];assert v['ShowCount']==4 and v['TimedShowCount']==69 and v['LineEndCount']==62 and v['history']==136 and v['RevealedRecords']==3028 and v['DoubleByteGlyphs']==7 and v['configWrites']==8 and v['a5198']==0 and v['Native59394']==0 and v['revealTimer']['Duration']==5
 assert v['ruby']['RubyCalls']==6 and v['ruby']['RubyGlyphs']==6 and v['ruby']['RubyBlankLocks']==6
 c=v['caret'];assert c['WaitIndicatorFrames63A04']==32 and c['WaitIndicatorDrawCount']==10 and c['WaitIndicatorEraseCount']==35 and c['NativeMessageWaitCompletions']==35 and c['NativeHostShortSleeps']==143
 t=v['readText'];assert t['sc0000']==DRAINED and t['Count464']==35 and t['Head460']==35 and t['High470']==35 and t['DrainedCount']==35
 s0,s1=g['stripeAt'];assert s0['Mode1FBC']==8 and s0['Count2020']==64 and s0['Stride2024']==16 and s0['timer']==15 and s1['StripeSteps']==80 and s1['LastStripeStep']==2 and s1['FrameCount']==76 and s1['presented']==s1['source'] and s1['diff']==[0,0,0,0] and t['ScriptCount']==1
 q=v['regions'];assert q['Count']==11 and q['ActiveRegionIndex']==-1 and q['LifecycleLatch'] is True and q['OwnerScriptName']=='SC0000.BIN'
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=38 and y['nodeOk'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost511Frame/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost511Frame/identity.json'),pin(a/'UnityQueueHost511Frame/unity-type0-queue-host.json')]
adv=a/'Advance511';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeQueue510Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs','Ported Game/Assets/Scripts/Sys4PreparedType0QueueHost.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeRenderTargets.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeBlend511.ps1','Doc/CombatNativeGraphicsWait.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeBlend511Dev{n}/stderr.log') for n in range(1,10) if (a/f'NativeBlend511Dev{n}/stderr.log').exists()]+[pin(a/'NativeBlend511Dev7/native-opening360-frame-budget.json'),pin(r/'Tools/Artifacts/WorkflowHygiene/selection/logo-budget-nativeblend511dev7.json')]
research=[pin(p) for n in ('Reviewer511-dac0-tail',) for p in sorted((a/n).glob('*.txt'))+[a/n/'identity.json'] if p.exists()]
research+=[pin(a/'Reviewer509-Transition28-draw/function-0047dac0.txt'),pin(a/'NativeBlend511Dev5/native-gamestart506-scenario.json'),pin(a/'NativeBlend511Dev10/native-gamestart511-scenario.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeBlend511Acceptance.json';assert not mp.exists()
scope="Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SYSTEM4 into SC0000:4864E0 forwards record+0x30 to 47DAC0;blend switch 1 add,2 ONE/ZERO only for a selected kind1 target (else Begin defaults),3 unmodelled,others no write,then the window override;type0 queue host created-destination composites per cold occurrence key resolved by the slot's current physical target;canonical clear of created selected slots. The 0x223 command composites during the 0x21C wait@82F1C (record52001 blend2 on kind2 slot51 -> defaults) and completes with slot51 byte-identical to target37. Route continues to FD41B=117,six ruby lines,35 waits,to the 0x6E@6184 auto line-feed wrap frontier. 38 synthetics;RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS."
limitations=['45B710 auto line-feed wrap (57C==1 overflow) not recovered (frontier 0x6E@6184)', '47DAC0 blend3 (REVSUBTRACT) and the sprite+0x2C/+0x5C/+0x60 Begin gates not modelled beyond the proven selectors', 'Queued transition intermediate frames not compared with native video (end state only)', 'LOGO modal single-pass spike recurred in Dev7 (466c81c497b224e11024670f;cause unproven)', 'Synthetic16ms manager clock;production timing host not exercised', 'GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']
delegation=dict(agent='native-reviewer',model='claude-haiku-5-5',question='47DAC0 blend parameter render states and record+0x30 forwarding',
 outcome='verified finding (static):blend2 copy is conditional on a selected kind1 target;primary re-checked 0047DE90..0047DED5',
 artifacts=['Tools/Artifacts/CombatC3Animated/Reviewer511-dac0-tail'])
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC0000_QUEUED_TRANSITION_TO_WRAP_FRONTIER',scope=scope,correctsPrior=dict(claim='port selector2 for any record blend2',correction='47DAC0 writes ONE/ZERO for blend2 only on a selected kind1 target;otherwise Begin defaults'),reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=['466c81c497b224e11024670f'],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC0000 queued type0 transition (47DAC0 blend selection,created destinations) to the wrap frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='0047DAC0 blend switch/window override,004864E0 forwarding statically exported (reviewed)',
 oracle='Completed fallback composite end state equals target37 byte-for-byte;route/reveal/history oracles',
 managed='SC0000 through the queued transition to the wrap frontier twice byte-identical;38 synthetics;--advance PASS',
 unity='Tier2 FrameQueue compile and queue-host suites PASS',production='not integrated',acceptance='open'),
 blockers='45B710 auto line-feed wrap;47DAC0 blend3;opener 313D8/8140 glyphs;region/auto/voice/backlog wait branches;GameSession and first battle not reached;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress511:' not in s
note='Progress511: the 47DAC0 blend selection now follows native (blend2 copy only on a selected kind1 target,otherwise sprite Begin defaults;window override for all values);the type0 queue host composites into created (0047D980) destinations via cold per-occurrence owners. The SC0000 0x223 queued fallback transition completes during the 0x21C wait@82F1C with slot51 equal to target37;the route continues to FD41B=117 and stops at the 0x6E@6184 auto line-feed wrap. Evidence:Tools/Artifacts/CombatC3Animated/NativeBlend511Acceptance.json;contracts:Doc/CombatNativeGraphicsWait.md Progress511. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover the native copied-draw blend word2 branch')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover the 45B710 auto line-feed wrap (57C==1 overflow:mid-line 454E90/459640 history,4590D0 ruby split at 45BC1A,45B0A0 line end and 4647D0 overflow flags) on the canonical ADV owners for SC0000 0x6E@6184,then continue SC0000 toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published queued transition511;C3 open')
