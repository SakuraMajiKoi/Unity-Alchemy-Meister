"""Publish owned notification mechanism without promoting shared runtime stages."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return {'path': p.relative_to(root).as_posix(), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest().upper()}
identity = art / 'NativeSound371PhysicalRetired/identity.json'
machine = read(identity)
assert machine['status'] == 'PASS_SCOPED_SYSTEM_SOUND_BANK'
sources = [root / p for p in [
    'Tools/Native/SoundBankProbe/sound_bank_probe.cpp',
    'Tools/Native/SoundDeviceBootstrap/sound_device_probe.cpp',
    'Tools/Automation/Test-NativeSoundBank371.ps1']]
assert pin(sources[0])['sha256'] == machine['sourceSha256']
assert pin(sources[1])['sha256'] == machine['bootstrapSha256']
for ref in machine['protected'] + machine['binaries']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for architecture in ['x86', 'x64']:
    for repeat in range(2):
        p = identity.parent / architecture / f'repeat-{repeat}.json'
        result = read(p)
        assert result['status'] == 'PASS_SCOPED_SYSTEM_SOUND_BANK' and result['callbacks'] >= 52
        assert result['channels'] == 13 and result['notifications'] == 52 and result['workerRetired']
        reports.append(pin(p))
static = []
for folder in ['NativeSound371Bank', 'NativeSound371Teardown',
               'NativeSound371Destructor', 'NativeSound371Retirement']:
    static += [pin(p) for p in sorted((art / folder).glob('*')) if p.suffix in ['.json', '.txt']]
scope = ('Four owned x86/x64 System32 13-channel/52-notification silent ring fixtures; '
         'each bank receives all four callbacks, stops and verifies worker exit before destruction. '
         'Diagnostic worker replacement and all-quarter zeroing are explicit fixture steps. '
         'Static pending570 is seek time, not cancellation; setter and teardown order recovered. '
         'No managed/shared bank, native codec/FPU/cadence, Unity audio, persistence, production or C3 acceptance.')
manifest = art / 'NativeSound371Acceptance.json'
assert not manifest.exists()
manifest.write_text(json.dumps({
    'status': 'PASS_SCOPED_SYSTEM_SOUND_BANK', 'scope': scope,
    'reports': reports, 'regressions': [pin(identity)],
    'sources': [pin(p) for p in sources], 'static': static,
    'protected': machine['protected'], 'retainedFailures': [],
    'productionFactoryInstalled': False,
    'limitations': ['Native bank synchronization/control/load policy remains unimplemented.',
        'Native ignored retirement timeout is not safe storage-release authorization.',
        'Earlier Physical pass predates final worker exit/error verification and is historical.',
        'Four-word vtable scan includes adjacent raw words; only one entry is established.']
}, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/ProjectProgress.metadata.json'
meta = read(p)
meta['boundaries'].append({
    'id': 'Owned physical Sound bank notification and retirement mechanism',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope,
    'stages': {'native': 'scoped static bank/seek/teardown',
        'oracle': 'four owned system API fixtures', 'managed': 'not exercised',
        'unity': 'not exercised', 'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Shared bank policy, exact codec/resource/FPU/seek/gain owners, canonical TITLE/Unity audio, producer persistence and C3 comparison remain open.'})
p.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'
content = p.read_text(encoding='utf-8-sig')
assert 'Progress371:' not in content
note = ('Progress371: four owned x86/x64 physical 13-channel/52-notification samples PASS, '
    'all callbacks/Stop/verified worker exit before destruction. Fixture worker replacement/'
    'all-quarter zeroing do not prove native bank ownership or cadence. Pending Sound570 '
    'corrected to seek time; native seek/gain-setter/teardown evidence pinned. Prior runtime '
    '370 unchanged; no unnecessary Unity remap/rerun. No production/save/C3 acceptance. '
    'Next recover and implement shared bank policy with exact decoder/resource/FPU/seek/gain '
    'capabilities before canonical TITLE audio. Evidence: Tools/Artifacts/CombatC3Animated/NativeSound371Acceptance.json.\n\n')
p.write_text(content.replace('Remaining gates, in dependency order:', note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped Sound371 published; C3 remains open.')
