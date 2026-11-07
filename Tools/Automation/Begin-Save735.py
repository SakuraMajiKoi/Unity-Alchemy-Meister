"""Retain the735 baseline and bounded thumbnail contract before implementation."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save735';OUT.mkdir(exist_ok=False)
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text());assert d['document_version']==21
create('checklist-before.json',d)
d.update(document_version=22,session='20261026-735',session_status='Guarded native1AFthumbnail resource ownership work; baseline78outstanding. Full load/adoption/readiness not accepted.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
create('risk.json',dict(question='Reach actual populated Title-load menu past1AF with header-only opaque producer and native47B700replace order; no real thumbnail pixels.',
    contract='DrawMode1only; native1AFopen before destination evaluation; release A5A8 destination before parsing, construct/publish before initialize. Preserve718/71C/728descriptors and movie bank. Other SAVE guards stay active.',
    delegation='Primary owns coupled native/VM/graphics integration. No new delegated session; no unverified agent resumed.',
    acceptance='Synthetic lifecycle/VM ordering; original header-only metadata; fresh once-built guarded Unity input route. No shipping writes/adoption or protected pixels. F07 remains open until full presentation/native acceptance.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
for n,path in enumerate(['Plan.md','Ported Game/Assets/Scripts/Sys4NativeSurfaceGeometryRegistry.cs'],1):
    raw='Get-Content: Cannot find path '+path+' because it does not exist.'
    create('lookup-failure-'+str(n)+'.json',dict(raw=raw,scope='Read-only failed lookup; corrected with existing Doc/Plan.md and discovered Sys4NativeSurfaceGeometry.cs.'))
    p=OUT/('lookup-failure-'+str(n)+'.json')
    print(h['record_failure'](ROOT,dict(test='Save735 source discovery',build=None,subsystem='workflow',classification='Tool invocation failure',normalized_signature='Undiscovered source path',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),registry))
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
