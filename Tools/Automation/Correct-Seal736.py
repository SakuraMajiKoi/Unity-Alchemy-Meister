"""Preserve failed finalization diagnostics and use fresh exclusive B outputs."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save736'
def create(name,value):
    p=OUT/name
    with p.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
    return p
source=ROOT/'Tools/Automation/Finalize-Save736.py'
assert source.read_bytes()==(OUT/'finalizer-source-before-sealB.py').read_bytes()
create('seal-A-failure.json',dict(status='FAIL',error='FileNotFoundError: Save733/component-result-A.json does not exist.',diagnostics='Preparev25andgenerate/checkpassed. Sealer verified frozen binaries, sourcepins,331DATand331STHheaders, then created fixture-post-player.json/ChecklistA/ReviewA. At source line66,manifest evidence comprehension called sha on absent Save733component-result-A. Source line8Path.read_bytes→pathlib777read_bytes→pathlib771open→FileNotFoundError. Source before correction preserved in finalizer-source-before-sealB.py. No component-result-A or progress metadata published.',correction='rgdiscovered Save733/component-result-B.json. Preserve all partial A outputs;use exclusive B paths;no runtime/source/test change.'))
create('patch-failure-B.json',dict(status='FAIL',raw='apply_patch verification failed: Failed to find expected lines in '+str(ROOT/'Doc/NativeLoadCaller736.md')+':\nFailures retained:3optional read-only path lookup errors, the baseline counting error, earlier confirmation guard and driver geometry failure, final expected1A1guard/aggregate, and every mixed frame-budget failure.',scope='Multi-file patch rejected atomically;finalizer byte-identical to saved prepatch source and no proposed seal-A-failure.txt created. Correct with explicit single owned helper and checked string replacements.'))
s=source.read_text()
for old,new in [('Save733/component-result-A.json','Save733/component-result-B.json'),('fixture-post-player.json','fixture-post-player-B.json'),('ChecklistA','ChecklistB'),('ReviewA','ReviewB'),("manifest=OUT/'component-result-A.json'","manifest=OUT/'component-result-B.json'")]:
    assert old in s;s=s.replace(old,new)
s=s.replace("OUT/'baseline-metric-finding.json'","OUT/'baseline-metric-finding.json',OUT/'seal-A-failure.json',OUT/'patch-failure-B.json',OUT/'finalizer-source-before-sealB.py'")
source.write_text(s,encoding='utf-8')
p=ROOT/'Doc/NativeLoadCaller736.md';text=p.read_text();assert text.count('Failures retained:')==1
text=text.replace('Failures retained:','Finalization diagnostics: first sealing attempt referenced the wrong733manifest variant;partialAoutputs/source retained and freshBpaths used after discovery. One subsequent patch was rejected atomically by a mismatched documentation line;no runtime/source change occurred. Both failures are registered.\n\nFailures retained:');p.write_text(text,encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));d=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,signature in [('seal-A-failure.json','Undiscovered733manifest variant during first seal'),('patch-failure-B.json','Atomic patch rejected by mismatched documentation line')]:
    p=OUT/name
    print(h['record_failure'](ROOT,dict(test='Save736 finalization',build=None,subsystem='workflow',classification='Retained tool failure;partial evidence preserved,new corrected finalization stage',normalized_signature=signature,raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),d))
h['save'](ROOT,'Doc/WorkflowFailures.json',d)
