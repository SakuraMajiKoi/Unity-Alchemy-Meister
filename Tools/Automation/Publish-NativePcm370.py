"""Publish explicit PCM arithmetic profiles separately from decoder integration."""
from pathlib import Path
import hashlib
import json

root=Path.cwd(); art=root/'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path':p.relative_to(root).as_posix(),'sha256':hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior=read(art/'NativeSound369Acceptance.json')
for ref in prior['protected']: assert pin(root/ref['path'])['sha256']==ref['sha256']
reports=[]
for folder in ['NativeSound370FullKnown/repeat-0','NativeSound370FullKnown/repeat-1','NativeSound370UnityKnown']:
    for name,count in [('native-pcm-quantization370-tests.json',27),
        ('native-sound-refill369-tests.json',39),('native-sound-buffer368-tests.json',32),
        ('native-music-index366-tests.json',28),('native-pcm-owner365-tests.json',44),
        ('native-bgm-forced364-tests.json',79),('native-sound-playing363-tests.json',1218)]:
        p=art/folder/name;r=read(p);assert r['status']=='PASS' and r['checks']==count
        if count==27: assert r['machineConversions']==540744
        reports.append(pin(p))
regressions=[]
for folder,status in [('NativeSound370FullKnown','PASS'),('NativeSound370UnityKnown','PASS'),
                      ('NativeSound370Machine','PASS_SCOPED_PCM_MACHINE_ORACLE')]:
    p=art/folder/'identity.json';assert read(p)['status']==status;regressions.append(pin(p))
machine=read(art/'NativeSound370Machine/identity.json')
assert machine['sourceSha256']==pin(root/'Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp')['sha256']
assert machine['binarySha256']==pin(art/'NativeSound370Machine/sound_quantization_probe.exe')['sha256']
for ref in machine['reports']:
    p=root/ref['path'];assert pin(p)['sha256']==ref['sha256'];reports.append(pin(p))
sources=[root/ref['path'] for ref in prior['sources']]+[root/p for p in [
    'Ported Game/Assets/Scripts/Sys4NativePcmQuantization.cs',
    'Ported Game/Assets/Editor/NativePcmQuantizationTests.cs',
    'Ported Game/Assets/Editor/PreparedRecordRasterTests.cs',
    'Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp',
    'Tools/Automation/Test-NativeSoundQuantization370.ps1']]
static=prior['static']+[pin(root/p) for p in [
    'Tools/Artifacts/CombatC3Animated/NativeSound370CodecNumeric/factor.json',
    'Tools/Artifacts/CombatC2d/NativeConstants/function-00557c30.txt',
    'Tools/Artifacts/CombatC3Animated/NativeSound365Bootstrap/function-0048a570.txt',
    'Tools/Artifacts/CombatC3Animated/NativeStartupFpu219/function-0055f1cb.txt']]
scope=('Explicit nearest x8724/53/64 PCM32767 multiplication/truncation/clipping/interleave '
    'in proved finite signed32 domain:27 structural checks and540744 comparisons to '
    'two repeated90124-sample independent owned machine oracles. Two final full managed/'
    'full pinned Unity PASS; Sound1218/B9 79/PCM44/Music28/Buffer32/Refill39 refreshed. '
    'Earlier26-check runs predate empty-profile rejection and remain historical. '
    'Bare thread007F/027F observation does not establish native decoder context, '
    'codec output parity, physical audio/cadence, persistence, production or C3 acceptance.')
manifest=art/'NativePcm370Acceptance.json';assert not manifest.exists()
manifest.write_text(json.dumps({'status':'PASS_SCOPED_PCM_NUMERIC_PROFILES','scope':scope,
    'reports':reports,'regressions':regressions,'sources':[pin(p) for p in sources],
    'static':static,'protected':prior['protected'],'retainedFailures':prior['retainedFailures'],
    'productionFactoryInstalled':False,'limitations':prior['limitations']+[
        'Nearest numeric profiles only; no complete FPU status/context ownership or native codec implementation.',
        'Out-of-domain conversion/allocation/unknown profiles fail closed, including empty output.']},indent=2)+'\n',encoding='utf-8')
p=root/'Doc/ProjectProgress.metadata.json';meta=read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('NativeSound369Acceptance.json'):
        boundary['manifest']=manifest.relative_to(root).as_posix();boundary['sha256']=pin(manifest)['sha256'].lower()
        boundary['scope']+=' Refreshed in PCM370 two final full managed/full pinned Unity.'
meta['boundaries'].append({'id':'Native PCM explicit numeric precision and interleave',
    'manifest':manifest.relative_to(root).as_posix(),'sha256':pin(manifest)['sha256'].lower(),
    'scope':scope,'stages':{'native':'scoped assembly/numeric factor',
        'oracle':'two owned x86 instruction oracles, explicit profiles',
        'managed':'27/540744 two final full scoped passes','unity':'27/540744 full scoped pass',
        'production':'not integrated','acceptance':'open'},
    'blockers':'Native codec call/worker FPU and full decoder resource/reset state, shared physical bank/worker, TITLE/Unity audio, persistence and C3 comparison remain open.'})
meta['delegation']+=' Focused read-only gpt-6-luna367-370 reviews: primary verified retirement hazard/empty PCM profile guard and corrected both; no subagent tests or production acceptance.'
p.write_text(json.dumps(meta,indent=2)+'\n',encoding='utf-8')
p=root/'Doc/Plan.md';content=p.read_text(encoding='utf-8-sig');assert 'Progress370:' not in content
note=('Progress370: native PCM factor32767/truncation/clipping/interleave now explicit '
    'nearest24/53/64 profiles;27 structural/540744 owned machine comparisons, two final '
    'full managed/full pinned Unity PASS. Initial26-check runs remain pre-guard history; '
    'unknown empty profile now rejects. Bare creator007F/worker027F is fixture evidence '
    'only, not native audio context. No real codec/bank/audio/factory/save acceptance. '
    'Next bind physical shared bank and recover codec resource/reset plus actual FPU '
    'context before authentic TITLE audio. Evidence: Tools/Artifacts/CombatC3Animated/NativePcm370Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:',note+'Remaining gates, in dependency order:',1),encoding='utf-8')
print('PASS: scoped PCM370 published; C3 remains open.')
