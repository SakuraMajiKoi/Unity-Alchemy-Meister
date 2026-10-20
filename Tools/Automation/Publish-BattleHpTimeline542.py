"""Publish milestone 542: C3 gate-5 timing comparison completed for the whole first battle presentation: every phase duration from Crossed Swords through
the defeat fade, and the HP-bar intermediate animation of each exchange (step count, strike-to-first-step delay, span), overlap the native actual-PTS intervals.
Visual likeness remains the user's comparison."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
d = a / 'UnityBattleCapture542A'; i, rep = read(d / 'identity.json'), read(d / 'canonical-session533.json')
assert i['status'] == rep['status'] == 'PASS' and i['presentationProbe'] and rep['gatedFrameMaxMs'] < 33.0 and rep['preparedAhead'] == 8
cmp = read(a / 'BattleTimeline542A/battle-timeline-comparison.json')
assert all(x['status'] == 'OVERLAP' for x in cmp['durations']), [(x['id'], x['status']) for x in cmp['durations']]
assert len(cmp['hpDrain']) == 3 and all(h['status'] == 'OVERLAP' for h in cmp['hpDrain']) and cmp['status'] == 'REVIEW_REQUIRED' and not cmp['nativeVisualParity']
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check', str(d)], capture_output=True, text=True); assert res.returncode == 0, res.stdout[-1500:]
led = d / 'frame-budget-ledger-check.txt'
if not led.exists(): led.write_text(res.stdout, encoding='utf-8')
n = a / 'NativeBattleDense542'
reports = [pin(n / 'native-dense.json'), pin(a / 'NativeBattleDense539/native-phases.json'), pin(d / 'identity.json'), pin(d / 'canonical-session533.json'),
           pin(d / 'presentation-timeline.json'), pin(a / 'BattleTimeline542A/battle-timeline-comparison.json'), pin(led)]
src = ['Tools/Automation/Extract-C3BattleNativeDense.py', 'Tools/Automation/Compare-C3BattleTimeline.py', 'Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'BattleHpTimeline542Manifest.json'; assert not mp.exists()
scope = ('542: native-versus-port timing of the whole first battle presentation from actual presented frames: swords, dim, status delay, intro wait, entrances, '
         'first/counter/second exchange durations and the HP-bar intermediate animation of each exchange (6/1/6 steps; strike-to-first-step delay and drain span) '
         'all overlap the native actual-PTS intervals at both recordings\' frame resolution; same-build Unity battle capture PASS (26.6 ms).')
limitations = ['Timing and structure only: visual likeness, audio and pixel content need the user native-versus-port comparison',
               'Event detection uses band-difference rules on analysis masks; native events labelled once by inspection', 'Animation-off and forecast-cancel routes not compared',
               'FB-012 frame gaps at exchange starts widen the port intervals', 'Unity editor batchmode, not a player build']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_GATE5_TIMING_FIRST_BATTLE', scope=scope, reports=reports, sources=sources, retainedFailures=[], failureIds=[],
    delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); ident = 'First battle presentation and HP-bar timing against native video'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=pin(mp)['sha256'].lower(), scope=scope, stages=dict(
    native='reference video, every decoded frame at actual PTS (NativeBattleDense542)', oracle='labelled native event intervals (native-phases.json)', managed='n/a',
    unity='UnityBattleCapture542A PASS', production='not integrated', acceptance='open (user comparison required)'),
    blockers='Animation-off and forecast-cancel routes; FB-012; user native-versus-port comparison.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress542:' not in s
s = s.replace(marker, 'Progress542: gate-5 timing of the whole first battle matches the native video: every phase from Crossed Swords to the defeat fade and each '
              'HP-bar drain (6/1/6 steps, delay, span) overlap native actual-PTS intervals. Evidence:Tools/Artifacts/CombatC3Animated/BattleHpTimeline542Manifest.json. '
              'Next:animation-off and forecast-cancel routes, FB-012 measurement split, ENTERMAP margin.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published BATTLEHP542;C3 open')
