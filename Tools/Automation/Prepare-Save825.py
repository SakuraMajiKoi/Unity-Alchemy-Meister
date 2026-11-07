"""Correct the private probe's CPU-count deadline; preserve actual authored short sleep and all failures."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save825';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save824.py').read_text().replace('Save824','Save825').replace('BUILT824','BUILT825').replace('frozen824','frozen825')
    with (ROOT/f'Tools/Automation/{name}-Save825.py').open('x',encoding='utf-8') as f:f.write(s)
prior=json.loads((ROOT/'Tools/Artifacts/Save824/VerifiedA/frame824/restore-frame824.json').read_text())
assert prior['status']=='BOUNDED_NOT_READY' and prior['FrameCount']==5000 and prior['milliseconds']<100
assert all(p['StopLabel']=='native-short-sleep-pending' for p in prior['passes'])
(OUT/'intent-A.json').write_text(json.dumps(dict(changes='Probe-only: elapsed10s deadline replaces CPU-speed5000poll cap; empty authored-sleep polls yield to existing worker and publish no new frame',
    evidence=dict(previousMilliseconds=prior['milliseconds'],previousPasses=prior['FrameCount'],previousStop=prior['passes'][-1]),
    runtime='No native clock/duration/state/owner/adoption/writer change; canonical interpreter and default public candidate guard unchanged',
    test='Frozen selected genuine Map/Town bounded private frame/draw; runtime failures stay failures, not expected passes',
    acceptance='Headless synthetic-caller integration only; actual Unity/ordinary interaction/native/2s/33ms/C3 separate'),indent=2)+'\n')
# Resume invalidated the old PTY handle. Use retained final artifacts, never
# rerun or pretend the unavailable poll returned the final process result.
failure=OUT/'completed-session-poll-failure-A.json'
failure.write_text(json.dumps(dict(status='FAIL_TOOL_POLL',cell='write_stdin',sessionId=19733,
    raw='Unknown process id 19733',correction='Read final Save824/VerifiedA/failure.json and complete emitted diagnostic block. No rerun.',
    scope='Tool session unavailable after user continuation/environment refresh; no game-state change'),indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save825 resumed process result retrieval',build='Save824-frozen',subsystem='workflow',classification='Completed/unavailable tool-session poll',
    normalized_signature='Unknown process id19733 on resume',raw_signature='write_stdin failed: Unknown process id 19733',
    evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T21-26-17-01a18431-2b7c-7781-9e22-7b82dd3ea3a0.jsonl');models=[];usage=None
for n,line in enumerate(rollout.open(encoding='utf-8'),1):
    d=json.loads(line);p=d.get('payload',{})
    if d['type']=='turn_context':models.append(dict(line=n,model=p.get('model'),effort=p.get('effort')))
    if d['type']=='event_msg' and p.get('type')=='token_count' and p.get('info'):usage=dict(line=n,info=p['info'])
assert models and all(m['model']=='gpt-6-luna' and m['effort']=='low' for m in models)
(OUT/'delegation-review-A.json').write_text(json.dumps(dict(requestedModel='gpt-6-luna',requestedEffort='low',contextInheritance='none',source=str(rollout),observed=models,
    usage=usage,usageUnavailableReason='No token_count in available child rollout' if usage is None else None,
    outcome='Review session no longer present in collaboration tree after environment refresh; no completed findings returned. Primary continues source review and tests; no substitute model or claimed independent acceptance.'),indent=2)+'\n')
print('Prepared825 elapsed-time/cooperative-wait harness correction;824failure and unavailable poll retained.')
