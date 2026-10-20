"""Publish scoped capture-cost diagnosis; retain the remaining native timing mismatch."""
from pathlib import Path
import hashlib
import json
import statistics
import subprocess
import sys

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
run = art / 'CodexBattleOff545H'

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def pin(path):
    return {'path': path.relative_to(root).as_posix(), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest()}

identity, report = read(run / 'identity.json'), read(run / 'canonical-session533.json')
assert identity['status'] == report['status'] == 'PASS'
for source in identity['sources']:
    assert pin(root / source['path'])['sha256'] == source['sha256'].lower(), source['path']
assert report['gatedFrameMaxMs'] < 33 and report['fieldReturnPass'] > report['battlePass']
assert report['battlePreference'] == 1 and report['movieRuns'] == report['battleMovieRunsBefore']
comparison_path = art / 'CodexBattleOffTimeline545H/battle-off-timeline-comparison.json'
comparison = read(comparison_path)
assert comparison['status'] == 'DIFFERENT' and not comparison['nativeVisualParity']
assert [x['id'] for x in comparison['durations'] if x['status'] == 'DIFFERENT'] == ['counter->hit2']
ledger = subprocess.run([sys.executable, str(root / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check', str(run)], capture_output=True, text=True)
assert ledger.returncode == 0, ledger.stdout + ledger.stderr
with (run / 'frame-budget-ledger-check.txt').open('x', encoding='utf-8') as f:
    f.write(ledger.stdout + ledger.stderr)
timeline = read(run / 'presentation-timeline.json')
metrics = {key: {'median': statistics.median(row[key] for row in timeline['rows']), 'maximum': max(row[key] for row in timeline['rows'])}
           for key in ('captureMs', 'presentMs', 'callbackGapMs', 'passStartGapMs')}
metrics['liveGapMedianMs'] = statistics.median(b['live'] - a['live'] for a, b in zip(timeline['rows'], timeline['rows'][1:]))
before = art / 'CodexCaptureTiming545PublicationBefore'
before.mkdir()
for path in ('Doc/Plan.md', 'Doc/ProjectProgress.metadata.json', 'Doc/CanonicalGameSessionHost.md'):
    (before / Path(path).name).write_bytes((root / path).read_bytes())

scope = ('545 Codex C020 implementation cover: capture diagnostic cost reduced with exact-tested Windows CNG SHA256 and equivalent RGB band sums; '
         'no live clock/VM/input/render routing or pacing change. 545H compact route and frame ledger pass, median capture9.03ms versus545D25.54ms; '
         'original hit1-to-counter now overlaps native, but counter-to-hit2 remains DIFFERENT. No native timing or production acceptance.')
section = '''
- **545 — capture-cost diagnosis (Codex availability cover, 2026-10-15).**
  - Empty exact-editor callbacks are variable (545B median3.23545ms), so a fixed30Hz editor-wide explanation was falsified. The invalid544F extra-tick experiment was not repeated.
  - Equivalent RGB band sums passed73cases/1278checks. In actual Unity, per-frame default SHA256 used a managed implementation costing18.60ms (545E); the alternative .NET provider did not help. An Editor-only public Windows CNG SHA256 helper passed62cases/249checks against .NET8, plus57actualUnity checks; its synthetic frame hash median was1.20ms (545G). Exact digests/input ownership were preserved.
  - The driver changes only capture analysis/hash and diagnostic timing fields; clocks, 16ms pacing fixture, VM, input and render routing are unchanged. Source review preserved before bytes and corrected an initial reviewer before/current hash attribution before execution.
  - 545D route/ledger PASS but cards-to-hit1 and hit1-to-counter timing DIFFERENT (failure34ba584d528f18c665991e2b). Corrected545H route/ledger PASS, capture median9.02545ms versus25.5433ms, live presented gap median18ms versus32ms; gated frame maximum26.5252ms. Capture overhead remains in the real live clock even though diagnostic read time is excluded from frame-cost reporting. These scopes must not be conflated.
  - Original first-hit-to-counter now overlaps: port[0.617,0.652]s/native[0.5665,0.6332]s. Counter-to-second-hit remains DIFFERENT: port[0.672,0.706]s/native[0.5998,0.6664]s (failure5ad610eecee4960006c01356). Event-band anchors and host/queue scheduling require further review; no widened intervals, parity claim or unchanged full-route retry.
  - FB012 source correction: current canonical startup sends command13, which skips the post-command Current/Stop/Rate queries; legacy command3 includes them. The pinned172 helper measures Run/mute internally but only sends total worker time. See Codex's pinned source-review note; a reviewed versioned telemetry rebuild is next, with graph commands/order/clocks unchanged.
  - Sandbox545A failed before ExecuteMethod (licensing startup, failure9e49d53df81b7837580926da). Normal-user545B/D/E/G/H succeeded without account/license/settings mutation. Pinned original executable, QUICKSAVE/backup and shipping assembly unchanged. Editor diagnostics require Windows10+; no shipping player or new native engine contract is claimed. Animations-on recapture, production, complete regression/persistence and mandatory user comparison remain open.
  - Evidence: `Tools/Artifacts/CombatC3Animated/CodexCaptureTiming545Manifest.json`. C3 OPEN; C4 gated. Sources/tests/metadata remain separate from user acceptance.
'''
p = root / 'Doc/CanonicalGameSessionHost.md'
with p.open('r', encoding='utf-8', newline='') as f:
    text = f.read()
marker = '## Open gate-6 item: isolated live-movie frame stalls'
assert text.count(marker) == 1 and '**545 —' not in text
newline = '\r\n' if '\r\n' in text else '\n'
with p.open('w', encoding='utf-8', newline='') as f:
    f.write(text.replace(marker, section.replace('\n', newline) + newline + marker))

reports = [art / 'CodexHostCadence545B/measurement/cadence.json', art / 'CodexHostCadence545B/identity.json',
           art / 'CodexCaptureBand545C/Result/result.json', art / 'CodexCaptureCost545E/measurement/capture-cost.json',
           art / 'CodexCaptureHash545F/Result/result.json', art / 'CodexCaptureHash545F/execution.json',
           art / 'CodexCaptureCost545G/measurement/capture-cost.json', art / 'CodexBattleOff545D/identity.json',
           art / 'CodexBattleOff545D/canonical-session533.json', art / 'CodexBattleOffTimeline545D/battle-off-timeline-comparison.json',
           run / 'identity.json', run / 'canonical-session533.json', run / 'presentation-timeline.json', comparison_path,
           run / 'frame-budget-ledger-check.txt', run / 'counter-hit2-diagnosis.json']
manifest = {'status': 'PARTIAL_CAPTURE_COST_CORRECTED_TIMING_OPEN', 'scope': scope, 'metrics': metrics,
            'reports': [pin(p) for p in reports], 'sources': [dict(path=x['path'], sha256=x['sha256'].lower()) for x in identity['sources']] + [pin(Path(__file__).resolve())],
            'retainedFailures': [pin(art / p / 'failure-event.json') for p in ('CodexHostCadence545A', 'CodexBattleOff545D', 'CodexBattleOff545H')],
            'failureIds': ['9e49d53df81b7837580926da', '34ba584d528f18c665991e2b', '5ad610eecee4960006c01356'],
            'productionFactoryInstalled': False, 'nativeVisualParity': False,
            'limitations': ['Editor batchmode development route; no player/production/user/native timing acceptance.',
                            'Counter-to-hit2 remains outside native event intervals; rootcause unknown.',
                            'Frame-ledger pass excludes isolated loading/diagnostic cost; no universal below33ms claim.',
                            'No new native opcode verification or acceptance; independent research count unchanged.',
                            'Historical restricted operations remain excluded; no original executable run.']}
mp = art / 'CodexCaptureTiming545Manifest.json'
with mp.open('x', encoding='utf-8') as f:
    json.dump(manifest, f, indent=2); f.write('\n')
p = root / 'Doc/ProjectProgress.metadata.json'
m = read(p); ident = 'Canonical capture cost diagnosis (Codex cover)'
assert not any(x['id'] == ident for x in m['boundaries'])
m['boundaries'].append({'id': ident, 'manifest': mp.relative_to(root).as_posix(), 'sha256': pin(mp)['sha256'], 'scope': scope,
                        'stages': {'native': 'no new engine contract', 'oracle': 'SHA256 .NET8 equivalence and existing native video intervals only',
                                   'managed': '62 hash cases/249 checks;73 band cases/1278 checks scoped pass',
                                   'unity': '545G synthetic57checks;545H route/ledger pass, timing DIFFERENT', 'production': 'not integrated', 'acceptance': 'open'},
                        'blockers': 'Counter-to-hit2 timing/event-anchor/queue review, FB012 telemetry, FB006, production/player/persistence/regression and mandatory user comparison.'})
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = root / 'Doc/Plan.md'
with p.open('r', encoding='utf-8', newline='') as f:
    text = f.read()
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress545:' not in text
newline = '\r\n' if '\r\n' in text else '\n'
entry = ('Progress545: Codex availability cover reduced actual battle capture cost from median25.54ms to9.03ms using equivalent RGB sums and exact-tested Editor-only CNG SHA256, '
         'without changing live clock/VM/input/render routing or pacing. 545H compact route/frame ledger pass; original first hit->counter now overlaps native. '
         'Counter->hit2 still DIFFERENT (port0.672-0.706s/native0.5998-0.6664s); cause/event anchors remain under review. No native timing, player or user acceptance. '
         'Evidence:Tools/Artifacts/CombatC3Animated/CodexCaptureTiming545Manifest.json. Next:focused remaining compact timing review, FB012 versioned telemetry, FB006; no unchanged long-route retry.')
text = text.replace(marker, entry + newline * 2 + marker)
start = text.index('Next actionable step:')
end = text.index(newline, start)
text = text[:start] + ('Next actionable step: finish the counter-to-second-hit event/queue/pacing review from545H; pursue the cheapest decisive focused proof, then the reviewed FB012 movie worker telemetry rebuild and FB006 ENTERMAP margin. '
                     'Reevaluate open native requests by the next demonstrated shared producer/ownership gate; preserve parked restrictions and do not wait for Claude. Corrected player, full native/user acceptance and C3/C4 gates remain binding.') + text[end:]
with p.open('w', encoding='utf-8', newline='') as f:
    f.write(text)
print('Published545 scoped capture diagnosis; native timing/C3 remain open')
