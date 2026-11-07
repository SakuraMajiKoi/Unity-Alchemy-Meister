"""Retain a pre-build directory error, then create its confined artifact parent."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save807';OUT.mkdir(exist_ok=False)
raw="807Build preflight FileNotFoundError WinError3 at OUT.mkdir(exist_ok=False):Tools/Artifacts/Save807/HeadlessA;Prepare807 had not created Save807 parent. No SDK/compiler/test process started and no binary existed.807B creates only confined fresh parent;same Build807 will now perform its first compilation. Failure occurred before the runner try block, so retained explicitly here."
p=OUT/'prebuild-directory-failure-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_PREBUILD_FAILURE',raw=raw,buildScriptSha256=hashlib.sha256((ROOT/'Tools/Automation/Build-Save807.py').read_bytes()).hexdigest()),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save807 build artifact-parent preflight',build='not-started807A',subsystem='tooling',classification='Missing artifact parent;no compiler/test executed',normalized_signature='807-parent-directory-absent',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared807 parent;prebuild failure retained;no prior compilation or test.')
