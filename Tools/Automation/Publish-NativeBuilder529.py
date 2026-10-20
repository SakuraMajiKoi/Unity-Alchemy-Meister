"""Publish milestone 529: the gate-3 runtime builder chain (steps 4-8) extracted from the probe with the canonical first-battle route preserved; retain failures."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q): assert pin(r / q['path'])['sha256'] == q['sha256'].upper(), q['path']

run = a / 'NativeBattle529Acceptance'; i = read(run / 'identity.json'); assert i['status'] == 'PASS'
WORKER = 'E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B'; DLL = '665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256'] == WORKER and i['codecDllSha256'] == DLL
for p, h in zip(i['protectedPaths'], i['protectedHashes']): verify(dict(path=p, sha256=h))
binaries = [pin(a / 'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'), pin(a / 'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
reports = [pin(run / 'identity.json'), pin(run / 'live-timing-repeats.json'), pin(run / 'synthetic/native-concat193-tests.json'), pin(run / 'synthetic/native-operand-text-tests.json')]
for k in (0, 1):
    g = read(run / f'repeat-{k}/field-turns527.json')
    assert g['status'] == 'PASS_SCOPED_FIRST_BATTLE_TO_FIELD_RETURN' and g['gsError'] is None and g['fieldReturn'] is not None and g['battleSamples'][-1]['eofs'] == 11
    reports += [pin(run / f'repeat-{k}' / n) for n in ('field-turns527.json', 'native-gamestart506-scenario.json', 'native-gamestart523-select.json', 'native-catalog351-input.bin', 'native-catalog351-managed.bin')]

compare = r / 'Tools/Automation/Compare-RouteRun.py'; eq = a / 'NativeBuilder529Equivalence'
def compared(ref, cand, out):
    res = subprocess.run([sys.executable, str(compare), str(ref), str(cand)], capture_output=True, text=True)
    out.write_text(res.stdout + res.stderr, encoding='utf-8'); return res.returncode, res.stdout
# The two acceptance repeats of one binary: equivalent under the classified live-timing rules.
code, text = compared(run / 'repeat-0', run / 'repeat-1', eq / 'acceptance-repeats.txt'); assert code == 0 and 'EQUIVALENT' in text, text
reports.append(pin(eq / 'acceptance-repeats.txt'))
# The chain: each slice run against the previous one; the only allowed difference is the executed-assertion count with the documented delta.
CHAIN = [('NativeBattle528Acceptance2/repeat-0', 'NativeDeviceStack529Explore1', -1), ('NativeDeviceStack529Explore1', 'NativeMovieStack529Explore1', 0),
         ('NativeMovieStack529Explore1', 'NativeColdResources529Explore1', -38), ('NativeColdResources529Explore1', 'NativeScriptClosure529Explore1', -6),
         ('NativeScriptClosure529Explore1', 'NativeMapImages529Explore1', -155), ('NativeMapImages529Explore1', 'NativeFonts529Explore1', -3201),
         ('NativeFonts529Explore1', 'NativeDirectText529Explore1', -10056), ('NativeDirectText529Explore1', 'NativeDirectText529Explore2', 0),
         ('NativeDirectText529Explore2', 'NativeAdvText529Explore1', -1)]
chain = []
for ref, cand, delta in CHAIN:
    code, text = compared(a / ref, a / cand, eq / (cand + '.txt'))
    problems = [l.strip() for l in text.splitlines() if l.startswith('  ')]
    assert code == 0 or problems == ['differs: native-opening356-resume.json'], (cand, problems)
    x = read(a / ref / 'native-opening356-resume.json'); y = read(a / cand / 'native-opening356-resume.json')
    assert {k for k in set(x) | set(y) if x.get(k) != y.get(k)} <= {'checks'} and y['checks'] - x['checks'] == delta, (cand, y['checks'] - x['checks'])
    chain.append(dict(reference=ref, candidate=cand, assertionDelta=delta)); reports.append(pin(eq / (cand + '.txt')))
# The acceptance ran the last slice's binary.
last = read(a / 'NativeAdvText529Explore1/run.json'); assert last['probe']['sha256'] == i['probeSha256'], 'acceptance binary differs from the last slice run'
reports.append(pin(a / 'NativeAdvText529Explore1/run.json'))
k526Fail = a / 'NativeFieldKeys526With529Binary'; assert (k526Fail / 'FAILED.txt').exists(); k526 = a / 'NativeFieldKeys526With529BinaryB'; ki = read(k526 / 'identity.json'); assert ki['status'] == 'PASS' and ki['probeSha256'] == i['probeSha256']; reports += [pin(k526 / 'identity.json'), pin(k526 / 'clock-journal-repeats.json')]
reg = a / 'NativeSelect523With529Binary'; ri = read(reg / 'identity.json'); assert ri['status'] == 'PASS' and ri['probeSha256'] == i['probeSha256']; reports += [pin(reg / 'identity.json'), pin(reg / 'stdout-0.log'), pin(reg / 'stdout-1.log')]
UNITY_PASS = ['UnityQueueHost529Frame', 'UnityQueueHost529MovieFrameB', 'UnityQueueHost529ColdFrame', 'UnityQueueHost529ClosureFrameB', 'UnityQueueHost529MapFrame', 'UnityQueueHost529FontsFrameB', 'UnityQueueHost529DirectFrameB', 'UnityQueueHost529AdvFrame']
for n in UNITY_PASS:
    u = read(a / n / 'identity.json'); assert u['status'] == 'PASS' and u['unityVersion'] == '6000.5.8f1', n
    for q in u['sources']: verify(q)
    reports.append(pin(a / n / 'identity.json'))
UNITY_FAIL = ['UnityQueueHost529MovieFrame', 'UnityQueueHost529ClosureFrame', 'UnityQueueHost529FontsFrame', 'UnityQueueHost529DirectFrame']
failures = [pin(a / n / 'FAILED.txt') for n in UNITY_FAIL] + [pin(a / n / 'unity.log') for n in UNITY_FAIL] + [pin(k526Fail / 'FAILED.txt'), pin(k526Fail / 'stderr-1.log'), pin(k526Fail / 'repeat-1/native-opening360-frame-budget.json')]
src = ['Ported Game/Assets/Scripts/' + f for f in ('Sys4CanonicalSessionCore.cs', 'Sys4CanonicalDeviceStack.cs', 'Sys4CanonicalMovieStack.cs', 'Sys4CanonicalColdResources.cs', 'Sys4CanonicalScriptClosure.cs',
       'Sys4CanonicalMapImages.cs', 'Sys4CanonicalFonts.cs', 'Sys4CanonicalDirectText.cs', 'Sys4CanonicalAdvText.cs')]
src += ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs', 'Tools/Automation/Compare-RouteRun.py', 'Tools/Automation/Test-NativeBattle528.ps1', 'Tools/Automation/Test-NativeFieldKeys526.ps1',
        'Doc/ProductionActivationInventory.md', 'Doc/DevelopmentTestWorkflow.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'NativeBuilder529Manifest.json'; assert not mp.exists()
scope = ('529: C3 gate-3 owner chain steps 4-8 are shared runtime builders: device stack, movie stack (battle-entry movie preparation, blocked-host-pass rule), first-battle cold resources '
         '(shared host-key cursor), script closure, FIELD/BTL image planner, fonts (injected font-link catalog inputs), direct text, ADV text and scenario-load boundary. '
         'The probe is a client that injects the seams and writes evidence; authored-recipe checks became runtime fail-closed preconditions, effective-script identity pins and '
         'Readable-BIN comparisons stay in the probe. Each slice was proven equivalent to the previous one (Compare-RouteRun.py: deterministic files identical, every fixed trace run identical, '
         'live movie timing classified), with every assertion-count change accounted for. The 528 acceptance (two fresh repeats), the 523 regression, the 526 regression (second attempt) and Unity Tier 2 pass on the final build.')
limitations = ['Not a GameSession client: production seams still fixture-shaped (range host, input, BGM, clock, constructor random, font-link catalog inputs, movie helper)',
               'The cold preparation is the first-battle profile, not a whole-game preparation policy (decision 2026-10-14 in ProductionActivationInventory.md)',
               'Headless probe for the route; no Unity player frames of the route or battle; no native timing/pixel/audio parity',
               'Unity Tier 2 movie editor tests showed three isolated single-frame budget overruns today (17.78/18.33/20.37 ms; failures 516c2aa8, 760e8405, 93f37711), cause not established (gate 6)',
               'Live movie timing still varies battle pass counts between repeats (classified, not native timing evidence)',
               'Process note: the equivalence-chain comparisons (CPU heavy) ran concurrently with the 528 acceptance repeat 0 (against the no-overlap rule); that repeat passed. The 526 regression on this binary failed once (one live LOGO modal frame at 19.6 ms, movie copy 13.9 ms; failure 625cec5c, not concurrent with other work) and passed on its single rerun (NativeFieldKeys526With529BinaryB)',
               'Unity Tier 2 identities pin a fixed list of 88 older sources, not the new gate-3 files: a passing run shows they compiled in Unity, but their hashes are pinned only in this manifest']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_GATE3_BUILDER_CHAIN_EQUIVALENT', scope=scope, reports=reports, binaries=binaries, sources=sources,
    protected=[dict(path=p, sha256=h) for p, h in zip(i['protectedPaths'], i['protectedHashes'])], equivalenceChain=chain, retainedFailures=failures,
    failureIds=['516c2aa8a8c0e41b41ea9e38', '760e8405d5862028c92942bb', '93f37711dba31bdf8d2aece4', '625cec5c036e950234ae0fce'], delegation='none (no subagents used for this milestone)',
    productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Gate-3 runtime builder chain'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='unchanged contracts; recipes from authored script bytes (as 528)', oracle='none independent (route equivalence to the published 528 evidence)',
    managed='builder chain equivalent slice by slice; 528 acceptance, 526/523 regressions PASS on the final build', unity='Unity Tier2 PASS for every new runtime file (failures retained)',
    production='not integrated (no GameSession client yet)', acceptance='open'),
    blockers='GameSession client with live seams; whole-game preparation policy; battle phases vs native video; movie editor-test frame outliers; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress529:' not in s
s = s.replace(marker, 'Progress529: the C3 gate-3 owner chain (steps 4-8: device, movies, cold resources, script closure, FIELD/BTL images, fonts, direct text, ADV text/scenario boundary) is shared runtime code; '
              'the probe is one client with injected seams, the canonical first-battle route is preserved slice by slice. Evidence:Tools/Artifacts/CombatC3Animated/NativeBuilder529Manifest.json. '
              'Next:a GameSession client with live seams.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published BUILDER529;C3 open')
