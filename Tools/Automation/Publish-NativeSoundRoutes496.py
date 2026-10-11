"""Publish native PCM494, SE495 and WavePCM496 routes;retain failures and superseded runs."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'NativeSe496Compared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_UNITY_NATIVE_WAVEPCM_SE_PCM'
for key in ['reports','binaries','sources','nativeExports','dependencies','protected']:
 for q in i[key]:verify(q)
tier={'PhysicalSound490Tier2After496b':'PASS_SCOPED_MANAGED_PHYSICAL_SOUND','SoundGain491Tier2After496':'PASS_SCOPED_NATIVE_SOUND_GAIN','SoundBoot492Tier2After496':'PASS_SCOPED_NATIVE_SOUND_BOOT','OggCodecWorker489Tier2After496':'PASS_SCOPED_PORTABLE_CODEC_TRANSPORT'}
regress=[pin(ip)]
for d,status in tier.items():assert read(a/d/'identity.json')['status']==status;regress.append(pin(a/d/'identity.json'))
failures=[]
for d in ['NativeSe495Dev1','NativeSe496Dev1','NativeSe496Dev2','PhysicalSound490Tier2After496']:failures+=[pin(a/d/'failure.txt'),pin(a/d/'failure-event.json')]
superseded=[pin(a/'PcmSound494Compared/identity.json')]
doc=r/'Doc/NativeSoundRoutes.md';mp=a/'NativeSoundRoutes496Acceptance.json';assert not mp.exists()
scope=i['scope']
mp.write_text(json.dumps(dict(status=i['status'],scope=scope,reports=i['reports'],regressions=regress+i['binaries'],sources=i['sources']+[pin(doc),pin(Path(__file__))],static=i['nativeExports'],dependencies=i['dependencies'],protected=i['protected'],retainedFailures=failures,superseded=superseded,productionFactoryInstalled=False,limitations=['Diagnostic mute automation profile;no audible or user acceptance','Plain resource IDs only;AOGG and namespaced resolution unimplemented','Voice manager,SE/voice enable writers,canonical TITLE past0xB4@220 and persistence open']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower()
rows=[('Native PCM channel11 route','0046DF70/0044EAB0/0048AF80/0048AAE0 exports','Offline main24-prefill/worker53 decode sequence','Real BGM036 route under diagnostic mute','12checks twice'),
('Native SE manager and opcodes','00489FB0/0048A0B0/0048A0E0/A1A0/A1D0 and 0xB4/B5/B6/BA handler exports','Native call/identity order','SE020 load/start/query/unload via Sys4AudioState forwarding','13checks twice'),
('Native WavePCM RIFF decoder','004901F0 vtable00583268 methods/reset/destructor exports','Real winmm native-handle oracle and independent chunk walk','11 SE*.WAV resources all bytes/chunks/rewind/close','89checks twice')]
for ident,native,oracle,managed,unity in rows:
 assert not any(q['id']==ident for q in m['boundaries'])
 m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(native=native,oracle=oracle,managed=managed,unity=unity,production='not integrated',acceptance='open'),blockers='AOGG/namespaced resources,voice manager,canonical TITLE past0xB4@220,persistence and audible user acceptance remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress494–496:' not in s
note='Progress494–496: native Sound routes on the shared physical bank under explicit diagnostic mute. PCM 0046DF70 via 0044EAB0 (ECX=resource manager; plain IDs only) to channel11:real BGM036 full ring after first worker refill equals main24-prefill/worker53 offline sequence. SE manager 00489FB0/0048A0B0/0048A0E0/A1A0/A1D0 behind Sys4AudioState 0xB4/B5/BA/B6 forwarding:authentic startup SE020 load/start/unload. WavePCM 004901F0 family recovered and implemented with real winmm through a custom I/O procedure (MMIOINFO pshpack1):all 11 SE*.WAV equal native-handle winmm oracle and independent walk. Each probe twice in Unity;Tier2 489/490/491/492 reruns pass. Retained 348e93f61f46e411ce812943,6ddecc860d2a21d4297bea0f,bfe29589fc8c1f4dfaf3941a,5794f5d070be564be7471cbe (Tier2 compile list);494 first run superseded (auxiliary-argument claim). Evidence:Tools/Artifacts/CombatC3Animated/NativeSoundRoutes496Acceptance.json;Doc/NativeSoundRoutes.md. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: attach Sys4NativeSoundBoot/Sys4NativeDirectSoundBank to the canonical startup VM')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: attach the native Sound boot/bank, PCM backend and SE manager (bound per 00415A20) to the canonical startup VM TestAdvStartup with diagnostic mute and continue authentic TITLE execution past 0xB4@220 to the next honest frontier. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published native Sound routes494-496;C3 open')
