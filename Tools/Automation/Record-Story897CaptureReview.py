"""Record verified Luna routing and independently checked live readback gap."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save896'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
source=Path('C:/Users/patri/.codex/sessions/2026/11/04/rollout-2026-11-04T20-11-52-01a1a7f9-8f27-7ae3-89d0-ffbcd16ce0f1.jsonl')
rows=[(n,json.loads(s)) for n,s in enumerate(source.read_text(encoding='utf-8').splitlines(),1)]
meta=next(d['payload'] for n,d in rows if d['type']=='session_meta');assert meta['agent_path']=='/root/luna897_live_capture_audit'
observed=[dict(line=n,model=d['payload'].get('model'),effort=d['payload'].get('effort')) for n,d in rows if d['type']=='turn_context'];assert observed and all(x['model']=='gpt-6-luna' and x['effort']=='low' for x in observed)
usage=[(n,d['payload']['info']) for n,d in rows if d['type']=='event_msg' and d['payload'].get('type')=='token_count' and d['payload'].get('info')][-1]
with (OUT/'live-capture-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(task=meta['agent_path'],requestedModel='gpt-6-luna',requestedEffort='low',contextInheritance='none',observed=observed,source=str(source),sha256=sha(source),usage=dict(line=usage[0],total=usage[1]['total_token_usage'],last=usage[1]['last_token_usage']),
    primaryReview='Independently read Sys4CanonicalRestoreUnity834.Prepare:livepresenter byte callback unconditionally Raster.Reads. PrivateWitness828already checks storyguard. Driver consumes witnesscopies;Fieldonlyminimap special path not admitted tostory. New live mode1adoption must stay refused until guarded pre-readback routing/normalUpdate proof. No global readback graph-completeness claim.',
    scope='Fresh read-only focused capture-path audit while primary integration work continued;no child edits/execution. Recorded assignment only,no physicalbackend/cost/savings claim.',evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in ['Ported Game/Assets/Scripts/Sys4CanonicalRestoreUnity834.cs','Ported Game/Assets/Scripts/Sys4CanonicalSession.NativeRestoreWitness828.cs','Ported Game/Assets/Scripts/Sys4CanonicalRestoreStoryGuard892.cs']]),f,indent=2)
pins=[('Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE66.DAT','81faf2ed71457d23e5fcfceaf7350e73d7e93bc31c6103a1f3fd8b999a0ae07f'),('Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI','80572ef02779de243a612401d857843aabfbe45d4f10687b7d291c409f697f50')]
assert all(sha(ROOT/p)==expected for p,expected in pins)
with (OUT/'original-inputs-after-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_IMMUTABLE_SELECTED_INPUTS_UNCHANGED',pins=[dict(path=p,sha256=s) for p,s in pins]),f,indent=2)
print('Verified Luna/low/none and usage;live capture gap confirmed;original66DAT/INI unchanged.')
