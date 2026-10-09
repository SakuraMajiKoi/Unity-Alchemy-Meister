"""Publish scoped native Ogg initialization and numeric lifecycle evidence."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = read(art / 'NativeSound375Acceptance.json')
for ref in prior['protected']: assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeOgg376FullRawChannels/repeat-0', 'NativeOgg376FullRawChannels/repeat-1', 'NativeOgg376Unity']:
    for name, count in [('native-ogg-init376-tests.json', 36), ('native-sound-load375-tests.json', 27), ('native-resource-cursor374-tests.json', 23), ('native-sound-gates373-tests.json', 31), ('native-sound-bank372-tests.json', 51),
        ('native-pcm-quantization370-tests.json', 27), ('native-sound-refill369-tests.json', 39),
        ('native-sound-buffer368-tests.json', 32), ('native-music-index366-tests.json', 28),
        ('native-pcm-owner365-tests.json', 44), ('native-bgm-forced364-tests.json', 79),
        ('native-sound-playing363-tests.json', 1218)]:
        p = art / folder / name
        result = read(p)
        expected = count
        assert result['status'] == 'PASS' and result['checks'] == expected
        if name == 'native-pcm-quantization370-tests.json': assert result['machineConversions'] == 540744
        reports.append(pin(p))
focused = art / 'NativeOgg376FocusedRawChannels/native-ogg-init376-tests.json'
assert read(focused)['status'] == 'PASS' and read(focused)['checks'] == 36
reports.append(pin(focused))
regressions = []
for folder in ['NativeOgg376FullRawChannels', 'NativeOgg376Unity']:
    p = art / folder / 'identity.json'; assert read(p)['status'] == 'PASS'; regressions.append(pin(p))
sources = list(dict.fromkeys([root / ref['path'] for ref in prior['sources']] + [root / p for p in [
    'Ported Game/Assets/Scripts/Sys4NativeOggInitialization.cs',
    'Ported Game/Assets/Editor/NativeOggInitializationTests.cs',
    'Ported Game/Assets/Scripts/Sys4NativeSoundBankProtocol.cs',
    'Ported Game/Assets/Editor/NativeSoundBankLoadTests.cs',
    'Ported Game/Assets/Scripts/Sys4NativeResourceCursor.cs',
    'Ported Game/Assets/Editor/NativeResourceCursorTests.cs',
    'Ported Game/Assets/Scripts/Sys4NativeSoundBankGate.cs',
    'Ported Game/Assets/Editor/NativeSoundBankGateTests.cs',
    'Ported Game/Assets/Editor/NativeSoundBankProtocolTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieLifecycleTests.cs']]))
static = prior['static'] + [pin(p) for p in sorted((art / 'NativeSound375DecoderLifetime').glob('*'))
    if p.suffix in ['.txt', '.json']]
failures = prior['retainedFailures'] + [pin(art / 'NativeOgg376Full/repeat-1' / name) for name in ['native-direct-text-budget-failure322.json', 'native-direct-text-stall-phases358.json']] + [pin(art / 'NativeOgg376Full/repeat-1.stderr.log')]
scope = ('Native Ogg initialization/header/format/cleanup/rewind/destruction protocol:36 focused, '
    'two full managed and full pinned Unity scoped PASS. Explicit fake numeric codec/resource callbacks, '
    'not genuine decoding or PCM/audio equivalence. Removed invented channel bound after native review. '
    'Earlier full34 text composition16.9593ms failure retained with matching pixels; cause unproved, '
    'no gameplay performance closure. Native codec revision/FPU/resource allocation/persistence/production/C3 remain open.')
manifest = art / 'NativeOgg376Acceptance.json'; assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_OGG_INITIALIZATION', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'sources': [pin(p) for p in sources],
    'static': static, 'protected': prior['protected'], 'retainedFailures': failures,
    'productionFactoryInstalled': False, 'limitations': prior['limitations'] + [
        'Known-channel adoption is not native resource load/replacement or readiness.',
        'Negative signed indexing and API wait errors reject uncaptured memory.',
        'Managed callback exceptions safely unwind gate/counter; native exception cleanup is unproved.']},
    indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'; meta = read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('NativeSound375Acceptance.json'):
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in Ogg376 two full managed/full pinned Unity; text budget failures remain retained.'
meta['boundaries'].append({'id': 'Native Ogg initialization and resource lifetime protocol',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped constructor/header/format/reset/retirement assembly',
        'oracle': 'literal header/cursor/callback/raw-state order including signed division', 'managed': '36 focused and two full scoped passes',
        'unity': '36/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Resource replacement/unload and real decoder/seek/gain/thread owners, canonical TITLE/Unity physical audio, full persistence and C3 comparison remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'; content = p.read_text(encoding='utf-8-sig'); assert 'Progress376:' not in content
note = ('Progress376: native Ogg constructor/header/format/cleanup/rewind/destruction protocol '
    'implemented with explicit numeric codec callbacks.36 focused/two full managed/full pinned Unity PASS. '
    'Removed invented signed channel bound after independent native review. Earlier full34 text '
    'composition16.9593ms failure retained, pixels match and cause unproved. No performance or C3 closure. '
    'Real codec revision/synthesis, decode/PCM, FPU/thread/resource owners and persistence remain open. '
    'Next recover native packet/page decode and bind genuine PCM producers before canonical TITLE audio. '
    'Evidence: Tools/Artifacts/CombatC3Animated/NativeOgg376Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Ogg376 published; C3 remains open.')
