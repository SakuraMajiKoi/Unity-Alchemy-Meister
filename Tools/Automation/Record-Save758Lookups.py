"""Preserve three distinct read-only guessed filename errors; no retries."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save758';h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
for tag,name in [('music-source','Sys4Vm.NativeSaveInit724.cs'),('sound-doc','NativePreparedSound740.md'),('value-probe','NativeValueBanks711Tests.cs')]:
    raw='Read-only Get-Content used an unverified filename '+name+' and failed. Other reads in the command may have succeeded. No source/native/runtime mutation;no unchangedretry. Correctiveaction:use rg--files and only exact returned paths for subsequent reads.';p=OUT/('lookup-'+tag+'-failure.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
    h['record_failure'](ROOT,dict(test='Save758 source lookup '+tag,build='758tooling',subsystem='workflow',classification='Avoidable guessed read path',normalized_signature='Unverified filename '+name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r)
h['save'](ROOT,'Doc/WorkflowFailures.json',r);print('Retained three distinct failed filename lookups;no retries.')
