"""Begin a preserved, private caller-to-candidate integration milestone."""
from pathlib import Path
import json,runpy,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save737';OUT.mkdir(exist_ok=False)
def create(name,value):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text());assert d['document_version']==25
create('checklist-before.json',d)
d.update(document_version=26,session='20261026-737',session_status='Private actual caller-to-candidate integration in progress; all inherited requirements retained; no adoption or gameplay acceptance.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
create('risk.json',dict(question='At the exact guarded Title SAVE05 1A1 boundary, capture current managed audio/timer without backend calls, prepare733 and execute its admitted prefix with fresh muted Sound/graphics owners. Preserve active VM and B7 refusal.',reuse='Frozen736 caller and default rejection;733 preparation;729 physical owner/prefix;730 immutable snapshots. Changed contract is their actual caller integration, requiring headless and fresh Unity proof.',delegation='Primary owns coupled VM execution lease, audio/device lifetime and acceptance. No subagent spawned.',scope='Guarded development diagnostic only; no protected source resolution, pixel export, voice playback, original writes or active-session adoption.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
errors=[('literal-wildcard-before-compaction','rg passed Sys4Vm* as literal Windows path; error123; corrected by directory/glob filter'),('missing-test-path','Read of guessed NativeSaveOwner729Tests.cs failed; actual NativeSaveSeOwner729Tests.cs discovered'),('literal-wildcard729','rg passed *729* as literal Windows path; error123; corrected by discovered filename'),('missing-graphics-path','Search included guessed Sys4Vm.NativeSaveInitialization722.cs; actual Sys4Vm.NativeSaveGraphics722.cs discovered'),('powershell-quoting','Unquoted Ported\\ Game path rejected by PowerShell; corrected with single-quoted literal path')]
for name,raw in errors:
    create(name+'.json',dict(raw=raw,scope='Read-only tool invocation failure; no runtime effects.'))
    p=OUT/(name+'.json')
    print(h['record_failure'](ROOT,dict(test='Save737 discovery',build=None,subsystem='workflow',classification='Tool invocation failure',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),registry))
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
