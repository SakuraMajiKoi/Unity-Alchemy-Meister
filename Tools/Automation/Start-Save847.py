"""Focused bounded source/permission/return investigation;preserve846failure."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save847';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x') as f:json.dump(data,f,indent=2);f.write('\n')
create('investigation-intent-A.json',dict(status='FOCUSED_MAP_LIVENESS_INVESTIGATION',failure=dict(path='Tools/Artifacts/Save846/VerifiedA/failure.json',sha256=sha(ROOT/'Tools/Artifacts/Save846/VerifiedA/failure.json')),
    observation='846full frame procedure still ends at ALLMAPidle. Saved root resume is authenticated call3@7016→ALLMAP17567. Do not guess a return increment from this alone. Existing ManagedInstruction metadata did not observe kernel integer writes.',
    next='Record actual region1permission G3614,regiontypeG13E93D,mode and source changes;force only SELSTAGE onto existing managed-observation seam so its actual mode-write branch is visible. Export every input-click phase and leave native state unmodified. Determine authored denial vs return/click regression before runtime correction.'))
failures=[('missing-route-paths-A.json','846mixed route trace search','Guessed RouteTrace.cs and RouteTableClick.cs paths','rg reported both nonexistent files;discovery found both classes in DevelopmentFixtures/CanonicalRouteDrivers.cs.'),
    ('unquoted-space-search-A.json','846route file discovery quoting','PowerShell split Ported Game path','rg received Ported\\ and Game/Assets/Scripts separately;correct quoted literal directory search succeeded.'),
    ('missing-callers-test-path-A.json','846mixed caller test search','Guessed NativeCallers815Tests.cs path','rg reported nonexistent guessed test;other supplied source returned matches. No retry of guessed path.'),
    ('missing-doc-paths-A.json','846native return documentation search','Guessed NativeSavedSource717.md and NativeLoadContexts715.md paths','rg reported nonexistent names after discovery already returned actual NativeSaveTransitions717.md/NativeSaveSources716.md/NativeSaveOwners715.md. Correct names then read.')]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,test,signature,raw in failures:
    create(name,dict(status='RETAINED_LOOKUP_FAILURE',raw=raw,correction='Use discovered exact paths and quote literal directories;no execution or source mutation in the failed lookup.'));p=OUT/name
    h['record_failure'](ROOT,dict(test=test,build='diagnostic846',subsystem='workflow',classification='Retained failed path lookup;corrected by discovery',normalized_signature=signature,raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
for src,dest in [('Build-Save846.py','Build-Save847.py'),('Verify-Save846.py','Verify-Save847.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save846','Save847').replace('BUILT846','BUILT847').replace('frozen846','frozen847')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Prepared847bounded permission/mode/click/root-flow diagnostic;no runtime behavior change or guessed state.')
