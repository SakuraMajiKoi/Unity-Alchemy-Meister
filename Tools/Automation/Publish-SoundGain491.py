"""Publish native Sound physical gain491;retain proof/oracle/harness failures."""
from pathlib import Path
import json,hashlib,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'SoundGain491Compared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_NATIVE_SOUND_GAIN'
for key in ['reports','binaries','sources','nativeExports','dependencies','protected']:
 for q in i[key]:verify(q)
for q in [i['proof'],i['unity']['report'],i['unity']['log']]:verify(q)
u=read(r/i['unity']['report']['path']);assert u['status']=='PASS_SCOPED_UNITY_NATIVE_SOUND_GAIN' and u['compared']==200002 and u['hostPointerBytes']==8
proof=read(r/i['proof']['path']);assert proof['managedEmulationExact']=={'pc24_sse2':True,'pc53_sse2':True} and not proof['ambiguous']['pc24_sse2'] and not proof['ambiguous']['pc53_sse2']
tier2=[read(a/d/'identity.json') for d in sys.argv[1:]];assert len(tier2)==2 and tier2[0]['status']=='PASS_SCOPED_MANAGED_PHYSICAL_SOUND' and tier2[1]['status']=='PASS_SCOPED_PORTABLE_CODEC_TRANSPORT'
failures=[]
for d,f in [('SoundGain491Dev','failure.txt'),('SoundGain491Dev2','failure.txt'),('PhysicalSound490Tier2After491','host-build.stdout.log')]:failures+=[pin(a/d/f),pin(a/d/'failure-event.json')]
doc=r/'Doc/NativeSoundGain.md';mp=a/'SoundGain491Acceptance.json';assert not mp.exists()
scope='Exact0048ACD0/0048BA50 attenuation from pinned age.exe constants and CRT SSE2 policy:unique PC24 and PC53 tables for v=0..100000(36 context differences),managed emulation exact;200002 values twice on .NET8 and under Unity Mono;real DirectSound SetVolume/GetVolume incl. DSERR_INVALIDPARAM below -10000. Tier2 reruns of490 and489 pass after shared-owner change. Live main-thread precision caller-supplied;no canonical boot,persistence,audible or gameplay acceptance.'
regress=[pin(ip),pin(a/sys.argv[1]/'identity.json'),pin(a/sys.argv[2]/'identity.json')]
mp.write_text(json.dumps(dict(status=i['status'],scope=scope,reports=i['reports']+[i['proof'],i['unity']['report'],i['unity']['log']],regressions=regress+i['binaries'],sources=i['sources']+[pin(doc),pin(Path(__file__))],static=i['nativeExports'],dependencies=i['dependencies']+[pin(a/'NativeCrtContext394Acceptance.json')],protected=i['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Live main-thread x87 precision at each0048ACD0 call site must be bound by canonical startup','Writers of master530 and per-channel53C not recovered;constructor values only','No audible content,canonical boot,persistence or gameplay timing']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Native Sound physical gain';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=scope,stages=dict(native='Pinned0048B2F0/ACD0/BA50/A620 exports;raw m64 constants;CRT SSE2 initializer0055E2EA',oracle='Exact rational proof:unique PC24/PC53 SSE2 tables v=0..100000',managed='200002 values twice;real DirectSound SetVolume readback',unity='Unity Mono 200002 values plus physical readback',production='not integrated',acceptance='open'),blockers='Live main-thread precision binding,canonical boot,persistence and audible gameplay gates remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress491:' not in s
note='Progress491: native Sound physical gain. 0048B2F0→0048ACD0→0048BA50 recovered;CRT log path is SSE2 libm (initializer0055E2EA=IsProcessorFeaturePresent(10)). Exact rational proof:unique PC24 and PC53 attenuation tables for v=0..100000,differing at36 values (2643:-1919/-1920);managed Sys4NativeSoundGain emulation exact;200002 values twice on .NET8 and under Unity Mono;real DirectSound SetVolume readback incl. native DSERR_INVALIDPARAM below -10000. Bank ApplyVolume requires explicit live main-thread precision (never defaulted). Tier2 490/489 reruns pass after shared-owner change. Retained failures a797f03119ae3677c660bee0,72f99b0903c4a7405f4a6277,310d6ffede39a0922d9fce01. Evidence:Tools/Artifacts/CombatC3Animated/SoundGain491Acceptance.json;Doc/NativeSoundGain.md. No canonical boot/persistence/audible/gameplay acceptance. Factory off/C3 open/C4 gated.\n\n'
s=s.replace(marker,note+marker,1)
old=[l for l in s.splitlines() if l.startswith('Next actionable step: recover 0048B2F0 physical gain mapping')];assert len(old)==1
s=s.replace(old[0],'Next actionable step: implement canonical Sound boot 00406980 with 00471270/00472530 Sound preferences, then bind it and the live main-thread precision into canonical engine startup (00415A20) on the game window; version Sound producer state for fresh native-timing persistence. Existing timing/state/RNG/input gates remain binding.',1)
p.write_text(s,encoding='utf-8');print('PASS published native Sound gain491;C3 open')
