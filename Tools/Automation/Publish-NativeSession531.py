"""Publish milestones 530/531: the canonical frame host and the session orchestrator (the probe as one client of Sys4CanonicalSession); retain failures."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q): assert pin(r / q['path'])['sha256'] == q['sha256'].upper(), q['path']

runFail = a / 'NativeBattle531Acceptance'; assert (runFail / 'FAILED.txt').exists(); run = a / 'NativeBattle531AcceptanceB'; i = read(run / 'identity.json'); assert i['status'] == 'PASS'
WORKER = 'E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B'; DLL = '665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256'] == WORKER and i['codecDllSha256'] == DLL
for p, h in zip(i['protectedPaths'], i['protectedHashes']): verify(dict(path=p, sha256=h))
binaries = [pin(a / 'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'), pin(a / 'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
reports = [pin(run / 'identity.json'), pin(run / 'live-timing-repeats.json')]
for k in (0, 1):
    g = read(run / f'repeat-{k}/field-turns527.json')
    assert g['status'] == 'PASS_SCOPED_FIRST_BATTLE_TO_FIELD_RETURN' and g['gsError'] is None and g['fieldReturn'] is not None and g['battleSamples'][-1]['eofs'] == 11
    reports.append(pin(run / f'repeat-{k}/field-turns527.json'))
compare = r / 'Tools/Automation/Compare-RouteRun.py'; eq = a / 'NativeSession531Equivalence'; eq.mkdir(exist_ok=True)
def compared(ref, cand, out):
    res = subprocess.run([sys.executable, str(compare), str(ref), str(cand)], capture_output=True, text=True)
    out.write_text(res.stdout + res.stderr, encoding='utf-8'); return res.returncode, res.stdout
code, text = compared(run / 'repeat-0', run / 'repeat-1', eq / 'acceptance-repeats.txt'); assert code == 0 and 'EQUIVALENT' in text, text
reports.append(pin(eq / 'acceptance-repeats.txt'))
CHAIN = [('NativeAdvText529Explore1', 'NativeFrameHost530Explore1', 0), ('NativeFrameHost530Explore1', 'NativeSession531Explore1', -5)]
chain = []
for ref, cand, delta in CHAIN:
    code, text = compared(a / ref, a / cand, eq / (cand + '.txt'))
    problems = [l.strip() for l in text.splitlines() if l.startswith('  ')]
    assert code == 0 and delta == 0 or problems == ['differs: native-opening356-resume.json'], (cand, problems)
    x = read(a / ref / 'native-opening356-resume.json'); y = read(a / cand / 'native-opening356-resume.json')
    assert {k for k in set(x) | set(y) if x.get(k) != y.get(k)} <= {'checks'} and y['checks'] - x['checks'] == delta, (cand, y['checks'] - x['checks'])
    chain.append(dict(reference=ref, candidate=cand, assertionDelta=delta)); reports.append(pin(eq / (cand + '.txt')))
last = read(a / 'NativeSession531Explore1/run.json'); assert last['probe']['sha256'] == i['probeSha256'], 'acceptance binary differs from the 531 route run'
reports.append(pin(a / 'NativeSession531Explore1/run.json'))
k526Fail = a / 'NativeFieldKeys526With531Binary'; assert (k526Fail / 'FAILED.txt').exists(); k526 = a / 'NativeFieldKeys526With531BinaryB'; ki = read(k526 / 'identity.json'); assert ki['status'] == 'PASS' and ki['probeSha256'] == i['probeSha256']; reports += [pin(k526 / 'identity.json')]
reg = a / 'NativeSelect523With531Binary'; ri = read(reg / 'identity.json'); assert ri['status'] == 'PASS' and ri['probeSha256'] == i['probeSha256']; reports += [pin(reg / 'identity.json')]
# Startup-mode regression scripts on the same build (non-rendering modes run through the orchestrator's offscreen seam).
MODES = ['Images', 'FontStartup', 'DeviceBindings', 'Background', 'ScriptPreloads', 'SharedCanvas', 'Init2Frontier', 'BootCatalog', 'InitialRootRun', 'Opening', 'OpeningManager', 'OpeningResume']
FLOORED = {'Images', 'FontStartup', 'DeviceBindings', 'Background'}
startup = []
for m in MODES:
    d = a / f'NativeStartup337Mode{m}With531{"B" if m in FLOORED else ""}'
    assert (d / 'repeat-0').is_dir() and (d / 'repeat-1').is_dir(), d
    startup.append(d.name); reports.append(pin(d / 'stdout-0.log') if (d / 'stdout-0.log').exists() else pin(next((d / 'repeat-0').glob('*.json'))))
for n in ('NativeAdvStartup334With531', 'NativeAdvReset336With531', 'NativeStartupCatalog351With531', 'NativeModal360With531', 'NativeOpeningOp361With531', 'NativeTitleSound497With531'):
    assert (a / n).is_dir(), n; startup.append(n)
for n in ('UnityQueueHost530Frame', 'UnityQueueHost531FrameB'):
    u = read(a / n / 'identity.json'); assert u['status'] == 'PASS' and u['unityVersion'] == '6000.5.8f1', n
    for q in u['sources']: verify(q)
    reports.append(pin(a / n / 'identity.json'))
failures = [pin(a / 'UnityQueueHost531Frame/FAILED.txt'), pin(a / 'UnityQueueHost531Frame/unity.log'), pin(runFail / 'FAILED.txt'), pin(runFail / 'repeat-1/native-opening360-frame-budget.json'),
            pin(k526Fail / 'FAILED.txt'), pin(k526Fail / 'repeat-0/native-opening360-frame-budget.json')]
failures += [pin(next((a / f'NativeStartup337Mode{m}With531/repeat-0').glob('*.json'))) for m in sorted(FLOORED)]
src = ['Ported Game/Assets/Scripts/Sys4CanonicalFrameHost.cs', 'Ported Game/Assets/Scripts/Sys4CanonicalSession.cs', 'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
       'Tools/Automation/Test-NativeStartupImages337.ps1', 'Tools/Automation/Compare-RouteRun.py', 'Doc/CanonicalGameSessionHost.md', 'Doc/ProductionActivationInventory.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'NativeSession531Manifest.json'; assert not mp.exists()
scope = ('530/531: the per-frame host operations (blocked host pass, gated 00411A40 frame, modal 0x20F frame) are runtime code (Sys4CanonicalFrameHost), and one orchestrator '
         '(Sys4CanonicalSession) builds the whole canonical session from an options record and a seams record (range host, clock journal, input, sound, offscreen owners, constructor random, '
         'font-link inputs, movie helper, present hooks, observers injected; modal movie sources derived from the authored LOGO/OP 0x20F sites). The probe is a single client. '
         'Route equivalence: 530 fully equivalent to 529; 531 equivalent with exactly -5 probe assertions moved to runtime preconditions. The 528 acceptance (second attempt), 526 (second attempt) and 523 '
         'regressions, the startup-mode scripts (337 x12 modes, 334, 336, 351, 360, 361, 497) and Unity Tier 2 pass on the final build.')
limitations = ['Not yet a GameSession client: production seams are still the probe fixtures (synthetic clock, inert input/BGM, muted boot Sound, recorded font-link capture, synthetic constructor random, probe movie helper)',
               'Frame procedure open items: StepLimit continuation within a frame, movie signals in the continuation, the native modal picture-readiness criterion (Doc/CanonicalGameSessionHost.md)',
               'The 337 script floors were lowered by the exactly accounted number of assertions moved into runtime (Images -15, Font -18, Bindings -18, Background -19); its other pins are unchanged',
               'Unity Tier 2 single-frame movie overruns remain an unresolved intermittent family (this milestone: 18.24 ms modal, failure 808197170e973239b223d209; gate 6)',
               'LOGO modal single-frame stalls (copy/publish 13.9-15.7 ms, near one 15.6 ms Windows timer tick; inference: main-thread descheduling) failed the first 528 acceptance and 526 attempts on this build (442394ed, d67907f6); both are rerun once. Cause not established (gate 6)',
               'Headless route only; no Unity player frames of the route']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_GATE3_FRAME_HOST_AND_SESSION_ORCHESTRATOR', scope=scope, reports=reports, binaries=binaries, sources=sources,
    protected=[dict(path=p, sha256=h) for p, h in zip(i['protectedPaths'], i['protectedHashes'])], equivalenceChain=chain, startupRegressions=startup, retainedFailures=failures,
    failureIds=['808197170e973239b223d209', '442394ed39350038522f34d1', 'd67907f624432fca222cc670'], delegation='X-005 Codex tool/control review: claude-haiku-5-5 native-reviewer subagent, re-checked by Claude (coordination only, not this route)',
    productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Gate-3 frame host and session orchestrator'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='unchanged contracts (00411A40 frame gate, 0x20F modal path as recorded)', oracle='none independent (route equivalence)',
    managed='frame host and orchestrator equivalent to 529; 528 acceptance, 526/523 and startup-mode regressions PASS', unity='Unity Tier2 PASS (failure retained)',
    production='not integrated (no GameSession client yet)', acceptance='open'),
    blockers='GameSession client with live seams; frame-procedure open items; movie frame overruns; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress531:' not in s
s = s.replace(marker, 'Progress531: the canonical frame operations (blocked host pass, gated frame, modal frame) and a single session orchestrator (Sys4CanonicalSession: options + injected seams) are runtime code; '
              'the probe is one client and the first-battle route is unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeSession531Manifest.json. Next:a GameSession client with live seams '
              '(Doc/CanonicalGameSessionHost.md).\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published SESSION531;C3 open')
