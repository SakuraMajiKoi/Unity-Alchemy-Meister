"""Retain refused evidence mismatch; inspect only the matching effective patch."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save805'
s=(ROOT/'Tools/Automation/Inspect-Save805Init.py').read_text().replace("OUT.mkdir(exist_ok=False)","assert OUT.is_dir()").replace('ALF_ORIGINAL/DATA1/INIT2.BIN','ENG_Patched/patch/INIT2.bin').replace('init-loop-metadata-A.json','init-loop-metadata-B.json')
with (ROOT/'Tools/Automation/Inspect-Save805InitB.py').open('x') as f:f.write(s)
raw='805numeric inspector correctly refused ALF_ORIGINAL/DATA1 INIT2 hash5e4932184f30e6d35d9ee9b259f2987bd62e443479fa2d207fde2edfbac5a65d versus effective a60b27687b52d51c06ecfb1371e3aea7393b45a21612bb3715992ef2970925f8 before parsing. Full original script retained;ENG_Patched/patch/INIT2.bin matches exact effective804 source. Fresh805B inspector changes only admitted metadata path/output. Earlier read-only guessed Sys4Header.cs lookup rejected;actual type discovered in Sys4ScriptParser.cs. No runtime effects or original mutations.'
p=OUT/'metadata-and-lookup-failures-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_METADATA_GATE',raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save805 INIT2 metadata identity',build='effective804',subsystem='native-save-load',classification='Correct source identity refusal and read-only lookup failure',normalized_signature='805-INIT2-readable-original-effective-patch-mismatch',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared805B matching patch metadata;refusal retained.')
