"""Publish scoped native buffer playback sequencing, retaining movie timing failure."""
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

prior = read(art / 'NativeMusic366Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for folder in ['NativeSound368FullRepeat/repeat-0', 'NativeSound368FullRepeat/repeat-1', 'NativeSound368Unity']:
    for name, count in [('native-sound-buffer368-tests.json', 32),
                        ('native-music-index366-tests.json', 28),
                        ('native-pcm-owner365-tests.json', 44),
                        ('native-bgm-forced364-tests.json', 79),
                        ('native-sound-playing363-tests.json', 1218)]:
        p = art / folder / name
        value = read(p)
        assert value['status'] == 'PASS' and value['checks'] == count
        reports.append(pin(p))
regressions = []
for folder in ['NativeSound368FullRepeat', 'NativeSound368Unity']:
    p = art / folder / 'identity.json'
    assert read(p)['status'] == 'PASS'
    regressions.append(pin(p))
sources = [root / p['path'] for p in prior['sources']]
sources += [root / p for p in ['Ported Game/Assets/Scripts/Sys4NativeSoundBufferPlayback.cs',
    'Ported Game/Assets/Editor/NativeSoundBufferPlaybackTests.cs']]
static = list(prior['static'])
for folder in ['NativeSound368Streaming', 'NativeSound368Decoder']:
    static += [pin(p) for p in (art / folder).iterdir() if p.suffix in ['.txt', '.json']]
static += [pin(root / p) for p in [
    'Tools/Artifacts/OpcodeBatch/native-sc0000-next-0ba/owner-48b400.txt',
    'Tools/Artifacts/OpcodeBatch/native-sc0000-next-0ba/consumer-48b5d0.txt',
    'Tools/Artifacts/OpcodeBatch/native-sc0000-next-0ba/consumer-48ac50.txt',
    'Tools/Artifacts/CombatC2c/Native/function-0048bd20.txt',
    'Tools/Artifacts/OpcodeBatch/native-sc0000-next-1bc/helper-48b500.txt']]
failures = list(prior['retainedFailures'])
failures += [pin(art / 'NativeSound368Full' / p) for p in [
    'repeat-1.stderr.log', 'repeat-1/native-movie-runtime-frame-max.log']]
scope = ('Native buffer constructor/start/stop/resume field and call ordering:32 '
    'focused checks, two full managed/full pinned Unity regressions. Music28/PCM44/'
    'B9 79/Sound1218 refreshed. Explicit fake device/refill; synchronization, physical '
    'stream decoder, notification refill, persistence and production remain unimplemented. '
    'Retained first full run movie-frame19.3697ms sample; later unrelated passes do not '
    'establish cause or gameplay performance closure. C3 remains open.')
manifest = art / 'NativeSound368Acceptance.json'
assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_NATIVE_SOUND_BUFFER_PROTOCOL',
    'scope': scope, 'reports': reports, 'regressions': regressions,
    'sources': [pin(p) for p in sources], 'static': static,
    'protected': prior['protected'], 'retainedFailures': failures,
    'productionFactoryInstalled': False, 'limitations': [
        'Start ignores Stop/seek/refill return failures as native does; physical owners remain required.',
        'No native locking/counter, stream decode/refill, notification cadence, save or factory acceptance.',
        'Native lost-Lock failed-Restore and noncontiguous first Lock region require knownness recovery.',
        'Ogg codec revision/FPU conversion/resources/reset not yet implemented.']}, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'
meta = read(p)
for boundary in meta['boundaries']:
    if boundary['id'] in ['Shared native Sound / recorded playback query',
                          'Native B9 forced start and fade ordering',
                          'Native shared PCM adapter and audio startup ownership',
                          'Authored native music vectors and fresh PCM lookup']:
        boundary['manifest'] = manifest.relative_to(root).as_posix()
        boundary['sha256'] = pin(manifest)['sha256'].lower()
        boundary['scope'] += ' Refreshed in Sound368 full managed twice/full pinned Unity.'
meta['boundaries'].append({'id': 'Native Sound buffer start stop resume sequencing',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped static contract',
        'oracle': 'raw fields and literal call-order cases', 'managed': '32/two full scoped passes',
        'unity': '32/full scoped pass', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Native stream refill/decoder/locking, shared physical bank, TITLE/Unity audio, producer persistence and fresh C3 comparison remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'
content = p.read_text(encoding='utf-8-sig')
assert 'Progress368:' not in content
note = ('Progress368: native buffer start/stop/resume protocol implemented with explicit '
    'owner callbacks;32 focused/two full managed/full pinned Unity PASS, Music28/PCM44/'
    'B9 79/Sound1218 refreshed. Shared decoder/refill/bank locking still open; Ogg vtable '
    'and init/decode/reset exports recovered. First full run retained movie-frame19.3697ms '
    'sample, cause unproved; repeat passes do not close representative gameplay. '
    'Next implement native notification refill/EOF tail/drain against independent '
    'byte/state/order cases, then bind physical shared bank. Evidence: '
    'Tools/Artifacts/CombatC3Animated/NativeSound368Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Sound368 published; C3 remains open.')
