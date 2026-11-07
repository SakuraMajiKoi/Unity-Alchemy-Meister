"""Retain the first752seal-preflight failure and its source before correction."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752'
p=OUT/'finalize-preflight-failure-A.json';source=ROOT/'Tools/Automation/Finalize-Save752.py'
shutil.copyfile(source,OUT/'Finalize-Save752-before-manifest-fix.py')
raw="Finalize-Save752.py prepare exited1 in verify at old['headlessAssemblySha256']: KeyError: 'headlessAssemblySha256'. Follow-up751B manifest doesnotduplicate assemblyfields;its pinned predecessor751A contains them. Before checklist mutation/no nativejob or runtime started. One attempt;correct to explicit751A provenance,never fabricate or edit oldmanifest."
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest()),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save752 seal manifest field lookup',build='752tooling',subsystem='workflow/reporting',classification='Avoidable manifest schema lookup error',normalized_signature='Follow-up manifest lacks predecessor assemblySha256 fields',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r)
h['save'](ROOT,'Doc/WorkflowFailures.json',r)
print('Recordedonepreflightfailure;before-source retained;no unchanged retry.')
