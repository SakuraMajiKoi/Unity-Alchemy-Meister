"""Publish milestone 536: the Unity driver's gamestart profile (TITLE New Game through the GAMESTART 0x25 cross-fade to the GAMESTART idle loop) on the 33 ms frame gate with
the frame budget ledger (user decision 2026-10-14); 0x107 operand order; regressions on one probe build; retain every failed attempt."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
reports = []
unity = {}
for n, prof in (('UnityCanonicalSessionGamestart536E', 'gamestart'), ('UnityCanonicalSessionTitle536B', 'title'), ('UnityCanonicalSessionOp536B', 'op')):
    d = a / n; i = read(d / 'identity.json'); rep = read(d / 'canonical-session533.json')
    assert i['status'] == rep['status'] == 'PASS' and i['profile'] == prof, n
    assert rep['frameMaxMs'] < rep['hardGateMs'] == 33.0, n
    unity[prof] = (i, rep); reports += [pin(d / 'identity.json'), pin(d / 'canonical-session533.json')]
assert unity['gamestart'][0]['sources'] == unity['title'][0]['sources'] == unity['op'][0]['sources'], 'one driver/runtime identity'
g = unity['gamestart'][1]
assert g['gsOpsOk'] and g['hoverOk'] and g['pressOk'] and g['target1IsTitle'] and g['target2Distinct'] and g['finalIsTarget2'] and g['alphasMatchProbe']
assert g['drawnAlphas'] == [1 + 16 * k for k in range(15)] and g['transitionPresents'] == 18 and g['transitionAlphaFinal'] == 257 and g['gatePrepared'] == 0
assert g['se1Identity'] == 17648 and g['releaseAttenuations'] == '1:0;11:0;2:0;1:0' and g['gsIdleOther'] == 0 and g['gsIdleCallbacks'] >= 4 and g['rngUnchanged']
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check'] + [str(a / n) for n in ('UnityCanonicalSessionGamestart536E', 'UnityCanonicalSessionTitle536B', 'UnityCanonicalSessionOp536B')], capture_output=True, text=True)
assert res.returncode == 0, res.stdout
ledger = a / 'UnityCanonicalSessionGamestart536E/frame-budget-ledger-check.txt'
if not ledger.exists(): ledger.write_text(res.stdout, encoding='utf-8')
reports.append(pin(ledger)); reports.append(pin(r / 'Doc/FrameBudgetLedger.json'))
# Probe: rebuilt on the 536 runtime sources; all common outputs equal to 535 (the only listed difference is the 535 directory's own later comparison file).
eq = (a / 'NativeTitle536Build/equivalence-vs-535.txt').read_text(encoding='utf-8')
assert eq.strip().splitlines() == ['NOT EQUIVALENT', '  only in reference: equivalence-vs-534.txt'], eq
reports.append(pin(a / 'NativeTitle536Build/equivalence-vs-535.txt'))
probe = read(a / 'NativeTitle536Build/run.json')['probe']['sha256']
for n in ('NativeBattle536Acceptance', 'NativeFieldKeys526With536Binary', 'NativeSelect523With536Binary', 'NativeTitleSound497With536'):
    q = read(a / n / 'identity.json'); assert q['status'] == 'PASS' and q['probeSha256'] == probe, n; reports.append(pin(a / n / 'identity.json'))
u = read(a / 'UnityQueueHost536Frame/identity.json'); assert u['status'] == 'PASS'; reports.append(pin(a / 'UnityQueueHost536Frame/identity.json'))
failures = [pin(a / n / 'canonical-session533.json') for n in ('UnityCanonicalSessionGamestart536A', 'UnityCanonicalSessionGamestart536B', 'UnityCanonicalSessionOp536')]
failures.append(pin(a / 'NativeTitle536Build/equivalence-vs-535.txt'))
ids = ['2be05eeaeb322124c8cadddf', 'fc6a19747b0c1f57aa543a9c', '3b3608b646a60a713999494c', '633402c65adcd21b7c76588e']
src = ['Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Ported Game/Assets/Scripts/Sys4Vm.cs', 'Tools/Automation/Test-UnityCanonicalSession533.ps1', 'Tools/Automation/Frame-Budget-Ledger.py',
       'Doc/FrameBudgetLedger.md', 'Doc/CanonicalGameSessionHost.md', '.github/workspace.instructions.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'UnityCanonicalSessionGamestart536Manifest.json'; assert not mp.exists()
scope = ('536: the Unity editor driver runs the canonical session from LOGO through OP, TITLE, the authored New Game selection (in-player Sys4InputSnapshot), the GAMESTART '
         'release pass to native 0x25(1,2,30)@0xAC8, the live cross-fade (alphas 1..225, 18 presents, final frame = target2) and the GAMESTART idle sleep(1)@0xC34 loop, matching '
         'probe 499/500. Frame gate 33 ms with every frame over 16.67 ms ledgered (user decision 2026-10-14). 0x107 reads operand 2 first (codex-response-6a08892b); probe '
         'outputs unchanged; 528/526/523/497 and Unity Tier 2 pass on one build.')
limitations = ['Unity editor batchmode, not a player build', 'TITLE entry pass 17.5-22.8 ms over the 16.67 ms target (FB-001, below the 33 ms gate)',
               'LOGO modal single-frame spikes (FB-002, cause not established)', 'Drawn-without-picture modal frame (3b3608b6) did not recur after gate-input instrumentation; cause open',
               'GAMESTART menu Start and later route (scenario, FIELD, battle) not yet in the Unity driver', 'Joystick 20 ms poll throttle not implemented (no joystick producer attached)']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_UNITY_GAMESTART_TRANSITION', scope=scope, reports=reports, sources=sources, probeSha256=probe, retainedFailures=failures,
    failureIds=ids, delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Unity canonical session through GAMESTART'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='probe 499/500 order, transition timing and pixels reproduced', oracle='probe artifacts (NativeSelect523With536Binary transition record)',
    managed='probe route unchanged; 528/526/523/497 PASS', unity='Unity driver gamestart/title/op PASS; Tier2 PASS', production='not integrated', acceptance='open'),
    blockers='GAMESTART Start to first battle in the Unity driver; player build; ledgered frames FB-001/FB-002; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress536:' not in s
s = s.replace(marker, 'Progress536: the Unity driver runs through New Game and the GAMESTART 0x25 cross-fade to the GAMESTART idle loop (probe 499/500 order, live alphas 1..225, final frame = target2). '
              'Frame gate 33 ms with every frame over 16.67 ms ledgered (Doc/FrameBudgetLedger.md). Evidence:Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536Manifest.json. '
              'Next:GAMESTART Start through the scenario to FIELD in the Unity driver.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published UNITYGAMESTART536;C3 open')
