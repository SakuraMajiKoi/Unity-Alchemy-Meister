"""Publish canonical Sound boot492."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'SoundBoot492Compared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_NATIVE_SOUND_BOOT'
for key in ['reports','binaries','sources','nativeExports','dependencies','protected']:
 for q in i[key]:verify(q)
d=a/'SoundBoot492Dev2';failures=[pin(d/'failure.txt'),pin(d/'failure-event.json')]
doc=r/'Doc/NativeSoundBoot.md';mp=a/'SoundBoot492Acceptance.json';assert not mp.exists()
scope=i['scope']
mp.write_text(json.dumps(dict(status=i['status'],scope=scope,reports=i['reports'],regressions=[pin(ip)]+i['binaries'],sources=i['sources']+[pin(doc),pin(Path(__file__))],static=i['nativeExports'],dependencies=i['dependencies'],protected=i['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Canonical engine boot00415A20/GameSession activation not implemented','Native prompt is a host callback;engine flag A5198 meaning unassessed','Library-load failure not reproducible;no Unity execution,persistence or audible content']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Canonical Sound boot and preferences';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=scope,stages=dict(native='Pinned00406980/00415A20 exports;raw00471270 defaults',oracle='Branch order from native pushes/flow',managed='18checks twice on real DirectSound',unity='not exercised',production='not integrated',acceptance='open'),blockers='Canonical engine boot,live precision binding,Unity/player activation,persistence and audible gates remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress492:' not in s
note='Progress492: canonical Sound boot. 00471270 registers sound:Sound/UseDirectSound/UseDirectSoundEmuration/DirectSoundCooperativeLevel default1;Sys4NativeSoundPreferences applies present stored overrides. Sys4NativeSoundBoot implements00406980 (called by00415A20 at00415CF4):suppression,no-DirectSound,library failure,0048A7B0(window,cooperativeLevel,emulation→+420) and failure prompt/flag24/sound:Sound=0/suppression order via host callbacks. 18checks twice on real DirectSound;NULL-window failure path physical. Retained oracle failure d7b82d8617726ecb13451430 (destroyed HWND accepted). Evidence:Tools/Artifacts/CombatC3Animated/SoundBoot492Acceptance.json;Doc/NativeSoundBoot.md. No canonical engine boot/Unity/persistence/audible acceptance. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: implement canonical Sound boot 00406980')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: bind Sound boot492, gain491 live main-thread precision and the physical bank into the canonical engine startup (00415A20) on the game window together with the remaining gate-1 startup owners; then version Sound producer state for fresh native-timing persistence. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published canonical Sound boot492;C3 open')
