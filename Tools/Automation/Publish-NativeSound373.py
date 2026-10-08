"""Publish same-bank buffer synchronization and unload without physical adoption."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = read(art / 'NativeSound372Acceptance.json')
for ref in prior['protected']: assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeSound373Full/repeat-0', 'NativeSound373Full/repeat-1', 'NativeSound373Unity']:
    for name, count in [('native-sound-gates373-tests.json', 31), ('native-sound-bank372-tests.json', 51),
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
for folder in ['NativeSound373Full', 'NativeSound373Unity']:
    p = art / folder / 'identity.json'; assert read(p)['status'] == 'PASS'; regressions.append(pin(p))
sources = list(dict.fromkeys([root / ref['path'] for ref in prior['sources']] + [root / p for p in [
    'Ported Game/Assets/Scripts/Sys4NativeSoundBankProtocol.cs',
    'Ported Game/Assets/Scripts/Sys4NativeSoundBankGate.cs',
    'Ported Game/Assets/Editor/NativeSoundBankGateTests.cs',
    'Ported Game/Assets/Editor/NativeSoundBankProtocolTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieLifecycleTests.cs']]))
static = prior['static'] + [pin(p) for folder in ['NativeSound373BufferGates', 'NativeSound373RefillGates']
    for p in sorted((art / folder).glob('*')) if p.suffix in ['.txt', '.json']]
failures = prior['retainedFailures']
scope = ('Same Sound bank gate/counter supplied to buffer Start/Stop and Unload:31 focused '
    'checks, two full managed/full pinned Unity PASS. Buffer Start/Stop decrement before '
    'conditional entry and restore only the negative branch; worker Stop retains minus1 '
    'counter history. Prior bank51/audio/pixel/state fixtures refreshed. Earlier23.9432ms '
    'direct-text failed sample retained, cause unproved; no gameplay performance closure. '
    'Explicit fake physical callbacks; no loader/decoder/audio/persistence/production/C3 acceptance.')
manifest = art / 'NativeSound373Acceptance.json'; assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_SOUND_BUFFER_GATES', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'sources': [pin(p) for p in sources],
    'static': static, 'protected': prior['protected'], 'retainedFailures': failures,
    'productionFactoryInstalled': False, 'limitations': prior['limitations'] + [
        'Known-channel adoption is not native resource load/replacement or readiness.',
        'Negative signed indexing and API wait errors reject uncaptured memory.',
        'Managed callback exceptions safely unwind gate/counter; native exception cleanup is unproved.']},
    indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'; meta = read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('NativeSound372Acceptance.json'):
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in Sound373 two full managed/full pinned Unity; earlier direct-text failure remains retained.'
meta['boundaries'].append({'id': 'Native Sound same-bank buffer gate and unload protocol',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped buffer gate/unload assembly',
        'oracle': 'literal counter/state/call order', 'managed': '31/two full scoped passes',
        'unity': '31/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Resource replacement/unload and real decoder/seek/gain/thread owners, canonical TITLE/Unity physical audio, full persistence and C3 comparison remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'; content = p.read_text(encoding='utf-8-sig'); assert 'Progress373:' not in content
note = ('Progress373: shared bank gate/counter now supplied to buffer Start/Stop and '
    'native Unload.31 focused/two full managed/full pinned Unity PASS; bank51 and prior '
    'audio/pixel/state checks refreshed. Native nonnegative decrement intentionally '
    'retained: worker Stop may leave minus1, next Start retains history. Callback error '
    'cleanup is owned safety, not native exception parity. Earlier direct-text23.9432ms '
    'failure retained, cause unproved; no gameplay performance closure. Native resource '
    'acquire/header/rewind/release, replacement, exact decoder/gain/seek/thread ownership '
    'remain next. No production/save/C3 acceptance. Evidence: Tools/Artifacts/CombatC3Animated/NativeSound373Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Sound373 published; C3 remains open.')
