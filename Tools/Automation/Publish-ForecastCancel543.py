"""Publish milestone 543: forecast cancel on the canonical session (C3 gate 5 'forecast cancel'): the probe 528 route to the first SELACT forecast, then SELACT's
authored right-button cancel returns to the controllable FIELD selection wait without BTL; plus setup-time retention of literal sound-effect bytes (FB-013/014).
Retains every failed attempt."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
d = a / 'UnityCanonicalSessionBattleCancel543D'; i, rep = read(d / 'identity.json'), read(d / 'canonical-session533.json')
assert i['status'] == rep['status'] == 'PASS' and i['profile'] == 'battlecancel' and rep['gatedFrameMaxMs'] < 33.0
assert rep['cancelReturnPass'] > 0 and rep['cancelSe'] and rep['battlePass'] < 0 and not rep['engageDone'] and rep['routeIdleOther'] == 0
assert rep['preparedSe'] > 0 and rep['pcmRetainedHits'] > 7
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check', str(d)], capture_output=True, text=True); assert res.returncode == 0, res.stdout[-1500:]
led = d / 'frame-budget-ledger-check.txt'
if not led.exists(): led.write_text(res.stdout, encoding='utf-8')
c = a / 'UnityCanonicalSessionBattleCancel543C'; assert read(c / 'canonical-session533.json')['status'] == 'PASS'
reports = [pin(d / 'identity.json'), pin(d / 'canonical-session533.json'), pin(led), pin(c / 'canonical-session533.json'), pin(r / 'Doc/FrameBudgetLedger.json'),
           pin(r / 'Tools/Artifacts/Workflow/Plans/543-dev.json'), pin(r / 'Tools/Artifacts/Workflow/Stages543D/stages.json')]
failures = [pin(a / ('UnityCanonicalSessionBattleCancel543' + k) / 'failure-event.json') for k in 'AB']
fids = ['a4bbf1cc55d195c686506727', '0289c644c8535462a5252c3b']
src = ['Ported Game/Assets/Editor/CanonicalFieldBattleRoute.cs', 'Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Ported Game/Assets/Scripts/Sys4NativePcmSoundOwners.cs',
       'Tools/Automation/Test-UnityCanonicalSession533.ps1', 'Doc/CanonicalGameSessionHost.md', 'Doc/FrameBudgetLedger.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'ForecastCancel543Manifest.json'; assert not mp.exists()
scope = ('543: Unity battlecancel profile: the probe 528 route (message waits, scenario loads, completed turns equal to the probe prefix) to the first SELACT forecast; '
         'SELACT reads 0x108 bit 2 press/release and takes its authored cancel path (G428A bit0 clear, G60CAE[actor]==1; SE 13380); no engage, no BTL; the FIELD '
         'selection wait 0xC8@0x5284 returns and holds 64 passes; displayed frames below 33 ms. Literal sound-effect bytes are read at setup (53 SEs, 52 in-frame hits).')
limitations = ['Unity editor batchmode, not a player build', 'Cancel exercised once, at the first (tutorial) forecast; re-engaging after a cancel is not driven',
               'Native reference for the cancel has no video; correctness is the authored SELACT/FIELD path plus route equality with the probe prefix',
               'The battle profile was not rerun after the SE retention (same bytes; the battlecancel run covers TITLE..FIELD SE starts)']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_FORECAST_CANCEL', scope=scope, reports=reports, sources=sources, retainedFailures=failures, failureIds=fids,
    delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); ident = 'Forecast cancel on the canonical session'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=pin(mp)['sha256'].lower(), scope=scope, stages=dict(
    native='authored SELACT cancel path (label_49B) and FIELD selection wait', oracle='probe 528 route prefix (NativeBattle537Acceptance)', managed='n/a',
    unity='UnityCanonicalSessionBattleCancel543D PASS', production='not integrated', acceptance='open'), blockers='Re-engage after cancel; animation-off route; user comparison.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress543:' not in s
s = s.replace(marker, 'Progress543: forecast cancel works on the canonical session: at the first SELACT forecast the authored right-button cancel plays its SE and returns '
              'to the controllable FIELD selection wait without a battle (route prefix equal to the probe); sound-effect bytes are prepared at setup. '
              'Evidence:Tools/Artifacts/CombatC3Animated/ForecastCancel543Manifest.json. Next:animation-off route (configuration-dependent battle path), FB-012 '
              'measurement split, ENTERMAP margin.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published FORECASTCANCEL543;C3 open')
