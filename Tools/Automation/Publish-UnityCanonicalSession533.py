"""Publish milestone 533 step 1: Unity editor drives the canonical session (LOGO modal profile) through the unified native frame; Tier 2 import-worker guard fix; retain attempts."""
from pathlib import Path
import json, hashlib
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q): assert pin(r / q['path'])['sha256'] == q['sha256'].upper(), q['path']

expected = read(a / 'NativeModal360With532/repeat-0/native-opening360-modal.json')
reports = []; runs = []
for name in ('UnityCanonicalSession533C', 'UnityCanonicalSession533D'):
    d = a / name; i = read(d / 'identity.json'); rep = read(d / 'canonical-session533.json')
    assert i['status'] == 'PASS' and rep['status'] == 'PASS' and i['unityVersion'] == '6000.5.8f1'
    for q in i['sources']: verify(q)
    assert rep['firstExecuted'] == 89236 and rep['resumeExecuted'] == 5 and rep['entryOffset'] == expected['entryOffset'] and rep['resumeOffset'] == expected['resumeOffset']
    assert (rep['loadCount'], rep['runCount'], rep['eofCount']) == (expected['LoadCount'], expected['RunCount'], expected['EofCount']) and rep['payloadSha256'] == expected['payloadSha256']
    assert rep['rngUnchanged'] and rep['activeUploadDelta'] == 0 and rep['frameMaxMs'] <= 16.67 and rep['overBudget'] == 0
    assert rep['modalDrawn'] == rep['modalPictureFrames'] == rep['publishedFrames'] and rep['modalPictureNotDrawn'] == 0 and rep['modalDrawnWithoutPicture'] == 0
    log = (d / 'unity.log').read_text(encoding='utf-8', errors='replace'); assert 'Starting new worker id: 1' not in log
    reports += [pin(d / 'identity.json'), pin(d / 'canonical-session533.json')]
    runs.append(dict(run=name, passes=rep['passes'], openingDrawn=rep['openingDrawn'], modalDrawn=rep['modalDrawn'], published=rep['publishedFrames'], blocked=rep['blockedFrames'],
                     frameMaxMs=rep['frameMaxMs'], openingWaitMs=rep['openingWaitMs']))
assert read(a / 'UnityCanonicalSession533C/identity.json')['sources'] == read(a / 'UnityCanonicalSession533D/identity.json')['sources'], 'C and D must share one source identity'
for name in ('UnityQueueHostWorkers533', 'UnityQueueHostWorkers533B', 'UnityQueueHostWorkers533C', 'UnityQueueHostWorkers533D'):
    d = a / name; i = read(d / 'identity.json'); assert i['status'] == 'PASS'
    log = (d / 'unity.log').read_text(encoding='utf-8', errors='replace'); assert 'Import worker isolation: desired 1' in log and 'Starting new worker id: 1' not in log
    reports.append(pin(d / 'identity.json'))
attempts = [dict(run='UnityCanonicalSession533A', result='compile error CS0266 in the new driver (uint StopOpcode); no test ran', log=pin(a / 'UnityCanonicalSession533A/unity.log')),
            dict(run='UnityCanonicalSession533B', result='PASS before the per-phase picture counters were added (superseded source)', report=pin(a / 'UnityCanonicalSession533B/canonical-session533.json'))]
src = ['Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Ported Game/Assets/Editor/PreparedType0QueueProbe.cs', 'Tools/Automation/Test-UnityCanonicalSession533.ps1', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'UnityCanonicalSession533Manifest.json'; assert not mp.exists()
scope = ('533 step 1: the Unity editor (6000.5.8f1, batchmode) builds the canonical session through Sys4CanonicalSession (LOGO modal profile) and drives it from EditorApplication.update '
         'with one uniform frame (VM pass 250000 + NativeFrame) on a live recorded clock to LOGO modal EOF. Same pass sequence as the probe (89236 to the 21C wait, zero-instruction polls '
         'and completion, 5 instructions to the 20F entry), same movie payload and Load/Run/Eof, RNG unchanged, no active source preparation; the modal draws exactly once per new picture. '
         'Tier 2 import-worker guard corrected (Unity rejects 0; 1 accepted), four clean repeats.')
limitations = ['Unity editor batchmode, not a player build; no game-owned frame readback or Player.log yet',
               'Fixture seams: probe range host, inert input/BGM, constructor random 1000, recorded font-link inputs, probe movie helper (StreamingAssets helper b09c... differs from probe 4d27..., unverified), clock origin held during cold preparation, 16 ms host pacing (native pacing unrecovered)',
               'LOGO profile only: OP, TITLE, GAMESTART and the route to battle are not yet driven from Unity',
               'Import-worker cause supported by four passes, not proven; registry entries stay unresolved']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_UNITY_CANONICAL_SESSION_LOGO', scope=scope, reports=reports, runs=runs, sources=sources,
    retainedAttempts=attempts, delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Unity canonical session driver'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='authored LOGO pass sequence and movie identity equal the probe evidence (360)', oracle='probe 360 evidence (entry/resume offsets, payload, Load/Run/Eof, first-pass instructions)',
    managed='probe route unchanged (no runtime source change)', unity='Unity editor batchmode drives the shared session to LOGO modal EOF; Tier2 PASS x4', production='not integrated', acceptance='open'),
    blockers='Player build with game-owned frames/Player.log; OP/TITLE/GAMESTART/route from Unity; live seams (input, audio, movie helper identity); StepLimit-in-frame; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress533:' not in s
s = s.replace(marker, 'Progress533: the Unity editor builds the canonical session through the shared orchestrator and drives it from its own update loop with the unified native frame on a live '
              'recorded clock to LOGO modal EOF, matching the probe pass sequence and movie identity; the modal draws once per new picture. Tier 2 import-worker guard corrected. '
              'Evidence:Tools/Artifacts/CombatC3Animated/UnityCanonicalSession533Manifest.json. Next:extend the Unity driver through OP/TITLE/GAMESTART toward the first battle.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published UNITYSESSION533;C3 open')
