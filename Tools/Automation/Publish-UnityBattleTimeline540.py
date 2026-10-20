"""Publish milestones 539/540: battle presentation timing against the native video (C3 gate 5: intro phases and first exchange overlap native actual-PTS
intervals), the exchange stall fixes (timed-branch host pacing in the driver, timed-branch Sleep(0) as a native host-pass boundary in Sys4Vm), PCM prepared-byte
retention, and the ENTERMAP sprite transform speedup that restored the 33 ms gate. Retains every failed attempt."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
reports = []
# Gate-5 evidence: native dense extraction + labels, port capture run, comparison.
dense = a / 'NativeBattleDense539'; reports += [pin(dense / 'native-dense.json'), pin(dense / 'native-phases.json')]
cap = a / 'UnityBattleCapture539F'; ci, cr = read(cap / 'identity.json'), read(cap / 'canonical-session533.json')
assert ci['status'] == cr['status'] == 'PASS' and ci['presentationProbe'] and cr['battleCapture'] and cr['captureEnd'].startswith('left BTL:REWARD')
reports += [pin(cap / 'identity.json'), pin(cap / 'canonical-session533.json'), pin(cap / 'presentation-timeline.json')]
cmp = read(a / 'BattleTimeline539F/battle-timeline-comparison.json'); reports.append(pin(a / 'BattleTimeline539F/battle-timeline-comparison.json'))
rows = {d['id']: d for d in cmp['durations']}
for k in ('swords', 'dim', 'status-delay', 'intro-wait', 'entrance', 'first-exchange'): assert rows[k]['status'] == 'OVERLAP', k
assert cmp['status'] == 'REVIEW_REQUIRED' and not cmp['nativeVisualParity']
timing = [m for m in read(cap / 'presentation-timeline.json')['movieTiming'] if m.startswith('movie_timing') and ':delay' in m and int(m.split('start_clock')[1].split(':')[0]) > 0]
late = [int(m.split('submitted_clock')[1].split(':')[0]) - int(m.split('start_clock')[1].split(':')[0]) - int(m.split(':delay')[1].split(':')[0]) for m in timing]
assert len(timing) == 9 and max(late) < 100, late  # delayed movies submitted within one manager pass interval of their onset
# 540 acceptance (Run-TestStages.py): probe build, battle528 x2 + equivalence vs 539, Unity battle timing.
st = read(r / 'Tools/Artifacts/Workflow/Stages540/stages.json'); assert [s['exit'] for s in st] == [0, 0, 0, 0]
reports += [pin(r / 'Tools/Artifacts/Workflow/Stages540/stages.json'), pin(r / 'Tools/Artifacts/Workflow/Plans/540-acceptance.json')]
ub = a / 'UnityCanonicalSessionBattle540'; ui, ur = read(ub / 'identity.json'), read(ub / 'canonical-session533.json')
assert ui['status'] == ur['status'] == 'PASS' and ur['gatedFrameMaxMs'] < 33.0 and ur['battleAt'] == ur['expectedBattleAt'] and ur['movieEofs'] == ur['movieRuns'] == 11
reports += [pin(ub / 'identity.json'), pin(ub / 'canonical-session533.json')]
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Frame-Budget-Ledger.py'), 'check', str(ub)], capture_output=True, text=True); assert res.returncode == 0, res.stdout[-1500:]
led = ub / 'frame-budget-ledger-check.txt'
if not led.exists(): led.write_text(res.stdout, encoding='utf-8')
reports += [pin(led), pin(r / 'Doc/FrameBudgetLedger.json')]
for n in ('NativeBattle540Acceptance',):
    q = read(a / n / 'identity.json'); assert q['status'] == 'PASS'; reports.append(pin(a / n / 'identity.json'))
q = read(a / 'NativeSpriteTransform540/managed-0/native-sprite-transform-tests.json'); assert q['status'] == 'PASS' and q['cases'] == 4096 and q['allocationBytes'] == 0
reports.append(pin(a / 'NativeSpriteTransform540/managed-0/native-sprite-transform-tests.json'))
# 539 chain on the 539 build (stages not reached by the 540 transform change keep their 539 evidence).
for n in ('NativeBattle539Acceptance', 'NativeFieldKeys526With539Binary', 'NativeSelect523With539Binary', 'NativeTitleSound497With539', 'UnityQueueHost539Frame',
          'UnityCanonicalSessionOp539', 'UnityCanonicalSessionTitle539', 'UnityCanonicalSessionGamestart539', 'UnityCanonicalSessionField539'):
    q = read(a / n / 'identity.json'); assert q['status'] == 'PASS', n; reports.append(pin(a / n / 'identity.json'))
failures = [pin(a / ('UnityBattleCapture539' + k) / 'failure-event.json') for k in 'AB'] + [pin(a / 'NativeTitle539Build/failure-event.json'), pin(a / 'UnityCanonicalSessionBattle539/failure-event.json')]
fids = ['76e89c4aa2fc3dadd6ef6147', '35b1330f223917cae291cd56', '04b83d134711c81953ee9e17', '64f0795d55704d11855384ca']
src = ['Ported Game/Assets/Scripts/Sys4Vm.cs', 'Ported Game/Assets/Scripts/Sys4NativePcmSoundOwners.cs', 'Ported Game/Assets/Scripts/Sys4NativePcmBgmBackend.cs',
       'Ported Game/Assets/Scripts/Sys4NativeSpriteTransformMath.cs', 'Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs', 'Ported Game/Assets/Scripts/Sys4NativeSpriteBatchState.cs',
       'Ported Game/Assets/Scripts/Sys4PreparedSpriteRasterHost.cs', 'Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs', 'Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs',
       'Ported Game/Assets/Editor/CanonicalSessionSound.cs', 'Tools/Automation/Test-UnityCanonicalSession533.ps1', 'Tools/Automation/Extract-C3BattleNativeDense.py',
       'Tools/Automation/Compare-C3BattleTimeline.py', 'Tools/Automation/Compare-RouteRun.py', 'Tools/Automation/Run-TestStages.py', 'Doc/DevelopmentTestWorkflow.md', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'UnityBattleTimeline540Manifest.json'; assert not mp.exists()
scope = ('539/540: battle presentation timing against the native video from actual presented frames (game-owned backbuffer capture, every native decoded frame at actual PTS): '
         'Crossed Swords, dim, status delay, intro wait/entrances and first exchange overlap the native intervals; delayed attack movies start on time after the '
         'timed-branch Sleep(0) host-pass fix (Sys4Vm) and the driver pacing fix; PCM prepared-byte retention; exact sprite transform speedup; Unity battle timing '
         'run below the 33 ms gate (25.3 ms) with every pass over 16.67 ms ledgered.')
limitations = ['Reference battle (Wilfred vs Green Putetto, turn 19) differs from the route battle: exchange durations are participant-dependent and reported for review (counter exchange differs)',
               'Visual likeness, audio and animation-off/forecast-cancel phases not compared; user native-versus-port comparison remains required',
               'FB-012: 155-186 ms without a presented frame at exchange starts (helper Run acknowledgments)', 'FB-008: BTL entry movie preparation 14-15 s (loading boundary)',
               'ENTERMAP FB-006 25.3 ms (spread on unchanged code 24.5-33.4 ms before the transform change); margin not yet proven over repeated runs',
               'Unity editor batchmode, not a player build; driver pacing is a fixture standing in for the present interval']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_GATE5_INTRO_TIMING', scope=scope, reports=reports, sources=sources, retainedFailures=failures, failureIds=fids,
    delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Unity battle presentation timing against native video'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='reference video decoded at actual PTS; authored BTL durations (0x239 1000 ms, 0x202 300 ms, entrances 400+500/100+800, 0xD5 exchange timeline)',
    oracle='NativeBattleDense539 labelled event intervals; native timed-manager evidence Doc/CombatMovieTimedCallbacks.md',
    managed='battle528 probe route equivalent incl. presented-frame hashes; sprite transform 4096-case native oracle', unity='capture 539F; battle timing 540 PASS 25.3 ms',
    production='not integrated', acceptance='open'),
    blockers='Exchange phases vs a same-participant native reference; HP-bar intermediate frames; animation-off/forecast-cancel; FB-012/FB-008 stalls; user comparison.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress540:' not in s
s = s.replace(marker, 'Progress540: battle presentation timing measured from actual presented frames against the native video: swords, dim, entrances, intro wait and first exchange '
              'overlap native actual-PTS intervals after two fixes (timed-branch Sleep(0) ends a native host pass so delayed attack movies start on time; driver pacing inside '
              'timed waits). Exact sprite transform speedup restored the 33 ms gate (ENTERMAP 25.3 ms). Risk-based testing policy adopted (DevelopmentTestWorkflow section 8). '
              'Evidence:Tools/Artifacts/CombatC3Animated/UnityBattleTimeline540Manifest.json. Next:battle movie Run latency (FB-012) and BTL entry movie preparation ahead of '
              'the battle (FB-008), then HP-bar intermediate frames and a same-participant exchange comparison.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published UNITYTIMELINE540;C3 open')
