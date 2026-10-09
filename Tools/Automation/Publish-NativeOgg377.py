"""Publish scoped shared native Ogg decode and EOF protocol evidence."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = read(art / 'NativeOgg376Acceptance.json')
for ref in prior['protected']: assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeOgg377FullZeroFrames/repeat-0', 'NativeOgg377FullZeroFrames/repeat-1', 'NativeOgg377Unity']:
    for name, count in [('native-ogg-decode377-tests.json', 30), ('native-ogg-init376-tests.json', 36), ('native-sound-load375-tests.json', 27), ('native-resource-cursor374-tests.json', 23), ('native-sound-gates373-tests.json', 31), ('native-sound-bank372-tests.json', 51),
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
focused = art / 'NativeOgg377FocusedZeroFrames/native-ogg-decode377-tests.json'
assert read(focused)['status'] == 'PASS' and read(focused)['checks'] == 30
reports.append(pin(focused))
regressions = []
for folder in ['NativeOgg377FullZeroFrames', 'NativeOgg377Unity']:
    p = art / folder / 'identity.json'; assert read(p)['status'] == 'PASS'; regressions.append(pin(p))
sources = list(dict.fromkeys([root / ref['path'] for ref in prior['sources']] + [root / p for p in [
    'Ported Game/Assets/Scripts/Sys4NativeOggDecode.cs',
    'Ported Game/Assets/Editor/NativeOggDecodeTests.cs',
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
static = prior['static'] + [pin(p) for p in sorted((art / 'NativeSound368Decoder').glob('*')) if p.suffix in ['.txt', '.json']]
failures = prior['retainedFailures']
scope = ('Shared native Ogg page/packet/synthesis/PCM/EOF/resource refill protocol:30 focused, '
    'two full managed and full pinned Unity scoped PASS. Explicit fake numeric codec samples and '
    'known precision, not genuine decoding/PCM/audio equivalence. Initial29-case full passes '
    'precede zero-frame correction and remain historical. Native consume/PCM/EOF ordering and '
    'zero-frame no-conversion edge recovered. Earlier16.9593ms text failure retained, cause '
    'unproved; no gameplay performance closure. Real codec/FPU/physical audio/allocation/'
    'persistence/production and C3 remain open.')
manifest = art / 'NativeOgg377Acceptance.json'; assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_OGG_DECODE', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'sources': [pin(p) for p in sources],
    'static': static, 'protected': prior['protected'], 'retainedFailures': failures,
    'productionFactoryInstalled': False, 'limitations': prior['limitations'] + [
        'Known-channel adoption is not native resource load/replacement or readiness.',
        'Negative signed indexing and API wait errors reject uncaptured memory.',
        'Managed callback exceptions safely unwind gate/counter; native exception cleanup is unproved.']},
    indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'; meta = read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('NativeOgg376Acceptance.json'):
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in Ogg377 two full managed/full pinned Unity; text budget failures remain retained.'
meta['boundaries'].append({'id': 'Native Ogg decode PCM and EOF protocol',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped0046D9F0 page/packet/PCM/refill/EOF assembly',
        'oracle': 'literal page/packet/cursor/PCM/EOF callbacks and raw states', 'managed': '30 focused and two full scoped passes',
        'unity': '30/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Resource replacement/unload and real decoder/seek/gain/thread owners, canonical TITLE/Unity physical audio, full persistence and C3 comparison remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'; content = p.read_text(encoding='utf-8-sig'); assert 'Progress377:' not in content
note = ('Progress377: shared native Ogg page/packet/synthesis/PCM/refill/EOF protocol implemented. '
    '30 focused/two full managed/full pinned Unity PASS with explicit fake codec samples/precision. '
    'Native EOF retains HasPCM/prior frames; zero-frame raw4097 channel case avoids sample/FPU conversion. '
    'Independent native review and literal oracles; earlier29-case full passes remain historical. '
    'Text budget failures retained, no gameplay performance closure. Real codec revision/ABI/synthesis, '
    'thread FPU/physical audio/resource allocation and persistence remain open, C3 open. Next compare '
    'official licensed Xiph codec revisions against native numeric structures and bind genuine producers. '
    'Evidence: Tools/Artifacts/CombatC3Animated/NativeOgg377Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Ogg377 published; C3 remains open.')
