"""Publish owned System32 Sound bootstrap independently of producer integration."""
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

run = art / 'NativeSound367Retirement'
identity = read(run / 'identity.json')
assert identity['status'] == 'PASS_SCOPED_SYSTEM_SOUND_BOOTSTRAP'
for ref in identity['protected'] + identity['binaries']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
source = root / 'Tools/Native/SoundDeviceBootstrap/sound_device_probe.cpp'
assert pin(source)['sha256'] == identity['sourceSha256']
reports = []
for arch, width in [('x86', 4), ('x64', 8)]:
    for repeat in range(2):
        p = run / arch / f'repeat-{repeat}.json'
        r = read(p)
        assert r['status'] == identity['status'] and r['pointerBytes'] == width
        assert r['events'] == 53 and r['workerRetired'] is True
        assert r['primaryFlags'] == 0x81 and r['secondaryFlags'] == 0x18188
        reports.append(pin(p))
    p = run / arch / 'retirement-timeout.stderr.log'
    assert p.read_text().strip() == 'Owned Sound worker retirement timeout; terminating helper.'
    reports.append(pin(p))
scope = ('Owned hidden HWND/System32 DirectSound bootstrap: two x86/two x64 samples, '
    'native cooperative level/primary and silent secondary buffer flags/format, '
    '53 events and verified worker retirement. Two intentional timeout faults terminate '
    'only the helper with exit3 before owner destruction. SDK platform structure sizes; '
    'stricter HRESULT checks than native. Empty channel bank; no original code/assets, '
    'stream decoder, native cadence, Unity Sound, producer persistence, production or C3 acceptance.')
manifest = art / 'NativeSound367Acceptance.json'
assert not manifest.exists()
prior = read(art / 'NativeMusic366Acceptance.json')
failures = list(prior['retainedFailures'])
for folder in ['NativeSound367Physical', 'NativeSound367CompilerQuotes']:
    failures += [pin(p) for p in (art / folder).rglob('*.log')]
manifest.write_text(json.dumps({'status': identity['status'], 'scope': scope,
    'reports': reports, 'regressions': [pin(run / 'identity.json')],
    'sources': [pin(source), pin(root / 'Tools/Automation/Test-NativeSoundBootstrap367.ps1')],
    'static': prior['static'], 'protected': identity['protected'],
    'retainedFailures': failures, 'productionFactoryInstalled': False,
    'limitations': ['Native ignored API failures are not reproduced by this diagnostic.',
        'Earlier SdkHeaders pass predates corrected timeout retirement and is historical.',
        'Physical system bootstrap only; streaming and canonical shared channel ownership remain open.']},
    indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'
meta = read(p)
meta['boundaries'].append({'id': 'Owned physical native Sound bootstrap',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'scoped static bootstrap',
        'oracle': 'SDK ABI and native flags/order', 'managed': 'not exercised',
        'unity': 'not exercised', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Streaming decoder/shared bank and notification producers, canonical TITLE/Unity audio, full persistence and C3 acceptance remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'
content = p.read_text(encoding='utf-8-sig')
assert 'Progress367:' not in content
note = ('Progress367: owned System32 DirectSound bootstrap PASS in two x86/two x64 samples; '
    'native flags/format/53 events and worker retirement verified. Two intentional timeout '
    'faults exit3 before destroying worker-owned storage. Compiler launcher/header failures '
    'retained. Empty banks/silent buffers, stricter API checks, no stream decoder/Unity Sound '
    'or production/save/cadence acceptance. Next recover shared bank load/start/stop/refill '
    'ownership before TITLE audio. Evidence: Tools/Artifacts/CombatC3Animated/NativeSound367Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Sound367 published; C3 remains open.')
