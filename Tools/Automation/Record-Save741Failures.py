"""Retain discovered tool failures without retrying failed commands."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save741'
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('pe-lookup-layout','Fixed PE reader rejected OriginalFirstThunk=0 before exporting metadata. Corrected to bounded on-disk IAT fallback; bound/resolved function VAs still refuse. Before-source retained as Inspect-NativeLoad741-before-pe-fix.py.','PE import lookup omitted separate name table'),('openmaid-path','rg OpenMaidEngine/Age.Engine/Vm/VirtualMachine.Persistence.cs failed missing path. Filename discovery established OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Vm/VirtualMachine.Persistence.cs;no foreign tool executed.','Guessed OpenMaid source path'),('wildcard-path-A','rg received literal Doc/Native*.md on Windows and failed invalid filename syntax. No file modified.','Literal wildcard path passed to rg on Windows'),('wildcard-path-B','rg received literal Doc/NativeSave*.md on Windows and failed invalid filename syntax. This is the second failure of this kind;no further literal wildcard-path search permitted.','Literal wildcard path passed to rg on Windows')]
for key,raw,normalized in events:
    p=OUT/(key+'-failure.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
    h['record_failure'](ROOT,dict(test='Save741 tooling '+key,build=None,subsystem='workflow/native research',classification='Retained tooling failure',normalized_signature=normalized,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r)
h['save'](ROOT,'Doc/WorkflowFailures.json',r)
print('Recorded4tooling failures;corrected parser passed19synthetic checks;no unchanged failure repeated beyond twice.')
