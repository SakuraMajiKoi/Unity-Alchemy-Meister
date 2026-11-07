"""Preserve failed PS adapter and prepare fresh numeric-only correction."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save767';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
source=ROOT/'Tools/Automation/Inspect-Save767TextSources.ps1'
with (OUT/'TextAuditB/failed-source.ps1').open('x',encoding='utf-8') as f:f.write(source.read_text())
s=source.read_text().replace('TextAuditB','TextAuditC').replace('.Argument(0)','.Arguments[0]')
with (ROOT/'Tools/Automation/Inspect-Save767TextSourcesC.ps1').open('x',encoding='utf-8') as f:f.write(s)
raw="Where-Object: Tools/Automation/Inspect-Save767TextSources.ps1:12\nLine12: $taskRows=@($taskScript.Instructions | Where-Object {\nMethod invocation failed because [Kamidori.Scripting.Sys4Instruction] does not contain a method named 'Argument'.\nPowerShell public adapter cannot invoke the internal optimized Argument accessor; public Arguments collection is the corrected adapter. No VM/content execution or native defect."
p=OUT/'TextAuditB/failure.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save767 numeric text-source PS adapter',build='Frozen767B metadata only',subsystem='workflow/research',classification='Retained reflection adapter failure',normalized_signature='PowerShell cannot invoke internal Sys4Instruction.Argument',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Failed B adapter preserved; fresh C uses public Arguments collection, no source/expectation/native change.')
