"""Publish native Sound load replacement with explicit decoder factory capabilities."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = read(art / 'NativeResource374Acceptance.json')
for ref in prior['protected']: assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeSound375Full/repeat-0', 'NativeSound375Full/repeat-1', 'NativeSound375Unity']:
    for name, count in [('native-sound-load375-tests.json', 26), ('native-resource-cursor374-tests.json', 23), ('native-sound-gates373-tests.json', 31), ('native-sound-bank372-tests.json', 51),
        ('native-pcm-quantization370-tests.json', 27), ('native-sound-refill369-tests.json', 39),
        ('native-sound-buffer368-tests.json', 32), ('native-music-index366-tests.json', 28),
        ('native-pcm-owner365-tests.json', 44), ('native-bgm-forced364-tests.json', 79),
        ('native-sound-playing363-tests.json', 1218)]:
        p = art / folder / name
        result = read(p)
        expected = 27 if name == 'native-sound-load375-tests.json' and folder == 'NativeSound375Unity' else count
        assert result['status'] == 'PASS' and result['checks'] == expected
        if name == 'native-pcm-quantization370-tests.json': assert result['machineConversions'] == 540744
        reports.append(pin(p))
focused = art / 'NativeSound375FocusedNullUnknown/native-sound-load375-tests.json'
assert read(focused)['status'] == 'PASS' and read(focused)['checks'] == 27
reports.append(pin(focused))
regressions = []
for folder in ['NativeSound375Full', 'NativeSound375Unity']:
    p = art / folder / 'identity.json'; assert read(p)['status'] == 'PASS'; regressions.append(pin(p))
sources = list(dict.fromkeys([root / ref['path'] for ref in prior['sources']] + [root / p for p in [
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
failures = prior['retainedFailures']
scope = ('Sound shared bank replacement/header dispatch/decoder adoption/first format/setup '
    'and failure cleanup protocol:two full managed26-case runs, then added null allocation/'
    'unknown header oracle and focused/full pinned Unity27-case PASS. Runtime unchanged '
    'after full26; only test/wrapper case added. Existing bank51/gates31/resource23/audio/'
    'pixel/state checks refreshed. Earlier composition failure retained, cause unproved; '
    'no gameplay performance closure. Explicit fake factory/format/handle/gain owners; '
    'no actual decoder/physical audio/VFS allocation/persistence/production/C3 acceptance.')
manifest = art / 'NativeSound375Acceptance.json'; assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_SOUND_LOAD_PROTOCOL', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'sources': [pin(p) for p in sources],
    'static': static, 'protected': prior['protected'], 'retainedFailures': failures,
    'productionFactoryInstalled': False, 'limitations': prior['limitations'] + [
        'Known-channel adoption is not native resource load/replacement or readiness.',
        'Negative signed indexing and API wait errors reject uncaptured memory.',
        'Managed callback exceptions safely unwind gate/counter; native exception cleanup is unproved.']},
    indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'; meta = read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('NativeResource374Acceptance.json'):
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in Sound375 two full managed/full pinned Unity; earlier direct-text failure remains retained.'
meta['boundaries'].append({'id': 'Native Sound bank replacement decoder and format setup protocol',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped replacement/header/decoder/format assembly',
        'oracle': 'literal replacement/callback/raw-state order', 'managed': '27 focused plus two full26-case scoped passes',
        'unity': '27/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Resource replacement/unload and real decoder/seek/gain/thread owners, canonical TITLE/Unity physical audio, full persistence and C3 comparison remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'; content = p.read_text(encoding='utf-8-sig'); assert 'Progress375:' not in content
note = ('Progress375: native bank replacement, header dispatch, decoder adoption, '
    'first-format attempt and failure cleanup implemented with explicit factory callbacks. '
    'Two full managed26-case passes; additional null/unknown-header oracle yields27 focused/'
    'full pinned Unity PASS. Runtime unchanged after full26, only test/wrapper case added. '
    'Prior bank51/gates31/resource23/audio/pixel/state proofs refreshed. Real codec/format/'
    'resource allocation/physical audio/persistence remain open; no C3 acceptance. Next '
    'recover decoder initialization/reset/readiness and bind genuine codec/PCM producers '
    'before authentic TITLE audio. Evidence: Tools/Artifacts/CombatC3Animated/NativeSound375Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Sound375 published; C3 remains open.')
