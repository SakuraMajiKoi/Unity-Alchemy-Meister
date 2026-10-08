"""Publish the shared bank protocol independently from physical audio adoption."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior = read(art / 'NativePcm370Acceptance.json')
for ref in prior['protected']: assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeSound372FullRepeat/repeat-0', 'NativeSound372FullRepeat/repeat-1', 'NativeSound372Unity']:
    for name, count in [('native-sound-bank372-tests.json', 51),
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
for folder in ['NativeSound372FullRepeat', 'NativeSound372Unity']:
    p = art / folder / 'identity.json'; assert read(p)['status'] == 'PASS'; regressions.append(pin(p))
sources = list(dict.fromkeys([root / ref['path'] for ref in prior['sources']] + [root / p for p in [
    'Ported Game/Assets/Scripts/Sys4NativeSoundBankProtocol.cs',
    'Ported Game/Assets/Editor/NativeSoundBankProtocolTests.cs',
    'Ported Game/Assets/Editor/PreparedNativeMovieLifecycleTests.cs']]))
static = prior['static'] + [pin(p) for p in sorted((art / 'NativeSound372BankPolicy').glob('*.txt'))]
static += [pin(art / 'NativeSound372BankPolicy/identity.json'),
    pin(art / 'NativeSound371Bank/function-0048a620.txt'),
    pin(art / 'NativeSound371Bank/function-0048b2f0.txt'),
    pin(root / 'Tools/Artifacts/CombatC2c/Native/function-0048aae0.txt')]
failures = prior['retainedFailures'] + [pin(art / 'NativeSound372Full/repeat-0' / name) for name in [
    'native-direct-text-budget-failure322.json', 'native-direct-text-stall-phases358.json']]
scope = ('Sound constructor/start/stop/resume/query/base-setter and worker routing/gate/counter '
    'protocol:51 focused checks, two full managed/full pinned Unity PASS. Existing Sound1218/'
    'B9 79/PCM44/Music28/Buffer32/Refill39/quantization27 and540744 comparisons refreshed. '
    'First full attempt retained23.9432ms direct-text sample,23.5224ms in composition; '
    'later passes do not establish cause or gameplay performance closure. Explicit fake '
    'channel/seek/gain owners; no loader/codec/physical Unity audio/persistence/production/C3 acceptance.')
manifest = art / 'NativeSound372Acceptance.json'; assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_SOUND_BANK_PROTOCOL', 'scope': scope,
    'reports': reports, 'regressions': regressions, 'sources': [pin(p) for p in sources],
    'static': static, 'protected': prior['protected'], 'retainedFailures': failures,
    'productionFactoryInstalled': False, 'limitations': prior['limitations'] + [
        'Known-channel adoption is not native resource load/replacement or readiness.',
        'Negative signed indexing and API wait errors reject uncaptured memory.',
        'Managed callback exceptions safely unwind gate/counter; native exception cleanup is unproved.']},
    indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'; meta = read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('NativePcm370Acceptance.json'):
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in Sound372 two full managed/full pinned Unity; direct-text23.9432ms failed attempt retained.'
meta['boundaries'].append({'id': 'Native Sound shared bank wrapper and notification protocol',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped constructor/wrapper/worker assembly',
        'oracle': 'literal fields/call order/index distinctions', 'managed': '51/two full scoped passes',
        'unity': '51/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Resource replacement/unload and real decoder/seek/gain/thread owners, canonical TITLE/Unity physical audio, full persistence and C3 comparison remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'; content = p.read_text(encoding='utf-8-sig'); assert 'Progress372:' not in content
note = ('Progress372: Sound constructor/start/stop/resume/query/base setter and notification '
    'routing/reentrant gates/counters implemented with explicit owners.51 focused/two full '
    'managed/full pinned Unity PASS; existing audio/pixel/state fixtures refreshed. First '
    'full attempt failed23.9432ms direct-text frame,23.5224ms composition; retained, cause '
    'unproved, no gameplay performance closure. Native load replacement precedes header '
    'inspection; load/unload/resource/decoder and physical gain/seek remain separate. No '
    'production/save/C3 acceptance. Next bind native bank replacement and synchronized '
    'buffer owners before canonical TITLE audio. Evidence: Tools/Artifacts/CombatC3Animated/NativeSound372Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Sound372 published; C3 remains open.')
