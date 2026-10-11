"""Publish canonical startup native Sound to the TITLE image frontier (497);retain failures."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeTitleSound497c';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
assert binaries[0]['sha256']==WORKER and binaries[1]['sha256']==DLL
reports=[];first=None
for k in (0,1):
 d=run/f'repeat-{k}';s=read(d/'native-title363-sound.json')
 assert s['status']=='PASS_SCOPED_TITLE_NATIVE_SOUND' and s['seResource']=='SE020.WAV' and s['path']==[8352,8380] and s['activeScript']==17733
 assert s['rejected']=='Reached image source is not prepared.' and s['diagnostics']==[] and s['attenuations']==[[1,0],[11,0]] and s['rngUnchanged'] is True
 if first is None:first=s
 else:assert s==first,'repeats differ'
 reports+=[pin(d/n) for n in ['native-title363-sound.json','native-title362-prefix.json','native-opening361-op.json']]
assert (run/'repeat-0/native-title362-prefix.json').read_bytes()==(run/'repeat-1/native-title362-prefix.json').read_bytes()
# 361 op report: wall-clock samples (opPasses,frameMaxMs) vary;all state fields must match and frames stay in budget.
ops=[read(run/f'repeat-{k}/native-opening361-op.json') for k in (0,1)]
assert all(o['frameMaxMs']<16.67 for o in ops)
assert [{k:v for k,v in o.items() if k not in ('opPasses','frameMaxMs')} for o in ops][0]==[{k:v for k,v in o.items() if k not in ('opPasses','frameMaxMs')} for o in ops][1]
prior=read(a/'NativeSoundRoutes496Acceptance.json')
for q in prior['protected']:verify(q)
src=['Ported Game/Assets/Scripts/Sys4NativeStartupSoundConfig.cs','Tools/Probes/CombatBoundaryProbe/NativeStartupSound.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeTitleSound497.ps1','Doc/NativeSoundRoutes.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
failures=[]
for d,f in [('NativeTitleSound363Dev1','failure.txt'),('NativeTitleSound363Dev2','failure.txt'),('NativeTitleSound363Dev3','failure-stale-binary.txt'),('NativeTitleSound497','failure.txt'),('NativeTitleSound497b','stderr-0.log')]:failures+=[pin(a/d/f),pin(a/d/'failure-event.json')]
mp=a/'NativeTitleSound497Acceptance.json';assert not mp.exists()
scope='Managed net8 canonical startup VM (TestAdvStartup) with native 00415A20 Sound slice under diagnostic mute:first-run stored sound:Music from authored NOSETMUSIC3 selects PCM backend2 (other selectors reject);physical Sound boot result1;TITLE 0xB4@220 loads SE020.WAV on channel1;B9(36) starts PCM BGM on channel11 (worker refill);execution reaches call label_819 and set-texture 0x1F9 image17746 at byte8380,which fails closed on the unprepared cached image source. Twice,identical;RNG unchanged;no diagnostics.'
mp.write_text(json.dumps(dict(status='PASS_SCOPED_TITLE_NATIVE_SOUND',scope=scope,reports=[pin(run/'identity.json')]+reports,binaries=binaries,sources=sources,protected=prior['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Diagnostic mute and owned hidden window stand in for native main window;no audible or user acceptance','First-run stored configuration only;persisted 00472530 values,stored volumes and voice manager (+14500) not modelled','Managed host only;Unity editor compile of new shared owner not yet rerun','TITLE stops at unprepared image17746 set-texture (fail-closed frontier)']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Canonical startup native Sound to TITLE image frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native='00471270 defaults/00473B5A NOSETMUSIC/00469DB0 selector/00415A20 bind order disassembly',oracle='Authored TITLE bytecode path 220→240→292→8352→8380 and native selector dispatch',managed='SE020 ch1 load,BGM036 ch11 start,frontier rejection;twice identical',unity='not rerun (new shared file only)',production='not integrated',acceptance='open'),blockers='TITLE images17746/17747 and label_836 draw sources unprepared;persistence,voice manager and audible user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress497:' not in s
note='Progress497: canonical startup VM now boots the native 00415A20 Sound slice under diagnostic mute. First-run stored sound:Music derives from authored NOSETMUSIC3 (00473B5A: n-1) and selects music backend2=PCM (00469DB0;sel0 MCI/sel1/other reject). TITLE 0xB4@220 loads SE020.WAV on channel1;B9(36) starts BGM on channel11;call label_819 reaches set-texture 0x1F9 image17746@8380 and fails closed on the unprepared cached image. Twice identical,RNG unchanged,no diagnostics. Retained 663b0d8836e2cf80d5f60fe2 (bank retired with loaded channels),07838bfefa5d1a132be2e3a9/0c96df5672d8c113ee8ea8b7 (frontier;Dev3 stale binary invalid),298219f83ea420bad28481e8/57d1fdb4e26a6fd0c0ceca60 (runner CWD). Evidence:Tools/Artifacts/CombatC3Animated/NativeTitleSound497Acceptance.json. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: attach the native Sound boot/bank, PCM backend and SE manager')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: prepare TITLE cached image sources (17746/17747 and label_836 draw sources) in the canonical startup VM per the established startup image preparation, then continue authentic TITLE execution (fades 0x203/0x202,0x21C,0x20C,B4 ch2 loop,input poll) to the next honest frontier. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published canonical startup TITLE native Sound497;C3 open')
