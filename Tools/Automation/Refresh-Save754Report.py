"""Retain post-seal stale-report finding; regenerate only after publication."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save754'
p=OUT/'post-publication-report-failure.json';raw='Update-ProjectProgress.py --check returnedexit1: Progress report out of date. Reportgenerationpreceded754publication,whichupdatedDoc/Plan.md,a reportinput(Update-ProjectProgress.pyline106). Native753/754sealed evidencepins remainedstable. Correctorder ispublication,thenreportgeneration,thencheck;no runtime/native/fixturefailure.'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save754 post-publication report check',build='754reporting',subsystem='workflow/reporting',classification='Retained reporting order failure',normalized_signature='Progress report generated before Plan publication',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
p=ROOT/'Doc/NativeLoadAllocation754.md'
with p.open('a',encoding='utf-8') as f:f.write('\nPost-seal reporting note: a fourth754workflow failure was recorded when report verification found publication had changed its Plan input after generation. Sealed native/component manifests and their three earlier failure records remain unchanged. Reporting is regenerated after publication and checked separately; this is not a runtime/native failure or acceptance change. Evidence:Tools/Artifacts/Save754/post-publication-report-failure.json.\n')
print('Recordedpost-sealreportorderfailure;sealedmanifestsunchanged;regenerateafterpublication.')
