"""Retain resolved Luna identity/usage and primary review of the bounded findings."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save837'
p=Path('C:/Users/patri/.codex/sessions/2026/10/29/rollout-2026-10-29T13-42-33-01a187ae-f817-7780-823f-f05e71eab35d.jsonl')
rows=[(i,json.loads(line)) for i,line in enumerate(p.open(encoding='utf-8'),1)]
contexts=[(i,x['payload']) for i,x in rows if x['type']=='turn_context']
assert contexts and all(c['model']=='gpt-6-luna' and c['effort'] in ('low','medium') for _,c in contexts)
meta=next(x['payload'] for _,x in rows if x['type']=='session_meta');assert meta['agent_path']=='/root/luna837_map_action_review'
usage=[(i,x['payload']['info']) for i,x in rows if x['type']=='event_msg' and x['payload'].get('type')=='token_count' and x['payload'].get('info')]
last=usage[-1] if usage else None
with (OUT/'delegation-review-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(requested=dict(model='gpt-6-luna',reasoningEffort='low',contextInheritance='none',freshMinimal=True),
        observed=dict(session=meta['id'],agent=meta['agent_path'],models=[dict(line=i,model=c['model'],effort=c['effort']) for i,c in contexts],
            usageLine=last[0] if last else None,totalTokenUsage=last[1].get('total_token_usage') if last else None,lastTokenUsage=last[1].get('last_token_usage') if last else None,
            provenance=str(p),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope='Resolved turn_context proves recorded assignment, not physical backend. Counters are recorded cumulative/last-turn values, not inferred cost or savings.'),
        task='Read-only source review for one source-proven ordinary Map Mode action and prerequisites; no edits, tests, processes, children or protected output.',
        findings='Correctly identifies Town-only834driver and ALLMAP1CB0/mode2/region inverse table/selector/TownBAC source contract. Notes supplied hypothetical document name absent; source path discovery succeeded.',
        primaryReview='Accepted source/readiness/admission findings. Rejected the conclusion that a Map→Town navigation action cannot count as ordinary gameplay; source-derived region/selector navigation with mode2→3 and unchanged saved day is a meaningful ordinary action. No missing native contract established by that inference. Implementation reuses existing CanonicalMap681 fixture rather than inventing coordinates.',
        limits='Luna review does not prove restored image/input/runtime integration or native acceptance. Primary independently read source and owns tests/acceptance; no new task assigned after completion.'),f,indent=2);f.write('\n')
print('Verified fresh Luna/low turn_context; recorded available input/cached token counters and primary correction.')
