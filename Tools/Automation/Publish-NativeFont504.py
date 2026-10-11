"""Publish the SYSTEM4 ADV-loop font owners, 0x8B/0x197 corrections and SC0000 entry to its first background image frontier (504);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeFont504Final';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart504-scenario.json','native-adv-text504-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart504-scenario.json');y=read(d/'native-adv-text504-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SYSTEM4_ADV_LOOP_TO_SC0000_IMAGE_FRONTIER' and g['gsError']=='NotSupportedException:Reached image source is not prepared.'
 assert g['scenarioStop']=={'global4F6':109,'global306C':2,'fd41b':110,'fd437':5,'fd435':1}
 v=g['adv'];assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=18 and y['nodeOk'] is True and len(y['preflight'])==3
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost504Frame/identity.json');assert u['status']=='PASS'
for q in u['sources']:verify(q)
reports.append(pin(a/'UnityQueueHost504Frame/identity.json'))
adv=a/'Advance504';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json')]
closure=read(a/'NativeScenario504Closure/native-scenario-closure504.json');assert closure['status']=='PASS_STATIC_SCENARIO_CLOSURE_NUMERIC_AUDIT' and closure['scriptCount']==64 and closure['readableUnmatched']==[]
reports.append(pin(a/'NativeScenario504Closure/native-scenario-closure504.json'))
prior=read(a/'NativeText503Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4ScriptParser.cs','Ported Game/Assets/Editor/PreparedNativeSurfaceCopyTests.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeFont504.ps1','Tools/Automation/Audit-NativeScenarioClosure504.py','Doc/NativeAdvText.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeFont504Dev{n}/stderr.log') for n in (1,3,4,5,6,7)]
research=[pin(a/'NativeSecondary504Fields'/f) for f in ('identity.json','numeric-field-references.txt')]
research+=[pin(r/'Tools/Artifacts/OpcodeBatch/native-presentation-batch'/f) for f in ('opcode-197.txt','opcode-08B.txt','helper-0044efe0.txt')]
research+=[pin(a/'NativeText503Op8B/function-0041d390.txt')]+[pin(a/f'NativeFont504Dev{n}/stdout.log') for n in (2,8,9)]
mp=a/'NativeFont504Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute):58C10 bootstrap scalars (564=6,355D8=8 with secondary 50C/510 and paired 18E90/18E94) now owned at font bootstrap;0x8B 0041D390 writes VM+14E9C = text+564 line spacing (text engine VM+14938;503 split corrected),so startup SYSTEM4 0x9BC makes 564=10;native 0x197 0041D500 writes 355D8/50C/18E90/510/18E94 then 44EFE0 self rebuild for a byte-identical secondary LOGFONT (355CC/355D0/355D4=-4/4/8),changed sizes and 0x196 fail closed. GAMESTART Start route now continues into the SYSTEM4 ADV loop label_47E:0x75(22) proven kind1 size self edge and 0x76/0x77 colour self rebuilds on the reached bold size22 node,306C==2 skips set-font,then 0x19C/0x1F5 and call-script global4F6=109 SC0000 (64-script literal closure framed by native catalog arity,304749 Readable-matched checks);SC0000 background routine 0x1F9 FD41B=110 fails closed (image unprepared). 18 synthetic fixtures incl. isolated preflight refusals. RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS.'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SYSTEM4_ADV_LOOP_TO_SC0000_IMAGE_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,failureIds=[],correctsPrior=dict(manifest='Tools/Artifacts/CombatC3Animated/NativeText503Acceptance.json',claim='0x8B wrote a VM field separate from text+564 and 564 stayed 6',correction='VM+14E9C is text+564;564=10 at GSMES;503 visible glyph/retained/reveal outputs unaffected (564 is read only by EndLine after the advAt6F snapshot)'),productionFactoryInstalled=False,limitations=['Secondary GDI/TEXTMETRIC490 for changed 0x197 sizes and the 528-empty-face 44EFE0 skip are not modelled (fail closed)','SYSTEM4 ADV-loop first-iteration branch (306C!=2) is only exercised at startup 0x940;label_47E 2nd+ iterations after SC0000 return not reached','Scenario image preparation policy undecided:SC0000 writes 125 literal background IDs to FD41B;characters/CG/voice/BGM owners not yet reached','Timed text reveal (speed5),0x72 waits,ReadTextSkip,wrap,DBCS remain fail-closed','Synthetic16ms manager clock;production timing host not exercised','GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SYSTEM4 ADV-loop font owners and SC0000 scenario entry to first background image frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='0041D390/0041D500/44EFE0/58C10 statically exported;exhaustive 50C/510/18E90/18E94/355D8/355CC-355D4 writer scan;text engine VM+14938 call sites;SYS4INI 109=SC0000',oracle='Derived 355CC/355D0/355D4 from FILD/FMUL/FADD0.5/_ftol arithmetic;EndLine size+564;64-script closure decoded by native catalog arity against identical-SHA Readable listings',managed='Start route to SC0000 twice byte-identical;18 synthetics;--advance regression PASS',unity='Tier2 FrameQueue compile and queue-host suites PASS',production='not integrated',acceptance='open'),blockers='SC0000 scenario image preparation policy (125 literal FD41B backgrounds) and character/CG/voice/BGM owners;timed text reveal/0x72 waits;GameSession and first battle not reached;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress504:' not in s
note='Progress504: 0x8B writes VM+14E9C = text+564 line spacing (text engine VM+14938;corrects 503\'s split;564=10 from SYSTEM4 0x9BC);58C10 scalars owned at font bootstrap;native 0x197 runs the 44EFE0 identical secondary self rebuild (changed sizes and 0x196 fail closed). GAMESTART Start now continues through the SYSTEM4 ADV loop (0x75 size and 0x76/0x77 colour self edges;306C==2 skips set-font) into call-script global4F6=109 SC0000 (64-script closure framed by native catalog arity) to its first background 0x1F9 FD41B=110,which fails closed. Evidence:Tools/Artifacts/CombatC3Animated/NativeFont504Acceptance.json;contracts:Doc/NativeAdvText.md. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: prepare the SYSTEM4 ADV-loop font/setting owners from 0x125C')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: establish evidence-backed SC0000 scenario image preparation (the 125 authored FD41B background literals and the 0x1F9 background routine at 0x84074;native loads synchronously at 0x1F9) on the canonical source/loader owners,then follow SC0000 to its first dialogue and recover the timed 0x6E reveal (speed5,45B710/44C8C0) and 0x72 wait toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published SYSTEM4 ADV loop and SC0000 entry frontier504;C3 open')
