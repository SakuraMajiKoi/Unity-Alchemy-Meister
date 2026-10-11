"""Publish native double-byte ADV glyphs (45B710 nb2/font44C/460250 uncalibrated GGO/45C560 centring) and SC0000 target occurrences to the canonical 0x28 frontier (508);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeDbcs508Final';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
syn=read(run/'synthetic/native-target-transition-tests.json');assert syn['status']=='PASS' and syn['checks']>=1092
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json')]
deterministic=['native-gamestart508-scenario.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-gamestart500-gsops.json','native-title499-selection.json','native-title499-release-trace.json','native-title499-locals.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
MARKS=list(range(1,46,2));DRAINED=list(range(1,44,2))
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'native-gamestart508-scenario.json');y=read(d/'native-adv-text506-synthetic.json');m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert g['status']=='PASS_SCOPED_SC0000_DOUBLE_BYTE_TO_0x28_FRONTIER' and g['gsError']=='InvalidOperationException:GAMESTART stop InvalidOperand@SC0000.BIN:51B0:Canonical native 0x28 transition is not recovered; the legacy transition path is not canonical.'
 assert g['scenarioStop']['global4F6']==109 and g['scenarioImageSummary']['count']==125 and g['scenarioTextSummary']['shows']==1474 and g['scenarioTextSummary']['ruby']==13 and g['scenarioTextSummary']['rubyRefused']==0 and g['scenarioTextSummary']['refused']==10 and g['scenarioTextSummary']['packets']==148 and g['timedPasses']==g['timedLengths'] and len(g['timedPasses'])==47 and g['ref313E8']==23 and len(g['lineAt'])==45
 assert g['expectedMarks']==MARKS and g['drainedMarks']==DRAINED and g['clickPasses']==[40]+[2]*22 and len(g['msgWaits'])==23 and len(g['msgClicks'])==23 and g['caretFrame']==10 and g['caretFollow']==1
 assert sum(1 for w in g['msgWaits'] if w['a5198']==0xC0000200)>=1 and all(w['a5198'] in (0xC0000000,0xC0000200) for w in g['msgWaits'])
 assert g['rubyMeasured']=={'Cx':4,'Cy':8} and [x['StopByteOffset'] for x in g['rubyAt']]==[0x3F68,0x4B44] and all(x['b0']==0 and x['bc']==3 and x['c8']==8 and x['cc']==0 for x in g['rubyAt'])
 v=g['adv'];assert v['TimedShowCount']==47 and v['LineEndCount']==45 and v['history']==93 and v['RevealedRecords']==2181 and v['DoubleByteGlyphs']==1 and v['a5198']==0 and v['Native59394']==0 and v['revealTimer']['Duration']==5
 assert v['ruby']['RubyCalls']==2 and v['ruby']['RubyGlyphs']==2 and v['ruby']['RubyBlankLocks']==2
 c=v['caret'];assert c['WaitIndicatorFrames63A04']==32 and c['WaitIndicatorDrawCount']==10 and c['WaitIndicatorEraseCount']==23 and c['NativeMessageWaitCompletions']==23 and c['NativeHostShortSleeps']==107
 t=v['readText'];assert t['sc0000']==DRAINED and t['Count464']==23 and t['Head460']==22 and t['High470']==22 and t['DrainedCount']==22 and t['ScriptCount']==1
 q=v['regions'];assert q['Count']==11 and q['ActiveRegionIndex']==-1 and q['LifecycleLatch'] is True and q['OwnerScriptName']=='SC0000.BIN'
 assert v['NativeField564']==10 and v['SecondaryRebuildCount']==1 and (v['Native355CC'],v['Native355D0'],v['Native355D4'])==(-4,4,8) and v['fontAtStop']['EpochCurrent'] is True and v['fontAtStop']['CurrentNode'] in v['fontAtStop']['gsSizedNodes']
 assert g['diagnostics']==[] and g['reports']==[] and g['rngUnchanged'] is True and g['hoverOk'] and g['pressOk'] and g['releaseOk']
 assert y['status']=='PASS' and y['checks']>=33 and y['nodeOk'] is True
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['images']==8 and b['status']=='PASS' and b['frameMaxMs']<=16.67 and len(b['perPass'])==24
 reports+=[pin(d/n) for n in deterministic+['native-title364-menu.json','native-title364-frame-budget.json']]
u=read(a/'UnityQueueHost508Frame2/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost508Frame2/identity.json'),pin(a/'UnityQueueHost508Frame2/unity-type0-queue-host.json')]
adv=a/'Advance508';assert adv.joinpath('stderr.log').stat().st_size==0 and adv.joinpath('result.txt').read_text(encoding='utf-8').startswith('PASS')
reports+=[pin(adv/'stdout.log'),pin(adv/'result.txt'),pin(adv/'native-target-transition-tests.json'),pin(adv/'native-mouse-vm-tests.json'),pin(adv/'native-skip-vm-tests.json')]
prior=read(a/'NativeRuby507Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeAdvText.cs','Ported Game/Assets/Editor/NativeAdvTextureClearTests.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeDbcs508.ps1','Doc/NativeAdvText.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[pin(a/f'NativeDbcs508Dev{n}/stderr.log') for n in range(1,13)]+[pin(a/'NativeDbcs508Dev9/native-opening360-frame-budget.json'),pin(r/'Tools/Artifacts/WorkflowHygiene/selection/logo-budget-508dev9.json'),pin(a/'UnityQueueHost508Frame/unity.log'),pin(a/'UnityQueueHost508Frame/identity.json'),pin(r/'Tools/Artifacts/WorkflowHygiene/selection/unity-advclear-508frame.json')]
research=[pin(p) for n in sorted(x.name for x in a.iterdir() if x.is_dir() and x.name.startswith('Reviewer508-')) for p in sorted((a/n).glob('*.txt'))+[a/n/'identity.json'] if p.exists()]
research+=[pin(a/'NativeFont282GlyphKeysEvidence/function-00460250.txt'),pin(a/'NativeRuby507Funcs/function-0045b710.txt'),pin(a/'NativeDbcs508Dev3/native-gamestart506-scenario.json'),pin(a/'NativeDbcs508Dev13/native-gamestart508-scenario.json')]+[pin(run/f'repeat-{k}/native-scenario506-preparation-timing.json') for k in (0,1)]
mp=a/'NativeDbcs508Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (native Sound slice under diagnostic mute) from GAMESTART Start through SYSTEM4 into SC0000:45B710 double-byte units (lead>=0x80 outside A0..DF;SelectObject(44C) at 0045BD94 instead of 51B70,tmAscent of font44C in the 313F0/31430/355E4 y terms,advance (short)313E8/1=23,no per-glyph 52320 rebuild);font44C = 52320 layout record3 (00452320 @004526C2);460250 >=0x100 uncalibrated GGO on the selected 44C (packets prepared cold from record3);0045C560 centring classes from age.exe tables VA57D1A0/57D184 (-1:313D4/2 cell,0:no centring,1:313D8 fail-closed);18 cold fresh SC0000 0x1F8 kind2 target occurrences. Twenty-three SC0000 waits,two ruby sites,47 timed lines (one reached double-byte unit;per-record advance oracle over 45 lines),authored 0x1F8@4EB4,to the canonical 0x28@51B0 frontier which fails closed. 33 synthetics incl. a double-byte immediate draw and 45C560 classes;RNG unchanged,no diagnostics;twice byte-identical;--advance and Unity Tier2 FrameQueue PASS (one recorded ADV-clear budget failure on the first Unity run).'
limitations=['Canonical native 0x28 striped transition not implemented (frontier SC0000:51B0)', 'Only one double-byte unit reached (translated SC0000);double-byte glyph pixels not compared with native frames', 'Opening brackets under 45C560 centring (313D8),full-width blank 8140,trail-0 keys and the variable-slot 0x1F8@0x85574 fail closed', 'LOGO modal budget spike recurred in Dev9 (f1caa1feebfe025bf3327333,17.56ms,cause unproven);Unity ADV texture-clear budget/allocation failure 8a6f9a3ca6b687351973fa60 (no values captured;diagnostic extended;rerun passed)', 'Synthetic16ms manager clock;production timing host not exercised', 'GameSession and first battle not reached;diagnostic mute,no audible/visual user acceptance']
delegation=dict(agent='native-reviewer',model='claude-haiku-5-5',question='writers/creation recipe of text-engine font +44C,0045C560 contract,00460250 DBCS branches',
 outcome='verified findings (static) with documented unknowns (451340 measured DBCS width,5CE848 ftol path,AspectMode runtime);primary re-checked 0045BD94 SelectObject(44C),00460250 >=0x100 GGO without 51B70,the 460954..460A11 centring branches and decoded the two tables',
 artifacts=sorted('Tools/Artifacts/CombatC3Animated/'+x.name for x in a.iterdir() if x.is_dir() and x.name.startswith('Reviewer508-')))
mp.write_text(json.dumps(dict(status='PASS_SCOPED_SC0000_DOUBLE_BYTE_TO_0x28_FRONTIER',scope=scope,reports=reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],
 retainedFailures=failures,failureIds=['f1caa1feebfe025bf3327333','8a6f9a3ca6b687351973fa60'],delegation=delegation,productionFactoryInstalled=False,limitations=limitations),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='SC0000 native double-byte ADV glyphs and target occurrences to the 0x28 frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='0045B710 @0045BD41..0045BE86,00452320 44C creation,00452080/00451340,0045C560,00460250 DBCS branches and tables VA57D1A0/57D184 statically exported/decoded (reviewed)',
 oracle='Independent per-record advance/chain/bottom oracle over 45 timed lines;unit-count timed-pass oracle;45C560 class fixtures',
 managed='SC0000 23 waits,ruby and double-byte dialogue to 0x28 twice byte-identical;33 synthetics;--advance PASS',
 unity='Tier2 FrameQueue compile and queue-host suites PASS (rerun after one recorded ADV-clear failure)',production='not integrated',acceptance='open'),
 blockers='Canonical native 0x28 transition;opener 313D8 and 8140 glyph paths;region/auto/voice/backlog wait branches;scenario image memory policy;GameSession and first battle not reached;persistence and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress508:' not in s
note='Progress508: double-byte ADV text now draws on the canonical owners:45B710 selects font44C (52320 layout record3) for double-byte units,advances (short)313E8,skips the per-glyph 52320 rebuild,and 460250 renders the uncalibrated GGO;45C560 centring classes come from the two age.exe punctuation tables (openers/313D8 and 8140 fail closed). SC0000 0x1F8 target re-creations consume cold fresh occurrences. The authentic route reaches the canonical 0x28 transition @51B0,which fails closed. Evidence:Tools/Artifacts/CombatC3Animated/NativeDbcs508Acceptance.json;contracts:Doc/NativeAdvText.md. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover native double-byte ADV glyph ownership')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: recover the canonical native 0x28 striped image transition (SC0000:51B0) on the target/transition owners (its 00411A40 manager branch,stripe geometry,timer and completion),then continue SC0000 toward GameSession and the first battle. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published native double-byte ADV508;C3 open')
