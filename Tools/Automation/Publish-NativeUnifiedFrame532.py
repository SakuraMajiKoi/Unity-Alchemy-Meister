"""Publish milestone 532: the unified native frame (gated 00411A40 frame with movie signals; blocked while movie host work is pending); retain failures."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q): assert pin(r / q['path'])['sha256'] == q['sha256'].upper(), q['path']

RUN = sys.argv[1] if len(sys.argv) > 1 else 'NativeBattle532Acceptance'
K526 = sys.argv[2] if len(sys.argv) > 2 else 'NativeFieldKeys526With532Binary'
run = a / RUN; i = read(run / 'identity.json'); assert i['status'] == 'PASS'
WORKER = 'E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B'; DLL = '665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256'] == WORKER and i['codecDllSha256'] == DLL
for p, h in zip(i['protectedPaths'], i['protectedHashes']): verify(dict(path=p, sha256=h))
binaries = [pin(a / 'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'), pin(a / 'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
reports = [pin(run / 'identity.json'), pin(run / 'live-timing-repeats.json')]
compare = r / 'Tools/Automation/Compare-RouteRun.py'; eq = a / 'NativeUnifiedFrame532Equivalence'; eq.mkdir(exist_ok=True)
def compared(ref, cand, out):
    res = subprocess.run([sys.executable, str(compare), str(ref), str(cand)], capture_output=True, text=True)
    out.write_text(res.stdout + res.stderr, encoding='utf-8'); return res.returncode, res.stdout
code, text = compared(run / 'repeat-0', run / 'repeat-1', eq / 'acceptance-repeats.txt'); assert code == 0, text; reports.append(pin(eq / 'acceptance-repeats.txt'))
code, text = compared(a / 'NativeSession531Explore1', a / 'NativeUnifiedFrame532Explore1', eq / 'NativeUnifiedFrame532Explore1.txt'); assert code == 0, text; reports.append(pin(eq / 'NativeUnifiedFrame532Explore1.txt'))
last = read(a / 'NativeUnifiedFrame532Explore1/run.json'); assert last['probe']['sha256'] == i['probeSha256'], 'acceptance binary differs from the 532 route run'
# Exploration evidence: opening wait byte-identical through the gate; modal draws exactly once per published picture.
for ref, cand in (('NativeOpening532Reference', 'NativeOpening532Gate'), ('NativeOpening532ResumeReference', 'NativeOpening532ResumeGate'),
                  ('NativeOpening532Reference', 'NativeOpening532Unified354'), ('NativeOpening532ResumeReference', 'NativeOpening532Unified356')):
    for f in (a / ref).iterdir():
        if f.name != 'run.json': assert f.read_bytes() == (a / cand / f.name).read_bytes(), (cand, f.name)
    reports.append(pin(a / cand / 'native-opening354-manager.json'))
gate = read(a / 'NativeOpening532Gate/native-opening532-gate.json'); assert all(x['Prepared'] and x['Requested'] and x['Drew'] for x in gate['gateSamples']) and len(gate['gateSamples']) == 10
modal = read(a / 'NativeModal532GateB/native-modal532-gate.json')['histogram']
drew = sum(x['passes'] for x in modal if x['drew']); assert all(x['newPicture'] for x in modal if x['drew'])
mb = read(a / 'NativeModal532GateB/native-opening360-frame-budget.json'); assert mb['status'] == 'PASS' and mb['frames'] == mb['PublishedFrameCount'] == drew
reports += [pin(a / 'NativeOpening532Gate/native-opening532-gate.json'), pin(a / 'NativeModal532GateB/native-modal532-gate.json'), pin(a / 'NativeModal532GateB/native-opening360-frame-budget.json')]
k526 = a / K526; ki = read(k526 / 'identity.json'); assert ki['status'] == 'PASS' and ki['probeSha256'] == i['probeSha256']; reports.append(pin(k526 / 'identity.json'))
reg = a / 'NativeSelect523With532Binary'; ri = read(reg / 'identity.json'); assert ri['status'] == 'PASS' and ri['probeSha256'] == i['probeSha256']; reports.append(pin(reg / 'identity.json'))
for n in ['NativeModal360With532', 'NativeOpeningOp361With532', 'NativeTitleSound497With532'] + ['NativeStartup337Mode' + m + 'With532' for m in
          ('Images', 'FontStartup', 'DeviceBindings', 'Background', 'ScriptPreloads', 'SharedCanvas', 'Init2Frontier', 'BootCatalog', 'InitialRootRun', 'Opening', 'OpeningManager', 'OpeningResume')]:
    assert (a / n / 'repeat-0').is_dir(), n
u = read(a / 'UnityQueueHost532Frame/identity.json'); assert u['status'] == 'PASS' and u['unityVersion'] == '6000.5.8f1'
for q in u['sources']: verify(q)
reports.append(pin(a / 'UnityQueueHost532Frame/identity.json'))
failures = [pin(a / 'NativeModal532Gate/FAILED.txt'), pin(a / 'NativeModal532Gate/native-opening360-frame-budget.json')]
for extra in sys.argv[3:]: failures += [pin(a / extra / 'FAILED.txt')]
src = ['Ported Game/Assets/Scripts/Sys4CanonicalFrameHost.cs', 'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs', 'Tools/Probes/CombatBoundaryProbe/Program.cs', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'NativeUnifiedFrame532Manifest.json'; assert not mp.exists()
scope = ('532: one native frame operation (Sys4CanonicalFrameHost.NativeFrame): blocked while movie host work is pending (no frame, no clock advance), otherwise the gated 00411A40 frame '
         'with the movie runtime new-picture/copy-interlock signals. Opening graphics wait: gated frame byte-identical to the former forced frames (354/356, independent fade pixels). '
         'LOGO modal: the gate draws exactly once per newly published picture (former forced redraw per pass retired). Adopted for the opening, both modal movies and the continuation; '
         'the first-battle route stays equivalent to 531; the 528 acceptance, 526/523 regressions, startup-mode scripts and Unity Tier 2 pass.')
limitations = ['Still open: StepLimit continuation within one frame; TITLE/transition frames under a recorded live clock; GameSession client with live seams',
               'Headless probe; no Unity player frames of the route', 'LOGO modal single-frame stalls remain an unresolved gate-6 family (exploration occurrence 3041cf82)']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_UNIFIED_NATIVE_FRAME', scope=scope, reports=reports, binaries=binaries, sources=sources,
    protected=[dict(path=p, sha256=h) for p, h in zip(i['protectedPaths'], i['protectedHashes'])], retainedFailures=failures, failureIds=['3041cf8241d76ccc40291384'],
    delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Unified native frame procedure'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='00411A40 frame gate predicates (existing reconstruction) with movie new-picture/interlock signals', oracle='independent fade-pixel oracle (opening); modal draws vs publications',
    managed='route equivalent to 531; startup and route regressions PASS', unity='Unity Tier2 PASS', production='not integrated', acceptance='open'),
    blockers='GameSession client with live seams; StepLimit-in-frame; recorded live clocks; movie frame stalls; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress532:' not in s
s = s.replace(marker, 'Progress532: one native frame procedure (blocked while a movie Run awaits acknowledgment, otherwise the gated 00411A40 frame with movie signals) drives the opening, both modal movies '
              'and the continuation; opening byte-identical to the forced frames, modal draws once per new picture, first-battle route unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeUnifiedFrame532Manifest.json. '
              'Next:the GameSession client with live seams.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published UNIFIEDFRAME532;C3 open')
