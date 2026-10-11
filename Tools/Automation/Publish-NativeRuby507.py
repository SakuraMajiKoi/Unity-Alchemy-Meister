"""Publish native 0x196 display-furigana (0041D3C0/45B710 tail/4590D0/45E4E0 blank/450AC0 flagged reveal) and the 00411A40 0x4000/0x200 wait fall-through to the SC0000 double-byte frontier (507);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeRuby507Final';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart507-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,40,2))
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart507-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SC0000_RUBY_TO_DOUBLE_BYTE_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop InvalidOperand@SC0000.BIN:4CF8:Native ADV double-byte text remains unrecovered.'
 assert g['scenarioStop']['global4F6']==109 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==43
 assert g['expectedMarks']==MARKS and g['clickPasses']==[40]+[2]*19 and len(g['msgWaits'])==20 and len(g['msgClicks'])==20 and g['caretFrame']==10 and g['caretFollow']==1
 assert sum(1 for w in g['msgWaits'] if w['a5198']==0xC0000200)>=1 and all(w['a5198'] in (0xC0000000,0xC0000200) for w in g['msgWaits'])
 assert g['rubyMeasured']=={'Cx':4,'Cy':8} and [x['StopByteOffset'] for x in g['rubyAt']]==[0x3F68,0x4B44] and all(x['b0']==0 and x['bc']==3 and x['c8']==8 and x['cc']==0 for x in g['rubyAt'])
 v=g['adv'];assert v['TimedShowCount']==43 and v['LineEndCount']==41 and v['history']==85 and v['RevealedRecords']==1988 and v['a5198']==0 and v['Native59394']==0 and v['revealTimer']['Duration']==5
 assert v['ruby']['RubyCalls']==2 and v['ruby']['RubyGlyphs']==2 and v['ruby']['RubyBlankLocks']==2
 c=v['caret'];assert c['WaitIndicatorFrames63A04']==32 and c['WaitIndicatorDrawCount']==10 and c['WaitIndicatorEraseCount']==20 and c['NativeMessageWaitCompletions']==20 and c['NativeHostShortSleeps']==98
 t=v['readText'];assert t['sc0000']==MARKS and t['Count464']==20 and t['Head460']==20 and t['High470']==20 and t['DrainedCount']==20 and t['ScriptCount']==1
 q=v['regions'];assert q['Count']==11 and q['ActiveRegionIndex']==-1 and q['LifecycleLatch'] is True and q['OwnerScriptName']=='SC0000.BIN'
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=30 and y['nodeOk'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost507Frame2/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost507Frame2/identity.json'),pin(a/'UnityQueueHost507Frame2/unity-type0-queue-host.json')]
adv=a/'Advance507b';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeWait506Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/RubyExtentOracle.cs','Tools/Automation/Test-NativeRuby507.ps1','Doc/NativeAdvText.md','Doc/NativeOpcodeEvidence.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeRuby507Dev{n}/stderr.log') for n in (1,2,3)]+[pin(a/'Advance507/stderr.log'),pin(a/'Advance507/NOT-THE-GATE.txt'),pin(a/'UnityQueueHost507Frame/unity.log'),pin(a/'UnityQueueHost507Frame/identity.json'),pin(r/'Tools/Artifacts/WorkflowHygiene/selection/unity-warmcopy-507frame.json')]
research=[pin(p) for n in ('NativeRuby507Op196','NativeRuby507Draw','NativeRuby507Plain','NativeRuby507Funcs','NativeRuby507Tail','NativeRuby507Fields','Reviewer507-Tail-00412320-b') for p in sorted((a/n).glob('*.txt'))+[a/n/'identity.json']]
research+=[pin(a/'NativeFont259Initialization/function-00458C10.txt'),pin(a/'NativeFont259Initialization/function-004588d0.txt'),pin(a/'NativeWait506Funcs/function-00411A40.txt')]
research+=[pin(a/'NativeRuby507Dev4/native-gamestart507-scenario.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeRuby507Acceptance.json';assert not mp.exists()
scope=('Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SYSTEM4 into SC0000:native 0x196 0041D3C0 (progress7,operand3 reading bounded to 1023 bytes,'
 '0x6E immediate/timed structure without the ReadTextSkip head,operand1 = 4198D0 slot) with the 45B710 reading tail (pen flag1,4590D0(slot,reading,flags,close.right-start.x,&rec[start].x)):'
 '4590D0 on secondary font448 (50C LOGFONT;C8=-50C,CC=355DC=0;GetTextExtentPoint32A cx/cy,bc/b0 spacing,y=start.y+50C under D3D),45EB30->45E4E0 blank (47BA80 geometry,47E580/47E600 lock only,'
 'BlankExtentMode1 local measure),457A10 history and 454E90 retained flags|4,flag-1 ruby records revealed in one 450AC0 pass;00411A40 0x4000/0x200 fall through to the 0x80000000 wait (reviewed static evidence) '
 'so the 0xC2 BGM fade coexists with a serviced 0x72. Twenty SC0000 waits,two ruby sites (0x3F68,0x4B44;independent GDI extent oracle cx4/cy8),43 timed lines,to the double-byte 0x6E@4CF8 which fails closed '
 'as InvalidOperand. 30 synthetics;RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS (one recorded warm-copy timing outlier on the first Unity run).')
limitations=['Double-byte glyph ownership (44C ascent/45C560) not implemented (frontier 0x6E@4CF8)',
 'Nonblank ruby glyphs (45E4E0 GGO on font355C8,45CFF0),DBCS readings,multi-character reading extents,empty readings with a base,B61C!=0,44F180 (548==0) and the GDI device fail closed',
 '0x2BE (00423320) and 4596F0 writers of 355DC not modelled','Ruby pixels not compared with native frames (blank only;record words)',
 'Pass-prologue BGM service order vs the 00411A40 render block not re-verified (audio/frame ordering unchanged from prior acceptance)',
 'Unity warm-copy single-sample stall ee8bc022dab421a798e6464a (31.75ms,cause unproven;rerun passed)',
 'Synthetic16ms manager clock;production timing host not exercised','GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']
delegation=dict(agent='native-reviewer',model='claude-haiku-5-5',question='00411A40 A5198 branch fall-through vs exclusive relative to 004127D1',
 outcome='verified finding (static);decisive instructions 004120B1..004120EC,00412445,004127D1..004127E4 re-checked by the primary',
 artifacts=['Tools/Artifacts/CombatC3Animated/Reviewer507-Tail-00412320-b','Tools/Artifacts/CombatC3Animated/Reviewer507-Tail-00412320 (failed export attempt,not evidence)'])
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC0000_RUBY_TO_DOUBLE_BYTE_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=['ee8bc022dab421a798e6464a'],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC0000 native 0x196 display-furigana ruby and wait fall-through bits to the double-byte frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='0041D3C0,0045B710 tail,004590D0,0045EB30,0045E4E0,00450AC0,0045C1F0,0044EFE0,00454E90,00457A10,00453800 statically exported;355C8/31478/355DC/355E8/B61C scans;00411A40 tail reviewed',
 oracle='Independent probe GDI extent oracle (own DC/font,GetTextExtentPoint32A=GetTextExtentExPointA) for ruby placement;timed passes = base length+1',
 managed='SC0000 twenty waits and two ruby sites to the double-byte frontier twice byte-identical;30 synthetics;--advance PASS',
 unity='Tier2 FrameQueue compile and queue-host suites PASS (rerun after one recorded timing outlier)',production='not integrated',acceptance='open'),
 blockers='Double-byte ADV glyphs (44C/45C560);nonblank ruby glyph pixels;region/auto/voice/backlog wait branches;scenario image memory policy;GameSession and first battle not reached;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress507:' not in s
note=('Progress507: native 0x196 display-furigana (0041D3C0) now runs on the canonical ADV owners:45B710 tail calls the 4590D0 ruby renderer on secondary font448;blank ruby glyphs become flag-1 records '
 '(one extra 450AC0 reveal pass) with flags|4 history/retained entries,checked against an independent GDI extent oracle. 00411A40 bits 0x4000/0x200 (voice restoration/BGM fade) fall through to the 0x80000000 wait,'
 'so the 0xC2 fade coexists with 0x72. The authentic route services twenty SC0000 waits and two ruby sites to the double-byte 0x6E@4CF8,which fails closed. '
 'Evidence:Tools/Artifacts/CombatC3Animated/NativeRuby507Acceptance.json;contracts:Doc/NativeAdvText.md. Factory off/C3 open/C4 gated.\n\n')
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover native 0x196 display-furigana (0041D3C0)')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover native double-byte ADV glyph ownership for 45B710/462DD0/460250 (DBCS extents,44C ascent,45C560 cell centring,the aspect1 SelectObject(44C) path) on the canonical text owners with cold prepared DBCS packets,then continue SC0000 dialogue from 0x6E@4CF8 toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published native 0x196 ruby507;C3 open')
