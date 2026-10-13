"""Publish the type3 ZoomBlur/SlideBlur draw path through the prepared auxiliary effect (522;route unchanged);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeBlur522Route';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart520-select.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,284,2));DRAINED=MARKS
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart520-select.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 mi=g['mapImageSummary'];assert mi['count']==803 and mi['column8']==208 and mi['sprites']==208 and mi['literalCreations']==47 and mi['targetCreations']==6 and mi['minimapSizes']==76 and mi['appendUnprepared']==[] and mi['portraits']==129 and len(g['mapImages'])==803 and g['fontClosure']['nodes']==3192 and g['scenarioStop']['global306C']==8 and g['scenarioStop']['mapTex']==[13339,13340] and len(g['fieldOrder'])==8 and g['fieldOrder']==sorted(g['fieldOrder'])
 pt=g['panelText'];assert pt['strings']==5099 and pt['characters']==267 and pt['signatures']==46 and pt['packets']==12282 and pt['profiles']==6412 and pt['sizes']==[8,12,14,16,18,20,22,24,26,28,32] and len(pt['directConsumers'])==27 and [c for c in pt['directConsumers'] if c['LogicalId']=='AIM.BIN'][0]['unresolved']==0
 ss=g['scenarioStop'];assert ss['next4F6']==11684 and ss['next4F6Registered'] is False and ss['registeredScenes']==46 and g['secondaryAtField']==1 and g['fadeModeAtField']==8
 assert g['status']=='PASS_SCOPED_TURN2_SELECTION_TO_SELBOMB_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop InvalidOperand@SELBOMB.BIN:2174:unsupported string read type 0xC' and g['gsErrorAt']['script']=='SELBOMB.BIN' and g['unparsableScripts']==[] and g['closureScripts']==217 and g['rngDraws']==102 and g['adv']['WrapCount']==1 and g['advLoadBoundaryReopens']==2
 sl=g['scenarioLoads'];assert len(sl)==2 and sl[1]['name']=='SC2500.BIN' and sl[1]['refused']==0 and sl[0]['id']==11543 and sl[0]['name']=='SC2000.BIN' and sl[0]['sha256']=='311F838DD8FDC4A07BEF15162939148301049CCAA35E337DE976691F77025D73' and sl[0]['refused']==0 and sl[0]['rubyRefused']==0 and sl[0]['directNonLiteral']==0 and sl[0]['banks'][0]['bank']==0x322 and sl[0]['banks'][0]['end']==0x16AA and sl[0]['banks'][0]['nonLiteral']==0 and sl[0]['pictureSites']==[0x1B7E8,0x1C0E8] and 'ms' not in sl[0]
 ae=g['aimEvents'];assert [e['phase'] for e in ae]==['press','release'] and ae[1]['latchAt']==0x538 and g['fieldControllable'] is not None and g['fieldControllable2'] is not None
 fe=g['fieldEvents'];assert [e['phase'] for e in fe]==['move','press','release','press','release','done'] and fe[0]['fieldTarget']==23 and fe[0]['point']==[512,368]
 sv=g['selectEvents'];assert [e['phase'] for e in sv]==['move','press','release','done'] and sv[0]['expected']==22
 be=g['bunkiEvents'];assert [e['phase'] for e in be]==['move','press','release'] and be[0]['point']==[512,467] and g['onDemand']==1 and len(g['localTableTargets'])==30
 seq=[r['script'] for r in g['ownerRuns']];j=seq.index('SC2500.BIN');assert 'BUNKI.BIN' in seq[j:] and 'MVRTN.BIN' in seq[j:] and 'STAGEROUND.BIN' in seq[j:];k=seq.index('AIM.BIN');assert 'MVSEEK.BIN' in seq[k:] and 'ATSEEK.BIN' in seq[k:] and 'SETROUTE.BIN' in seq[k:] and g['ownerRuns'][-1]['script']=='SELBOMB.BIN' and g['ownerRuns'][-1]['last']==0x2174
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
u=read(a/'UnityQueueHost522Frame/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost522Frame/identity.json'),pin(a/'UnityQueueHost522Frame/unity-type0-queue-host.json'),pin(a/'TargetRaster522/identity.json'),pin(r/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')]
adv=a/'Advance522';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeQueue521Acceptance.json')
for q in prior['protected']:verify(q)
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/ScenarioEventInventory.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeBattle520.ps1','Tools/Probes/CombatBoundaryProbe/TableClickDriver.cs','Ported Game/Assets/Scripts/Sys4NativeQueueType3.cs','Tools/Probes/CombatBoundaryProbe/NativeQueueType3Tests.cs','Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Tools/Probes/CombatBoundaryProbe/PreparedQueueBlurTests.cs','Ported Game/Assets/Scripts/Sys4ScriptParser.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Doc/NativeAdvText.md','Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Scripts/Sys4PreparedCachedImageLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeDirectText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs']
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
RESPONSES=['codex-response-dc2b799eeea34a889765d09b5f921b21','codex-response-e726868b3808406da0f78dc26af2ed20','codex-response-c525d2f047f74d369cedab293f2543cd','codex-response-01908dadedf94c4e8dd137c43da73717','codex-response-4abbbebac5ae4c46aebe1fc1d7f27c66','codex-response-ff12d0d1ee924a559637a446df3fd2e7']
sources+=[pin(r/'Doc/AgentCoordination/responses'/(q+'.json')) for q in RESPONSES]+[pin(r/'Doc/Game Systems/Opcodes/scenario-requests-codex-f1c17d4d42b54a61a266b08226d36092/Findings.md')]
REQUESTS=['claude-request-d5ef49b0a4664ffc989797d98c398b6e','claude-request-d03d16852f2b45c696977bfd57b42dc1','claude-request-95cbc4af5c0e44fc82d3e56f329809bf','claude-request-25c40a3f529d4a0abdf8d43e1c90ef12','claude-request-5740cb95e83c403a9daa3c9d68da69f4','claude-request-c5b07ac330fa4b7fa7cb0f12e1bda0ac']
sources+=[pin(r/'Doc/AgentCoordination/requests'/(q+'.json')) for q in REQUESTS]
mp=a/'NativeBlur522Acceptance.json';assert not mp.exists()
scope=('Target raster gains the native type3 shader branch (sys4_target_zoom_blur/slide_blur, ABI blur1):technique ZoomBlur (CenterU/CenterV/Length) or SlideBlur (Angle/Width/Height/Length) of the identity-pinned user-supplied RCDATA203 auxiliary effect compiled by the installed D3DX24 runtime,Tex0=source,Begin(0) and the native loop over every returned pass,destination-sized FVF244 quad with -0.5 offsets,ambient blend state untouched apart from the native Z toggles (codex-response-e21d4466/75d0e7cb);managed ZoomBlur/SlideBlur wrappers. Functional GPU checks PASS (Length0 reproduces the source exactly for both techniques,Length>0 blurs deterministically,feedback and non-auxiliary effects rejected);no native pixel oracle,so not parity. Type3 model 342 checks PASS. Not yet consumed by the canonical route. 520 route regression twice byte-identical on the rebuilt plugin;--advance PASS;Unity Tier2 PASS (UnityQueueHost522Frame).')
limitations=['Blur draw functional only:no native pixel oracle;compiled bytecode/GPU rounding equivalence unproved','Canonical consumer not wired:slot36 range capture,557C30 rounding and ambient draw state pending (claude-request-c06bce5d)','CPU fallback 481200 not implemented (capability>=2 shader path only)','SELBOMB 0xA3 tag-12 string operand still blocks the first battle (claude-request-d8e310ce)','GameSession integration and user acceptance open']
delegation=None
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC2000_TO_CONTROLLABLE_FIELD',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=[],delegation=delegation,productionFactoryInstalled=False,limitations=limitations,coordinationRequests=REQUESTS+['claude-request-5c96917a40f54e7bb410dee6805d1fab','claude-request-4c127d0ee0ac485fa457568c13e70a6c','claude-request-d02b2f81ea074736947334d1ae83cdf6'],coordinationResponsesIntegrated=RESPONSES),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Type3 ZoomBlur/SlideBlur draw path'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='Shader branch technique/parameter bindings and pass loop from research static byte evidence;effect bytes are the identity-pinned user-supplied RCDATA203',
 oracle='Functional GPU checks only (no native pixel oracle)',
 managed='Blur 7 checks and type3 342 checks PASS;520 route regression twice byte-identical;--advance PASS',
 unity='UnityQueueHost522Frame Tier2 PASS on the rebuilt plugin',production='not integrated',acceptance='open'),
 blockers='Canonical type3 consumer (range capture/557C30/draw state);fallback 481200;SELBOMB tag-12 string operand;first battle;GameSession integration;user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress522:' not in s
s=s.replace(marker,'Progress522: the target raster draws the native type3 ZoomBlur/SlideBlur techniques through the identity-pinned auxiliary effect (functional GPU checks;no native pixel oracle);the canonical consumer stays unwired pending 557C30,draw state and the slot36 range capture. Evidence:Tools/Artifacts/CombatC3Animated/NativeBlur522Acceptance.json. Factory off/C3 open/C4 gated.'+chr(92)+'n'+chr(92)+'n'+marker,1)
p.write_text(s,encoding='utf-8');print('PASS published BLUR522;C3 open')
