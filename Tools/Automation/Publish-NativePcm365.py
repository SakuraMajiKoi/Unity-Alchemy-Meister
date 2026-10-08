"""Publish scoped PCM adapter and static startup evidence."""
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


prior = read(art / 'NativeBgm364Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativePcm365Full/repeat-0', 'NativePcm365Full/repeat-1', 'NativePcm365Unity']:
    for name, count in [('native-pcm-owner365-tests.json', 44),
                        ('native-bgm-forced364-tests.json', 79),
                        ('native-sound-playing363-tests.json', 1218)]:
        path = art / folder / name
        value = read(path)
        assert value['status'] == 'PASS' and value['checks'] == count
        reports.append(pin(path))
regressions = []
for folder in ['NativePcm365Full', 'NativePcm365Unity']:
    path = art / folder / 'identity.json'
    assert read(path)['status'] == 'PASS'
    regressions.append(pin(path))
static = []
for folder in ['NativeSound365Initialization', 'NativeSound365Owners',
               'NativeSound365Bootstrap', 'NativeSound365Bindings',
               'NativeSound365Pcm', 'NativeSound365MusicTables',
               'NativeSound365TableProducers', 'NativeSound365TableLoader']:
    identity = art / folder / 'identity.json'
    assert read(identity)['status'] == 'PASS_STATIC_EXPORT'
    static.append(pin(identity))
    static += [pin(p) for p in sorted((art / folder).glob('*.txt'))]
static.append(pin(art / 'NativeSound365Bindings/music-table-numeric.json'))
scope = ('Native PCM0057EA34 shared slot11/table-selection/gain/query adapter:44 focused '
    'checks and two full managed/full pinned Unity regressions. B9 79/shared Sound1218 '
    'refreshed in all full runs. Static startup distinguishes SE scheduler from Sound '
    'bank and captures physical initializer/worker/bindings. Numeric music vectors '
    'extracted, not adopted by managed loader. Fake owners; no physical PCM/readiness/'
    'audio timing, production installation, producer persistence or C3 acceptance.')
manifest = art / 'NativePcm365Acceptance.json'
assert not manifest.exists()
sources = [root / p['path'] for p in prior['sources']]
sources += [root / p for p in ['Ported Game/Assets/Scripts/Sys4NativePcmBgmBackend.cs',
    'Ported Game/Assets/Editor/NativePcmBgmOwnerTests.cs']]
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_PCM_OWNER', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'static': static,
    'sources': [pin(p) for p in sources], 'protected': prior['protected'],
    'retainedFailures': prior['retainedFailures'], 'productionFactoryInstalled': False,
    'limitations': 'Earlier isolated timing failures retained; later scoped passes '
        'do not prove their cause or representative gameplay performance. Packed '
        'one-past allocation reads fail closed without explicit provenance.'},
    indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
meta = read(path)
for boundary in meta['boundaries']:
    if boundary['id'] in ['Shared native Sound / recorded playback query',
                          'Native B9 forced start and fade ordering']:
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in PCM365 full managed twice/full pinned Unity.'
meta['boundaries'].append({'id': 'Native shared PCM adapter and audio startup ownership',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped static contract',
        'oracle': 'scoped raw assembly/owner cases', 'managed': '44/two full scoped passes',
        'unity': '44/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Authored music vector loader, shared physical producer/readiness/timing, '
                'complete TITLE/boot/persistence and fresh C3 comparison remain open.'})
path.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
content = path.read_text(encoding='utf-8-sig')
assert 'Progress365:' not in content
note = ('Progress365: native Sound/SE/PCM boot binding graph recovered;2460 activity '
    'follows successful physical Play/Stop. PCM adapter uses shared slot11, gain '
    'separation and exact selection/load/start/failure order, including packed raw '
    'allocation reads with uncaptured-memory rejection.44 focused/two full managed/'
    'full pinned Unity PASS; B9 79/Sound1218 refreshed. Original music block168 bytes '
    'contains empty non-PCM vector and40-word PCM vector; title36 resolves index34 '
    'to35/BGM036. Other aliases prohibit filename synthesis. Next exact vector reader/'
    'catalog owner, then shared physical readiness/timing; factory/save/C3 open. '
    'Evidence: Tools/Artifacts/CombatC3Animated/NativePcm365Acceptance.json.\n\n')
path.write_text(content.replace('Remaining gates, in dependency order:',
    note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped PCM365 published; C3 remains open.')
