"""Publish exact authored music vectors independently from physical audio."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def pin(path):
    return {'path': path.relative_to(root).as_posix(),
            'sha256': hashlib.sha256(path.read_bytes()).hexdigest().upper()}


prior = read(art / 'NativePcm365Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeMusic366Full/repeat-0', 'NativeMusic366Full/repeat-1', 'NativeMusic366Unity']:
    for name, count in [('native-music-index366-tests.json', 28),
                        ('native-pcm-owner365-tests.json', 44),
                        ('native-bgm-forced364-tests.json', 79),
                        ('native-sound-playing363-tests.json', 1218)]:
        path = art / folder / name
        value = read(path)
        assert value['status'] == 'PASS' and value['checks'] == count
        reports.append(pin(path))
for folder in ['NativeMusic366Authored/repeat-0', 'NativeMusic366Authored/repeat-1']:
    path = art / folder / 'native-music-index366-authored.json'
    value = read(path)
    assert value['status'] == 'PASS_SCOPED_AUTHORED_MUSIC'
    assert value['pcmCount'] == 40 and value['firstCount'] == 0 and value['selection36Resource'] == 35
    reports.append(pin(path))
regressions = []
for folder in ['NativeMusic366Full', 'NativeMusic366Unity', 'NativeMusic366Authored']:
    path = art / folder / 'identity.json'
    assert read(path)['status'] == 'PASS'
    regressions.append(pin(path))
sources = [root / p['path'] for p in prior['sources']]
sources += [root / p for p in ['Ported Game/Assets/Scripts/Sys4IndexReader.cs',
    'Ported Game/Assets/Scripts/Sys4NativePcmInitialMusicTables.cs',
    'Ported Game/Assets/Editor/NativeMusicIndexTests.cs']]
static = prior['static'] + [pin(art / 'NativeMusic366WordCopy' / p)
    for p in ['identity.json', 'function-0046a3d0.txt', 'function-0044def0.txt']]
scope = ('Native index music presence/count/cursor/raw-word reader and immutable fresh '
    'PCM table capability.28 focused structural checks, two independent authored '
    '40-word/alias/catalog comparisons, two full managed/full pinned Unity regressions. '
    'PCM44/B9 79/shared Sound1218 refreshed. Bounded supported S4IC/80-byte catalog '
    'profile only; inherited archive-count1..256 validation is not claimed as native '
    'malformed-input behavior. No physical producer/audio timing, canonical table '
    'activation, full title, save/factory or C3 acceptance.')
manifest = art / 'NativeMusic366Acceptance.json'
assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_MUSIC_INDEX', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'sources': [pin(p) for p in sources],
    'static': static, 'protected': prior['protected'],
    'retainedFailures': prior['retainedFailures'], 'productionFactoryInstalled': False,
    'limitations': prior['limitations']}, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
meta = read(path)
for boundary in meta['boundaries']:
    if boundary['id'] in ['Shared native Sound / recorded playback query',
                          'Native B9 forced start and fade ordering',
                          'Native shared PCM adapter and audio startup ownership']:
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in Music366 full managed twice/full pinned Unity.'
meta['boundaries'].append({'id': 'Authored native music vectors and fresh PCM lookup',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped static/index contract',
        'oracle': 'independent numeric vector extraction', 'managed': '28/full plus two authored passes',
        'unity': '28/full structural pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Shared physical producer/readiness/timing, authentic TITLE/startup ownership, '
                'complete persistence and fresh C3 comparison remain open.'})
path.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
content = path.read_text(encoding='utf-8-sig')
assert 'Progress366:' not in content
note = ('Progress366: exact native music vectors now read from original compressed index; '
    'presence/sign/count/cursor/raw words preserved, fresh packed vector remains known '
    'empty.40 PCM words/aliases match independent numeric extraction in two authored '
    'runs; title36 maps35/BGM036 through catalog.28 focused/two full managed/full pinned '
    'Unity structural PASS; PCM44/B9 79/Sound1218 refreshed. No physical audio, canonical '
    'startup adoption or factory/save acceptance. Next recover/shared physical Sound '
    'buffer readiness, start/stop/notification/retirement and recorded audio ownership '
    'before TITLE B4/B9. Evidence: Tools/Artifacts/CombatC3Animated/NativeMusic366Acceptance.json.\n\n')
path.write_text(content.replace('Remaining gates, in dependency order:',
    note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Music366 published; C3 remains open.')
