"""Publish the canonical native ADV text owner (GSMES immediate show-text) and the GAMESTART Start/0x24 fade route to the SYSTEM4 0x75 frontier (503);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeText503Final3';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
assert binaries[0]['sha256']==WORKER and binaries[1]['sha256']==DLL
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart503-text.json','native-adv-text503-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
ORDER=['898:6E','8AC:6F','1014:1B5','67AC:24','6864:1F9','69A8:3','6AE0:1F8','6BB8:2']
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart503-text.json');y=read(d/'native-adv-text503-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_GAMESTART_START_TO_SYSTEM4_ADV_FONT_FRONTIER'
 assert g['gsError']=='InvalidOperationException:GAMESTART stop InvalidOperand@SYSTEM4.BIN:125C:Native selected font rebuild remains unprepared'
 assert g['adv']['ShowCount']==1 and g['adv']['LineEndCount']==1 and g['advAt6F']['RevealedRecords']==41 and len(g['fadeAlphas'])==79
 assert g['hoverOk'] and g['pressOk'] and g['releaseOk'] and g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True
 assert y['status']=='PASS' and y['checks']>=14
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost503Frame2/identity.json');assert u['status']=='PASS'
for q in u['sources']:verify(q)
reports.append(pin(a/'UnityQueueHost503Frame2/identity.json'))
adv=a/'Advance503c';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json')]
prior=read(a/'NativeHover502Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Scripts/Sys4NativeAdvLayouts.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeDirectGlyph.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeDirectText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontLayout.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Editor/PreparedNativeSurfaceCopyTests.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeText503.ps1','Doc/NativeAdvText.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/'NativeText503Dev7/failure-event.json'),pin(a/'NativeText503Dev7/native-opening360-frame-budget.json'),pin(a/'NativeText503Dev13/INVALID-STALE-BINARY.txt'),pin(a/'NativeText503Final/INVALID-TEST-EXPECTATION.txt'),pin(a/'NativeText503Final2/INVALID-TEST-EXPECTATION.txt'),pin(a/'Advance503/INVALID-INVOCATION.txt'),pin(a/'Advance503b/INVALID-INVOCATION.txt'),pin(a/'UnityQueueHost503Frame/unity.log'),pin(r/'Tools/Artifacts/WorkflowHygiene/selection/unity-warm-copy-503.json')]
research=[]
for n in ('AutoLf','AutoLf2','B61C','B710Tail','C560','Glyph250Head','Glyph250Tail','Handlers','Helpers','Init','Init2','Init3','Op81','Op8B','Speed','Tier2','Tier3','Fields','Fields2','Fields3','Fields4','Fields5','Fields6'):
 d=a/f'NativeText503{n}';research+=[pin(f) for f in sorted(d.iterdir()) if f.name!='stderr.log']
mp=a/'NativeText503Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute):canonical ADV text owner Sys4NativeAdvText on the same VM/font session/record registry/layout/raster owners runs GSMES native 0x7F/0x1B5/0x6E/0x6F/0x1B5 on the immediate path (45C1F0/45B710/460250/450AC0/45B0A0):41-glyph vector from (63,28) advance 11 bottom 51,retained rect (63,28,514,51),41 reveal SetDraw records and same-node rebuilds on the prepared bold size22 aspect1 node,edge radius from CHECKCONFIG-authored FD49A {0,1}. In-player Sys4InputSnapshot hover/press/release of GAMESTART Start reaches the authored 0x24(1,80) mode3 white fade (79 frames within 1 of an independent blend),image17839,0x21C waits,UNITECH/CCINIT through the 3D4260 call-script table,target1 re-create/capture and GAMESTART exit to SYSTEM4 0x75(22)@0x125C,which fails closed (selected font rebuild unprepared). 14 fail-closed synthetics. RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS.'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_GAMESTART_START_TO_SYSTEM4_ADV_FONT_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,failureIds=['ed09e84b3c5f68432b4a9403','260ec3d7582d6c70a96ca6cd'],productionFactoryInstalled=False,limitations=['Immediate (speed 0) single-line path only;timed reveal,ReadTextSkip,wrap,DBCS,aspect0/2 and 548==0 fail closed','Preflight refusals with a current font epoch are not isolated by synthetics (asserted behind the stale-epoch gate)','TextState may be partially mutated by the failing SYSTEM4 0x75 rebuild;ShowImmediate leaves Native35598=1 on a throw (both terminal)','Authentic writer of +0x14E9C before GAMESTART not identified','Synthetic16ms manager clock;production timing host not exercised','LOGO modal budget spike ed09e84b3c5f68432b4a9403 and Unity warm-copy failure 260ec3d7582d6c70a96ca6cd single occurrences,cause unproven','Prologue,GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Canonical native ADV text owner and GAMESTART Start 0x24 fade route to SYSTEM4 0x75 frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='0x6E/0x6F/0x7F/0x1B5/0x8B handlers and 45C1F0/45B710/460250/450AC0/45B0A0 immediate path statically exported;CHECKCONFIG FD49A literals',oracle='Glyph vector/retained rect recomputed from metrics;fade alphas compared with an independent white blend;authored trace order from GAMESTART/GSMES/SYSTEM4 bytes',managed='GAMESTART Start route twice byte-identical;14 fail-closed synthetics;--advance regression PASS',unity='Tier2 FrameQueue compile and queue-host suites PASS',production='not integrated',acceptance='open'),blockers='SYSTEM4 ADV-loop font/setting owners from 0x125C (0x75/0x76/0x77/set-font/0x2BD/0x197/0x8B/0x78/0x1A4) unprepared;timed/ReadTextSkip/wrap/DBCS text;prologue,GameSession and first battle not reached;persistence,voice manager and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress503:' not in s
note='Progress503: canonical ADV text owner Sys4NativeAdvText runs GSMES native 0x7F/0x1B5/0x6E/0x6F immediate show-text on the same VM/font/record/raster owners (41 glyphs,retained rect,reveal records,CHECKCONFIG edge radius);GAMESTART Start press/release reaches the authored 0x24(1,80) white fade,UNITECH/CCINIT and exits to SYSTEM4 0x75(22)@0x125C,which fails closed. Retained ed09e84b3c5f68432b4a9403 (LOGO budget spike) and 260ec3d7582d6c70a96ca6cd (Unity warm-copy,single occurrence),causes unproven. Evidence:Tools/Artifacts/CombatC3Animated/NativeText503Acceptance.json;contracts:Doc/NativeAdvText.md. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover native 0x6E show-text')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: prepare the SYSTEM4 ADV-loop font/setting owners from 0x125C (0x75(22),0x76,0x77(FD498),set-font global string 279,0x2BD,0x197,0x8B,0x78(FD499),0x1A4(FD49A),call 0xBAC,0x19C) on the canonical font session,then follow call-script global 4F6 into the prologue scenario toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published canonical ADV text owner and GAMESTART Start route to SYSTEM4 0x75 frontier503;C3 open')
