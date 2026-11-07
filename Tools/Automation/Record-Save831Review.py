"""Record only resolved child identity and reported counters;never infer backend or savings."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save831'
p=Path('C:/Users/patri/.codex/sessions/2026/10/29/rollout-2026-10-29T07-48-27-01a1866a-c95b-7161-ae11-31c13e307444.jsonl')
contexts=[];usage=[];session=None
for i,line in enumerate(p.open(encoding='utf-8'),1):
    d=json.loads(line);v=d.get('payload',{})
    if d.get('type')=='session_meta':session=dict(line=i,id=v['id'],source=v.get('source'))
    if d.get('type')=='turn_context':contexts.append(dict(line=i,model=v.get('model'),effort=v.get('effort')))
    if d.get('type')=='event_msg' and v.get('type')=='token_count' and v.get('info'):usage.append(dict(line=i,info=v['info']))
assert session['source']['subagent']['thread_spawn']['agent_path']=='/root/luna831_game_join_review'
assert contexts and all(x['model']=='gpt-6-luna' and x['effort']=='low' for x in contexts)
last=usage[-1] if usage else None
d=dict(requested=dict(model='gpt-6-luna',reasoning_effort='low',fork_turns='none',task='/root/luna831_game_join_review'),
    observed=contexts,session=session,rollout=str(p),reportedUsage=last,
    metricsReason='Reported cumulative and last-token counters retained verbatim;input/cached tokens are not estimated cost or savings. Null if unavailable. Followup stays in same focused child context.',
    task='Bounded read-only GameSession/source review;fresh minimal context;primary owns architecture/implementation/tests/final acceptance.',
    finding='Strict exactVFS/freshhostepoch;clock/input/audio seams must bind game.NativeInputOrdinal beforefactory;normalTick budgets preserveinputordinal;publiccandidateguard/save/refusal andretirement remain. Optionalpath reviewed afterimplementation;final findings retained separately.',
    limits='Resolved turn_context proves recorded assignment,not physicalbackend. No independent native/runtime acceptance or tests by reviewer.')
dest=OUT/'delegation-review-A.json'
with dest.open('x') as f:json.dump(d,f,indent=2);f.write('\n')
print(json.dumps(dict(observed=contexts,usageLine=last['line'] if last else None,artifact=dest.relative_to(ROOT).as_posix())))
