"""Publish milestone 544: combat animations off (C3 gate 5 'animation-off route') on the canonical session, set through the game's own TITLE -> CONFIG ->
CONFIG1 item 11 option; the probe 528 route then runs BTL's compact branch to REWARD and the controllable FIELD return. Timing compared with the
animations-off reference video (5 of 6 durations overlap; first hit -> counter remains an open difference). Retains every failed attempt."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
c = a / 'UnityCanonicalSessionConfig544C'; ci, cr = read(c / 'identity.json'), read(c / 'canonical-session533.json')
assert ci['status'] == cr['status'] == 'PASS' and cr['profile'] == 'config' and cr['preferenceBefore'] == 0 and cr['preferenceAfter'] == 1 and cr['configCurrentData'] == 1
d = a / 'UnityCanonicalSessionBattleOff544E'; i, rep = read(d / 'identity.json'), read(d / 'canonical-session533.json')
assert i['status'] == rep['status'] == 'PASS' and i['profile'] == 'battleoff' and rep['gatedFrameMaxMs'] < 33.0
assert rep['battlePreference'] == 1 and rep['movieRuns'] == rep['battleMovieRunsBefore'] and rep['rewardDismissals'] >= 1 and rep['fieldReturnPass'] > rep['battlePass'] and rep['routeIdleOther'] == 0
# The current sources are the ones 544E ran (the 544F host-tick experiment was removed byte-exactly).
for s in i['sources']: assert pin(r / s['path'])['sha256'] == s['sha256'], s['path']
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check', str(d)], capture_output=True, text=True); assert res.returncode == 0, res.stdout[-1500:]
led = d / 'frame-budget-ledger-check.txt'
if not led.exists(): led.write_text(res.stdout, encoding='utf-8')
cmp = read(a / 'BattleOffTimeline544E/battle-off-timeline-comparison.json'); crop = read(a / 'ReferenceCrop544/reference-crop.json')
assert crop['status'] == 'SAME_CROP' and not cmp['nativeVisualParity']
overlap = [x['id'] for x in cmp['durations'] if x['status'] == 'OVERLAP']; different = [x['id'] for x in cmp['durations'] if x['status'] != 'OVERLAP']
assert len(overlap) == 5 and different == ['hit1->counter'], (overlap, different)
reports = [pin(c / 'identity.json'), pin(c / 'canonical-session533.json'), pin(d / 'identity.json'), pin(d / 'canonical-session533.json'), pin(d / 'presentation-timeline.json'), pin(led),
           pin(a / 'NativeBattleOffDense544/native-dense.json'), pin(a / 'ReferenceCrop544/reference-crop.json'), pin(a / 'BattleOffTimeline544E/battle-off-timeline-comparison.json'),
           pin(a / 'BattleOffTimeline544D/port-sheet-00.png'), pin(r / 'Tools/Artifacts/Workflow/Plans/544-dev.json')]
failures = [pin(a / ('UnityCanonicalSession' + k) / 'failure-event.json') for k in ('Config544A', 'Config544B', 'BattleOff544D')]
fids = ['7c33f9a234e7dd85385c693e', '52474375aa5e4186df1f86f3', '7174f56e8d99554c2be6aa76']
invalidated = [pin(a / 'UnityCanonicalSessionBattleOff544F/canonical-session533.json'), pin(a / 'BattleOffTimeline544F/battle-off-timeline-comparison.json')]
src = ['Ported Game/Assets/Editor/CanonicalTitleConfigRoute.cs', 'Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Ported Game/Assets/Scripts/Sys4CanonicalScriptClosure.cs',
       'Ported Game/Assets/Scripts/Sys4CanonicalColdResources.cs', 'Ported Game/Assets/Scripts/Sys4CanonicalSession.cs', 'Tools/Automation/Test-UnityCanonicalSession533.ps1',
       'Tools/Automation/Extract-C3BattleNativeDense.py', 'Tools/Automation/Check-C3ReferenceCrop.py', 'Tools/Automation/Compare-C3BattleOffTimeline.py', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'BattleOff544Manifest.json'; assert not mp.exists()
scope = ('544: combat animations off through the authored option: TITLE item3 -> CONFIG.BIN -> CONFIG1 item 11 sets G321D bit0 (0x135@0x17D4) and stores it '
         '(0x1A2@0x17E8); right-button exit returns to TITLE. The probe 528 route then enters BTL with the bit set; BTL@0x3054 takes the compact branch (no battle '
         'movie runs), REWARD is dismissed and the FIELD selection wait 0xC8@0x5284 holds 64 passes; displayed frames below 33 ms, all over 16.67 ms ledgered. '
         'Against the animations-off reference at actual PTS, 5 of 6 compact-presentation durations overlap; first hit -> counter is at least 4 ms longer in the port.')
limitations = ['Unity editor batchmode, not a player build; the editor driver presents at about 30 Hz (median gap 32-34 ms), half the native 60 Hz',
               'Open difference: first hit -> counter (port 0.637-0.702 s, native 0.567-0.633 s); host-cadence hypothesis not established; 16 ms host-tick experiment (544F) falsified as a tool',
               'Damage numbers differ from the recording by design (recording RNG/difficulty); only timing and sequence compared',
               'Event detection uses analysis-band rules (compact card masks); visual likeness and audio need the user native-versus-port comparison',
               'Config persistence across sessions (native current-data file) is not implemented (PP3B); the preference lives in the session current-data map',
               'BTL entry still prepares the 8 battle movie sources (host work native does not do with animations off); no stall observed (prepared ahead)',
               'Only CONFIG1 item 11 and the right-button exit are driven; other CONFIG tabs/items are unprepared and fail closed']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_ANIMATION_OFF_ROUTE', scope=scope, reports=reports, sources=sources, retainedFailures=failures, failureIds=fids,
    invalidatedExperiments=invalidated, comparison=dict(overlap=overlap, different=different), delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); ident = 'Animation-off route on the canonical session'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=pin(mp)['sha256'].lower(), scope=scope, stages=dict(
    native='authored CONFIG1 item 11 setter/store; BTL@0x3054 compact branch; animations-off reference video at actual PTS (NativeBattleOffDense544)',
    oracle='probe 528 route decisions (NativeBattle537Acceptance); labelled compact-presentation events', managed='n/a',
    unity='UnityCanonicalSessionConfig544C PASS; UnityCanonicalSessionBattleOff544E PASS', production='not integrated', acceptance='open (user comparison required)'),
    blockers='First hit -> counter timing difference; 30 Hz editor host cadence; user native-versus-port comparison.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress544:' not in s
s = s.replace(marker, 'Progress544: combat animations off work on the canonical session through the game\'s own option (TITLE -> Config -> CONFIG1 item 11 sets '
              'G321D bit0); the first battle then runs BTL\'s compact VS-card branch to REWARD and the controllable FIELD return, frames below 33 ms. Against the '
              'animations-off video, 5 of 6 durations overlap; first hit -> counter is at least 4 ms longer (open; editor driver presents at ~30 Hz). '
              'Evidence:Tools/Artifacts/CombatC3Animated/BattleOff544Manifest.json. Next:resolve the first hit -> counter difference (host cadence), FB-012 '
              'measurement split, ENTERMAP margin.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published BATTLEOFF544;C3 open')
