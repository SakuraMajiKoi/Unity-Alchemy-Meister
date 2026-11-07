"""Check frozen component evidence and retain preflight refusal without acceptance promotion."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save767';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
head=OUT/'HeadlessB';intent=read(head/'intent.json');execution=read(head/'execution.json')
assert execution['status']=='PASS_SCOPED_SHARED_STARTUP' and all(s['exit']==0 for s in execution['stages'])
for p in intent['sources']+intent['fixtures']:assert sha(ROOT/p['path'])==p['sha256']
assert sha(head/'Build/CombatBoundaryProbe.dll')==execution['assemblySha256']
checks=0;results=[]
for stage,name in [('startup767','shared767.json'),('shared762','shared762.json'),('boundary737','boundary737.json'),('preparation733','preparation733.json'),('owners764','owners764.json')]:
    p=head/stage/name
    # Preparation733's actual report name is discovered from its completed stage.
    if not p.is_file():
        files=sorted((head/stage).glob('*.json'));assert stage=='preparation733' and len(files)==1;p=files[0]
    result=read(p);assert result['status'].startswith('PASS');checks+=result['checks'];results.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),checks=result['checks']))
build=ROOT/'Tools/Artifacts/Frontend576/CodexLoad767A';preflight=read(build/'execution.json');assert preflight['status']=='BLOCKED_CONTEXT' and not preflight['editorLaunched'] and not preflight['violations']
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=build/'execution.json';raw='767A restricted WMI preflight denied before Editor launch; no license inference, no compilation or output reuse. Fresh767B approved normal-user operation required.'
h['record_failure'](ROOT,dict(test='Save767 restricted Unity preflight',build='CodexLoad767A no Editor launch',subsystem='workflow/build context',classification='Retained execution-context blocker',normalized_signature='Restricted read-only WMI preflight denied before Editor launch',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
with (OUT/'component-review-B.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_SCOPED_FROZEN_COMPONENTS',assemblySha256=execution['assemblySha256'],checksExcludingGuard=checks,guardChecks=13,sourceAndFixturePinsUnchanged=True,results=results,limits='M09 still unfinished. Source fallback only for unavailable/open-failed primary; unsupported/failed supplied primary refuses. No catalog/RT/config/backup refresh/native lifecycle/Unity/adoption/resumed-gameplay closure.'),f,indent=2)
print(json.dumps(dict(status='PASS_SCOPED_COMPONENT_REVIEW',checksExcludingGuard=checks,guard=13)))
