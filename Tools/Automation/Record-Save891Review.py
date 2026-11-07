"""Record resolved Luna identity/usage and primary review, plus read-only workflow errors."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save891'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
source=Path('C:/Users/patri/.codex/sessions/2026/11/04/rollout-2026-11-04T17-20-02-01a1a75c-3af4-7380-bb1d-68bd9e7396e4.jsonl')
rows=[(n,json.loads(s)) for n,s in enumerate(source.read_text(encoding='utf-8').splitlines(),1)]
meta=next(d['payload'] for _,d in rows if d['type']=='session_meta')
assert meta['agent_path']=='/root/luna891_story_owner_review'
observed=[dict(line=n,model=d['payload'].get('model'),effort=d['payload'].get('effort')) for n,d in rows if d['type']=='turn_context']
assert observed and all(x['model']=='gpt-6-luna' and x['effort']=='low' for x in observed)
usage=[(n,d['payload']['info']) for n,d in rows if d['type']=='event_msg' and d['payload'].get('type')=='token_count' and d['payload'].get('info')][-1]
with (OUT/'delegation-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(task=meta['agent_path'],requestedModel='gpt-6-luna',requestedEffort='low',contextInheritance='none',observed=observed,source=str(source),sha256=sha(source),
    usage=dict(line=usage[0],total=usage[1]['total_token_usage'],last=usage[1]['last_token_usage']),
    division='Primary owns architecture/integration/tests;Luna fresh read-only review of four focused sources while Unity compiles. No child changes or execution;recorded assignment only,no backend/cost/savings claim.',
    primaryReview='Confirmed ordered once-only retirement and no ordinaryframe/adoption/readback. Reviewer uncertainty about generic setup catch not retaining owner is resolved by StoryConstructionOwner888.Dispose catch,which adds this to retained before rethrow. No runtime fault-injection/native parity claim.',
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in ['Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.Story888.cs','Ported Game/Assets/Scripts/Sys4CanonicalStoryRestoreProfile891.cs','Ported Game/Assets/Scripts/Sys4CanonicalRestoreClient832.cs','Tools/Automation/Test-TitleStory888.py']]),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,test,raw,cause in [('path-errors-A.json','891private owner path discovery',
    'Get-Content: Cannot find Ported Game/Assets/Scripts/Sys4CanonicalSession.NativeRestoreOwner824.cs because it does not exist.\nGet-Content: Cannot find Ported Game/Assets/Scripts/Sys4CanonicalMovieStack.Restore817.cs because it does not exist.',
    'Guessed filenames before discovery. Correct source identified by directory rg search:Sys4CanonicalSession.NativeRestoreFrame824.cs. No mutation.'),
    ('python-invocation-error-A.json','891delegation metadata inspection',
    'File "<string>",line1: ... lines=0;\\n\nSyntaxError: unexpected character after line continuation character',
    'Literal escaped newline accidentally passed to python -c. Corrected metadata-only command uses actual one-line code. No rollout or runtime mutation.')]:
    p=OUT/name
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,cause=cause),f,indent=2)
    h['record_failure'](ROOT,dict(test=test,build='read-only source/metadata command',subsystem='workflow',classification='Retained read-only command error',normalized_signature=test,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Verified recorded Luna/low/none assignment and retained review/usage/errors;no backend or acceptance inference.')
