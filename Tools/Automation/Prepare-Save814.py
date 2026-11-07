"""Move the completed-sequence assertion after actual execution; retain813 compile failure."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save814';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save813.py').read_text().replace('Save813/','Save814/').replace('Save813 ','Save814 ').replace('BUILT813','BUILT814').replace('frozen813','frozen814')
    if name=='Build':
        old="        if p.returncode:raise RuntimeError(name+' failed\\n'+p.stdout.decode('utf-8',errors='replace')+'\\n'+p.stderr.decode('utf-8',errors='replace'))"
        new="        if p.returncode:\n            raw=p.stdout.decode('utf-8',errors='replace')+'\\n'+p.stderr.decode('utf-8',errors='replace')\n            errors=[line for line in raw.splitlines() if 'error ' in line or 'Error(s)' in line]\n            raise RuntimeError(name+' failed;full emitted stdout/stderr retained in '+str(OUT)+'\\n'+('\\n'.join(errors) if errors else raw))"
        assert old in s;s=s.replace(old,new)
    with (ROOT/f'Tools/Automation/{name}-Save814.py').open('x') as f:f.write(s)
raw='813compile CS0841: completed-sequence assertion was inserted into the earlier catalogue-check block, before entry was declared. Full813frozen source/stdout/stderr/failure retained.814moves only that test assertion after actual source execution. Runtime813/814unchanged. No verifier/player was launched after the failed build.814console shows compiler error blocks with full logs retained.'
p=OUT/'oracle-placement-correction-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_COMPILE_CORRECTION',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save813 completed-sequence test placement',build='failed813HeadlessA',subsystem='native-save-load',classification='CS0841 test scope error;no test execution',normalized_signature='813-entry-before-declaration',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared814 test placement correction;813failed build retained,not executed.')
