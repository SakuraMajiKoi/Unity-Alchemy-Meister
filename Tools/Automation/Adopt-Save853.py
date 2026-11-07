"""Adopt only exact guarded Map/Town player proofs; never launch user profiles."""
from pathlib import Path
import csv
import hashlib
import json

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Tools/Artifacts/Save853'
BUILD = ROOT / 'Tools/Artifacts/Frontend576/CodexLoad853A'
read = lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()

def create(name, value):
    with (OUT / name).open('x', encoding='utf-8') as f:
        json.dump(value, f, indent=2)
        f.write('\n')

assert read(OUT / 'VerifiedA/execution.json')['status'] == 'PASS_SELECTED_MAP_CORE_AND_AFFECTED_REGRESSIONS'
budget = read(OUT / 'BudgetA/execution.json')
assert budget['status'] == 'PASS_RETAINED_COMPLETE_MEASUREMENTS' and budget['activeHardBudgetPassed']
identity = read(BUILD / 'execution.json')
assert identity['status'] == 'PASS' and not identity['violations']
assert sha(BUILD / 'Build/KamidoriPort.exe') == identity['executableSha256']
assert sha(BUILD / 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll') == identity['assemblySha256']
runs = [('Tools/Artifacts/Frontend576/CodexLoad853MapPlayerA', 'PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'),
        ('Tools/Artifacts/Frontend576/CodexLoad853TownPlayerA', 'PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY')]
outcomes = {}
timings = {}
for mode, (path, status) in zip(('map', 'town'), runs):
    run = ROOT / path
    result = read(run / 'execution.json')
    intent = read(run / 'intent.json')
    assert result['status'] == status and result['ownedProcessRetired'] and not result['changedPins']
    assert all(intent['buildIdentity'][k] == identity[k] for k in ('assemblySha256', 'executableSha256'))
    assert all(sha(ROOT / x['path']) == x['sha256'] for x in intent['sources'] + intent['protected'])
    outcomes[mode] = result['outcome']
    with (run / 'frame-journal.tsv').open(encoding='utf-8-sig', newline='') as f:
        rows = [r for r in csv.DictReader(f, delimiter='\t') if r.get('frameGate') is not None]
    ready = next(r for r in rows if r['name'] == 'TITLE.BIN' and r['user'] == '1')
    timings[mode] = dict(titleReadyJournalMs=float(ready['tMs']),
                         maximumOldTitleFrameMs=max(float(r['updateMs']) for r in rows),
                         ordinaryActionMs=float(result['outcome']['milliseconds']),
                         scope='Journal includes setup, not exact launch/readiness or native timing acceptance. Old frame includes candidate construction, not complete original-load readiness.')
assert outcomes['map']['before'] == outcomes['map']['after'] == '0'
assert outcomes['map']['coldFontExtensions'] > 0 and outcomes['map']['lateFontExtensions'] == 0
assert outcomes['map']['freshAllocations'] > 0 and outcomes['map']['beforeIoSaveGuardBound']
assert outcomes['map']['conditionalSaveRefusals'] >= 0  # Report naturally observed count; no forced autosave.
assert outcomes['town']['before'] == '0' and outcomes['town']['after'] == '1'
assert outcomes['town']['sha256'] == 'f1480d810bf825c05d44fd283d64b2b312d87bb26f719f7db99f5fa3c437222f'
view = read(OUT / 'ViewA/provenance.json')
assert view['status'] == 'COMPLETED_GUARDED_SAFE_FRAMES_HASHED_BEFORE_VIEW'
prior_view = read(ROOT / 'Tools/Artifacts/Save849/ViewA/provenance.json')
assert [x['sourceSha256'] for x in view['frames']] == [x['sourceSha256'] for x in prior_view['frames']]
create('frame-observation-A.json', dict(status='IDENTICAL_HASH_SAFE_MAP_AND_TOWN_OBSERVATIONS_REUSED', provenance=view,
       priorObservedProvenance='Tools/Artifacts/Save849/ViewA/provenance.json',
       observation='These two raw hashes were inspected once after hashing in849. First Map frame contains the full map, location labels, minimap, zoom controls and day0 indicator. Settled Town frame contains its complete background, location controls and day controls at day0; no loading/white transition frame. Exact853raw hash identity reuses those observations without reopening pixels; not native pixel/layout parity.',
       unchangedTownDayFrameReused='Town05 day1 raw hash matches previously inspected830/833/834/835/836 frame; no repeat pixel inspection.'))
create('selected-integration-A.json', dict(status='PASS_SELECTED_MAP_AND_TOWN_UNITY_INTEGRATION',
       build=BUILD.relative_to(ROOT).as_posix(), runs=runs, outcomes=outcomes, timings=timings,
       scope='Authenticated original Map02 and Town05; guarded same manual startup/production Load input; raw mode/day and first complete frame verified before active replacement; changed candidate and duplicate rejection; old retirement and same owned-window/device binding; ordinary Map-to-Town/day unchanged and Town day0-to1 through normal Unity Update; new graph/Sound/Timing retirement.',
       limits='Actual physical/persistent Map entry is still mandatory. Two selected modes are not whole-corpus/native/persistence/writer/2s/C3 acceptance. Conditional19E policy bound, not invoked by the correct Map action; W11 remains open. Graph22 completeness unknown; historical failures and838missing samples retained.'))
wrapper = ROOT / 'Play Original Saves Development.cmd'
old = read(ROOT / 'Tools/Artifacts/Save836/adopted-user-profile-A.json')
prior = next(x for x in old['pins'] if x['path'] == wrapper.relative_to(ROOT).as_posix())
assert sha(wrapper) == prior['sha256']
with (OUT / 'previous836-launcher.cmd').open('xb') as f:
    f.write(wrapper.read_bytes())
text = wrapper.read_text()
assert text.count('Launch-Save836.py') == 1
wrapper.write_text(text.replace('Launch-Save836.py', 'Launch-Save853.py'))
map_wrapper=ROOT/'Play Original Saves Map Mode Development.cmd'
map_text=map_wrapper.read_text();assert map_text.count('Launch-Save849.py')==1
with (OUT/'previous849-map-launcher.cmd').open('xb') as f:f.write(map_wrapper.read_bytes())
map_wrapper.write_text(map_text.replace('Launch-Save849.py','Launch-Save853.py'))
commands = {}
for mode in ('town', 'map'):
    cmd = list(old['command'])
    cmd[0] = str(BUILD / 'Build/KamidoriPort.exe')
    cmd[cmd.index('-logFile') + 1] = str(OUT / 'User-only-placeholder.log')
    if mode == 'map':
        cmd.append('--canonical-original-map837')
    commands[mode] = cmd
paths = ['Tools/Automation/Launch-Save853.py', 'Play Original Saves Development.cmd',
         'Play Original Saves Map Mode Development.cmd',
         'Tools/Artifacts/Save853/selected-integration-A.json',
         'Tools/Artifacts/Save853/BudgetA/execution.json']
paths += [path + '/execution.json' for path, _ in runs]
paths += ['Ported Game/Saves/NativeImport710/InputsA/' + p for p in
          ('SYS4REG.INI', 'SAVE/SAVE.DAT', 'SAVE/SAVE.BAK', 'SAVE/SAVE02.DAT', 'SAVE/SAVE05.DAT')]
create('adopted-user-profiles-A.json', dict(status='VERIFIED_SELECTED_PROFILES', build=BUILD.relative_to(ROOT).as_posix(),
       commands=commands, verificationRuns=runs, pins=[dict(path=p, sha256=sha(ROOT / p)) for p in paths],
       scope='Persistent835 manual branch with836 startup fix, same exact849 binary for selected Map02 and Town05. No test/driver/timed-exit arguments. Agent check-only; user owns physical input and lifetime. Shipping writers/other-slot admission remain disabled.'))
print(json.dumps(dict(status='ADOPTED_SELECTED853_PROFILES_NO_USER_PLAYER_LAUNCHED', timings=timings)))
