"""Publish the native per-context 5800C/0x71 reset and the GAMESTART Start hover to the GSMES native 0x6E frontier (502);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeHover502Final';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
assert binaries[0]['sha256']==WORKER and binaries[1]['sha256']==DLL
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
IDLE='6C4350618EFB143785266C8B47E75548496EFB6A4A21E3FBB007C0334D721A8A';T2='777248EBE7BF1EC6789558AB5450AA1726BE53D24A3FBF56936F046EC30318F4'
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart502-hover.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
TAIL=['6630:75','663C:76','6648:77','6654:5B','6670:A0','66F0:51','670C:8F','7864:55','7878:55','788C:55','78A0:5A','78BC:5F','78D8:56','78F4:A0','79EC:51','7A08:5A','7A24:A0','7A7C:77','7A88:78','7A94:1A4','7AA8:5','6718:3','3C:7F','48:1B5','54:5A','70:A0','898:6E']
for k in (0,1):
 d=run/f'repeat-{k}';s=read(d/'native-title499-selection.json');t=read(d/'native-gamestart500-transition.json');g=read(d/'native-gamestart502-hover.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert s['status']=='PASS_SCOPED_TITLE_NEW_GAME_TO_GAMESTART_0x25_SETUP' and s['target1Sha']==IDLE and s['target2Sha']==T2 and s['rngUnchanged'] is True
 assert t['status']=='PASS_SCOPED_GAMESTART_TRANSITION_TO_IDLE' and t['finalPresented']==T2
 assert g['status']=='PASS_SCOPED_GAMESTART_HOVER_TO_GSMES_0x6E_FRONTIER' and (g['gsX'],g['gsY'])==(734,401)
 assert g['hoverLocals']=={'l3F5':0,'l3ED':734,'l3EE':401,'l3F4':0,'l3F3':16} and g['gsLastDepth']==3 and g['callbackAt71'] is False
 assert g['gsError']=='InvalidOperationException:GAMESTART stop UnsupportedOpcode@GSMES.BIN:898:show-text' and g['gsTrace'][-len(TAIL):]==TAIL and g['gsTrace'].count('6244:71')==1 and g['gsTrace'][g['gsTrace'].index('6244:71')-1]=='6230:1F7'
 assert g['context5800C']==[136,-1,6274,-1,-1,-1,-1,-1] and g['reset71WordOffset']==6274
 assert g['gsBlock']=={'BlockResetCount':10,'LastBlockWordOffset':6274,'FreshBlockOwnership':True,'NativeField7207C':0}
 assert (g['gsFont']['Size'],g['gsFont']['Weight'],g['gsFont']['Aspect'])==(22,700,1) and g['gsFont']['RebuildGeneration']-g['gsFontBefore']['RebuildGeneration']==5
 assert g['fadeMode']==4 and g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24 and b['evidenceReadMaxMs']>0
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost502Frame/identity.json');assert u['status']=='PASS'
for q in u['sources']:verify(q)
reports.append(pin(a/'UnityQueueHost502Frame/identity.json'))
adv=a/'Advance502';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json')]
prior=read(a/'NativeStart501Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeAdvLayouts.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4NativeScriptPreload.cs','Ported Game/Assets/Scripts/Sys4NativeTargetTransition.cs','Ported Game/Assets/Scripts/Sys4PreparedTargetTransitionHost.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeTargetTransitionTests.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeHover502.ps1']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/'NativeAdv502Dev1/stderr.log'),pin(a/'NativeAdv502Dev1/failure-event.json')]
research=[pin(a/f'NativeAdv502{n}/identity.json') for n in ('Helpers','Fields','Context')]
research+=[pin(a/'NativeAdv502Context'/f) for f in ('function-00405300.txt','function-0040e380.txt','function-00416f10.txt','function-0041c410.txt')]
research+=[pin(a/'NativeAdv502Helpers'/f) for f in ('function-004198d0.txt','function-00454a80.txt','function-0046e410.txt','function-0046eba0.txt','function-0046fb90.txt')]
research+=[pin(a/'NativeAdv502Fields/numeric-field-references.txt')]+[pin(a/f'NativeAdv502Dev{n}/stdout.log') for n in range(2,7)]
mp=a/'NativeHover502Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute):native per-context script record field 5800C (VM+57FA0 stride0x78;initializer 00405300 and clear 0040E380 set -1;0041C620 0x71 writes the code-relative word offset of its instruction) now owned per context slot and cleared on every context dispose;the canonical 0x71 owner runs in nested non-callback contexts (fresh blocks,ReadTextSkip off). In-player Sys4InputSnapshot hover at authored GAMESTART item0 (734,401) selects item0 (3F5=0),executes hover routine 0x187D:0x1F7 then native 0x71@0x6244 in context slot2 (5800C=6274,block reset10),authored font ops (size22/weight700/aspect1 through the sealed prepared font graph,5 rebuilds),call-script GSMES (external depth3) to native 0x6E@GSMES:0x898,which fails closed (show-text glyph/read-text owner unrecovered). TITLE idle budget max <=1.87ms excluding probe readback. BGM ch11 playing,RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS.'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_GAMESTART_HOVER_TO_GSMES_0x6E_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Only 5800C of the native per-context record is modelled;57FB4/57FB8/58014 remain owned by existing port state;save-version restore 00416F10 parked (PP3B)','ReadTextSkip 0x71 branch (0046E410/0046EBA0 with 57FF0/57FF4/57FF8) and 0x71 inside host callbacks still fail closed','GSMES description text (0x6E/0x6F/0x72 glyph/history/read-text ownership) unrecovered','0x22/0x24 authentic call site not yet reached;fade proof synthetic only','Synthetic16ms manager clock;production timing host not exercised','GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Native per-context 5800C/0x71 reset and GAMESTART hover to GSMES native 0x6E frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='00405300/0040E380/0041C620/0041C410/00416F10 5800C references statically exported;0041C620 non-ReadTextSkip path',oracle='Expected context words recomputed from the authored instruction offset;hover trace tail fixed from authored GAMESTART/GSMES bytes',managed='GAMESTART hover twice byte-identical;--advance regression PASS',unity='Tier2 FrameQueue compile and queue-host suites PASS',production='not integrated',acceptance='open'),blockers='GSMES native 0x6E/0x6F/0x72 text ownership unrecovered;ReadTextSkip 0x71 branch;authentic 0x24 fade,GameSession and first battle not reached;persistence,voice manager and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress502:' not in s
note='Progress502: native per-context record field 5800C (VM+57FA0 stride0x78;-1 from 00405300/0040E380,written by 0x71 0041C620) owned per context slot and cleared on every context dispose,so canonical 0x71 runs in nested contexts. GAMESTART Start hover (Sys4InputSnapshot,item0 734,401) now runs 0x71@0x6244 (slot2,5800C=6274),authored font ops through the sealed prepared font graph and call-script GSMES to native 0x6E@GSMES:0x898,which fails closed. Retained a11928f45a9d984ad7ca41ed (single TITLE budget spike,cause unproven). Evidence:Tools/Artifacts/CombatC3Animated/NativeHover502Acceptance.json. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover native script-context records (VM+57FA0 stride0x78')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover native 0x6E show-text (handler and its glyph/history/read-text producers on the canonical font/raster owners) with 0x6F/0x72 for the GSMES description,so the GAMESTART Start hover completes;then press/release Start through Sys4InputSnapshot to the authentic 0x24(1,80) fade and onward to UNITECH,prologue,GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published per-context 0x71 and GAMESTART hover GSMES 0x6E frontier502;C3 open')
