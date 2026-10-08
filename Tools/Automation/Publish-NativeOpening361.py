"""Publish scoped authored OP continuation; no permanent-policy journal."""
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


prior = read(art / 'NativeModal360Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports = []
for repeat in range(2):
    base = art / 'NativeOpening361Cleanup' / f'repeat-{repeat}'
    r = read(base / 'native-opening361-op.json')
    assert r['status'] == 'PASS_SCOPED_AUTHORED_OP_CANCEL_RETURN'
    assert (r['opScriptResource'], r['opResource'], r['rootResumeOffset']) == (17713, 17715, 2620)
    assert r['LoadCount'] == r['RunCount'] == r['EofCount'] == 2 and r['created'] == 12
    assert r['clickInjected'] and r['deviceEdgePollDelta'] > 0 and r['opFrames'] > 0
    assert r['frameMaxMs'] <= 16.67 and r['activeUploadDelta'] == 0 and r['rngUnchanged']
    for name in ['native-opening361-op.json', 'native-opening361-op-identity.json',
                 'native-opening361-frame-budget.json', 'native-opening360-modal.json']:
        reports.append(pin(base / name))
identity = art / 'NativeOpening361Cleanup/identity.json'
assert read(identity)['status'] == 'PASS'
manifest = art / 'NativeOpening361Acceptance.json'
assert not manifest.exists()
scope = ('Actual SYSTEM4 LOGO cleanup into OP17713, media17715; fresh source42, '
         'owned native left-button edge cancellation, real EOF/cleanup/root return2620. '
         'Two managed GPU runs only; synthetic clock/window, muted graphs, cold prepared owners '
         'and research budget before INIT. No Unity execution of this complete startup route, '
         'native cadence/audio/persistence/factory or gameplay acceptance.')
manifest.write_text(json.dumps({'status': 'PASS_SCOPED_AUTHORED_OP_CANCEL_RETURN',
    'scope': scope, 'reports': reports, 'regressions': [pin(identity)],
    'static': prior['native'], 'protected': prior['protected'],
    'sources': [pin(root / name) for name in [
        'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
        'Tools/Probes/CombatBoundaryProbe/Program.cs',
        'Tools/Automation/Test-NativeOpeningOp361.ps1']],
    'retainedFailures': [pin(art / 'NativeOpening361First/stderr-0.log'),
        pin(art / 'NativeOpening361First/repeat-0/native-opening361-frame-budget.json')],
    'correctedOracle': 'TryReadTextSource returns bank-index validity; released source is null, '
                       'not false. Verified current owner retirement separately; runtime unchanged.',
    'productionFactoryInstalled': False}, indent=2) + '\n', encoding='utf-8')
metadata_path = root / 'Doc/ProjectProgress.metadata.json'
meta = read(metadata_path)
meta['boundaries'].append({'id': 'Authored OP cancellation and root return',
    'manifest': manifest.relative_to(root).as_posix(), 'sha256': pin(manifest)['sha256'].lower(),
    'scope': scope, 'stages': {'native': 'historical scoped pass', 'oracle': 'unknown',
        'managed': 'historical scoped pass', 'unity': 'not exercised',
        'production': 'not integrated', 'acceptance': 'open'},
    'blockers': 'INIT/title/full boot and production producer ownership, native timing/audio, '
                'fresh save/replay and C3 gameplay comparison remain open.'})
metadata_path.write_text(json.dumps(meta, indent=2) + '\n', encoding='utf-8')
plan = root / 'Doc/Plan.md'
content = plan.read_text(encoding='utf-8-sig')
assert 'Progress361:' not in content
note = ('Progress361: effective SYSTEM4 calls OP17713 at2608 (17732 is subsequent INIT, '
        'correcting earlier summary). Two fresh managed GPU routes execute LOGO cleanup, '
        'fresh OP source42, actual media17715 and owned native consuming left-button cancellation, '
        'EOF/record erase/source free/return to root2620. Complete OP pass maxima4.3743/8.4435ms; '
        'zero active uploads/RNG changes. First source-cleanup assertion confused valid index '
        'with present owner; corrected independent oracle, no runtime changes; failure retained. '
        'Synthetic clock/window and muted graphs remain research fixtures. Unity startup, '
        'INIT/title/full boot, producer persistence, native audio/timing/fresh save/production '
        'and gameplay comparison remain open. Evidence: Tools/Artifacts/CombatC3Animated/'
        'NativeOpening361Acceptance.json.\n\n')
plan.write_text(content.replace('Remaining gates, in dependency order:',
    note + 'Remaining gates, in dependency order:', 1), encoding='utf-8')
print('PASS: scoped OP361 published; C3 remains open.')
