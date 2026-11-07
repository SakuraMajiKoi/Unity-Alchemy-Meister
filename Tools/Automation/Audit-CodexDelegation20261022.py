"""Read-only rollout metadata audit. Never export prompts, messages or credentials."""
from pathlib import Path
import json,hashlib,sys,collections
root=Path.cwd();out=root/sys.argv[1];out.mkdir(parents=True,exist_ok=False)
sessions=Path('C:/Users/patri/.codex/sessions');records=[];bad=[]
for path in sorted(sessions.rglob('*.jsonl')):
 if path.parent.parent.name!='10' or int(path.parent.name)<12:continue
 with path.open('rb') as f:
  first=f.readline()
  try:meta=json.loads(first).get('payload',{})
  except (ValueError,UnicodeError):continue
  if str(meta.get('cwd','')).lower()!=str(root).lower():continue
  digest=hashlib.sha256();digest.update(first);length=len(first)
  turns=[];spawns=[];links=[];usage=[];types=collections.Counter()
  for line_no,line in enumerate(f,2):
   digest.update(line);length+=len(line)
   try:d=json.loads(line)
   except (ValueError,UnicodeError):bad.append({'file':str(path),'line':line_no});continue
   typ=d.get('type');p=d.get('payload',{});types[typ]+=1
   if typ=='event_msg' and isinstance(p,dict) and p.get('type')=='token_count':
    info=p.get('info') or {};values={}
    for scope in ('total_token_usage','last_token_usage'):
     raw=info.get(scope)
     if isinstance(raw,dict):values[scope]={k:raw.get(k) for k in ('input_tokens','cached_input_tokens','output_tokens','reasoning_output_tokens','total_tokens')}
    if values:usage.append(dict(line=line_no,timestamp=d.get('timestamp'),**values))
   if typ=='turn_context':
    turns.append(dict(line=line_no,timestamp=d.get('timestamp'),**{k:p[k] for k in ('model','effort','reasoning_effort','model_reasoning_effort','collaboration_mode') if k in p and k!='collaboration_mode'}))
   if typ=='response_item' and isinstance(p,dict) and p.get('type')=='function_call' and str(p.get('name','')).split('.')[-1] in ('spawn_agent','followup_task'):
    try:a=json.loads(p.get('arguments','{}'))
    except ValueError:a={}
    item=dict(line=line_no,timestamp=d.get('timestamp'),tool=p['name'],call_id=p.get('call_id'),**{k:a[k] for k in ('task_name','model','reasoning_effort','fork_turns','target') if k in a})
    spawns.append(item)
   if typ=='response_item' and isinstance(p,dict) and p.get('type')=='function_call_output' and any(s.get('call_id')==p.get('call_id') for s in spawns):
    try:value=json.loads(p.get('output','{}'))
    except (ValueError,TypeError):value={}
    if isinstance(value,dict):links.append(dict(call_id=p.get('call_id'),**{k:value[k] for k in ('agent_id','task_name','status','thread_id') if k in value}))
 record=dict(file=str(path),prefixBytes=length,prefixSha256=digest.hexdigest(),metadata={k:meta[k] for k in ('id','session_id','parent_thread_id','timestamp','originator','cli_version','source','thread_source','history_mode','subagent_history_start_ordinal') if k in meta},turns=turns,requests=spawns,spawnResults=links,usage=usage,recordTypes=dict(types))
 records.append(record)
result=dict(scope='Workspace rollouts created Oct12–22, metadata only; append-only prefixes hashed at read time. Recorded session model is not physical backend attestation. Platform guardian distinguished from requested collaboration agents.',sessions=records,parseFailures=bad)
(out/'rollout-metadata.json').write_text(json.dumps(result,indent=2)+'\n')
for x in records:
 counts=collections.Counter((t.get('model','unknown'),t.get('effort',t.get('reasoning_effort',t.get('model_reasoning_effort','unknown')))) for t in x['turns'])
 print(json.dumps(dict(id=x['metadata'].get('id'),source=x['metadata'].get('source'),parent=x['metadata'].get('parent_thread_id'),models=[dict(model=k[0],effort=k[1],turns=v) for k,v in counts.items()],requests=x['requests'],spawnResults=x['spawnResults'])))
print(json.dumps(dict(sessions=len(records),parseFailures=len(bad),artifact=str(out/'rollout-metadata.json'))))
