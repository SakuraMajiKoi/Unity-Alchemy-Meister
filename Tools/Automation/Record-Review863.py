"""Record available resolved routing/usage for the interrupted read-only review."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];path=Path('C:/Users/patri/.codex/sessions/2026/10/30/rollout-2026-10-30T17-32-41-01a18da8-0496-7653-8e3f-7585166cecb8.jsonl')
data=dict(agent='/root/luna863_minimap_release',requestedModel='gpt-6-luna',requestedEffort='low',contextInheritance='none',observed=[],usage=None,source=None,limitation='Agent no longer listed after continuation;no follow-up or additional delegation. Primary owns diagnosis/implementation and all tests. No child edits/tests/native collection accepted.')
if path.is_file():
    usage=[];meta=None;final=[]
    for n,line in enumerate(path.read_text(encoding='utf-8').splitlines(),1):
        r=json.loads(line);p=r.get('payload',{})
        if r.get('type')=='session_meta':meta=p
        if r.get('type')=='turn_context':data['observed'].append(dict(line=n,model=p.get('model'),effort=p.get('effort')))
        if r.get('type')=='event_msg' and p.get('type')=='token_count' and p.get('info'):usage.append(dict(line=n,total=p['info'].get('total_token_usage'),last=p['info'].get('last_token_usage')))
        if r.get('type')=='response_item' and p.get('role')=='assistant' and p.get('phase')=='final_answer':final.append(dict(line=n,text='\n'.join(x.get('text','') for x in p.get('content',[]) if x.get('type')=='output_text')))
    assert meta and meta.get('agent_path')==data['agent']
    assert all(x['model']=='gpt-6-luna' and x['effort'] in ('low','medium') for x in data['observed'])
    data.update(source=dict(path=str(path),sha256=hashlib.sha256(path.read_bytes()).hexdigest()),usage=usage[-1:] or None,retainedFinal=final[-1:] or None)
with (ROOT/'Tools/Artifacts/Save863/delegation-observation-A.json').open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
print(json.dumps(dict(observed=data['observed'],usageAvailable=data['usage'] is not None,finalAvailable=bool(data.get('retainedFinal')),scope='Recorded assignment/usage only;no physical backend/cost or correctness inference.')))
