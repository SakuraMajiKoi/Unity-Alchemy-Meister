"""Finish848after retained stable-ID collision;never reuse an existing requirement ID."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save848'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text())['requirements'];assert max(int(r['id'][1:]) for r in rows if r['id'].startswith('V'))==12
failures=[('id-collision-A.json','848requirement ID allocation','V09already exists;Start848refused before checklist write','Allocate next stable V13;preserve existing V09identity/admission requirement. Original partial848evidence remains unchanged.'),
    ('failed-dependent-build-A.json','848dependent build after preparation failure','Python could not open Build-Save848.py after failed Start848','Do not run dependent steps after nonzero exit;finish metadata/tool preparation then exit-gate build. No build/player executed.'),
    ('missing-instruction-path-A.json','848instruction source search','rg reported guessed Sys4Instruction.cs does not exist','Discovery found Sys4Instruction in Sys4ScriptParser.cs;correct source read;no retry of guessed path.')]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,test,raw,correction in failures:
    p=OUT/name
    with p.open('x') as f:json.dump(dict(status='RETAINED_WORKFLOW_FAILURE',raw=raw,correction=correction),f,indent=2);f.write('\n')
    h['record_failure'](ROOT,dict(test=test,build='pre848',subsystem='workflow',classification='Retained preparation/dependency/path failure;corrected before build',normalized_signature=raw,raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
source=(ROOT/'Tools/Automation/Start-Save848.py').read_text();tail=source[source.index('d=json.loads'):].replace('V09','V13')
exec(compile(tail,str(ROOT/'Tools/Automation/Start-Save848.py')+' correctedV13','exec'))
