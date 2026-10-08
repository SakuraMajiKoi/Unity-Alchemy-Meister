"""Publish numeric INIT/TITLE prefix only; no title/audio acceptance."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def pin(path):
    return {'path': path.relative_to(root).as_posix(),
            'sha256': hashlib.sha256(path.read_bytes()).hexdigest().upper()}


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


prior = read(art / 'NativeOpening361Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    base = art / 'NativeTitle362Operands' / f'repeat-{repeat}'
    r = read(base / 'native-title362-prefix.json')
    assert r['status'] == 'PASS_SCOPED_AUTHORED_INIT_TITLE_ARRAYS'
    assert (r['initResource'], r['titleResource'], r['initInstructions'],
            r['titleInstructions'], r['titleWords'], r['frontierOffset']) == (17732, 17733, 5, 8, 36, 220)
    assert r['rngUnchanged'] and r['activeUploadDelta'] == 0
    reports.extend(pin(base / name) for name in ['native-title362-prefix.json',
        'native-title362-identities.json', 'native-opening361-op.json',
        'native-opening360-modal.json'])
assert read(art / 'NativeTitle362Operands/identity.json')['status'] == 'PASS'
scope = ('Actual canonical startup through effective INIT four global assignments/return and '
         'eight patched TITLE numeric arrays. Independent explicit global patch plus 36 raw DWORD '
         'local values; same global digest in two fresh managed GPU runs. Explicit synthetic '
         'clock/window and muted opening movies remain fixtures. Research budget stops before '
         'TITLE B4 audio at220; no full title/audio/Unity startup/persistence/factory/gameplay acceptance.')
manifest = art / 'NativeTitle362Acceptance.json'
assert not manifest.exists()
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_AUTHORED_INIT_TITLE_ARRAYS',
    'scope': scope, 'reports': reports,
    'regressions': [pin(art / 'NativeTitle362Operands/identity.json')],
    'sources': [pin(root / name) for name in [
        'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
        'Tools/Probes/CombatBoundaryProbe/Program.cs',
        'Tools/Automation/Test-NativeOpeningOp361.ps1']],
    'static': [pin(root / name) for name in [
        'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/INIT.BIN',
        'Doc/Readable_BIN_Files/ENG_Patched/patch/TITLE.bin',
        'Tools/Artifacts/CombatC3Animated/NativeStartup324Dependencies/repeat-0/native-startup-instructions324.json']],
    'protected': prior['protected'],
    'retainedFailures': [pin(art / name) for name in [
        'NativeTitle362First/stderr-0.log',
        'NativeTitle362Version/repeat-0/native-opening360-frame-budget.json',
        'native-title362-build.log']],
    'limitations': 'First reference assertion chose unpatched TITLE; corrected to effective pinned '
                   'D50D2A6B... patched bytes. One 28.4861ms LOGO pass retained with phase telemetry; '
                   'cause unproved, no gameplay performance closure. Initial compile error retained.',
    'productionFactoryInstalled': False}, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
meta = read(path)
meta['boundaries'].append({'id': 'Canonical INIT / TITLE numeric prefix',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'authored numeric evidence', 'oracle': 'scoped raw values',
        'managed': 'historical scoped pass', 'unity': 'not exercised',
        'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'Native audio/shared channel ownership and TITLE drawing/cache/interaction, full boot, '
                'fresh timing/save/replay and native C3 gameplay comparison remain open.'})
path.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
content = path.read_text(encoding='utf-8-sig')
assert 'Progress362:' not in content
note = ('Progress362: same canonical VM now executes actual root INIT17732 four authored globals '
        'and return, then TITLE17733 eight numeric arrays/36 local DWORD values. Two fresh managed '
        'GPU runs equal explicit global patch/raw-array oracle; full global digest14AFA222... identical, '
        'RNG/uploads unchanged. Research budget stops before TITLE B4@220; no fabricated audio '
        'or title acceptance. Corrected reference to effective ENG_Patched/patch/TITLE.bin; first '
        'mismatch/compile error and 28.4861ms LOGO stall retained, cause unproved. Next: native '
        'audio/shared channel ownership, title source/font/cache/draw and interaction. Evidence: '
        'Tools/Artifacts/CombatC3Animated/NativeTitle362Acceptance.json.\n\n')
path.write_text(content.replace('Remaining gates, in dependency order:',
    note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped INIT/TITLE362 published; C3 remains open.')
