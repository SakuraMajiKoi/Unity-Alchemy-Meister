"""Publish FIELD unit-panel direct text,kind1/2 literal creations and FIELD completion to the next-scenario frontier (516);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeText516Final2';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart516-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,284,2));DRAINED=MARKS
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart516-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 mi=g['mapImageSummary'];assert mi['count']==595 and mi['sprites']==208 and mi['literalCreations']==42 and mi['targetCreations']==4 and mi['minimapSizes']==76 and mi['appendUnprepared']==[] and mi['portraits']==129 and len(g['mapImages'])==595 and g['fontClosure']['nodes']==3192 and g['scenarioStop']['global306C']==2 and g['scenarioStop']['mapTex']==[13339,13340] and len(g['fieldOrder'])==8 and g['fieldOrder']==sorted(g['fieldOrder'])
 pt=g['panelText'];assert pt['strings']==1641 and pt['characters']==99 and pt['signatures']==12 and pt['packets']==1188 and pt['profiles']==870 and pt['sizes']==[14,16,20] and pt['stringsSha256']=='156B546921F481C2D9BC2AE2CC72267A5540157D5C0D1A3DC4BE7D1F5BBB96B4'
 ss=g['scenarioStop'];assert ss['next4F6']==11543 and ss['next4F6Registered'] is False and ss['registeredScenes']==46 and g['secondaryAtField']==1 and g['fadeModeAtField']==8
 assert g['status']=='PASS_SCOPED_FIELD_COMPLETE_TO_NEXT_SCENARIO_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop InvalidOperand@SYSTEM4.BIN:13E0:call-script 0x2D17 resolution failed: INIT2 reached an unprepared external script resource 11543' and g['gsErrorAt']['ByteOffset']==0x13E0 and g['gsErrorAt']['Opcode']==3 and g['unparsableScripts']==[870] and g['closureScripts']==178 and g['rngDraws']==102 and g['adv']['WrapCount']==1
 w=g['q21c'];assert w['at']==0x82F1C and w['diff37']==[0,0,0,0] and w['hash51']==w['hash37'] and any(w['diff36'][:3]) and g['scenarioStop']['fd41b']==117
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
u=read(a/'UnityQueueHost515Frame4/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost515Frame4/identity.json'),pin(a/'UnityQueueHost515Frame4/unity-type0-queue-host.json'),pin(a/'TargetRaster512/identity.json'),pin(r/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')]
adv=a/'Advance516';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeSprite515Acceptance.json')
for q in prior['protected']:verify(q)
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeText516.ps1','Doc/NativeAdvText.md','Ported Game/Assets/Editor/PreparedType0QueueProbe.cs']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeText516Dev{n}/stderr.log') for n in range(1,14) if (a/f'NativeText516Dev{n}/stderr.log').exists()]+[pin(a/'NativeText516Final/identity.json')]
research=[pin(a/'NativeText516Dev7/native-gamestart506-scenario.json'),pin(a/'NativeText516Dev8/native-gamestart506-scenario.json'),pin(a/'UnityQueueHost515Frame4/unity.log')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeText516Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SC0000 and FIELD to its exit:515 vocabulary plus the DRAWCHP direct-text owner (1641 authored panel strings from tables 0x2E9F/0x4228/0x5998 and literals,99 glyph characters incl. the 0x205 numeric alphabet,1188 format5 packets,870 node profiles),4 kind1/2 literal target creations and a 4096-quad host sprite capacity;FIELD runs DRAWCHP and ENTERMAP to its exit;SYSTEM4 0xBC8 0x4F6=0x1372DD[FEC10] then 0x13E0 calls scenario 11543 (not among 46 registered scenes),which the cold closure does not hold. Synthetics PASS;twice byte-identical;--advance PASS;Unity Tier2 PASS (UnityQueueHost515Frame4) on the unchanged runtime sources after isolating the batch run from the Editor import worker (causal effect unproven).'
limitations=['Next scheduled scenario 11543 not prepared:246 SCINIT event-table scenarios need a scenario-loading preparation strategy that keeps registered scenes guarded (frontier)', '0x1B0 operand direction unverified natively', 'Opcode 0x24F unknown to the parser (script 870 unprepared)', 'Vocabularies over-approximate by authored literal tables;non-literal writers are not modelled;quarantined writers excluded', 'Append-namespace ids unprepared', 'Font closure ~12s cold setup;SELFONT enumerated faces unprepared', 'Panel text profiles only for DRAWCHP sizes 14/16/20 and effect 1', 'Synthetic16ms manager clock;production timing host not exercised', 'Unity warm-copy isolation effect unproven (import worker still started)', 'Map/unit presentation pixels not compared to native;GameSession and first battle not reached;no audible/visual user acceptance']
delegation=None
mp.write_text(json.dumps(dict(status='PASS_SCOPED_FIELD_COMPLETE_TO_NEXT_SCENARIO_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=[],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='FIELD unit-panel direct text and completion to the next-scenario frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='existing 0x204/0x205 text handlers,numeric formatter and 0x1F8 target creation;SYSTEM4 0xBC8 scenario table read verified from script bytes',
 oracle='Authored string-table vocabulary;FIELD exit and SYSTEM4 return;registered-scene catalog check',
 managed='FIELD completion to the next-scenario frontier twice byte-identical;synthetics PASS;--advance PASS',
 unity='UnityQueueHost515Frame4 Tier2 PASS on unchanged runtime sources (import-worker isolation;effect unproven)',production='not integrated',acceptance='open'),
 blockers='scenario-loading preparation for 11543 and the event-table scenarios (registered scenes guarded);opcode 0x24F parse;map presentation/GameSession;first battle;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress516:' not in s
note='Progress516: DRAWCHP direct text (1641 authored panel strings,1188 glyph packets,870 profiles),kind1/2 literal target creations and a 4096-quad sprite capacity let FIELD run to its exit;SYSTEM4 then calls the next scheduled scenario 11543 (not a registered scene),which is not yet prepared. Unity Tier2 passes again after isolating the batch run from the Editor import worker. Evidence:Tools/Artifacts/CombatC3Animated/NativeText516Acceptance.json;contracts:Doc/NativeAdvText.md Progress516. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: attach a cold-prepared direct-text owner')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: design and implement scenario-loading preparation at the authored SYSTEM4 0x13E0 call boundary (parse plus per-scenario ADV text glyphs for the scheduled scenario 11543 from the SCINIT event table,registered scenes kept behind the established guard and never text-prepared),then continue toward controllable FIELD state and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published FIELD text516;C3 open')
