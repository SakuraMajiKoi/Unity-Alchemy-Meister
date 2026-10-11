"""Publish canonical startup TITLE images, fades and menu idle loop (498);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeTitleMenu498b';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
assert binaries[0]['sha256']==WORKER and binaries[1]['sha256']==DLL
FINAL='C7F30D3CB6371C5640DE63D5D641622C66800D4AC279DE5D9BF5805C474AC293'
# Absolute manager clocks carry the wall-clock-dependent OP pass count;compare relative to the first fade sample.
def relative(m):
 base=m['fadeSamples'][0]['drawClock']
 return dict(m,fadeSamples=[dict(s,drawClock=s['drawClock']-base) for s in m['fadeSamples']],idle=[dict(s,drawClock=s['drawClock']-base) for s in m['idle']])
reports=[];first=None
for k in (0,1):
 d=run/f'repeat-{k}';m=read(d/'native-title364-menu.json');b=read(d/'native-title364-frame-budget.json')
 assert m['status']=='PASS_SCOPED_TITLE_MENU_IDLE' and m['waitOffset']==9936 and m['idleOffset']==1052 and m['postWaitSteps']==34 and m['images']==6
 assert [s['elapsed'] for s in m['fadeSamples']]==[0,1,250,499,500,501,650,799,800] and [s['pending'] for s in m['fadeSamples']]==[1]*8+[0]
 assert m['fadeSamples'][4]['pixelSha256']==m['image17747PixelSha256'] and m['fadeSamples'][8]['pixelSha256']==FINAL
 assert all(s['drawClock']-m['fadeSamples'][0]['drawClock']==s['elapsed'] for s in m['fadeSamples'])
 assert m['callbackPasses']==[4,8,12,16,20] and m['callbacks']==5 and m['shortSleeps']==24
 assert [s['FrameExecutedInstructionCount'] for s in m['idle'] if s['callback']==0]==[1]+[14]*18
 assert m['attenuations']==[[1,0],[11,0],[2,0]] and m['diagnostics']==[] and m['rngUnchanged'] is True
 assert b['status']=='PASS' and b['frameMaxMs']<=16.67 and b['passes']==24
 rel=relative(m)
 if first is None:first=rel
 else:assert rel==first,'repeats differ beyond absolute clock base'
 reports+=[pin(d/n) for n in ['native-title364-menu.json','native-title364-frame-budget.json','native-title362-prefix.json','native-opening361-op.json']]
assert (run/'repeat-0/native-title362-prefix.json').read_bytes()==(run/'repeat-1/native-title362-prefix.json').read_bytes()
ops=[read(run/f'repeat-{k}/native-opening361-op.json') for k in (0,1)]
assert all(o['frameMaxMs']<16.67 for o in ops)
strip=lambda o:{k:v for k,v in o.items() if k not in ('opPasses','frameMaxMs')}
assert strip(ops[0])==strip(ops[1])
prior=read(a/'NativeSoundRoutes496Acceptance.json')
for q in prior['protected']:verify(q)
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Probes/CombatBoundaryProbe/NativeStartupSound.cs','Tools/Automation/Test-NativeTitleMenu498.ps1']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[]
for d,f in [('NativeTitleImages364Dev2','native-title364-frontier.json'),('NativeTitleMenu498','stderr-0.log')]:failures+=[pin(a/d/f),pin(a/d/'failure-event.json')]
research=[pin(a/d/f) for d,f in [('NativeTitleImages364Dev1','native-title364-frontier.json'),('NativeTitleImages364Dev3','native-title364-idle.json'),('NativeTitleMenu364Dev4','native-title364-menu.json')]]
mp=a/'NativeTitleMenu498Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (TestAdvStartup,native Sound slice under diagnostic mute):TITLE label_819 prepares cached images17746/17747 (authored local42=-1 key),label_836 draws,label_8F1 0x203/0x202 fades;0x21C graphics wait polls without instructions and retires exactly at authored800ms under explicit synthetic manager clock;presented pixels at500ms equal independently prepared image17747 pixels;label_44 loads SE0x3443 ch2,registers joy/50ms timer callbacks and reaches the authored input-poll idle sleep(1)@1052;24 idle passes with real native short sleeps:14-instruction poll,timer callback every fourth synthetic16ms pass,stable pixels,BGM ch11 playing,RNG unchanged,no diagnostics,processing within16.67ms. Twice identical (relative clocks).'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_TITLE_MENU_IDLE',scope=scope,reports=[pin(run/'identity.json')]+reports,research=research,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Synthetic16ms manager clock and synchronous real Thread.Sleep short-sleep fixture;production timing host not exercised here','Callback cadence follows the existing Sys4TimerState re-arm model;not independently re-verified against native here','Diagnostic mute and owned hidden window;no audible/visual user acceptance','No input injected;menu selection,attract-OP restart (label_FE) and game start not yet exercised','Managed host only;Unity not rerun (probe-only changes)']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Canonical startup TITLE images, fades and menu idle loop'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='Authored TITLE bytecode (label_819/836/8F1/44/AC/182) and established 0x21C/0xC8 VM semantics',oracle='Independent prepared image17747 pixel hash at authored500ms fade boundary;authored fade durations',managed='Twice identical relative to clock base;frame budget met',unity='not rerun (probe-only changes)',production='not integrated',acceptance='open'),blockers='Menu input selection,label_FE attract restart and game start not exercised;persistence,voice manager and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress498:' not in s
note='Progress498: canonical startup TITLE now prepares images17746/17747 (authored local42=-1 key),runs label_836 draws and label_8F1 fades;0x21C retires exactly at authored800ms (synthetic manager clock),presented pixels at500ms equal independently prepared image17747. label_44 loads SE0x3443 ch2,registers callbacks and reaches the input-poll idle sleep(1)@1052;24 idle passes with real native short sleeps:14-instruction poll,50ms timer callback every fourth16ms pass,stable pixels,BGM playing,RNG unchanged,processing<=16.67ms. Twice identical relative to clock base. Retained 385858176152fa881e1cf223 (startup fixture rejected TITLE short sleep),9b457225f66c1a23f3c47c1a (budget measured authored sleep wall time;fixed by timing sleep separately). Evidence:Tools/Artifacts/CombatC3Animated/NativeTitleMenu498Acceptance.json. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: prepare TITLE cached image sources')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: inject an authentic in-player TITLE menu selection (New Game) through the native device input path (never global input),follow the authored TITLE selection branch into game start toward the first GameSession/battle;separately characterize label_FE attract-OP restart (local29>100). Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published canonical startup TITLE menu idle498;C3 open')
