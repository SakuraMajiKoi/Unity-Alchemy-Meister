"""Publish milestone 535: TITLE-entry stall reduced (pre-started codec worker, verified prepared first-buffer streams, host warm-ups, owned process-start lock); the Unity
driver's TITLE profile passes with the TITLE entry load boundary reported apart; retain every failed attempt."""
from pathlib import Path
import json, hashlib, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q): assert pin(r / q['path'])['sha256'] == q['sha256'].upper(), q['path']
reports = []
# Unity TITLE profile on the final driver: functional match, scoped budget, adopted prepared stream, equivalence proof.
d = a / 'UnityCanonicalSessionTitle535S'; i = read(d / 'identity.json'); rep = read(d / 'canonical-session533.json'); eqv = read(d / 'native-ogg-prepared535-tests.json')
assert i['status'] == rep['status'] == 'PASS' and i['profile'] == 'title'
for q in i['sources']: verify(q)
assert rep['titleEntryExecuted'] == 63 and rep['titleWaitOffset'] == 9936 and rep['postWaitExecuted'] == 35 and rep['idleOtherCounts'] == 0
assert rep['adoptedStreams'] == 1 and rep['rebuiltStreams'] == 0 and rep['titleEntryExchanges'] == 0 and rep['activeFrameMaxMs'] <= 16.67 and rep['titleEntryMs'] < 25
assert rep['bgmSoundId'] == 36 and rep['channel11Query'] == 1 and rep['soundDiagnostics'] == 0 and rep['rngUnchanged']
assert eqv['status'] == 'PASS' and eqv['cases'] == 4 and eqv['comparedBytes'] == 35280000
reports += [pin(d / 'identity.json'), pin(d / 'canonical-session533.json'), pin(d / 'native-ogg-prepared535-tests.json')]
for n in ('UnityCanonicalSessionTitle535N', 'UnityCanonicalSessionTitle535P', 'UnityCanonicalSessionTitle535Q', 'UnityCanonicalSessionTitle535R'):
    e = read(a / n / 'native-ogg-prepared535-tests.json'); assert e['status'] == 'PASS' and e['cases'] == 4, n; reports.append(pin(a / n / 'native-ogg-prepared535-tests.json'))
o = a / 'UnityCanonicalSessionOp535'; oi = read(o / 'identity.json'); orep = read(o / 'canonical-session533.json')
assert oi['status'] == orep['status'] == 'PASS' and oi['profile'] == 'op' and oi['sources'] == i['sources'], 'OP pass on the same driver/runtime identity'
reports += [pin(o / 'identity.json'), pin(o / 'canonical-session533.json')]
# Probe: same runtime sources, route outputs unchanged against 534; regressions on that exact binary.
res = subprocess.run([sys.executable, str(r / 'Tools/Automation/Compare-RouteRun.py'), str(a / 'NativeTitle534Adopted'), str(a / 'NativeTitle535Build')], capture_output=True, text=True)
assert res.returncode == 0, res.stdout
eq = a / 'NativeTitle535Build/equivalence-vs-534.txt'
if not eq.exists(): eq.write_text(res.stdout, encoding='utf-8')
reports.append(pin(eq))
probe = read(a / 'NativeTitle535Build/run.json')['probe']['sha256']
for n in ('NativeBattle535Acceptance', 'NativeFieldKeys526With535Binary', 'NativeSelect523With535Binary', 'NativeTitleSound497With535'):
    q = read(a / n / 'identity.json'); assert q['status'] == 'PASS', n
    if 'probeSha256' in q: assert q['probeSha256'] == probe, n
    reports.append(pin(a / n / 'identity.json'))
u = read(a / 'UnityQueueHost535FrameB/identity.json'); assert u['status'] == 'PASS'; reports.append(pin(a / 'UnityQueueHost535FrameB/identity.json'))
ids = read(a / 'UnityCanonicalSessionTitle535S/registered-failures.json')
failures = [pin(a / n / 'canonical-session533.json') for n in ('UnityCanonicalSessionTitle535A', 'UnityCanonicalSessionTitle535D', 'UnityCanonicalSessionTitle535E', 'UnityCanonicalSessionTitle535F',
            'UnityCanonicalSessionTitle535G', 'UnityCanonicalSessionTitle535H', 'UnityCanonicalSessionTitle535J', 'UnityCanonicalSessionTitle535K', 'UnityCanonicalSessionTitle535L',
            'UnityCanonicalSessionTitle535N', 'UnityCanonicalSessionTitle535P', 'UnityCanonicalSessionTitle535Q', 'UnityCanonicalSessionTitle535R')]
failures += [pin(a / 'UnityCanonicalSessionTitle535B/unity.log'), pin(a / 'UnityCanonicalSessionTitle535C/unity.log'), pin(a / 'UnityCanonicalSessionTitle535M/native-ogg-prepared535-tests.json'),
             pin(a / 'OggCodecWorker535Explore/rpcbench.json')]
src = ['Ported Game/Assets/Scripts/Sys4NativeOggPreparedStreams.cs', 'Ported Game/Assets/Scripts/Sys4NativeOggWorkerPool.cs', 'Ported Game/Assets/Scripts/Sys4OwnedProcessStart.cs',
       'Ported Game/Assets/Scripts/Sys4NativeOggCodecWorker.cs', 'Ported Game/Assets/Scripts/Sys4NativeOggSoundFactory.cs', 'Ported Game/Assets/Scripts/Sys4NativePcmBgmBackend.cs',
       'Ported Game/Assets/Scripts/Sys4NativePcmSoundOwners.cs', 'Ported Game/Assets/Scripts/Sys4NativeDirectSound.cs', 'Ported Game/Assets/Scripts/Sys4NativeSoundBankProtocol.cs',
       'Ported Game/Assets/Scripts/Sys4NativePcmQuantization.cs', 'Ported Game/Assets/Scripts/Sys4NativeMovieBridgeProbe.cs', 'Ported Game/Assets/Editor/CanonicalSessionSound.cs',
       'Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Ported Game/Assets/Editor/NativeOggPreparedStreamTests.cs', 'Tools/Automation/Test-UnityCanonicalSession533.ps1',
       'Tools/Native/OggCodecWorker535/ogg_codec_worker.cpp', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'OggPreparedStreams535Manifest.json'; assert not mp.exists()
scope = ('535: TITLE entry pass 145-181 ms -> 17-18 ms in the Unity driver. Pre-started owned codec worker at Sound boot (native loads its codec at boot); verified prepared '
         'first-buffer streams (background recording of the exact load/start decode, live calls answered from the transcript only on exact match incl. input bytes, adoption of the '
         'prepared worker, rebuild on mismatch), byte-identical to unprepared decoding in four cases (adoption, rebuild at first input, rebuild after claim, adoption then live input); '
         'host warm-ups (dry replay, COM interop stubs); one lock for owned process starts (fixes an inherited-pipe teardown hang). The Unity TITLE profile passes with the TITLE '
         'entry load boundary reported apart; probe route outputs unchanged; 528 acceptance, 526/523, 497 and Unity Tier 2 pass.')
limitations = ['TITLE entry load boundary 17-18 ms (first SE/BGM loads; once per session) stays open over the 16.67 ms budget',
               'BGM preparation only for the TITLE literal sites; later BGM changes (FIELD, battle) still decode synchronously', 'Probe Sound seam unchanged (no pool/preparation)',
               'Unity editor batchmode, not a player build', 'Native B9 duration unmeasured', 'Unexplained single modal frame drawn without a new-picture signal (54e11eff, once in 20 runs)']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_PREPARED_OGG_STREAMS', scope=scope, reports=reports, sources=sources, probeSha256=probe, retainedFailures=failures,
    failureIds=ids, delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Prepared Ogg first-buffer streams'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='0048AF80 load / 0048BD20 start / 48BB00 buffer order reproduced by the preparation; codec calls unchanged', oracle='byte-identical unprepared decode (4 cases)',
    managed='probe route unchanged; 528/526/523/497 PASS', unity='Unity driver TITLE profile PASS (entry boundary apart); Tier2 PASS', production='not integrated', acceptance='open'),
    blockers='TITLE entry load boundary 17-18 ms; BGM preparation for later sites; player build; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress535:' not in s
s = s.replace(marker, 'Progress535: the Unity driver runs through TITLE; the TITLE entry stall fell from 145-181 ms to 17-18 ms (pre-started codec worker; verified prepared first-buffer streams, '
              'byte-identical to unprepared decoding; host warm-ups; owned process-start lock). The entry load boundary stays open. Evidence:Tools/Artifacts/CombatC3Animated/OggPreparedStreams535Manifest.json. '
              'Next:the Unity driver through GAMESTART toward the first battle.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published OGGPREPARED535;C3 open')
