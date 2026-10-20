"""Publish milestone 534: TITLE frames (fade, idle, selection, release wait) through the unified native frame; the forced range frame is retired from the route probe."""
from pathlib import Path
import json, hashlib, subprocess, sys, collections
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q): assert pin(r / q['path'])['sha256'] == q['sha256'].upper(), q['path']

compare = r / 'Tools/Automation/Compare-RouteRun.py'; eq = a / 'NativeTitleGate534Equivalence'; eq.mkdir(exist_ok=True)
def compared(ref, cand, out):
    res = subprocess.run([sys.executable, str(compare), str(a / ref), str(a / cand)], capture_output=True, text=True)
    (eq / out).write_text(res.stdout + res.stderr, encoding='utf-8'); return res.returncode, res.stdout
reports = []
# Exploration: same binary, forced reference vs gate; the only difference is the gate record.
ref, gate, adopted = (read(a / n / 'run.json') for n in ('NativeTitle534ReferenceB', 'NativeTitle534Gate', 'NativeTitle534Adopted'))
assert ref['result'] == gate['result'] == adopted['result'] == 'PASS' and ref['probe']['sha256'] == gate['probe']['sha256']
code, text = compared('NativeTitle534ReferenceB', 'NativeTitle534Gate', 'exploration.txt')
assert code != 0 and [l.strip() for l in text.strip().splitlines()] == ['NOT EQUIVALENT', 'only in candidate: native-title534-gate.json'], text
reports.append(pin(eq / 'exploration.txt'))
frames = read(a / 'NativeTitle534Gate/native-title534-gate.json')['frames']
decisions = collections.Counter((f['site'], f['blocked'], f['prepared'], f['requested'], f['drew']) for f in frames)
assert decisions == {('fade', False, True, True, True): 9, ('idle', False, False, False, False): 24, ('select', False, False, False, False): 5, ('release-wait', False, False, False, False): 3}, decisions
reports.append(pin(a / 'NativeTitle534Gate/native-title534-gate.json'))
code, text = compared('NativeTitle534ReferenceB', 'NativeTitle534Adopted', 'adoption.txt'); assert code == 0, text; reports.append(pin(eq / 'adoption.txt'))
probe = adopted['probe']['sha256']
# Route regressions on the adopted binary.
i = read(a / 'NativeBattle534Acceptance/identity.json'); assert i['status'] == 'PASS' and i['probeSha256'] == probe
for p, h in zip(i['protectedPaths'], i['protectedHashes']): verify(dict(path=p, sha256=h))
code, text = compared('NativeBattle534Acceptance/repeat-0', 'NativeBattle534Acceptance/repeat-1', 'acceptance-repeats.txt'); assert code == 0, text
code, text = compared('NativeUnifiedFrame532Explore1', 'NativeBattle534Acceptance/repeat-0', 'route-vs-532.txt'); assert code == 0, text
reports += [pin(a / 'NativeBattle534Acceptance/identity.json'), pin(eq / 'acceptance-repeats.txt'), pin(eq / 'route-vs-532.txt')]
for n in ('NativeFieldKeys526With534Binary', 'NativeSelect523With534Binary'):
    q = read(a / n / 'identity.json'); assert q['status'] == 'PASS' and q['probeSha256'] == probe, n; reports.append(pin(a / n / 'identity.json'))
retained = [pin(a / 'NativeTitle534Reference/run.json')]  # invocation error (mode prefix), nothing ran
for extra in sys.argv[1:]: retained.append(pin(a / extra / 'FAILED.txt'))
src = ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs', 'Tools/Probes/CombatBoundaryProbe/Program.cs', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'NativeTitleGate534Manifest.json'; assert not mp.exists()
scope = ('534: the TITLE fade, idle, New Game selection and release-wait frames run through the unified native frame (Sys4CanonicalFrameHost.NativeFrame) with the same clock steps; '
         'the forced range frame is retired from the route probe. Exploration on one binary: every deterministic output through GAMESTART and the FIELD frontier is byte-identical to the '
         'forced reference, with all TITLE pixel oracles (image 17747 at 500 ms, stable idle, exact 0x20C capture). The gate draws the 9 fade samples and leaves the 32 clean '
         'idle/selection frames undrawn. Adopted; the 528 acceptance and 526/523 regressions pass on the adopted binary.')
limitations = ['Headless probe; synthetic 16 ms clock steps at TITLE (recorded live clocks open)', 'GAMESTART 0x25 transition pump frames keep their own accounting', 'No Unity player frames of the route']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_TITLE_UNIFIED_FRAME', scope=scope, reports=reports, sources=sources, probeSha256=probe, retainedAttempts=retained,
    delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'TITLE frames on the unified native frame'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='00411A40 frame gate predicates (existing reconstruction)', oracle='TITLE pixel oracles (prepared image 17747, idle stability, 0x20C capture) and byte-identical forced reference',
    managed='route equivalent to 532; 528 acceptance and 526/523 regressions PASS', unity='not exercised (no runtime change)', production='not integrated', acceptance='open'),
    blockers='Unity driver through TITLE/GAMESTART; recorded live clocks at TITLE; GAMESTART transition frames; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress534:' not in s
s = s.replace(marker, 'Progress534: TITLE fade/idle/selection frames run through the unified native frame (byte-identical to the forced frames; the gate draws the fades and skips clean frames); '
              'the route probe has no forced range frame left. Evidence:Tools/Artifacts/CombatC3Animated/NativeTitleGate534Manifest.json. Next:the Unity driver through TITLE (boot Sound seam).\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published TITLEGATE534;C3 open')
