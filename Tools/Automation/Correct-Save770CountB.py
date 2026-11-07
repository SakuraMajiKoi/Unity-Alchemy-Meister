"""Complete the documentation-only count correction in a fresh artifact stage."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save770';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
raw='Traceback (most recent call last):\n  File "Tools/Automation/Correct-Save770Count.py", line 17, in <module>\n    text=p.read_text();assert \'1496\' in text;p.write_text(text.replace(\'1496\',\'1396\').replace(\'1,496\',\'1,396\').replace(\'1070\',\'970\').replace(\'1,070\',\'970\'),encoding=\'utf-8\')\nAssertionError\nThe correction had updated Complete-Save770.py, then its second assertion failed because the documentation uses comma-formatted 1,496. No native/runtime/test rerun;no checklist change. FreshB corrects the documentation only and retains this failure.'
p=OUT/'count-correction-format-failure-A.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save770 count correction formatting assertion',build=None,subsystem='workflow/reporting',classification='Retained correction tooling failure',normalized_signature='Save770 documentation comma-formatted1496assertion',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
p=ROOT/'Doc/NativeRawDataClock770.md';text=p.read_text();assert '1,496' in text
p.write_text(text.replace('1,496','1,396').replace('1,070','970'),encoding='utf-8')
assert '==1396' in (ROOT/'Tools/Automation/Complete-Save770.py').read_text()
print('Documentationcorrectedto1396=426+970;bothreportingfailuresretained;componentresultsunchanged.')
