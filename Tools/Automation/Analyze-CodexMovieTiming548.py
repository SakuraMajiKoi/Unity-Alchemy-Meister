"""Recover completed failed run after worker quota; preserve diagnostic scope."""
from pathlib import Path
import hashlib,json,subprocess,sys,statistics,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexBattle548C';out=a/('CodexMovieTiming548Analysis-'+uuid.uuid4().hex);out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
rep=read(run/'canonical-session533.json');t=read(run/'presentation-timeline.json');identity=read(run/'identity.json');plan=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-movie-timing-548c.json')
assert rep['status']==identity['status']=='FAIL' and rep['gatedFrameMaxMs']==86.5473
assert all(pin(r/x['path'])['sha256']==x['sha256'].lower() for x in plan['source_pins'])
assert all(pin(r/name)['sha256']==h.lower() for name,h in zip(identity['protectedPaths'],identity['protectedHashes']))
rows=[x for x in rep['slowFrames'] if not x.get('loading') and min(x['ms'],x.get('maxGapMs',x['ms']))>=33];assert len(rows)==1
assert len(t['inputs'])==1 and t['inputs'][0]['sha256']=='8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404'
measurements=[]
for line in t['movieTiming']:
    if not line.startswith('movie_timing='):continue
    fields={}
    for part in line.split(':'):
        if '=' in part:k,v=part.split('=',1)
        else:
            for k in ['first_render_ms','submitted_clock','scheduled_clock','run_post_current_ms','run_post_stop_ms','run_post_rate_ms','run_worker_ms','run_ack_ms','run_mute_ms','start_clock','system_clock','submit_ms','resource','surface','run_ms','delay']:
                if part.startswith(k):v=part[len(k):];break
            else:raise AssertionError(part)
        fields[k]=v
    measurements.append(fields)
battle=[x for x in measurements if int(x['resource'])<17000]
stats={k:dict(minimum=min(float(x[k]) for x in battle),maximum=max(float(x[k]) for x in battle),median=statistics.median(float(x[k]) for x in battle)) for k in ['run_ms','run_ack_ms','run_worker_ms','run_mute_ms']}
overheads=[float(x['run_ack_ms'])-float(x['run_ms']) for x in battle]
stats['ackMinusRunMs']=dict(minimum=min(overheads),maximum=max(overheads),median=statistics.median(overheads))
assert len(battle)==9 and all(x[k]=='unknown' for x in battle for k in ['run_post_current_ms','run_post_stop_ms','run_post_rate_ms'])
counts={hex(op):sum(x['opcode']==op for x in t['timedPoints']) for op in [0xd3,0xd4,0xd5]}
save(out/'result.json',dict(status='FAILED_GAMEPLAY_GATE_DIAGNOSTICS_ONLY',sourcePinsStable=True,protectedPinsStable=True,seconds=identity['seconds'],fieldReturnPass=rep['fieldReturnPass'],captures=len(t['rows']),parsedInput=t['inputs'][0],timedPointCounts=counts,movieMeasurements=measurements,battleRunStats=stats,failedFrames=rows,
 findings=['Actual battle COM Run durations29.993..42.016ms and acknowledgment30.546..53.064ms measured separately. Post-query triple is absent/unexecuted for command13, not measured0.',
 'Per-call acknowledgment-minus-Run is queue/pipe/native dispatch and host continuation work plus rounding; no attribution to one substage without more telemetry. Gain wait precedes submission and is excluded.',
 'Prior155-186ms exchange-gap event and current per-call samples have different endpoints; do not subtract/add blindly or claim complete delay correction.',
 'First-render helper and host submission absolute timestamp epochs are not proved identical. Do not subtract first_render_ms from submit_ms; relative durations remain within their own clock.',
 'One active86.5473ms displayed frame fails33ms, with69.2009ms soundload and222 exchanges recorded. Main-thread CPU26.564ms does not establish the cause of the remaining wall interval or exclude helper work.',
 'Route reached FIELD; native timeline comparator admission requires PASS, so do not relabel this report or claim native timing acceptance. No unchanged route retry.'],
 reports=[pin(run/x) for x in ['identity.json','canonical-session533.json','presentation-timeline.json','frame-budget-ledger-check.txt']],
 limits='Worker quota stopped final delivery after completed owned wrapper; root recovered immutable reports. Primary tools remain available; no root unavailability inferred. Native/player/rendered/acceptance still open.'))
failure=out/'failure.txt';failure.write_text((r/'Tools/Artifacts/Workflow/CodexC020MovieTiming548C/unity-animated-split-telemetry.log').read_text(encoding='utf-8')+'\nFailed active-frame record:\n'+json.dumps(rows,indent=2)+'\n',encoding='utf-8')
ev=dict(test='Unity548 animated KMB5 integration frame gate',build=None,subsystem='C3 active BTL sound/frame latency',classification='actual Unity hard-frame gate failure',normalized_signature='BTL21C49E8 active86.5473ms with soundload69.2009ms and222exchanges',raw_signature=rep['failure'],evidence=pin(failure),measurements=dict(gatedFrameMaxMs=rep['gatedFrameMaxMs'],loading=False,sourcePinsStable=True),manifests=[])
save(out/'failure-event.json',ev)
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],capture_output=True,text=True);(out/'registration.txt').write_text(p.stdout+p.stderr,encoding='utf-8');assert p.returncode==0,p.stdout+p.stderr
quota=out/'worker-quota.txt';quota.write_text('Both /root/compact_authored_gate_review and /root/movie_timing548_unity ended their last turns with:\nAgent errored: You\u2019ve hit your usage limit. Upgrade to Pro (https://chatgpt.com/explore/pro), visit https://chatgpt.com/settings/usage to purchase more credits or try again at 6:18 PM.\n\nNo replacement worker or quota probe was launched.548 Unity had completed before this notification; primary recovered its FAIL artifacts. A quota failure is not a platform cybersecurity restriction or a game failure.\n',encoding='utf-8')
print(out.relative_to(r));print(p.stdout.strip());print(json.dumps(stats))
