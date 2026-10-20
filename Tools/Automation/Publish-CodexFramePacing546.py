"""546: actual editor pacing achieved; preserve native comparison failures."""
from pathlib import Path
import json, hashlib, statistics, subprocess, sys
r = Path.cwd(); a = r / 'Tools/Artifacts/CombatC3Animated'; run = a / 'CodexBattleOff546C'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.relative_to(r).as_posix(), sha256=hashlib.sha256(p.read_bytes()).hexdigest())
i, rep, t = [read(run / p) for p in ('identity.json', 'canonical-session533.json', 'presentation-timeline.json')]
assert i['status'] == rep['status'] == 'PASS' and rep['gatedFrameMaxMs'] < 33
for s in i['sources']: assert pin(r / s['path'])['sha256'] == s['sha256'].lower(), s['path']
cmp = a / 'CodexBattleOffTimeline546C/battle-off-timeline-comparison.json'
c = read(cmp); assert c['status'] == 'DIFFERENT'
assert [d['id'] for d in c['durations'] if d['status'] == 'DIFFERENT'] == ['dim->cards', 'counter->hit2']
check = subprocess.run([sys.executable, str(r/'Tools/Automation/Frame-Budget-Ledger.py'), 'check', str(run)], capture_output=True, text=True)
assert check.returncode == 0, check.stdout + check.stderr
with (run/'frame-budget-ledger-check.txt').open('x', encoding='utf-8') as f: f.write(check.stdout + check.stderr)
metrics = {k: dict(median=statistics.median(x[k] for x in t['rows']), maximum=max(x[k] for x in t['rows'])) for k in ('captureMs','presentMs','callbackGapMs','passStartGapMs')}
scope = ('546 Codex cover: one actual60Hz editor deadline per callback, skipped missed slots and immediate unpaced rebase; no fabricated time or extra VM ticks. '
         'Focused .NET/Unity proof and546C route/ledger pass; actual pass-start median16.6666ms. Native compact timing remains DIFFERENT at dim/cards and counter/hit2; cadence alone is insufficient.')
reports = [a/'CodexFramePacing546A/Result/result.json',a/'CodexFramePacing546A/execution.json',a/'CodexFramePacing546B/measurement/frame-pacing.json',a/'CodexFramePacing546B/identity.json',
           run/'identity.json',run/'canonical-session533.json',run/'presentation-timeline.json',run/'frame-budget-ledger-check.txt',cmp,
           a/'CodexCompactEventSensitivity-635f4e28-2c23-4338-808d-7635e54a9610/result.json',a/'CodexFramePacingIntegration-94d4eda931394f88a625dd5c0ac5de39/review.json']
failure = r/'Tools/Artifacts/Workflow/Codex546DuplicateLaunchRejected-5bd8a7f47b6640ff8ecf3cee6c231f8a/failure-event.json'
manifest = dict(status='PARTIAL_REAL_60HZ_NATIVE_TIMING_DIFFERENT',scope=scope,metrics=metrics,reports=[pin(p) for p in reports],
                sources=[dict(path=s['path'],sha256=s['sha256'].lower()) for s in i['sources']]+[pin(Path(__file__).resolve())],
                retainedFailures=[pin(run/'failure-event.json'),pin(failure)],failureIds=['3d5d8e49a3e8aa9e908be8ca','402718fe216e5f80945737a6'],
                nativeVisualParity=False,productionFactoryInstalled=False,limitations=[
                    'Driver cadence is measured, not a complete native timing correction. Preserve original event thresholds/intervals.',
                    'BTL actual parsed-input hash and authored event/schedule correlation are absent from old reports; cannot retroactively establish them.',
                    'Participant/damage dependence, wait/dispatch clocks and event anchors require evidence; do not guess phase constants or replay unchanged routes.',
                    'Read-only delegated review mistakenly attempted prior546C command; fresh-directory guard refused before Unity. Failure preserved and worker stopped.',
                    'No new native opcode/production/player/persistence/user acceptance; C3 open/C4 gated.'])
mp=a/'CodexFramePacing546Manifest.json'
with mp.open('x',encoding='utf-8') as f: json.dump(manifest,f,indent=2);f.write('\n')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Actual editor cadence with native timing unresolved (Codex cover)'
assert not any(x['id']==ident for x in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'],scope=scope,stages=dict(native='no new engine contract',oracle='actual timestamp/known deadline checks; existing native video intervals',managed='546A41checks38actualtimestamps scoped pass',unity='546B258syntheticchecks;546C route/ledger pass, timing DIFFERENT',production='not integrated',acceptance='open'),blockers='Effective BTL identity/authored compact event clocks, FB012 split telemetry, FB006 and remaining production/player/persistence/regression/user gates.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
def edit(p,fn):
    with p.open('r',encoding='utf-8',newline='') as f: s=f.read()
    nl='\r\n' if '\r\n' in s else '\n'
    with p.open('w',encoding='utf-8',newline='') as f:f.write(fn(s,nl))
entry=('Progress546: the editor driver now measures a real60Hz deadline cadence (median16.6666ms in546C) with one actual callback/VM pass and skipped missed slots, after41.NET checks and258actualUnity syntheticchecks. '
       'Route/frame ledger pass; original firsthit-counter still overlaps, but dim->cards and counter->hit2 remain DIFFERENT. Cadence-only explanation is insufficient; no native timing acceptance. '
       'Evidence:Tools/Artifacts/CombatC3Animated/CodexFramePacing546Manifest.json. Next:effective BTL/dispatch/event provenance and FB012 focused telemetry, then FB006; no unchanged full-route retry.')
def plan(s,nl):
    marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress546:' not in s
    s=s.replace(marker,entry+nl*2+marker);start=s.index('Next actionable step:');end=s.index(nl,start)
    return s[:start]+('Next actionable step: establish effective BTL input and compact dispatch/timestamp anchors; inspect participant-dependent timing rather than retune constants. '
        'Complete the reviewed FB012 split telemetry/parser/helper build while that individual comparison remains open, then FB006 measured cost. Preserve parked restrictions and all native/production/player/persistence/user gates; continue without waiting for Claude.')+s[end:]
edit(r/'Doc/Plan.md',plan)
section='''
- **546 — actual editor cadence, native timing still open (Codex cover, 2026-10-15).**
  - A focused actual-wall-time pacer fixture passed41checks/38stamps (first/normal/missed/unpaced rebase). Actual Unity synthetic work (~9ms) yielded mean17.87046ms under the old minimum16ms skip versus16.666667ms under deadlines;258checks,128gaps per mode. Every stamp is observed time; late slots are skipped, no catch-up/backdating/extra VM tick.
  - Bytewise integration review confirms only the pacer call/comment/instance and wrapper pin changed. Runtime clocks, VM state/routing, input, renderer and timeout remain unchanged; the existing unpaced D5 predicate stays immediate with rebased next deadline.
  - 546C canonical compact route/ledger PASS,245capture samples, gated maximum25.6239ms. Pass-start median16.6666ms; capture median8.4994ms and Present0.092ms. All31over-target passes ledgered; loading/diagnostic and whole-pass maxima remain separate scopes.
  - Native comparison is still DIFFERENT: dim->cards port[0.366,0.400]s/native[0.2666,0.3332]s; counter->hit2 port[0.684,0.714]s/native[0.5998,0.6664]s. Firsthit->counter overlaps. Failure3d5d8e49a3e8aa9e908be8ca retained. Actual60Hz does not establish full timing parity or its cause.
  - The545Hscalar sensitivity audit kept both anchors unchanged under27±10%threshold combinations; it did not explain the earlier mismatch or justify changing thresholds. Exact parsed BTL input identity/authored dispatch correlation is missing from these run reports. Review parameter dependence and record the missing scalar producer before another instrumented route; do not manufacture native durations.
  - A delegated source-review task erroneously retried the prior546C command. Fresh-directory admission refused before Unity; failure402718fe216e5f80945737a6 retained, old completed run unchanged, worker stopped. New review tasks use isolated context. This is a workflow preflight error, not a platform cybersecurity restriction or native failure.
  - FB012 candidate sources and synthetic parser/ordinary muted transport tests are staged outside the active build, not yet compiled/run. Preserve older protocol unknownness and command/query order. Follow with FB006; composition is already content-cached, so inspect measured costs before another cache. Manifest: `Tools/Artifacts/CombatC3Animated/CodexFramePacing546Manifest.json`. C3 OPEN/C4 gated; no production/player/user acceptance.
'''
def doc(s,nl):
    marker='## Open gate-6 item: isolated live-movie frame stalls';assert s.count(marker)==1 and '**546 —' not in s
    return s.replace(marker,section.replace('\n',nl)+nl+marker)
edit(r/'Doc/CanonicalGameSessionHost.md',doc)
print('Published546 actualcadence; native timing/C3 remain open')
