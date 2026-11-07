"""Preserve source boundaries, delegated review metadata and tooling failures."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2]; OUT=ROOT/'Tools/Artifacts/Save767'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
log=Path('C:/Users/patri/.codex/sessions/2026/10/27/rollout-2026-10-27T16-42-48-01a17e07-4621-7711-822e-ccd9472dce70.jsonl')
rows=[(i,json.loads(s)) for i,s in enumerate(log.open(encoding='utf-8'),1)]
contexts=[dict(line=i,model=r['payload'].get('model'),reasoningEffort=r['payload'].get('effort')) for i,r in rows if r['type']=='turn_context']
assert all(r['model']=='gpt-6-luna' and r['reasoningEffort']=='low' for r in contexts)
usage=next(dict(line=i,info=r['payload']['info']) for i,r in reversed(rows) if r['type']=='event_msg' and r['payload'].get('type')=='token_count')
create(OUT/'delegation-review-A.json',dict(agent='/root/luna765_route_check',requestedModel='gpt-6-luna',requestedReasoningEffort='low',contextInheritance='none at spawn; focused child-context followup, no primary history',rollout=str(log),observed=contexts,usage=usage,scope='Read-only M09 integration/counterexample review. Recorded assignment, not physical backend attestation.',findings=['Strict raw-byte CP932 decode/reencode equality before mutation.','Whole-input validation, canonical map ownership, same-thread fresh one-shot binding before authored consumers.','Integer reset/string upsert asymmetry requires fresh-only scope; repeated-load lifecycle remains separate.','No hidden backup refresh, numbered-global writes, candidate/adoption bypass or mutable input aliases.','Component passes do not close unchanged integration acceptance target.']))
before=OUT/'Before';before.mkdir()
paths=['Sys4CanonicalSessionCore.cs','Sys4CanonicalBootstrapClient.cs','Sys4CanonicalSession.cs','Sys4Vm.cs','Sys4NativeSharedSnapshot762.cs','Sys4Vm.NativeSavedShared762.cs','Sys4NativeShared710.cs','Sys4NativeSharedVariables710.cs','Sys4NativeSaveContainer710.cs','Sys4TextEncoding.cs']
pins=[]
for name in paths:
    p=ROOT/'Ported Game/Assets/Scripts'/name;shutil.copyfile(p,before/name);pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
create(OUT/'before-source-pins.json',pins)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('missing-container-path','Get-Content guessed Sys4NativeContainer710.cs failed: Cannot find path. Existing discovered source is Sys4NativeSaveContainer710.cs. No retry or mutation.','Guessed native container filename'),('literal-rg-wildcards','rg received literal Tools/Artifacts/Save761/native-review*.json and Save760/native-review*.json; Windows invalid filename syntax. No retry; direct pinned graph lookup used instead. This repeats a known tooling family, not a native/runtime failure.','Literal wildcard path passed to rg on Windows')]
for key,raw,signature in events:
    p=OUT/(key+'-failure.json');create(p,dict(raw=raw))
    h['record_failure'](ROOT,dict(test='Save767 tooling '+key,build=None,subsystem='workflow/native research',classification='Retained tooling failure',normalized_signature=signature,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('767 sources preserved; Luna/low recorded assignment verified; two tooling failures retained, no native/runtime test run.')
