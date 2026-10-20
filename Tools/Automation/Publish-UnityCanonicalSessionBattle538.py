"""Publish milestone 538: the Unity driver's battle profile runs the probe 528 route from the first controllable FIELD wait through the first battle and REWARD to the
FIELD selection wait after it, with every route decision equal to the probe's recorded run; displayed frames below the 33 ms gate with every pass over 16.67 ms ledgered;
managed instruction tap, BTL managed observation, sprite batching (probe route equivalent incl. presented-frame hashes), battle BGM preparation; regressions on one build;
retain every failed attempt."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
reports = []; unity = {}
for n, prof in (('UnityCanonicalSessionBattle538D', 'battle'), ('UnityCanonicalSessionField538', 'field'), ('UnityCanonicalSessionGamestart538', 'gamestart'),
                ('UnityCanonicalSessionTitle538', 'title'), ('UnityCanonicalSessionOp538', 'op')):
    d = a / n; i = read(d / 'identity.json'); rep = read(d / 'canonical-session533.json')
    assert i['status'] == rep['status'] == 'PASS' and i['profile'] == prof, n
    unity[prof] = (i, rep); reports += [pin(d / 'identity.json'), pin(d / 'canonical-session533.json')]
assert len({json.dumps(u[0]['sources'], sort_keys=True) for u in unity.values()}) == 1, 'one driver/runtime identity'
b = unity['battle'][1]
assert b['gatedFrameMaxMs'] < 33.0 and b['msgWaits'] == b['msgClicks'] == b['expectedMsgWaits'] == 261
assert b['battleAt'] == b['expectedBattleAt'] and b['battleStop'] == b['expectedBattleStop'] and b['engageDone'] and b['fieldReturnPass'] > b['battlePass'] > 0
assert b['bunkiRows'][1:] == b['expectedBunkiRows'] and [l['name'] for l in b['scenarioLoads']] == b['expectedLoads'] and b['routeIdleOther'] == 0
assert b['battleMovieSources'] == 8 and b['movieRuns'] == b['movieEofs'] and b['rewardDismissals'] >= 1 and 'BGM032.OGG:adopted' in b['streamOutcomes']
assert b['spriteBatches'] < b['spritePackets']
runs = [str(a / n) for n in ('UnityCanonicalSessionBattle538D', 'UnityCanonicalSessionField538', 'UnityCanonicalSessionGamestart538', 'UnityCanonicalSessionTitle538', 'UnityCanonicalSessionOp538')]
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check'] + runs, capture_output=True, text=True); assert res.returncode == 0, res.stdout[-2000:]
ledger = a / 'UnityCanonicalSessionBattle538D/frame-budget-ledger-check.txt'
if not ledger.exists(): ledger.write_text(res.stdout, encoding='utf-8')
reports += [pin(ledger), pin(r / 'Doc/FrameBudgetLedger.json')]
for ref, cand, name in (('NativeTitle537Build', 'NativeTitle538Build', 'equivalence-vs-537.txt'), ('NativeBattle537Acceptance/repeat-0', 'NativeBattle538Batch', 'equivalence-vs-537.txt')):
    res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Compare-RouteRun.py'), str(a / ref), str(a / cand)], capture_output=True, text=True)
    assert res.returncode == 0 and 'EQUIVALENT' in res.stdout, (cand, res.stdout[-800:])
    eq = a / cand / name
    if not eq.exists(): eq.write_text(res.stdout, encoding='utf-8')
    reports.append(pin(eq))
probe = read(a / 'NativeTitle538Build/run.json')['probe']['sha256']
assert read(a / 'NativeBattle538Batch/run.json')['probe']['sha256'] == probe, 'batching identity run on the same probe binary'
for n in ('NativeBattle538Acceptance', 'NativeFieldKeys526With538Binary', 'NativeSelect523With538Binary', 'NativeTitleSound497With538'):
    q = read(a / n / 'identity.json'); assert q['status'] == 'PASS' and q['probeSha256'] == probe, n; reports.append(pin(a / n / 'identity.json'))
u = read(a / 'UnityQueueHost538Frame/identity.json'); assert u['status'] == 'PASS'; reports.append(pin(a / 'UnityQueueHost538Frame/identity.json'))
failures = [pin(a / ('UnityCanonicalSessionBattle538' + k) / 'canonical-session533.json') for k in 'ABC']
fids = ['52a2c9c52bee1d4a11903fe2', '9ccb2ffb2078bddc71c9ca39', 'd2648af634bfa4aa5800fdcd']
src = ['Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Ported Game/Assets/Editor/CanonicalFieldBattleRoute.cs', 'Ported Game/Assets/Editor/CanonicalRouteDrivers.cs',
       'Ported Game/Assets/Scripts/Sys4Vm.cs', 'Ported Game/Assets/Scripts/Sys4CanonicalMovieStack.cs', 'Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs',
       'Tools/Automation/Test-UnityCanonicalSession533.ps1', 'Tools/Automation/Frame-Budget-Ledger.py', 'Doc/FrameBudgetLedger.md', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'UnityCanonicalSessionBattle538Manifest.json'; assert not mp.exists()
scope = ('538: the Unity editor driver runs the canonical session from LOGO to the first controllable FIELD wait and on through the probe 528 route: tutorial move, '
         'BUNKI choices, SELBOMB menus, keyboard approach and three keyboard turns, MES, SELACT Engage, the first battle (8 movie sources prepared at BTL entry, 11 movie runs '
         'to EOF), REWARD and the FIELD selection wait after it; 261 message waits, scenario loads, BUNKI rounds, turn targets and the first BTL stop equal the probe run. '
         'Displayed frames below the 33 ms gate (longest 25.3 ms) with every pass over 16.67 ms ledgered; managed instruction tap (native integer kernel kept), sprite '
         'batching (probe route equivalent incl. presented-frame hashes), battle BGM prepared from G4FDC4; 528/526/523/497, Unity Tier 2 and the op/title/gamestart/field '
         'profiles pass on one build.')
limitations = ['Unity editor batchmode, not a player build', 'BTL entry movie preparation 15.3 s inside its pass (FB-008, loading boundary)',
               'Scenario-load boundaries 76 ms-1.47 s (FB-004)', 'FIELD multi-present passes 23-46 ms per pass (FB-009; displayed frames 6.6-12.9 ms)',
               'Scenario text-reveal frames 16.4-21.6 ms (FB-010)', 'ENTERMAP 25.3 ms (FB-006)',
               'Route inputs are the probe route test inputs; the 400-instruction release fallbacks count managed instructions in Unity',
               '538 Unity runs use release code optimization; the 537 baselines did not', 'Battle visuals are not compared against native video here (C3 gate 5)']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_UNITY_FIRST_BATTLE_TO_FIELD_RETURN', scope=scope, reports=reports, sources=sources, probeSha256=probe, retainedFailures=failures,
    failureIds=fids, delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Unity canonical session through the first battle'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='probe 528 route decisions, battle entry stop and FIELD return reproduced', oracle='probe artifacts NativeBattle537Acceptance field-turns527.json and native-gamestart523-select.json',
    managed='probe routes equivalent vs 537 with sprite batching; 528/526/523/497 PASS', unity='Unity driver battle/field/gamestart/title/op PASS; Tier2 PASS', production='not integrated', acceptance='open'),
    blockers='Player build; battle visual/timing phases vs native video (gate 5); persistence (gate 4); ledgered FB-001/2/4/6/8/9/10/11; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress538:' not in s
s = s.replace(marker, 'Progress538: the Unity driver plays the probe 528 route from the first FIELD wait through the first battle and REWARD to the FIELD return, every route decision '
              'equal to the probe; displayed frames below the 33 ms gate (longest 25.3 ms) after sprite batching, the managed instruction tap and battle BGM preparation. '
              'Evidence:Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538Manifest.json. Next:battle presentation phases (gate 5) in the Unity driver against the native video, '
              'and BTL entry movie preparation ahead of the battle (FB-008).\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published UNITYBATTLE538;C3 open')
