"""Publish the 45B710 auto line-feed wrap and physical 0047D980 re-creation of fresh occurrences to the SC0000 0x1FE frontier (512);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeWrap512Final2';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart512-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,100,2));DRAINED=list(range(1,98,2))
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart512-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SC0000_WRAP_TO_0x1FE_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop UnsupportedOpcode@SC0000.BIN:855C:set-entity-axis-angle' and g['adv']['WrapCount']==1 and g['recreatedOccurrences']>=1
 w=g['q21c'];assert w['at']==0x82F1C and w['diff37']==[0,0,0,0] and w['hash51']==w['hash37'] and any(w['diff36'][:3]) and g['scenarioStop']['fd41b']==125
 q=g['q223'];assert q['at']==0x85650 and q['kind36']==2 and q['slot51']==[1024,576,2] and q['created51']==1 and q['resource51']==-1 and q['dirty']==1 and q['commands']==[[52002,0,0,890,51,52001,52000,1,1]]
 assert g['scenarioStop']['global4F6']==109 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['scenarioTextSummary']['refused']==10 and g['scenarioTextSummary']['packets']==148 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==95 and g['ref313E8']==23 and len(g['lineAt'])==88 and len(g['rubyAt'])==7
 assert g['expectedMarks']==MARKS and g['drainedMarks']==DRAINED and g['clickPasses']==[40]+[2]*49 and len(g['msgWaits'])==50 and len(g['msgClicks'])==50 and g['caretFrame']==10 and g['caretFollow']==1
 assert any(w['a5198']&0x200 for w in g['msgWaits']) and all((w['a5198']&~0x4200)==0xC0000000 for w in g['msgWaits'])
 assert g['rubyMeasured']=={'Cx':4,'Cy':8} and [x['StopByteOffset'] for x in g['rubyAt']][:6]==[0x3F68,0x4B44,0x6114,0x6130,0x614C,0x6168] and all(x['b0']==0 and x['bc']==3 and x['c8']==8 and x['cc']==0 for x in g['rubyAt'])
 v=g['adv'];assert v['ShowCount']==16 and v['TimedShowCount']==95 and v['LineEndCount']==88 and v['history']==190 and v['RevealedRecords']==4155 and v['DoubleByteGlyphs']==31 and v['configWrites']==32 and v['a5198']==0x4200 and v['Native59394']==0 and v['revealTimer']['Duration']==5
 assert v['ruby']['RubyCalls']==7 and v['ruby']['RubyGlyphs']==7 and v['ruby']['RubyBlankLocks']==7
 c=v['caret'];assert c['WaitIndicatorFrames63A04']==32 and c['WaitIndicatorDrawCount']==10 and c['WaitIndicatorEraseCount']==50 and c['NativeMessageWaitCompletions']==50 and c['NativeHostShortSleeps']==188
 t=v['readText'];assert t['sc0000']==DRAINED and t['Count464']==50 and t['Head460']==49 and t['High470']==49 and t['DrainedCount']==49
 s0,s1=g['stripeAt'];assert s0['Mode1FBC']==8 and s0['Count2020']==64 and s0['Stride2024']==16 and s0['timer']==15 and s1['StripeSteps']==80 and s1['LastStripeStep']==2 and s1['FrameCount']==76 and s1['presented']==s1['source'] and s1['diff']==[0,0,0,0] and t['ScriptCount']==1
 q=v['regions'];assert q['Count']==11 and q['ActiveRegionIndex']==-1 and q['LifecycleLatch'] is True and q['OwnerScriptName']=='SC0000.BIN'
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=38 and y['nodeOk'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost512Frame2/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost512Frame2/identity.json'),pin(a/'UnityQueueHost512Frame2/unity-type0-queue-host.json'),pin(a/'TargetRaster512/identity.json'),pin(r/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')]
adv=a/'Advance512b';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeBlend511Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Editor/PreparedNativeSurfaceCopyTests.cs','Tools/Native/TargetRaster/sys4_target_raster.cpp','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeWrap512.ps1','Doc/NativeAdvText.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeWrap512Dev{n}/stderr.log') for n in range(1,12) if (a/f'NativeWrap512Dev{n}/stderr.log').exists()]+[pin(a/'NativeWrap512Final/SUPERSEDED.txt'),pin(a/'NativeWrap512Final/identity.json'),pin(a/'UnityQueueHost512Frame/unity.log'),pin(r/'Tools/Artifacts/WorkflowHygiene/selection/unity-occurrence322-512frame.json')]
research=[pin(p) for n in ('NativeWrap512Funcs',) for p in sorted((a/n).glob('*.txt'))+[a/n/'identity.json'] if p.exists()]
research+=[pin(a/'NativeRuby507Funcs/function-0045b710.txt'),pin(a/'NativeWrap512Dev13/native-gamestart512-scenario.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeWrap512Acceptance.json';assert not mp.exists()
scope="Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SYSTEM4 into SC0000:45B710 auto line-feed wrap (4647D0 bit1 with 57C==1 except 8141/8142/8176;line so far -> 459640 history and 454E90 retained,4163D0 same-size rebuild on a prepared self edge,45B0A0 line end;restart at the new pen;tail uses the last line) and physical 0047D980 re-creation of retired fresh occurrences (native sys4_target_recreate_created_render_target releases then CreateTexture's a driver-fresh texture;content unspecified;19 on the route). Route:one wrap@6184,seven ruby lines (empty 0x196@6590),50 waits,FD41B=125,to the 0x1FE set-entity-axis-angle@855C frontier. 38 synthetics incl. a positive wrap fixture;RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS (Occurrences322 fixture updated to the re-creation policy)."
limitations=['0x1FE set-entity-axis-angle (entity rotation) not routed on the canonical owners (frontier SC0000:855C)', 'Wrapped ruby (proportional reading split),wrap without a prepared self size edge,vertical overflow 407AB0 fail closed;wrap oracle cannot judge kinsoku on runtime-string lines', 'Physical re-creation of a still-selected target is refused (retained texture lease unrecovered)', 'Synthetic16ms manager clock;production timing host not exercised', 'GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']
delegation=None
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC0000_WRAP_TO_0x1FE_FRONTIER',scope=scope,correctsPrior=dict(claim='fresh occurrence pool exhaustion has no reusable fallback (Occurrences322)',correction='a retired occurrence is physically re-created by the native 0047D980 path and returned to its pool;previous texture bytes are never deliberately reused'),reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=['e628baa38a5a27472218ac03'],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC0000 45B710 auto line-feed wrap and physical occurrence re-creation to the 0x1FE frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='0045B710 wrap block 0045B9A4..0045BCA7,004163D0,004647D0,00459640 statically exported/re-read',
 oracle='Wrap-aware per-record pen oracle from the pre-draw pen (L.1C,L.24,size+564),wrap-aware history/line-end/unit counts;positive wrap fixture',
 managed='SC0000 to the 0x1FE frontier twice byte-identical;38 synthetics;--advance PASS',
 unity='Tier2 FrameQueue PASS with the rebuilt raster DLL (TargetRaster512)',production='not integrated',acceptance='open'),
 blockers='0x1FE entity axis angle and the entity/rotation family;wrapped ruby;opener 313D8/8140 glyphs;region/auto/voice/backlog wait branches;GameSession and first battle not reached;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress512:' not in s
note='Progress512: 45B710 now wraps lines natively (57C==1,kinsoku 8141/8142/8176,459640/454E90 line close,4163D0,45B0A0) and retired fresh occurrences are physically re-created through a new native raster entry (release then driver CreateTexture,content unspecified). The SC0000 route continues through wrapped dialogue and repeated background loads (FD41B=125,50 waits) to the 0x1FE set-entity-axis-angle@855C frontier. Evidence:Tools/Artifacts/CombatC3Animated/NativeWrap512Acceptance.json;contracts:Doc/NativeAdvText.md Progress512. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover the 45B710 auto line-feed wrap')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover the SC0000 entity setup family reached at 0x8458..0x855C (0x219/0x217/0x1FF/0x1FE set-entity-axis-angle) on the canonical record/rotation owners (native handlers,entity record fields,rotation math reuse),then continue SC0000 toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published wrap512;C3 open')
