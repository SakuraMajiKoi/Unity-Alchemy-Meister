"""Correct extraction validation, preserve842failure, and exit-gate fresh build."""
from pathlib import Path
import ast,json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save843';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x') as f:json.dump(d,f,indent=2);f.write('\n')
create('extraction-failure-A.json',dict(status='RETAINED_EXTRACTION_ASSERTION_AND_BUILD_ORDER_FAILURE',
    raw="Extract842assert 'r.' not in shared matched the substring in creator.; helper was not written. Build842was incorrectly started after that failed preparation and compiler correctly refused missing PrepareLiteralCreations842. No test/player ran on the failed build.",
    correction='Check only the two replaced receiver names;fresh843extraction and build with explicit exit gating. Keep failed842tool/source/build. Stop later regression stages after a concrete first failure;run complete affected set only on the successful frozen binary.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'extraction-failure-A.json'
h['record_failure'](ROOT,dict(test='842literal extraction validation and command order',build='pre-build843',subsystem='workflow',classification='Bad substring oracle/dependent build proceeded;retained and corrected',normalized_signature='Extract842r-dot check matched creator-dot;build started after failed extraction',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
s=(ROOT/'Tools/Automation/Extract-LiteralPlanner842.py').read_text().replace("OUT=ROOT/'Tools/Artifacts/Save842'","OUT=ROOT/'Tools/Artifacts/Save843'")
s=s.replace("(OUT/'BeforeA/Ported Game/Assets/Scripts/Sys4CanonicalMapImages.cs')","(ROOT/'Tools/Artifacts/Save842/BeforeA/Ported Game/Assets/Scripts/Sys4CanonicalMapImages.cs')")
s=s.replace("assert 'r.' not in shared","assert 'r.LiteralCreations' not in shared and 'r.TargetCreations' not in shared")
ast.parse(s)
with (ROOT/'Tools/Automation/Extract-LiteralPlanner843.py').open('x',encoding='utf-8') as f:f.write(s)
for src,dest in [('Build-Save842.py','Build-Save843.py'),('Verify-Save842.py','Verify-Save843.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save842','Save843').replace('BUILT842','BUILT843').replace('frozen842','frozen843')
    if dest.startswith('Verify'):
        old="        if p.returncode:failures.append(name+': '+p.stdout.decode(errors='replace')+'\\n'+p.stderr.decode(errors='replace'))"
        assert old in s;s=s.replace(old,old+';break')
    ast.parse(s)
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Prepared843corrected extraction/fresh build;842failed artifacts preserved.')
