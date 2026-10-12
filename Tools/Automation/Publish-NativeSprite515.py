"""Publish DRAWCH unit sprites,literal kind0 creations and the fail-closed 0x75 size guard to the DRAWCHP font frontier (515);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeSprite515Final5';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart515-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,284,2));DRAINED=MARKS
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart515-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 mi=g['mapImageSummary'];assert mi['count']==595 and mi['sprites']==208 and mi['literalCreations']==38 and mi['minimapSizes']==76 and mi['appendUnprepared']==[] and len(g['mapImages'])==595 and sum(1 for x in g['mapImages'] if x.get('key')==0xFF00FF00)==208 and sum(1 for x in g['mapImages'] if x['divided'])==165 and len(g['fieldOrder'])==8 and g['fontClosure']['nodes']==3192 and g['fontClosure']['faces']==1 and g['fontClosure']['weights']==[0,700] and mi['portraits']==129 and g['scenarioStop']['global306C']==8 and g['fieldOrder']==sorted(g['fieldOrder']) and g['scenarioStop']['mapTex']==[13339,13340]
 assert g['status']=='PASS_SCOPED_FIELD_UNIT_PANEL_TO_DIRECT_TEXT_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop UnsupportedOpcode@DRAWCHP.BIN:784:draw-string' and g['gsErrorAt']['script']=='DRAWCHP.BIN' and g['gsErrorAt']['ByteOffset']==0x784 and g['gsErrorAt']['Opcode']==0x204 and g['unparsableScripts']==[870] and g['closureScripts']==178 and g['rngDraws']==102 and g['adv']['WrapCount']==1
 w=g['q21c'];assert w['at']==0x82F1C and w['diff37']==[0,0,0,0] and w['hash51']==w['hash37'] and any(w['diff36'][:3]) and g['scenarioStop']['fd41b']==117
 q=g['q223'];assert q['at']==0x85650 and q['kind36']==2 and q['slot51']==[1024,576,2] and q['created51']==1 and q['resource51']==-1 and q['dirty']==1 and q['commands']==[[52002,0,0,890,51,52001,52000,1,1]]
 assert g['scenarioStop']['global4F6']==109 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['scenarioTextSummary']['refused']==10 and g['scenarioTextSummary']['packets']==148 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==229 and g['ref313E8']==23 and len(g['lineAt'])==222 and len(g['rubyAt'])==7
 assert g['expectedMarks']==MARKS and g['drainedMarks']==DRAINED and g['clickPasses']==[40]+[2]*141 and len(g['msgWaits'])==142 and len(g['msgClicks'])==142 and g['caretFrame']==10 and g['caretFollow']==1
 assert any(w['a5198']&0x200 for w in g['msgWaits']) and all((w['a5198']&~0x4200)==0xC0000000 for w in g['msgWaits'])
 assert g['rubyMeasured']=={'Cx':4,'Cy':8} and [x['StopByteOffset'] for x in g['rubyAt']][:6]==[0x3F68,0x4B44,0x6114,0x6130,0x614C,0x6168] and all(x['b0']==0 and x['bc']==3 and x['c8']==8 and x['cc']==0 for x in g['rubyAt'])
 v=g['adv'];assert v['ShowCount']==77 and v['TimedShowCount']==229 and v['LineEndCount']==222 and v['history']==458 and v['RevealedRecords']==9789 and v['DoubleByteGlyphs']==153 and v['configWrites']==154 and v['a5198']==0 and v['Native59394']==0 and v['revealTimer']['Duration']==5
 assert v['ruby']['RubyCalls']==7 and v['ruby']['RubyGlyphs']==7 and v['ruby']['RubyBlankLocks']==7
 c=v['caret'];assert c['WaitIndicatorFrames63A04']==32 and c['WaitIndicatorDrawCount']==10 and c['WaitIndicatorEraseCount']==142 and c['NativeMessageWaitCompletions']==142 and c['NativeHostShortSleeps']==464
 t=v['readText'];assert t['sc0000']==DRAINED and t['Count464']==142 and t['Head460']==142 and t['High470']==142 and t['DrainedCount']==142
 s0,s1=g['stripeAt'];assert s0['Mode1FBC']==8 and s0['Count2020']==64 and s0['Stride2024']==16 and s0['timer']==15 and s1['StripeSteps']==80 and s1['LastStripeStep']==2 and s1['FrameCount']==76 and s1['presented']==s1['source'] and s1['diff']==[0,0,0,0] and t['ScriptCount']==1
 q=v['regions'];assert q['Count']==0 and q['ActiveRegionIndex']==-1 and q['LifecycleLatch'] is False and q['ResetCount']==1 and q['TrackingBeginCount']==1 and q['OwnerScriptName']=='SC0000.BIN'
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] not in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=38 and y['nodeOk'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost512Frame2/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
ADD='internal bool HasOccurrenceRecipe(int slot,int width,int height,int kind)'
for q in u['sources']:
 if q['path'].endswith('Sys4PreparedNativeSurfaceCreation.cs'):
  b=(r/q['path']).read_bytes();lines=b.split(b'\n');keep=[l for l in lines if ADD.encode() not in l];assert len(keep)==len(lines)-1 and hashlib.sha256(b'\n'.join(keep)).hexdigest().upper()==q['sha256'].upper(),'only the additive recipe query changed since 512'
 else:verify(q)
unityFailures=[pin(a/f/'unity.log') for f in ('UnityQueueHost515Frame2','UnityQueueHost515Frame3')]
reports+=[pin(a/'UnityQueueHost512Frame2/identity.json'),pin(a/'UnityQueueHost512Frame2/unity-type0-queue-host.json'),pin(a/'TargetRaster512/identity.json'),pin(r/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')]
adv=a/'Advance515b';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeMap514Acceptance.json')
for q in prior['protected']:verify(q)
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeSprite515.ps1','Doc/NativeAdvText.md','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeSprite515Dev{n}/stderr.log') for n in range(1,8) if (a/f'NativeSprite515Dev{n}/stderr.log').exists()]+[pin(a/f'NativeSprite515Final{k}/identity.json') for k in ('',2,3,4) if (a/f'NativeSprite515Final{k}/identity.json').exists()]+[pin(a/f'NativeFont516Dev{n}/stderr.log') for n in range(1,16) if (a/f'NativeFont516Dev{n}/stderr.log').exists()]+unityFailures+[pin(a/'Advance515/stderr.log')]
research=[pin(a/'NativeSprite515Dev1/native-gamestart506-scenario.json'),pin(a/'NativeSprite515Dev2/native-gamestart506-scenario.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeSprite515Acceptance.json';assert not mp.exists()
scope="Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SC0000 into FIELD:514 map vocabulary plus DRAWCH unit sprites (208 ids,key 0xFF00),38 literal kind0 creation recipes,a canonical FIELD font closure (3192 nodes over closure 0x75 sizes,0x2BD weights and configured catalog faces;byte-identical rebuilds reuse nodes) and 129 divided DRAWCHP portraits;DRAWCHP's authored font block (306C!=8 path) runs to the DRAWCHP.BIN 0x204@0x784 unit-name direct-text frontier;a synthetic return 0x2BD/0x75(22)/0x1A5/0x75(22) reaches the prepared ADV node. 38 synthetics;twice byte-identical;--advance PASS;Unity Tier2:515 sources compiled in Unity but execution stopped twice at the warm-copy timing check (maxMs 28/30 during AssetImportWorker prewarm;failures recorded);512 Tier2 results reused for unchanged sources,the only pinned change being the additive HasOccurrenceRecipe query (verified by line removal);the additive canonical font transition is exercised by the managed probe only."
limitations=['DRAWCHP direct text (0x204/0x205:text profiles,glyph packets,string vocabulary) not prepared (frontier)', '0x1B0 operand direction unverified natively (column7 source set independent of it)', 'Opcode 0x24F unknown to the parser (script 870 unprepared)', 'Vocabulary over-approximates by authored literal tables;non-literal writers are not modelled;CGMODE/ROOM-family writers excluded from inspection by quarantine', 'Append-namespace ids unprepared', 'Synthetic16ms manager clock;production timing host not exercised', 'Unity Tier2 for 515 incomplete:warm-copy stall during AssetImportWorker prewarm (2 recorded;harness isolation needed)', 'Font closure costs ~12s cold setup (3192 nodes);SELFONT enumerated faces unprepared', 'Map/unit presentation pixels not compared to native;GameSession and first battle not reached;no audible/visual user acceptance']
delegation=None
mp.write_text(json.dumps(dict(status='PASS_SCOPED_FIELD_UNIT_PANEL_TO_DIRECT_TEXT_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=['9316169bb87afa832a37365b','65e67edb1c605915a3e489bf'],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Unit sprites,canonical font closure and portraits to the DRAWCHP direct-text frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='existing 0x1F9/0x1F8 handlers;SETCH/SETEN row-copy dataflow from verified script bytes;0x1B0 direction open',
 oracle='Authored literal column vocabularies;route order through DRAWCHP;font return to the ADV node',
 managed='FIELD to the DRAWCHP direct-text frontier twice byte-identical;synthetics PASS;--advance PASS',
 unity='512 Tier2 reused for unchanged sources (SurfaceCreation differs only by the additive query,verified);515 Tier2 compiled but blocked twice by the warm-copy timing stall during AssetImportWorker prewarm',production='not integrated',acceptance='open'),
 blockers='DRAWCHP direct text;Unity Tier2 warm-copy harness isolation;opcode 0x24F parse;map presentation/GameSession;first battle;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress515:' not in s
note='Progress515: DRAWCH unit sprites (208 ids,key 0xFF00),38 literal kind0 creations,a canonical FIELD font closure (3192 nodes) and 129 DRAWCHP portraits are prepared cold;the route stops at DRAWCHP.BIN 0x204@0x784 (unit-name direct text). Unity Tier2 is blocked by a recorded warm-copy harness stall. Evidence:Tools/Artifacts/CombatC3Animated/NativeSprite515Acceptance.json;contracts:Doc/NativeAdvText.md Progress515. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover the DRAWCH unit-sprite dataflow')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: attach a cold-prepared direct-text owner to the canonical route (per-node/effect text profiles,format5 glyph packets for the authored DRAWCHP string tables 0x2E9F/0x4228/0x5998 and literals,0x205 numeric extents),isolate the Unity warm-copy timing from AssetImportWorker prewarm,then continue DRAWCHP 0x2DA/0x23B and FIELD toward controllable map state and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published FIELD sprites515;C3 open')
