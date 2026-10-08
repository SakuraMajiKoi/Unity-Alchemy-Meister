"""Publish identified resource cursor ownership separately from decoder adoption."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = read(art / 'NativeSound373Acceptance.json')
for ref in prior['protected']: assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeResource374Full/repeat-0', 'NativeResource374Full/repeat-1', 'NativeResource374Unity']:
    for name, count in [('native-resource-cursor374-tests.json', 23), ('native-sound-gates373-tests.json', 31), ('native-sound-bank372-tests.json', 51),
        ('native-pcm-quantization370-tests.json', 27), ('native-sound-refill369-tests.json', 39),
        ('native-sound-buffer368-tests.json', 32), ('native-music-index366-tests.json', 28),
        ('native-pcm-owner365-tests.json', 44), ('native-bgm-forced364-tests.json', 79),
        ('native-sound-playing363-tests.json', 1218)]:
        p = art / folder / name
        result = read(p)
        assert result['status'] == 'PASS' and result['checks'] == count
        if count == 27: assert result['machineConversions'] == 540744
        reports.append(pin(p))
regressions = []
for folder in ['NativeResource374Full', 'NativeResource374Unity']:
    p = art / folder / 'identity.json'; assert read(p)['status'] == 'PASS'; regressions.append(pin(p))
sources = list(dict.fromkeys([root / ref['path'] for ref in prior['sources']] + [root / p for p in [
    'Ported Game/Assets/Scripts/Sys4NativeSoundBankProtocol.cs',
    'Ported Game/Assets/Scripts/Sys4NativeResourceCursor.cs',
    'Ported Game/Assets/Editor/NativeResourceCursorTests.cs',
    'Ported Game/Assets/Scripts/Sys4NativeSoundBankGate.cs',
    'Ported Game/Assets/Editor/NativeSoundBankGateTests.cs',
    'Ported Game/Assets/Editor/NativeSoundBankProtocolTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieLifecycleTests.cs']]))
static = prior['static'] + [pin(p) for p in sorted((art / 'NativeSound374Resources').glob('*'))
    if p.suffix in ['.txt', '.json']]
static += [pin(root / 'Tools/Artifacts/EushullyRoom/native-44e650.txt')]
failures = prior['retainedFailures']
scope = ('Identified resource cursor acquire/release/close/header4 read-and-rewind protocol: '
    '23 focused checks, two full managed/full pinned Unity PASS. Saved DWORD positions and '
    'ignored API status returns preserved; incomplete header rejects after native cursor '
    'side effects, adapter exceptions unwind owned gates safely. Prior bank51/gates31/'
    'audio/pixel/state fixtures refreshed. Earlier composition timing failure remains '
    'retained with cause unproved; no gameplay performance closure. Explicit fake handles; '
    'no resource allocation/table/Win32/VFS/decoder/live audio/persistence/production/C3 acceptance.')
manifest = art / 'NativeResource374Acceptance.json'; assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_RESOURCE_CURSOR', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'sources': [pin(p) for p in sources],
    'static': static, 'protected': prior['protected'], 'retainedFailures': failures,
    'productionFactoryInstalled': False, 'limitations': prior['limitations'] + [
        'Known-channel adoption is not native resource load/replacement or readiness.',
        'Negative signed indexing and API wait errors reject uncaptured memory.',
        'Managed callback exceptions safely unwind gate/counter; native exception cleanup is unproved.']},
    indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'; meta = read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('NativeSound373Acceptance.json'):
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in Resource374 two full managed/full pinned Unity; earlier direct-text failure remains retained.'
meta['boundaries'].append({'id': 'Native resource cursor acquire release close and header ownership',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped resource cursor/header assembly',
        'oracle': 'literal raw cursor/call-order/header fixtures', 'managed': '23/two full scoped passes',
        'unity': '23/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Resource replacement/unload and real decoder/seek/gain/thread owners, canonical TITLE/Unity physical audio, full persistence and C3 comparison remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'; content = p.read_text(encoding='utf-8-sig'); assert 'Progress374:' not in content
note = ('Progress374: native resource acquire/release/close and header read/rewind '
    'implemented for identified inactive entries.23 focused/two full managed/full pinned '
    'Unity PASS; bank51/gates31 and prior audio/pixel/state fixtures refreshed. Native '
    'saved DWORD positions/ignored BOOL/Close status retained; short header rejects after '
    'cursor side effects rather than filling unknown bytes. Owned adapter error cleanup '
    'does not claim native exception equivalence. Suppressed audio Load closes resolved '
    'resource; prior vague release label corrected. Resource construction/table, decoder '
    'callbacks/replacement and real audio/thread/FPU/gain/seek remain next. No '
    'production/save/C3 acceptance. Evidence: Tools/Artifacts/CombatC3Animated/NativeResource374Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Resource374 published; C3 remains open.')
