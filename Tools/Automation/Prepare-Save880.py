"""Add decisive stop-state evidence;retain the failed879probe unchanged."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save880';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
failed=ROOT/'Tools/Artifacts/Save879/VerifiedA/failure.json';assert failed.is_file()
intent=dict(reason='879source-initialization probe failed the callback-return check before its planned terminal diagnostic. Add pre-assert numeric stop/operand/progress evidence only. No runtime change,ordinaryframe or wider admission.',failed=dict(path=failed.relative_to(ROOT).as_posix(),sha256=sha(failed)),unchangedFailureRepeats=0)
(OUT/'test-intent-A.json').write_text(json.dumps(intent,indent=2)+'\n')
for kind in ('Build','Verify'):
    source=(ROOT/f'Tools/Automation/{kind}-Save879.py').read_text().replace('Save879','Save880').replace('BUILT879','BUILT880')
    with (ROOT/f'Tools/Automation/{kind}-Save880.py').open('x',encoding='utf-8') as f:f.write(source)
failures=[dict(raw='Get-Content: Cannot find Tools/Artifacts/Save879/VerifiedA/sourceInitialization/story879-initialization.json',cause='Test stopped earlier in callback;terminal source-state artifact was not written.',correction='Log reached callback state before assert.'),dict(raw='rg: Ported Game/Assets/Scripts/Sys4Adv*: IO error: filename/directory syntax incorrect(os error123)',cause='Second invalid literal rg glob;no mutation.',correction='Use existing directory and -g filters;do not repeat literal glob family.')]
p=OUT/'lookup-failures-A.json';p.write_text(json.dumps(failures,indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
for f in failures:h['record_failure'](ROOT,dict(test='879callback diagnostic lookup',build='879',subsystem='workflow',classification='Retained failed lookup',normalized_signature=f['raw'],raw_signature=json.dumps(f),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r)
h['save'](ROOT,'Doc/WorkflowFailures.json',r)
print('Prepared880stop-state diagnostic;879failure retained;production unchanged.')
