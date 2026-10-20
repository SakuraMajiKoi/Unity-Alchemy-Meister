"""Publish the native tag-12 operand text route,SELBOMB command menu and FIELD drag to the 0x086 frontier (523);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeSelect523Route';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
ot=read(run/'synthetic/native-operand-text-tests.json');assert ot['status']=='PASS' and ot['checks']==4277 and ot['tableRows']==9 and ot['oracleSamples']==4010
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json'),pin(run/'synthetic/native-operand-text-tests.json')]
deterministic=['native-gamestart523-select.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,284,2));DRAINED=MARKS
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart523-select.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 mi=g['mapImageSummary'];assert mi['count']==803 and mi['column8']==208 and mi['sprites']==208 and mi['literalCreations']==47 and mi['targetCreations']==6 and mi['minimapSizes']==76 and mi['appendUnprepared']==[] and mi['portraits']==129 and len(g['mapImages'])==803 and g['fontClosure']['nodes']==3192 and g['scenarioStop']['global306C']==8 and g['scenarioStop']['mapTex']==[13339,13340] and len(g['fieldOrder'])==8 and g['fieldOrder']==sorted(g['fieldOrder'])
 pt=g['panelText'];assert pt['strings']==5099 and pt['characters']==267 and pt['signatures']==46 and pt['packets']==12282 and pt['profiles']==6412 and pt['sizes']==[8,12,14,16,18,20,22,24,26,28,32] and len(pt['directConsumers'])==27 and [c for c in pt['directConsumers'] if c['LogicalId']=='AIM.BIN'][0]['unresolved']==0
 ss=g['scenarioStop'];assert ss['next4F6']==11684 and ss['next4F6Registered'] is False and ss['registeredScenes']==46 and g['secondaryAtField']==1 and g['fadeModeAtField']==8
 assert g['status']=='PASS_SCOPED_SELBOMB_MENU_TO_FIELD_DRAG_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop UnsupportedOpcode@FIELD.BIN:CD44:op_86' and g['gsErrorAt']['script']=='FIELD.BIN' and g['gsErrorAt']['ByteOffset']==0xCD44 and g['gsErrorAt']['args']==[[0,17475]]
 ab=g['a3Branch'];assert ab['key']==1 and ab['next']==0x3C+2131*4==ab['want'] and ab['operandIntegerText']>0
 assert [e['phase'] for e in g['menuEvents']]==['move','press','release','done'] and g['menuEvents'][0]['expected']==8 and g['menuPlan']['count']==11 and g['menuPlan']['items']==0 and g['menuPlan']['cmdTypes']==[[0,0],[1,0]]
 am=g['afterMenus'];assert len(am)==1 and am[0]['cands']==[] and len(am[0]['clipped'])>0 and am[0]['g4299']==80 and [e['phase'] for e in g['dragEvents']]==['move','press','begin'] and g['unparsableScripts']==[] and g['closureScripts']==217 and g['rngDraws']==102 and g['adv']['WrapCount']==1 and g['advLoadBoundaryReopens']==2
 sl=g['scenarioLoads'];assert len(sl)==2 and sl[1]['name']=='SC2500.BIN' and sl[1]['refused']==0 and sl[0]['id']==11543 and sl[0]['name']=='SC2000.BIN' and sl[0]['sha256']=='311F838DD8FDC4A07BEF15162939148301049CCAA35E337DE976691F77025D73' and sl[0]['refused']==0 and sl[0]['rubyRefused']==0 and sl[0]['directNonLiteral']==0 and sl[0]['banks'][0]['bank']==0x322 and sl[0]['banks'][0]['end']==0x16AA and sl[0]['banks'][0]['nonLiteral']==0 and sl[0]['pictureSites']==[0x1B7E8,0x1C0E8] and 'ms' not in sl[0]
 ae=g['aimEvents'];assert [e['phase'] for e in ae]==['press','release'] and ae[1]['latchAt']==0x538 and g['fieldControllable'] is not None and g['fieldControllable2'] is not None
 fe=g['fieldEvents'];assert [e['phase'] for e in fe]==['move','press','release','press','release','done'] and fe[0]['fieldTarget']==23 and fe[0]['point']==[512,368]
 sv=g['selectEvents'];assert [e['phase'] for e in sv]==['move','press','release','done'] and sv[0]['expected']==22
 be=g['bunkiEvents'];assert [e['phase'] for e in be]==['move','press','release'] and be[0]['point']==[512,467] and g['onDemand']==1 and len(g['localTableTargets'])==30
 seq=[r['script'] for r in g['ownerRuns']];j=seq.index('SC2500.BIN');assert 'BUNKI.BIN' in seq[j:] and 'MVRTN.BIN' in seq[j:] and 'STAGEROUND.BIN' in seq[j:];k=seq.index('AIM.BIN');assert 'MVSEEK.BIN' in seq[k:] and 'ATSEEK.BIN' in seq[k:] and 'SETROUTE.BIN' in seq[k:] and g['ownerRuns'][-1]['script']=='FIELD.BIN' and g['ownerRuns'][-1]['last']==0xCD44 and 'SELBOMB.BIN' in seq[k:]
 w=g['q21c'];assert w['at']==0x82F1C and w['diff37']==[0,0,0,0] and w['hash51']==w['hash37'] and any(w['diff36'][:3]) and g['scenarioStop']['fd41b']==117
 q=g['q223'];assert q['at']==0x85650 and q['kind36']==2 and q['slot51']==[1024,576,2] and q['created51']==1 and q['resource51']==-1 and q['dirty']==1 and q['commands']==[[52002,0,0,890,51,52001,52000,1,1]]
 assert g['scenarioStop']['global4F6']==11684 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['scenarioTextSummary']['refused']==10 and g['scenarioTextSummary']['packets']==148 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==229 and g['ref313E8']==23 and len(g['lineAt'])==222 and len(g['rubyAt'])==7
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
u=read(a/'UnityQueueHost523Frame/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost523Frame/identity.json'),pin(a/'UnityQueueHost523Frame/unity-type0-queue-host.json'),pin(a/'TargetRaster522/identity.json'),pin(r/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')]
adv=a/'Advance523';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeBlur522Acceptance.json')
for q in prior['protected']:verify(q)
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/ScenarioEventInventory.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeSelect523.ps1','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4NativeOperandText.cs','Tools/Probes/CombatBoundaryProbe/NativeOperandTextTests.cs','Tools/Probes/CombatBoundaryProbe/FieldDragDriver.cs','Doc/CanonicalFieldInteraction.md','Tools/Probes/CombatBoundaryProbe/TableClickDriver.cs','Ported Game/Assets/Scripts/Sys4NativeQueueType3.cs','Tools/Probes/CombatBoundaryProbe/NativeQueueType3Tests.cs','Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Tools/Probes/CombatBoundaryProbe/PreparedQueueBlurTests.cs','Ported Game/Assets/Scripts/Sys4ScriptParser.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Doc/NativeAdvText.md','Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Scripts/Sys4PreparedCachedImageLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeDirectText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[]
research=[pin(a/'ScenarioInventory521/framing521.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
fr=read(a/'ScenarioInventory521/framing521.json');assert fr['corpusParsed']==542 and fr['corpusUnparsable']==[] and [x['count'] for x in fr['sites']]==[10,34,21,12,1,1,1,2,1,1] and fr['sites'][-1]['tags']==['12/12/12/0/9'] and all(x['stop']=='UnsupportedOpcode' for x in fr['execution'])
t3=read(a/'NativeQueueType3Final522/native-queue-type3-tests.json');assert t3['status']=='PASS' and t3['checks']==342 and t3['failures']==[]
bl=read(a/'PreparedQueueBlur522Final/prepared-queue-blur.json');assert bl['status']=='PASS' and bl['checks']==7 and bl['zoomLength0MaxDelta']==0 and bl['slideLength0MaxDelta']==0
ti=read(a/'TargetRaster522/identity.json');assert ti['librarySha256']==pin(r/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256'] and ti['sourceSha256']==pin(r/'Tools/Native/TargetRaster/sys4_target_raster.cpp')['sha256']
reports+=[pin(a/'PreparedQueueBlur522Final/prepared-queue-blur.json'),pin(a/'PreparedQueueBlur522Final/stdout.log'),pin(a/'NativeQueueType3Final522/native-queue-type3-tests.json'),pin(a/'NativeQueueType3Final522/stdout.log'),pin(r/'Doc/Game Systems/Opcodes/type3-timing-codex-6421ea9d96784c8d88981cbfdf45c615/result.json')]
fr=read(a/'ScenarioInventory520/framing520.json');assert fr['corpusParsed']==541 and [x['count'] for x in fr['sites']]==[10,34,21,12,1,1,1,2,0] and all(x['stop']=='UnsupportedOpcode' for x in fr['execution'])
fr=read(a/'ScenarioInventory518/framing518.json');assert fr['corpusParsed']==538 and len(fr['corpusUnparsable'])==4 and [x['count'] for x in fr['sites']]==[10,34,21,12,1,1] and all(x['stop']=='UnsupportedOpcode' for x in fr['execution'])
assert [x['tags'] for x in fr['sites']]==[['9/12/9/0/12/0/3/3/3/3'],['9/3/3/0/9/9/9/9/0/0'],['3/0/0/0/9'],['3/3/3/3/3/3'],['0/0/0/0'],['0/0/0/0/0/0']]
RESPONSES=['codex-response-eafc54ad8fcd4cf3a506c636124857d0','codex-response-c5b6b63193354172a0a3676b159ec943','codex-response-12b9684c49aa4071b0a46e0493a2c744','codex-response-dc2b799eeea34a889765d09b5f921b21','codex-response-e726868b3808406da0f78dc26af2ed20','codex-response-c525d2f047f74d369cedab293f2543cd','codex-response-01908dadedf94c4e8dd137c43da73717','codex-response-4abbbebac5ae4c46aebe1fc1d7f27c66','codex-response-ff12d0d1ee924a559637a446df3fd2e7']
sources+=[pin(r/'Doc/AgentCoordination/responses'/(q+'.json')) for q in RESPONSES]+[pin(r/'Doc/Game Systems/Opcodes'/n) for n in ('StringOperandRoutesR8-Codex-2026-10-12.md','NumericTextWidthR9-Codex-2026-10-12.md','SignedNumericLabelsR10-Codex-2026-10-12.md')]+[pin(r/'Doc/Game Systems/Opcodes/scenario-requests-codex-f1c17d4d42b54a61a266b08226d36092/Findings.md')]
REQUESTS=['claude-request-d8e310ced50d45069f152188fa3c5b72','claude-request-96a724733d784afcb50cdd5832dffc61','claude-request-d5ef49b0a4664ffc989797d98c398b6e','claude-request-d03d16852f2b45c696977bfd57b42dc1','claude-request-95cbc4af5c0e44fc82d3e56f329809bf','claude-request-25c40a3f529d4a0abdf8d43e1c90ef12','claude-request-5740cb95e83c403a9daa3c9d68da69f4','claude-request-c5b07ac330fa4b7fa7cb0f12e1bda0ac']
sources+=[pin(r/'Doc/AgentCoordination/requests'/(q+'.json')) for q in REQUESTS]
mp=a/'NativeSelect523Acceptance.json';assert not mp.exists()
scope=('The generic native string operand reader (418FF0 tags 0/3/6/9/12;425750 shared stages) is integrated for 0xA2/0xA3/0x1A5/0x192:integer operands become signed decimal expanded by 4181F0 into two-byte CP932 text (codex-response-eafc54ad/c5b6b631;withdrawn 0d8b4fe1 not relied on);float and error tags stay fail-closed. Pure-stage synthetic 4277 checks PASS (research byte table,independent oracle,all 255 width bytes). Canonical route as 520,then SELBOMB 0xA3@0x2174 resolves its tag-12 key (1) to the A2-stored label (byte 0x2188),the SELBOMB command menu waits at 0xC8@0x8C0,its type-0 row is clicked through its own 0x12E (entry 8),FIELD returns to its selection wait with the view centred on the actor and every enemy-adjacent cell clipped under the HUD,and FIELD own drag scroll (press,>2px held move) starts;honest frontier 0x086(17475)@FIELD 0xCD44 (claude-request-96a72473). Twice byte-identical;--advance PASS;Unity Tier2 PASS (UnityQueueHost523Frame).')
limitations=['0x086 drag-start cursor opcode unknown:blocks the scroll to the enemy-adjacent cell and the first battle (claude-request-96a72473)','Float operand text (407AB0 %lf) and the 425750 special vector forms unrecovered (fail-closed)','Other text consumers (message/draw/length/font queries) keep their earlier integer formatting until their own readers are proven','SELBOMB command row choice is a test input (type0 row);its menu presentation is not pixel-verified','Type3 consumer still unwired (557C30 FPU control word,draw state;claude-request-c06bce5d)','GameSession integration and user acceptance open']
delegation=None
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC2000_TO_CONTROLLABLE_FIELD',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=[],delegation=delegation,productionFactoryInstalled=False,limitations=limitations,coordinationRequests=REQUESTS+['claude-request-5c96917a40f54e7bb410dee6805d1fab','claude-request-4c127d0ee0ac485fa457568c13e70a6c','claude-request-d02b2f81ea074736947334d1ae83cdf6'],coordinationResponsesIntegrated=RESPONSES),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SELBOMB native operand text and FIELD drag frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='418FF0 tag routes,558502 signed decimal and 4181F0 width map from research static byte evidence (R8/R9/R10);SELBOMB/FIELD control flow from authentic bytes',
 oracle='Research byte table and an independent standard-library decimal/full-width oracle',
 managed='Operand text 4277 checks PASS;canonical route twice byte-identical to the 0x086 frontier;--advance PASS',
 unity='UnityQueueHost523Frame Tier2 PASS',production='not integrated',acceptance='open'),
 blockers='0x086 drag-start cursor opcode (claude-request-96a72473);approach/engage/forecast/BTL;type3 consumer;GameSession integration;user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress523:' not in s
s=s.replace(marker,'Progress523: the native integer operand text route (signed decimal + 4181F0 CP932 width) serves 0xA2/0xA3/0x1A5/0x192;SELBOMB resolves its tag-12 label,its command menu type-0 row returns FIELD to its selection wait with the enemy-adjacent cells clipped,and FIELD own drag scroll stops honestly at 0x086@0xCD44 (claude-request-96a72473). Evidence:Tools/Artifacts/CombatC3Animated/NativeSelect523Acceptance.json. Factory off/C3 open/C4 gated.'+chr(92)+'n'+chr(92)+'n'+marker,1)
p.write_text(s,encoding='utf-8');print('PASS published SELECT523;C3 open')
