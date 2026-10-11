"""Publish the native 0x223 target step (004215B0/004862B0/0047D980), the unconditional B574 correction and the first authentic enqueue to the queued-pass blend2 frontier (510);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeQueue510Final';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart510-scenario.json','native-queue510-frontier.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,66,2));DRAINED=list(range(1,64,2))
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart510-scenario.json');fr=read(d/'native-queue510-frontier.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SC0000_QUEUE_ENQUEUE_TO_BLEND2_FRONTIER' and g['gsError']=='OperationCanceledException:queued type0 pass deferred after 0x21C@82F1C'
 assert fr['deferredAt']==0x82F1C and fr['deferredFlags']==0x4400 and fr['frontierError']=='Reached native blend branch remains required (record52001 blend2).'
 q=g['q223'];assert q['at']==0x85650 and q['kind36']==2 and q['slot51']==[1024,576,2] and q['created51']==1 and q['resource51']==-1 and q['dirty']==1 and q['commands']==[[52002,0,0,890,51,52001,52000,1,1]]
 assert g['scenarioStop']['global4F6']==109 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['scenarioTextSummary']['refused']==10 and g['scenarioTextSummary']['packets']==148 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==60 and g['ref313E8']==23 and len(g['lineAt'])==58
 assert g['expectedMarks']==MARKS and g['drainedMarks']==DRAINED and g['clickPasses']==[40]+[2]*32 and len(g['msgWaits'])==33 and len(g['msgClicks'])==33 and g['caretFrame']==10 and g['caretFollow']==1
 assert any(w['a5198']&0x200 for w in g['msgWaits']) and all((w['a5198']&~0x4200)==0xC0000000 for w in g['msgWaits'])
 assert g['rubyMeasured']=={'Cx':4,'Cy':8} and [x['StopByteOffset'] for x in g['rubyAt']]==[0x3F68,0x4B44] and all(x['b0']==0 and x['bc']==3 and x['c8']==8 and x['cc']==0 for x in g['rubyAt'])
 v=g['adv'];assert v['ShowCount']==3 and v['TimedShowCount']==60 and v['LineEndCount']==58 and v['history']==119 and v['RevealedRecords']==2771 and v['DoubleByteGlyphs']==5 and v['configWrites']==6 and v['a5198']==0x4400 and v['Native59394']==0 and v['revealTimer']['Duration']==5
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
u=read(a/'UnityQueueHost510Frame/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost510Frame/identity.json'),pin(a/'UnityQueueHost510Frame/unity-type0-queue-host.json')]
adv=a/'Advance510';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
adv_cmd=read(adv/'native-surface-command-vm-tests.json');assert adv_cmd['status']=='PASS' and adv_cmd['checks']==19
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeStripe509Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeQueueTargetPreparation.cs','Ported Game/Assets/Scripts/Sys4NativeSurfaceTransitionQueue.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeSurfaceCommandVmTests.cs','Tools/Automation/Test-NativeQueue510.ps1','Doc/CombatNativeGraphicsWait.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeQueue510Dev{n}/stderr.log') for n in range(1,9) if (a/f'NativeQueue510Dev{n}/stderr.log').exists()]
research=[pin(p) for n in sorted(x.name for x in a.iterdir() if x.is_dir() and x.name.startswith('Reviewer510-')) for p in sorted((a/n).glob('*.txt'))+[a/n/'identity.json'] if p.exists()]
research+=[pin(a/'NativeQueueEnqueue181/function-004862b0.txt'),pin(a/'NativeQueue510Dev4/native-gamestart506-scenario.json'),pin(a/'NativeQueue510Dev9/native-gamestart510-scenario.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeQueue510Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SYSTEM4 into SC0000:native 0x223 004215B0 (progress17,operands 8..1) and the 004862B0 target step (surfaceTable[surface] vs reference slot36 kind;empty or kind mismatch -> 0047D980(surface,w,h,refKind) through the source table CreateForCommand on cold fresh occurrences;matching kind no work) before the keyed record write;004863C5 sets B574 on every enqueue (corrects the earlier creation-only rule;surface-command VM tests updated);VM rebuilds the prepared key snapshot at 0x223/0x224. SC0000:85650 enqueues key52002 surface51 (slot51 kind1->kind2 1024x576,resource-1,created1,B574 1). Route to the 0x21C graphics wait@82F1C;its first queued type0 pass (deferred after the synthetics because a copied-draw refusal retires the registry) refuses record52001 native blend word2. 37 synthetics;RNG unchanged,no diagnostics;twice byte-identical;--advance (19 surface-command checks) and Unity Tier2 FrameQueue PASS.'
limitations=['Native record blend word2 (and other non-0/1 blends) in the copied draw not recovered (frontier record52001 during the 0x21C@82F1C queued pass)', '0047D980 failure logging,absent reference slot36,out-of-table surface indexes and kind3 (divided) creation fail closed;0x223 val3..val8 semantics beyond field placement not interpreted', 'Deferred frontier pass runs after the synthetic fixtures (state differs from the uninterrupted route;flags restored)', 'Synthetic16ms manager clock;production timing host not exercised', 'GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']
delegation=dict(agent='native-reviewer',model='claude-haiku-5-5',question='004215B0/004862B0 target-side behaviour,record fields,B574,0047D980 and create virtuals',
 outcome='verified findings (static);falsified operand-supplied dimensions;primary re-checked 004862BB..004862FA,the 004863C5 tail without bypassing branches and matched 0047D980 718/728 writes to CreateForCommand',
 artifacts=sorted('Tools/Artifacts/CombatC3Animated/'+x.name for x in a.iterdir() if x.is_dir() and x.name.startswith('Reviewer510-')))
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC0000_QUEUE_ENQUEUE_TO_BLEND2_FRONTIER',scope=scope,correctsPrior=dict(claim='Internal182/198 creation-only B574 dirty rule for 0x223',correction='004863C5 sets B574 on every enqueue including same-key replacement (NativeQueueEnqueue181 export,no bypassing branch)'),reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=[],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC0000 native 0x223 target step and enqueue to the queued-pass blend2 frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='004215B0,004862B0 target step/record/B574,0047D980,0046B020/00433670 create virtuals statically exported (reviewed);B574 rule corrected',
 oracle='Native-contract oracle for slot51 re-creation (kind36,dims,resource,created flag),single keyed record and B574;deferred-pass refusal',
 managed='SC0000 to the 0x21C queued pass twice byte-identical;37 synthetics;--advance PASS incl. corrected surface-command VM tests',
 unity='Tier2 FrameQueue compile and queue-host suites PASS',production='not integrated',acceptance='open'),
 blockers='Native copied-draw blend word2;0x28 row modes;opener 313D8/8140 glyphs;region/auto/voice/backlog wait branches;GameSession and first battle not reached;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress510:' not in s
note='Progress510: native 0x223 (004215B0/004862B0) now enqueues on the canonical owners:the target step compares the surface slot kind with reference slot36 and re-creates mismatched/empty slots through 0047D980 (CreateForCommand) on cold occurrences;004863C5 dirties B574 on every enqueue (the earlier creation-only rule is corrected). SC0000:85650 enqueues key52002 (slot51 kind1->kind2);the first queued type0 pass after the 0x21C graphics wait@82F1C refuses the record52001 native blend word2 copied draw. Evidence:Tools/Artifacts/CombatC3Animated/NativeQueue510Acceptance.json;contracts:Doc/CombatNativeGraphicsWait.md Progress510. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover native 0x223 (004862B0) surface-transition target preparation')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover the native copied-draw blend word2 branch (record+0x30==2) used by the queued type0 worker for record52001 during the SC0000 0x21C@82F1C graphics wait (47DAC0 blend states/render-state setup and pixel oracle),then continue SC0000 toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published native 0x223 enqueue510;C3 open')
