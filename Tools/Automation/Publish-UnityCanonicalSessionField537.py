"""Publish milestone 537: the Unity driver's field profile reaches the first controllable FIELD wait (GAMESTART Start, white fade, the scenario message waits, AIM,
FIELD 0xC8@0x5284) below the 33 ms gate with every frame over 16.67 ms ledgered; verified composition cache, prepared scenario BGM starts, texture preload; regressions
on one probe build; retain every failed attempt."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
reports = []; unity = {}
for n, prof in (('UnityCanonicalSessionField537', 'field'), ('UnityCanonicalSessionGamestart537', 'gamestart'), ('UnityCanonicalSessionTitle537', 'title'), ('UnityCanonicalSessionOp537', 'op')):
    d = a / n; i = read(d / 'identity.json'); rep = read(d / 'canonical-session533.json')
    assert i['status'] == rep['status'] == 'PASS' and i['profile'] == prof, n
    unity[prof] = (i, rep); reports += [pin(d / 'identity.json'), pin(d / 'canonical-session533.json')]
assert len({json.dumps(u[0]['sources'], sort_keys=True) for u in unity.values()}) == 1, 'one driver/runtime identity'
f = unity['field'][1]
assert f['gatedFrameMaxMs'] < 33.0 and f['msgWaits'] == f['msgClicks'] == f['expectedMsgWaits'] == 164 and f['fieldDepth'] == 1 and f['fieldIdleOther'] == 0
assert f['startHoverOk'] and f['startPressOk'] and f['startReleaseOk'] and f['fadeComplete'] and f['aimReleasePass'] > f['aimPressPass'] >= 0
assert f['preparedStreams'] == 12 and f['rebuiltStreams'] == 0 and f['preloadedTextures'] > 0
v = read(a / 'UnityCanonicalSessionField537Verify/canonical-session533.json')
assert v['verifyCompositionCache'] and v['compositionHits'] == v['compositionVerified'] > 1000000 and v['failure'].startswith('active frame max'), 'verify run: every hit identical; only the timing gate fails in verify mode'
reports.append(pin(a / 'UnityCanonicalSessionField537Verify/canonical-session533.json'))
runs = [str(a / n) for n in ('UnityCanonicalSessionField537', 'UnityCanonicalSessionGamestart537', 'UnityCanonicalSessionTitle537', 'UnityCanonicalSessionOp537')]
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check'] + runs, capture_output=True, text=True); assert res.returncode == 0, res.stdout
ledger = a / 'UnityCanonicalSessionField537/frame-budget-ledger-check.txt'
if not ledger.exists(): ledger.write_text(res.stdout, encoding='utf-8')
reports += [pin(ledger), pin(r / 'Doc/FrameBudgetLedger.json')]
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Compare-RouteRun.py'), str(a / 'NativeTitle536Build'), str(a / 'NativeTitle537Build')], capture_output=True, text=True)
assert res.returncode == 0, res.stdout
eq = a / 'NativeTitle537Build/equivalence-vs-536.txt'
if not eq.exists(): eq.write_text(res.stdout, encoding='utf-8')
reports.append(pin(eq))
probe = read(a / 'NativeTitle537Build/run.json')['probe']['sha256']
for n in ('NativeBattle537Acceptance', 'NativeFieldKeys526With537Binary', 'NativeSelect523With537Binary', 'NativeTitleSound497With537'):
    q = read(a / n / 'identity.json'); assert q['status'] == 'PASS' and q['probeSha256'] == probe, n; reports.append(pin(a / n / 'identity.json'))
u = read(a / 'UnityQueueHost537Frame/identity.json'); assert u['status'] == 'PASS'; reports.append(pin(a / 'UnityQueueHost537Frame/identity.json'))
reports.append(pin(a / 'TargetRaster537Build/identity.json'))
ids = read(a / 'UnityCanonicalSessionField537L/registered-failures.json')
failures = [pin(a / ('UnityCanonicalSessionField537' + k) / 'canonical-session533.json') for k in 'ABCDEFGHIJK']
fids = ['de8170f4554db394e7bcd209', '3f1f471df3b674d24307cbce', 'cbb1eea570e5286172418978'] + list(ids.values())
src = ['Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Ported Game/Assets/Scripts/Sys4PreparedRecordMatrixHost.cs', 'Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs',
       'Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs', 'Ported Game/Assets/Scripts/Sys4CanonicalSession.cs', 'Tools/Native/TargetRaster/sys4_target_raster.cpp',
       'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll', 'Tools/Automation/Test-UnityCanonicalSession533.ps1', 'Tools/Automation/Frame-Budget-Ledger.py',
       'Tools/Automation/Compare-RouteRun.py', 'Doc/FrameBudgetLedger.md', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'UnityCanonicalSessionField537Manifest.json'; assert not mp.exists()
scope = ('537: the Unity editor driver runs the canonical session from LOGO through New Game, GAMESTART Start, the authored 0x24(1,80) white fade, the opening scenario '
         '(164 message waits equal to the probe sites, owned clicks), the AIM objective panel and ENTERMAP to the first controllable FIELD wait 0xC8@0x5284, below the 33 ms '
         'gate with every frame over 16.67 ms ledgered (scenario load as loading boundary). Verified record-composition cache (1,078,641 hits identical), prepared first starts '
         'of the SC0000 BGMs, managed-pool texture preload at build and scenario loads; probe outputs unchanged; 528/526/523/497 and Unity Tier 2 pass on one build.')
limitations = ['Unity editor batchmode, not a player build', 'Scenario-load boundary 1.5 s inside its pass (FB-004, loading boundary, not hard-gated)',
               'ENTERMAP pass 30.6-30.7 ms (FB-006)', 'TITLE entry 17-21 ms (FB-001)', 'LOGO spikes (FB-002)', 'Audio-refill and texture re-upload frames (FB-007)',
               'FIELD tutorial move, battle and later route not yet in the Unity driver']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_UNITY_FIRST_FIELD', scope=scope, reports=reports, sources=sources, probeSha256=probe, retainedFailures=failures,
    failureIds=fids, delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Unity canonical session to first FIELD wait'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='probe 523 message-wait sites, AIM latch and FIELD wait reproduced', oracle='probe artifact native-gamestart523-select.json; composition cache verified against recomputation',
    managed='probe route unchanged vs 536; 528/526/523/497 PASS', unity='Unity driver field/gamestart/title/op PASS; Tier2 PASS', production='not integrated', acceptance='open'),
    blockers='FIELD move to the first battle in the Unity driver; player build; ledgered frames FB-001/2/4/6/7; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress537:' not in s
s = s.replace(marker, 'Progress537: the Unity driver reaches the first controllable FIELD wait (GAMESTART Start, white fade, 164 scenario message waits equal to the probe, AIM, ENTERMAP) '
              'below the 33 ms gate; verified composition cache, prepared scenario BGM starts and texture preload removed the 85-95 ms BGM and 23-45 ms composition frames. '
              'Evidence:Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537Manifest.json. Next:the FIELD tutorial move through the first battle in the Unity driver.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published UNITYFIELD537;C3 open')
