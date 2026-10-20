"""Publish milestone 541: battle movie sources prepared ahead of BTL entry (bounded queue + speculative start from the CALCDMG-written globals); BTL entry wait
15.3 s -> 2 ms with every first-battle source prepared ahead; route, battle stop, movie EOFs and FIELD return unchanged; 33 ms gate with every pass over 16.67 ms
ledgered. Test selection per Doc/DevelopmentTestWorkflow.md section 8 (only the Unity battle profile reaches Sys4CanonicalMovieStack)."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
d = a / 'UnityCanonicalSessionBattle541A'; i, rep = read(d / 'identity.json'), read(d / 'canonical-session533.json')
assert i['status'] == rep['status'] == 'PASS' and rep['gatedFrameMaxMs'] < 33.0
assert rep['preparedAhead'] == rep['battleMovieSources'] == 8 and rep['battleMovieMs'] < 100 and rep['speculativeSets'] >= 1
assert rep['battleAt'] == rep['expectedBattleAt'] and rep['movieRuns'] == rep['movieEofs'] == 11 and rep['fieldReturnPass'] > rep['battlePass'] > 0 and rep['rewardDismissals'] >= 1
assert rep['bunkiRows'][1:] == rep['expectedBunkiRows'] and [l['name'] for l in rep['scenarioLoads']] == rep['expectedLoads'] and rep['msgWaits'] == rep['expectedMsgWaits'] == 261
st = read(r / 'Tools/Artifacts/Workflow/Stages541A/stages.json'); assert [s['exit'] for s in st] == [0]
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check', str(d)], capture_output=True, text=True); assert res.returncode == 0, res.stdout[-1500:]
led = d / 'frame-budget-ledger-check.txt'
if not led.exists(): led.write_text(res.stdout, encoding='utf-8')
reports = [pin(d / 'identity.json'), pin(d / 'canonical-session533.json'), pin(led), pin(r / 'Doc/FrameBudgetLedger.json'),
           pin(r / 'Tools/Artifacts/Workflow/Stages541A/stages.json'), pin(r / 'Tools/Artifacts/Workflow/Plans/541-dev.json')]
src = ['Ported Game/Assets/Scripts/Sys4CanonicalMovieStack.cs', 'Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs', 'Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs',
       'Doc/CanonicalGameSessionHost.md', 'Doc/FrameBudgetLedger.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'BattleMoviePreparation541Manifest.json'; assert not mp.exists()
scope = ('541: the canonical session prepares the battle movie sources ahead of BTL entry: a bounded queue (3 sources in flight) started speculatively from the '
         'globals CALCDMG writes for the forecast (host poll on FIELD passes; reads only). BTL entry adopts the prepared sources: entry wait 15.3 s -> 2 ms, 8/8 '
         'sources prepared ahead; route decisions, battle stop, 11 movie EOFs, REWARD and FIELD return unchanged; displayed frames below 33 ms (longest 28.4 ms, ENTERMAP).')
limitations = ['One Unity battle-profile run (Unity editor batchmode, not a player build)', 'Unused speculative pools are kept until session retirement',
               'The host poll is a driver duty today; production integration must call it from the GameSession host', 'ENTERMAP (FB-006) 24.5-28.4 ms after 540; margin to 33 ms still thin']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_BATTLE_MOVIES_PREPARED_AHEAD', scope=scope, reports=reports, sources=sources, retainedFailures=[], failureIds=[],
    delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); ident = 'Battle movies prepared ahead of BTL entry'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=pin(mp)['sha256'].lower(), scope=scope, stages=dict(
    native='BTL entry semantics unchanged (host cache only)', oracle='probe route unaffected (does not use Sys4CanonicalMovieStack)', managed='n/a',
    unity='UnityCanonicalSessionBattle541A PASS', production='not integrated', acceptance='open'), blockers='Production host call site; per-source retirement; user comparison.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress541:' not in s
s = s.replace(marker, 'Progress541: battle movie sources are prepared ahead of the battle (bounded queue, speculative start from the forecast globals); the 15 s battle-entry stall '
              'is gone (2 ms, 8/8 prepared ahead), route and battle unchanged. Evidence:Tools/Artifacts/CombatC3Animated/BattleMoviePreparation541Manifest.json. '
              'Next:FB-012 measurement split (runMs vs reply queries) and ENTERMAP margin, then HP-bar intermediate frames and a same-participant exchange comparison.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published BATTLEMOVIES541;C3 open')
