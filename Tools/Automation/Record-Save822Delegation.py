"""Sanitized requested/observed assignment and available usage; no transcript/content export."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2]
p=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T21-00-57-01a18419-fba6-7032-a115-4c108f0c6b0f.jsonl')
observed=[];usage=[];meta=None
for line,raw in enumerate(p.open(encoding='utf-8'),1):
    r=json.loads(raw);d=r.get('payload',{})
    if r['type']=='session_meta':meta={k:d.get(k) for k in ('id','parent_thread_id','agent_path','timestamp','thread_source')}
    if r['type']=='turn_context':observed.append(dict(line=line,model=d.get('model'),effort=d.get('effort')))
    if r['type']=='event_msg' and d.get('type')=='token_count' and d.get('info'):
        usage.append(dict(line=line,total=d['info'].get('total_token_usage'),last=d['info'].get('last_token_usage')))
assert observed and all(x['model']=='gpt-6-luna' and x['effort']=='low' for x in observed)
result=dict(requested=dict(model='gpt-6-luna',reasoningEffort='low',contextInheritance='none; one focused source-review followup'),
    metadata=meta,source=str(p),observed=observed,usage=usage[-1] if usage else None,
    verified='Recorded turn_context assignment only; model provenance in base_instructions is not resolved assignment. No physical backend/cost/savings assertion.',
    result='Read-only review found cold ADV support reads outside the source cache/budget; primary integrated guarded immutable support reader821. Followup found no concrete regression. Review not native/runtime oracle; no files/processes/tests run by delegate.',
    division='Luna bounded independent source/safety review; primary owns integration, font failure diagnosis, edits/build/exact-binary/Unity acceptance.')
with (ROOT/'Tools/Artifacts/Save822/delegation-review-A.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps(dict(observed=observed,usage=result['usage'],metadata=meta)))
