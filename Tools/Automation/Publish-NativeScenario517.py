"""Publish the SYSTEM4 0x13E0 scenario-load boundary,SC2000 and the canonical route to the controllable FIELD wait (517);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeScenario517Final2';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart517-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,284,2));DRAINED=MARKS
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart517-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 mi=g['mapImageSummary'];assert mi['count']==595 and mi['sprites']==208 and mi['literalCreations']==42 and mi['targetCreations']==4 and mi['minimapSizes']==76 and mi['appendUnprepared']==[] and mi['portraits']==129 and len(g['mapImages'])==595 and g['fontClosure']['nodes']==3192 and g['scenarioStop']['global306C']==8 and g['scenarioStop']['mapTex']==[13339,13340] and len(g['fieldOrder'])==8 and g['fieldOrder']==sorted(g['fieldOrder'])
 pt=g['panelText'];assert pt['strings']==5091 and pt['characters']==267 and pt['signatures']==46 and pt['packets']==12282 and pt['profiles']==6412 and pt['sizes']==[8,12,14,16,18,20,22,24,26,28,32] and len(pt['directConsumers'])==26 and [c for c in pt['directConsumers'] if c['LogicalId']=='AIM.BIN'][0]['unresolved']==0
 ss=g['scenarioStop'];assert ss['next4F6']==11543 and ss['next4F6Registered'] is False and ss['registeredScenes']==46 and g['secondaryAtField']==1 and g['fadeModeAtField']==8
 assert g['status']=='PASS_SCOPED_SC2000_TO_CONTROLLABLE_FIELD' and g['gsError'] is None and g['gsErrorAt'] is None and g['unparsableScripts']==[870] and g['closureScripts']==179 and g['rngDraws']==102 and g['adv']['WrapCount']==1 and g['advLoadBoundaryReopens']==1
 sl=g['scenarioLoads'];assert len(sl)==1 and sl[0]['id']==11543 and sl[0]['name']=='SC2000.BIN' and sl[0]['sha256']=='311F838DD8FDC4A07BEF15162939148301049CCAA35E337DE976691F77025D73' and sl[0]['refused']==0 and sl[0]['rubyRefused']==0 and sl[0]['directNonLiteral']==0 and sl[0]['banks'][0]['bank']==0x322 and sl[0]['banks'][0]['end']==0x16AA and sl[0]['banks'][0]['nonLiteral']==0 and sl[0]['pictureSites']==[0x1B7E8,0x1C0E8] and 'ms' not in sl[0]
 ae=g['aimEvents'];assert [e['phase'] for e in ae]==['press','release'] and ae[1]['latchAt']==0x538 and g['fieldControllable'] is not None
 seq=[r['script'] for r in g['ownerRuns']];k=max(n for n,x in enumerate(seq) if x=='AIM.BIN');assert 'MVSEEK.BIN' in seq[k:] and 'ATSEEK.BIN' in seq[k:] and 'SETROUTE.BIN' in seq[k:] and g['ownerRuns'][-1]['script']=='FIELD.BIN' and g['ownerRuns'][-1]['last']==0x5284
 w=g['q21c'];assert w['at']==0x82F1C and w['diff37']==[0,0,0,0] and w['hash51']==w['hash37'] and any(w['diff36'][:3]) and g['scenarioStop']['fd41b']==136
 q=g['q223'];assert q['at']==0x85650 and q['kind36']==2 and q['slot51']==[1024,576,2] and q['created51']==1 and q['resource51']==-1 and q['dirty']==1 and q['commands']==[[52002,0,0,890,51,52001,52000,1,1]]
 assert g['scenarioStop']['global4F6']==11543 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['scenarioTextSummary']['refused']==10 and g['scenarioTextSummary']['packets']==148 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==229 and g['ref313E8']==23 and len(g['lineAt'])==222 and len(g['rubyAt'])==7
 assert g['expectedMarks']==MARKS and g['drainedMarks']==DRAINED and g['clickPasses']==[40]+[2]*141 and len(g['msgWaits'])==142 and len(g['msgClicks'])==142 and g['caretFrame']==10 and g['caretFollow']==1
 assert any(w['a5198']&0x200 for w in g['msgWaits']) and all((w['a5198']&~0x4200)==0xC0000000 for w in g['msgWaits'])
 assert g['rubyMeasured']=={'Cx':4,'Cy':8} and [x['StopByteOffset'] for x in g['rubyAt']][:6]==[0x3F68,0x4B44,0x6114,0x6130,0x614C,0x6168] and all(x['b0']==0 and x['bc']==3 and x['c8']==8 and x['cc']==0 for x in g['rubyAt'])
 v=g['adv'];assert v['ShowCount']==77 and v['TimedShowCount']==229 and v['LineEndCount']==222 and v['history']==458 and v['RevealedRecords']==9789 and v['DoubleByteGlyphs']==153 and v['configWrites']==154 and v['a5198']==0 and v['Native59394']==0 and v['revealTimer']['Duration']==5
 assert v['ruby']['RubyCalls']==7 and v['ruby']['RubyGlyphs']==7 and v['ruby']['RubyBlankLocks']==7
 c=v['caret'];assert c['WaitIndicatorFrames63A04']==32 and c['WaitIndicatorDrawCount']==10 and c['WaitIndicatorEraseCount']==142 and c['NativeMessageWaitCompletions']==142 and c['NativeHostShortSleeps']==464
 t=v['readText'];assert t['sc0000']==DRAINED and t['Count464']==142 and t['Head460']==142 and t['High470']==142 and t['DrainedCount']==142
 s0,s1=g['stripeAt'];assert s0['Mode1FBC']==8 and s0['Count2020']==64 and s0['Stride2024']==16 and s0['timer']==15 and s1['StripeSteps']==80 and s1['LastStripeStep']==2 and s1['FrameCount']==76 and s1['presented']==s1['source'] and s1['diff']==[0,0,0,0] and t['ScriptCount']==1
 q=v['regions'];assert q['Count']==0 and q['ActiveRegionIndex']==-1 and q['LifecycleLatch'] is False and q['ResetCount']==1 and q['TrackingBeginCount']==1 and q['OwnerScriptName']=='SC0000.BIN'
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==2 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] not in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=38 and y['nodeOk'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost517Frame2/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost517Frame2/identity.json'),pin(a/'UnityQueueHost517Frame2/unity-type0-queue-host.json'),pin(a/'TargetRaster512/identity.json'),pin(r/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')]
adv=a/'Advance517';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeText516Acceptance.json')
for q in prior['protected']:verify(q)
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/ScenarioEventInventory.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeScenario517.ps1','Doc/NativeAdvText.md','Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Scripts/Sys4PreparedCachedImageLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeDirectText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeScenario517Dev{n}/stderr.log') for n in range(1,21) if (a/f'NativeScenario517Dev{n}/stderr.log').exists()]+[pin(a/'NativeScenario517Final/identity.json'),pin(a/'NativeScenario517Final/repeat-0/native-gamestart517-scenario.json'),pin(a/'NativeScenario517Final/repeat-1/native-gamestart517-scenario.json')]
research=[pin(a/f'ScenarioInventory517{x}/scenario-event-inventory.json') for x in ('','b','c','d','e')]+[pin(a/'NativeScenario517Dev20/native-gamestart506-scenario.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
failures+=[pin(a/'UnityQueueHost517Frame/unity.log'),pin(a/'UnityQueueHost517Frame/native-movie-picture-warm-failure.json')]
REQUESTS=['claude-request-d5ef49b0a4664ffc989797d98c398b6e','claude-request-d03d16852f2b45c696977bfd57b42dc1','claude-request-95cbc4af5c0e44fc82d3e56f329809bf','claude-request-25c40a3f529d4a0abdf8d43e1c90ef12','claude-request-5740cb95e83c403a9daa3c9d68da69f4','claude-request-c5b07ac330fa4b7fa7cb0f12e1bda0ac']
sources+=[pin(r/'Doc/AgentCoordination/requests'/(q+'.json')) for q in REQUESTS]
mp=a/'NativeScenario517Acceptance.json';assert not mp.exists()
scope=('Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SC0000 and the first FIELD visit (516 vocabulary),'
 'then the SYSTEM4 0x13E0 scenario-load boundary (loader 0040E6B0 parses synchronously at the call):the scheduled non-registered SCINIT event-table scenario 11543 SC2000.BIN is prepared at the call '
 '(parse/closure,ADV glyph packets at the reached and boundary-reachable font nodes via an append-only sealed-owner reopen,string bank 0x322..0x16AA,picture routine images,objective string assignments into the direct-text vocabulary) and runs to its exit;'
 'SYSTEM4 CHECKCONTRACT,the FIELD map rebuild and the AIM objective panel (direct text for all 26 cold 0x204 consumers resolved by reaching assignments) follow;'
 'an in-player Sys4InputSnapshot press released only after the AIM 50ms callback latch (0x135@0x538) dismisses AIM;MVSEEK(31)/ATSEEK(29)/SETROUTE(30) retained contexts run and the route reaches the controllable FIELD cooperative wait 0xC8@0x5284. '
 'SC0000-era assertions read a read-only boundary snapshot. Synthetics PASS;twice byte-identical;--advance PASS;Unity Tier2 PASS (UnityQueueHost517Frame2,after one recorded warm-copy single-sample stall in UnityQueueHost517Frame).')
limitations=['0x251 (and 0x2DA) renderer-command records are stored but not consumed by the canonical raster (AIM panel motion not presented)',
 '27 of 246 SCINIT event-table scenarios unparsable (0x24F/0x250/0x234/0x227/0x027/0x22E);native contracts requested via the coordination exchange (6 open requests)',
 'Boundary preparation is synchronous at the call (~0.9s for SC2000,recorded as loading cost);scenario image memory never released',
 'Vocabularies over-approximate by authored literal assignments;non-literal writers fail closed at draw time',
 'AIM release driven by an in-player press/release snapshot;physical input,cursor and map interaction not exercised',
 'Synthetic16ms manager clock;production timing host not exercised',
 'FIELD/AIM presentation pixels not compared to native;GameSession/Unity production integration and first battle not reached;no audible/visual user acceptance',
 'First 517 harness run differed between repeats only by a wall-clock field placed in deterministic evidence (moved to the timing file;retained)']
delegation=None
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC2000_TO_CONTROLLABLE_FIELD',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=[],delegation=delegation,productionFactoryInstalled=False,limitations=limitations,coordinationRequests=REQUESTS),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC2000 scenario-load boundary to the controllable FIELD wait'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='call-script loader 0040E6B0 synchronous parse;SCINIT event table 0x1372DD verified from script bytes;AIM callback latch and retained contexts per prior native evidence',
 oracle='Registered-scene catalog guard;authored literal/bank/pointer assignment vocabulary;owner-run order to FIELD 0xC8@0x5284',
 managed='SC2000 to the controllable FIELD wait twice byte-identical;synthetics PASS;--advance PASS',
 unity='UnityQueueHost517Frame2 Tier2 PASS on the changed runtime sources (one recorded warm-copy stall,one rerun)',production='not integrated',acceptance='open'),
 blockers='0x251/0x2DA renderer-command consumption on the canonical raster;unparsable event-table scenarios (6 coordination requests open);map cursor/interaction;GameSession/Unity production integration;first battle;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress517:' not in s
note=('Progress517: SYSTEM4 0x13E0 prepares the scheduled non-registered scenario SC2000 (11543) at the call (parse,ADV glyphs via an append-only sealed-owner reopen,string bank 0x322,pictures,objective strings);'
 'SC2000 runs to its exit,FIELD rebuilds the map,AIM draws its objective panel (direct text resolved for all 26 cold consumers) and is dismissed by an in-player press released after its callback latch;'
 'MVSEEK/ATSEEK/SETROUTE run and the canonical fresh start reaches the controllable FIELD wait 0xC8@0x5284. Six opcode-contract requests (0x24F/0x250/0x234/0x227/0x027/0x22E) are open in Doc/AgentCoordination. '
 'Evidence:Tools/Artifacts/CombatC3Animated/NativeScenario517Acceptance.json;contracts:Doc/NativeAdvText.md Progress517. Factory off/C3 open/C4 gated.\n\n')
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: design and implement scenario-loading preparation at the authored SYSTEM4 0x13E0')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: consume the 0x251 (and 0x2DA) renderer-command records on the canonical raster per the native 00422FF0/00486B90 contract (AIM objective panel motion),then drive the first FIELD map interaction from the controllable 0xC8@0x5284 wait toward the first battle. Integrate coordination responses for the six open opcode requests when published. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published SC2000 scenario517;C3 open')
