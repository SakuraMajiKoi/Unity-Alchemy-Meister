"""Freeze a bounded, content-neutral story source-initialization probe."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save879'
OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
result=ROOT/'Tools/Artifacts/Save878/VerifiedA/execution.json'
assert json.loads(result.read_text())['status']=='PASS_SAVED_SECONDARY_RESOURCE_CONSTRUCTION_ONLY'
intent=dict(reason='878saved secondary row construction passed11pure+6physical checks. Now execute only the existing bounded callback/sequential source initialization interpreter against the same selected66metadata. Stop before any ordinary frame;retain all source/refusal/quarantine/adoption guards.',
    changes=['Test-only source initialization driver879;production resource implementation877unchanged.'],
    evidence=[dict(path=result.relative_to(ROOT).as_posix(),sha256=sha(result))],
    scope='Source-initializer numeric control metadata and reached marker only. No scene text/CG/voice output,ordinary frame/input/active replacement or native/gameplay acceptance. Current verified user player remains875.')
(OUT/'test-intent-A.json').write_text(json.dumps(intent,indent=2)+'\n')
for kind in ('Build','Verify'):
    source=(ROOT/f'Tools/Automation/{kind}-Save878.py').read_text().replace('Save878','Save879').replace('BUILT878','BUILT879')
    if kind=='Build':
        lines=source.splitlines()
        for n,line in enumerate(lines):
            if "create('intent.json',dict(scope=" in line:
                lines[n]="    create('intent.json',dict(scope="+repr(intent['reason']+' '+intent['scope'])+",sources=pins))"
        source='\n'.join(lines)+'\n'
    else:
        source=source.replace("[('reloadPlan','--saved-image-reload877'),('resourceOnly','--saved-image-physical877')]","[('sourceInitialization','--restore-story-initialization879')]")
        source=source.replace('PASS_SAVED_SECONDARY_RESOURCE_CONSTRUCTION_ONLY','PASS_STORY_SOURCE_INITIALIZATION_ONLY')
        source=source.replace('First frozen878saved-image plan and physical construction only. Owned hidden D3D/Sound/Timing in normal context;no scene source execution/frame/capture/voice or protected output. No rebuild/adoption/gameplay acceptance.',intent['reason']+' '+intent['scope'])
    with (ROOT/f'Tools/Automation/{kind}-Save879.py').open('x',encoding='utf-8') as f:f.write(source)
failure=dict(raw='rg: Ported Game/Assets/Scripts/Sys4Vm.NativeLoad*.cs: The filename, directory name, or volume label syntax is incorrect. (os error 123)',cause='Literal PowerShell file argument contained wildcard instead of rg directory plus -g. Other exact-file searches completed;no files mutated.',correction='Use rg directory plus -g filters or discovered exact paths.')
p=OUT/'lookup-failure-A.json';p.write_text(json.dumps(failure,indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='879source path search',build='metadata-only',subsystem='workflow',classification='Retained invalid literal glob',normalized_signature=failure['raw'],raw_signature=json.dumps(failure),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Prepared879bounded source initialization;878component passes pinned;no gameplay permit.')
