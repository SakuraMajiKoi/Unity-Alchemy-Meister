"""Preserve rejected publication arithmetic; measured JSON counts are authoritative."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save770';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
source=ROOT/'Tools/Automation/Complete-Save770.py';shutil.copyfile(source,OUT/'Complete-Save770-failed-count-A.py')
rows=[]
for group in ('raw770','clock558','guard'):
    for p in sorted((OUT/'HeadlessB'/group).glob('*.json')):
        d=json.loads(p.read_text())
        if 'checks' in d:rows.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),checks=d['checks']))
total=sum(x['checks'] for x in rows);assert total==1396
raw='Traceback (most recent call last):\n  File "Tools/Automation/Complete-Save770.py", line 14, in <module>\n    assert sum(x[\'checks\'] for x in checks)==1496 and read(OUT/\'HeadlessB/raw770/raw-data-clock770.json\')[\'checks\']==426\nAssertionError\nPublication arithmetic expected1496;actual independent per-file sum1396. No checklist/binding/report had been changed by this failed script. Runtime and all passing test outputs remain unchanged;correct counts1396=426raw+970affectedregressions,not1496=426+1070.'
p=OUT/'publication-count-failure-A.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,actualChecks=total,rows=rows,scope='Publication arithmetic error,not a native/runtime/test failure. Failed source retained before correction.'),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save770 publication count assertion',build='frozen770HeadlessBunchanged',subsystem='workflow/reporting',classification='Retained publication arithmetic failure',normalized_signature='Save770 expected1496actual1396sum',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
for p in (source,ROOT/'Doc/NativeRawDataClock770.md'):
    text=p.read_text();assert '1496' in text;p.write_text(text.replace('1496','1396').replace('1,496','1,396').replace('1070','970').replace('1,070','970'),encoding='utf-8')
print('Measured1396=426raw+970regressions;failed1496publicationassert/source retained;no runtime/test rerun.')
