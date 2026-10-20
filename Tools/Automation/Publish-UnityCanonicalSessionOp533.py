"""Publish milestone 533 step 2: the Unity driver continues through OP (owned click cancellation) on the unified native frame; LOGO profile rerun on the same source; retain failures."""
from pathlib import Path
import json, hashlib
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.resolve().relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q): assert pin(r / q['path'])['sha256'] == q['sha256'].upper(), q['path']

logo = read(a / 'NativeModal360With532/repeat-0/native-opening360-modal.json'); op = read(a / 'NativeOpeningOp361With532/repeat-0/native-opening361-op.json')
reports = []; runs = []; identities = []
for name, profile in (('UnityCanonicalSessionOp533C', 'op'), ('UnityCanonicalSessionOp533D', 'op'), ('UnityCanonicalSession533E', 'logo')):
    d = a / name; i = read(d / 'identity.json'); rep = read(d / 'canonical-session533.json')
    assert i['status'] == 'PASS' and rep['status'] == 'PASS' and i['profile'] == rep['profile'] == profile and i['unityVersion'] == '6000.5.8f1'
    for q in i['sources']: verify(q)
    identities.append(i['sources'])
    assert rep['firstExecuted'] == 89236 and rep['resumeExecuted'] == 5 and (rep['entryOffset'], rep['resumeOffset']) == (logo['entryOffset'], logo['resumeOffset']) and rep['payloadSha256'] == logo['payloadSha256']
    assert (rep['loadCount'], rep['runCount'], rep['eofCount']) == (1, 1, 1) and rep['rngUnchanged'] and rep['activeUploadDelta'] == 0 and rep['frameMaxMs'] <= 16.67 and rep['overBudget'] == 0
    assert rep['modalPictureNotDrawn'] == 0 and rep['modalDrawnWithoutPicture'] == 0 and all(not u['modalFlag'] and not u['prepared'] for u in rep['undrawnPictures'])
    if profile == 'op':
        assert (rep['opScriptResource'], rep['opResource'], rep['opEntryOffset'], rep['opResumeOffset']) == (op['opScriptResource'], op['opResource'], op['entryOffset'], op['resumeOffset'])
        assert rep['opEntryExecuted'] == 8 and rep['opPayloadSha256'] == op['payloadSha256'] and (rep['opLoadCount'], rep['opRunCount'], rep['opEofCount']) == (op['LoadCount'], op['RunCount'], op['EofCount'])
        assert rep['clickInjected'] and rep['opEdgePollDelta'] > 0 and rep['opQueuedEdges'] == 0 and rep['created'] == op['created'] and rep['pictureAfterModalEnd'] == 1
    else:
        assert rep['pictureAfterModalEnd'] == 0
    assert 'Starting new worker id: 1' not in (d / 'unity.log').read_text(encoding='utf-8', errors='replace')
    reports += [pin(d / 'identity.json'), pin(d / 'canonical-session533.json')]
    runs.append(dict(run=name, profile=profile, passes=rep['passes'], modalDrawn=rep['modalDrawn'], published=rep['publishedFrames'], afterEof=rep['pictureAfterModalEnd'],
                     frameMaxMs=rep['frameMaxMs'], opModalMs=rep['opModalMs']))
assert identities[0] == identities[1] == identities[2], 'one source identity for all three runs'
failures = [pin(a / n / 'canonical-session533.json') for n in ('UnityCanonicalSessionOp533A', 'UnityCanonicalSessionOp533B')]
reg = read(r / 'Doc/WorkflowFailures.json')['entries']; ids = ['5de9bcb95ff07a9191950217', '087463f687182479835170b1']
assert all(reg[k]['cause'] for k in ids)
src = ['Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs', 'Tools/Automation/Test-UnityCanonicalSession533.ps1', 'Doc/CanonicalGameSessionHost.md']
sources = [pin(r / p) for p in src] + [pin(Path(__file__))]
mp = a / 'UnityCanonicalSessionOp533Manifest.json'; assert not mp.exists()
scope = ('533 step 2: the Unity editor driver continues the canonical session past LOGO EOF through OP on the same uniform frame (VM pass + NativeFrame, live recorded clock). '
         'LOGO cleanup + OP entry in 8 instructions to the OP 20F barrier; an owned left click at the first new OP picture reaches the native consuming input and ends the OP by '
         'cancellation/EOF; OP resources, offsets, payload, Load/Run/Eof=2 and the twelfth prepared lifetime equal the 361 probe evidence. While the modal flag is set every new '
         'picture draws; the picture published together with EOF meets a cleared flag and the gate does not prepare. LOGO profile rerun on the same source passes.')
limitations = ['Unity editor batchmode, not a player build; no game-owned frame readback or Player.log yet',
               'Same fixture seams as 533 step 1 (probe range host, inert input/BGM, constructor random 1000, recorded font-link inputs, probe movie helper, held clock origin, 16 ms host pacing)',
               'Stops at OP EOF: OP cleanup, INIT, TITLE, GAMESTART and the route to battle are not yet driven from Unity']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_UNITY_CANONICAL_SESSION_OP', scope=scope, reports=reports, runs=runs, sources=sources,
    retainedFailures=failures, failureIds=ids, delegation='none', productionFactoryInstalled=False, limitations=limitations), indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/ProjectProgress.metadata.json'; m = read(p); sha = pin(mp)['sha256'].lower(); ident = 'Unity canonical session driver (OP)'
assert not any(q['id'] == ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident, manifest=mp.relative_to(r).as_posix(), sha256=sha, scope=scope, stages=dict(
    native='authored LOGO/OP pass sequence, owned click cancellation and movie identities equal the probe evidence (360/361)', oracle='probe 360/361 evidence',
    managed='probe route unchanged (no runtime source change)', unity='Unity editor batchmode drives the shared session through OP EOF', production='not integrated', acceptance='open'),
    blockers='TITLE/GAMESTART/route from Unity; player build with game-owned frames/Player.log; live seams; StepLimit-in-frame; user acceptance open.'))
p.write_text(json.dumps(m, indent=2) + '\n', encoding='utf-8')
p = r / 'Doc/Plan.md'; s = p.read_text(encoding='utf-8-sig'); marker = 'Remaining gates, in dependency order:'; assert s.count(marker) == 1 and 'Progress533op:' not in s
s = s.replace(marker, 'Progress533op: the Unity driver continues through OP: LOGO cleanup and OP entry, an owned left click at the first new OP picture, native cancellation/EOF, all equal to the '
              '361 probe evidence; modal frames draw once per new picture while the modal flag is set. Evidence:Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionOp533Manifest.json. '
              'Next:TITLE and GAMESTART from Unity.\n\n' + marker)
p.write_text(s, encoding='utf-8'); print('PASS published UNITYSESSIONOP533;C3 open')
