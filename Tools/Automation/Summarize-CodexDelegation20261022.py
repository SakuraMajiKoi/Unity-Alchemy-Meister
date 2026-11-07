from pathlib import Path
import json,collections,sys
p=Path(sys.argv[1]);out=Path(sys.argv[2]);data=json.loads(p.read_text(encoding='utf-8'));sessions={s['metadata'].get('id'):s for s in data['sessions']};rows=[];guardians=[]
for s in sessions.values():
 meta=s['metadata'];source=meta.get('source',{});sub=source.get('subagent',{}) if isinstance(source,dict) else {}
 if 'other' in sub:guardians.append(dict(id=meta.get('id'),owner=sub['other'],observed=sorted({(t.get('model'),t.get('effort')) for t in s['turns']})));continue
 if 'thread_spawn' not in sub:continue
 spawn=sub['thread_spawn'];parent=sessions.get(spawn.get('parent_thread_id'),{});path=spawn.get('agent_path','');task=path.rsplit('/',1)[-1]
 requests=[x for x in parent.get('requests',[]) if x['tool'].endswith('spawn_agent') and x.get('task_name')==task]
 request=requests[-1] if len(requests)==1 else None
 selection='unknown' if request is None else 'explicit' if request.get('model') else 'full-history inheritance' if request.get('fork_turns')=='all' else 'omitted/unknown resolution'
 observed=sorted({(t.get('model'),t.get('effort',t.get('reasoning_effort',t.get('model_reasoning_effort')))) for t in s['turns']})
 usage=s.get('usage',[]);latest=usage[-1] if usage else {};total=latest.get('total_token_usage',{})
 rows.append(dict(id=meta.get('id'),agent=path,created=meta.get('timestamp'),parent=spawn.get('parent_thread_id'),requestedModel=request.get('model') if request else None,requestedEffort=request.get('reasoning_effort') if request else None,contextMode=request.get('fork_turns','omitted/unknown') if request else 'unknown',selection=selection,requestLine=request.get('line') if request else None,observed=[dict(model=m,effort=e) for m,e in observed],reportedInputTokens=total.get('input_tokens'),reportedCachedInputTokens=total.get('cached_input_tokens'),usageProvenance=latest or None,usageScope='Latest reported cumulative session counter, not distinct context size or a calculated cost' if usage else 'No token_count usage record available',modelViolation=any(m!='gpt-6-luna' for m,e in observed),effortViolation=any(e not in ('low','medium','none','minimal') for m,e in observed),unknownIdentity=not observed))
result=dict(scope=data['scope'],rolloutCount=len(sessions),delegatedAgents=rows,platformGuardians=guardians,summary=dict(delegated=len(rows),nonLuna=sum(x['modelViolation'] for x in rows),aboveMedium=sum(x['effortViolation'] for x in rows),unknownModel=sum(x['unknownIdentity'] for x in rows),guardianCount=len(guardians)),limits='Observed model/effort means recorded turn_context, not provider-side physical backend attestation. Existing configurations are current snapshots; historical configuration changes are unknown. Earlier use is compared to the new policy, not asserted to violate a rule already in force.')
out.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8');print(json.dumps(result['summary']))
for row in rows:
 print(json.dumps({k:row[k] for k in ('id','agent','requestedModel','requestedEffort','selection','observed')}))
