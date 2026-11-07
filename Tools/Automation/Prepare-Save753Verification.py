"""Fresh guarded753driver/ledger derived from reviewed750templates."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save753'
p=ROOT/'Tools/Automation/Test-TitleLoad750.py';s=p.read_text(encoding='utf-8')
old="if not re.search(r'CANONICAL_TITLE_LOAD750_OBSERVED"
new="if not re.search(r'CANONICAL_TITLE_LOAD753_BUFFERS sites=13 inlineBytes=23340 graphicsBytes=740 runtimeBankBytes=[1-9]\\d* nativeHeapAliasesVerified=False guarded=True shippingLoad=False',log) or not re.search(r'CANONICAL_TITLE_LOAD750_OBSERVED"
assert s.count(old)==1;s=s.replace(old,new)
with (ROOT/'Tools/Automation/Test-TitleLoad753.py').open('x',encoding='utf-8') as f:f.write(s)
p=ROOT/'Tools/Automation/Ledger-Save750.py';s=p.read_text(encoding='utf-8').replace('Save750','Save753').replace('CodexLoad750PlayerA','CodexLoad753PlayerA').replace('CodexLoad750PlayerB','CodexLoad753PlayerB').replace('750UnityA','753UnityA').replace('measured750','measured753')
with (ROOT/'Tools/Automation/Ledger-Save753.py').open('x',encoding='utf-8') as f:f.write(s)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('source-typo','rg received nonexistent Sys4NativeSavePresentation710.cs; discovered actual Sys4NativeSavedPresentation710.cs before reading. No source modified.','Native source filename typo'),('runner-generation','Python -c runner generation failed SyntaxError: unexpected EOF while parsing due PowerShell nested quotes. No file created. Replaced with reviewed apply_patch source;no unchangedretry.','Nested shell quoting broke Python runner generation'),('dependent-runner','Subsequent runner invocation failed Errno2 because failedgeneration hadnotcreated Run-NativeBuffer753.py. Created concrete runner withapply_patch beforecorrected run.','Dependent command executed after failed generation')]
for key,raw,norm in events:
    p=OUT/(key+'-failure.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
    h['record_failure'](ROOT,dict(test='Save753 tooling '+key,build='753tooling',subsystem='workflow',classification='Retained avoidable tooling failure',normalized_signature=norm,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('753guardeddriver/ledgerprepared;threeadditionaltoolingfailuresretained;sixworkflowfindings total.')
