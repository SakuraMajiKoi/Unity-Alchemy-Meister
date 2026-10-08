"""Publish native contiguous refill contract without claiming physical audio."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p):
    return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):
    return {'path': p.relative_to(root).as_posix(),
            'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = read(art / 'NativeSound368Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeSound369Full/repeat-0','NativeSound369Full/repeat-1','NativeSound369Unity']:
    for name, count in [('native-sound-refill369-tests.json',39),
        ('native-sound-buffer368-tests.json',32),('native-music-index366-tests.json',28),
        ('native-pcm-owner365-tests.json',44),('native-bgm-forced364-tests.json',79),
        ('native-sound-playing363-tests.json',1218)]:
        p=art/folder/name; r=read(p)
        assert r['status']=='PASS' and r['checks']==count
        reports.append(pin(p))
regressions=[]
for folder in ['NativeSound369Full','NativeSound369Unity']:
    p=art/folder/'identity.json'; assert read(p)['status']=='PASS'; regressions.append(pin(p))
sources=[root/ref['path'] for ref in prior['sources']]+[root/p for p in [
    'Ported Game/Assets/Scripts/Sys4NativeSoundStreamRefill.cs',
    'Ported Game/Assets/Editor/NativeSoundStreamRefillTests.cs']]
scope=('Native contiguous notification refill, EOF tails/leftover/silence/loop/drain and '
    'error sequencing, joined with same playback owner:39 focused, two full managed/full '
    'pinned Unity PASS. Buffer32/Music28/PCM44/B9 79/Sound1218 refreshed. Explicit fake '
    'device/decoder; no codec equivalence, physical notification cadence, bank locking, '
    'Unity audio, producer persistence, production or C3 acceptance. Earlier movie '
    'timing failures retained with cause unproved.')
manifest=art/'NativeSound369Acceptance.json'; assert not manifest.exists()
manifest.write_text(json.dumps({'status':'PASS_SCOPED_NATIVE_SOUND_REFILL', 'scope':scope,
    'reports':reports,'regressions':regressions,'sources':[pin(p) for p in sources],
    'static':prior['static'],'protected':prior['protected'],
    'retainedFailures':prior['retainedFailures'],'productionFactoryInstalled':False,
    'limitations':prior['limitations']+['Split/short lock and failed Restore outputs reject uncaptured native memory.',
        'Looping empty decoder retains unbounded native retry; all owned test processes remain bounded.']},
    indent=2)+'\n',encoding='utf-8')
p=root/'Doc/ProjectProgress.metadata.json'; meta=read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('NativeSound368Acceptance.json'):
        boundary['manifest']=manifest.relative_to(root).as_posix()
        boundary['sha256']=pin(manifest)['sha256'].lower()
        boundary['scope']+=' Refreshed in Sound369 two full managed/full pinned Unity.'
meta['boundaries'].append({'id':'Native Sound notification refill EOF drain',
    'manifest':manifest.relative_to(root).as_posix(),'sha256':pin(manifest)['sha256'].lower(),
    'scope':scope,'stages':{'native':'scoped static contract','oracle':'literal byte/state/order cases',
        'managed':'39/two full scoped passes','unity':'39/full scoped pass',
        'production':'not integrated','acceptance':'open'},
    'blockers':'Exact codec PCM/resource/reset, shared physical bank and notification worker, canonical TITLE/Unity audio, persistence and C3 acceptance remain open.'})
p.write_text(json.dumps(meta,indent=2)+'\n',encoding='utf-8')
p=root/'Doc/Plan.md'; content=p.read_text(encoding='utf-8-sig'); assert 'Progress369:' not in content
note=('Progress369: native contiguous refill/EOF tail/leftover/format silence/loop/drain '
    'and failure order implemented; joined startup prefills before Play and later drain '
    'stops same owner.39 focused/two full managed/full pinned Unity PASS; Buffer32/'
    'Music28/PCM44/B9 79/Sound1218 refreshed. Fake buffer/decoder, no physical cadence '
    'or codec parity. Uncaptured split Lock/failed Restore output memory rejects. '
    'Next recover exact PCM conversion/codec stream ownership and bind shared physical '
    'bank/worker before TITLE audio. Evidence: Tools/Artifacts/CombatC3Animated/NativeSound369Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:',note+'Remaining gates, in dependency order:',1),encoding='utf-8')
print('PASS: scoped Sound369 published; C3 remains open.')
