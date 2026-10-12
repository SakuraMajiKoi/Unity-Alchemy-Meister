"""Publish SC0000 completion (prepared rotation commands) and the FIELD.BIN entry over the authored-call-table closure to the SETMAPTEX map-texture frontier (513);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeEntity513Final';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart513-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,284,2));DRAINED=MARKS
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart513-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SC0000_COMPLETE_TO_FIELD_MAPTEX_FRONTIER' and g['gsError']=='NotSupportedException:Reached image source is not prepared.' and g['gsErrorAt']['script']=='SETMAPTEX.BIN' and g['gsErrorAt']['ByteOffset']==0x58 and g['gsErrorAt']['Opcode']==0x1F9 and g['unparsableScripts']==[870] and g['closureScripts']==178 and g['rngDraws']==102 and g['adv']['WrapCount']==1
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
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=38 and y['nodeOk'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost512Frame2/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost512Frame2/identity.json'),pin(a/'UnityQueueHost512Frame2/unity-type0-queue-host.json'),pin(a/'TargetRaster512/identity.json'),pin(r/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')]
adv=a/'Advance513';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'native-surface-command-vm-tests.json'),pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeWrap512Acceptance.json')
for q in prior['protected']:verify(q)
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeEntity513.ps1','Doc/NativeAdvText.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeEntity513Dev{n}/stderr.log') for n in range(1,16) if (a/f'NativeEntity513Dev{n}/stderr.log').exists()]
research=[pin(a/'NativeEntity513Dev6/native-gamestart506-scenario.json'),pin(a/'NativeEntity513Dev12/native-gamestart506-scenario.json'),pin(a/'NativeEntity513Dev16/native-gamestart513-scenario.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeEntity513Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SYSTEM4 into SC0000 to completion:cold rotation-command preparation lets 0x1FE/0x21F entity setup run on the raw-record owners;229 timed lines,142 waits (all marks drained),seven ruby lines;SYSTEM4 0x1C08 mode4 literal call into FIELD.BIN; a cold authored-call-table closure (0x61/0x12C pointer tables feeding opcode3 calls;178 scripts parsed,1 unparsable unprepared);RNG unchanged to the FIELD call,102 authored draws after;to the SETMAPTEX.BIN 0x1F9@0x58 map-texture frontier. 38 synthetics;twice byte-identical;--advance PASS;Unity Tier2 reused from 512 by pinned unchanged runtime sources.'
limitations=['FIELD map-texture image vocabulary (SETMAPTEX 0x1F9 from global 0x140414) not cold-prepared (frontier)', 'Opcode 0x24F unknown to the parser (script 870 unprepared)', 'Closure over-approximates reachable scripts by authored literal tables (parse-only)', 'Unity Tier2 not re-run (runtime sources unchanged since 512;pinned reuse)', 'Synthetic16ms manager clock;production timing host not exercised', 'GameSession/map presentation and the first battle not reached;diagnostic mute,no audible/visual user acceptance']
delegation=None
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC0000_COMPLETE_TO_FIELD_MAPTEX_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=[],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC0000 completion and FIELD.BIN entry to the map-texture frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='existing handlers;rotation math NativeRotationMath223 reused;SYSTEM4 0x1C08 literal FIELD call verified from script bytes',
 oracle='Route,reveal,history,wait/read-mark and RNG-to-FIELD oracles over the full SC0000',
 managed='SC0000 complete and FIELD entry to the SETMAPTEX frontier twice byte-identical;38 synthetics;--advance PASS',
 unity='512 Tier2 reused by pinned unchanged runtime sources',production='not integrated',acceptance='open'),
 blockers='FIELD map-texture vocabulary;opcode 0x24F parse;map presentation/GameSession;first battle;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress513:' not in s
note="Progress513: cold rotation-command preparation lets SC0000's entity setup run;SC0000 now completes (229 lines,142 waits) and SYSTEM4 enters FIELD.BIN through a cold authored-call-table script closure. The route stops at SETMAPTEX.BIN 0x1F9@0x58,whose FIELD map-texture image is not cold-prepared. Evidence:Tools/Artifacts/CombatC3Animated/NativeEntity513Acceptance.json;contracts:Doc/NativeAdvText.md Progress513. Factory off/C3 open/C4 gated.\n\n"
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover the SC0000 entity setup family')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: cold-prepare the FIELD map-texture image vocabulary reached by SETMAPTEX.BIN 0x1F9 (global 0x140414 map texture table,slot 62,local key) and continue FIELD/map presentation toward GameSession and the first battle (decode opcode 0x24F when reached). Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published FIELD entry513;C3 open')
