"""Retain a primary source-review gap before correcting raw host retirement."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save770';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Ported Game/Assets/Scripts/Sys4NativeTimingHost.cs';frozen=OUT/'HeadlessA/Sources'/p.relative_to(ROOT);assert sha(p)==sha(frozen)
raw='Primary source review after passing770A components:RecordRawData770 captures existing Sample, which directly calls timeGetTime without checking retiring. The new raw capability can therefore continue to sample after owned-host retirement. This is a source-proved admission/lifetime gap, not an observed failed runtime test. Existing default Sample/Record behavior remains outside the new raw capability and must be preserved. New raw-only sample method must synchronize with gate, reject retiring/completed worker before API access, and retain a regression asserting no raw observation/journal/timer publication after retirement. No unchanged failed run is requested.'
q=OUT/'raw-retirement-review-gap-A.json'
with q.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,beforeSource=dict(path=frozen.relative_to(ROOT).as_posix(),sha256=sha(frozen)),dependency='R15 raw capability requires R07 exhausted-owner refusal; existing requirement retained,not a newly invented persisted owner.',scope='Primary semantic review finding;Acomponentpassesretainoriginalscope,notretirementacceptance.'),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save770 raw host retirement admission review',build='frozen770HeadlessA',subsystem='native-save-load',classification='Primary review lifetime gap',normalized_signature='Raw Data clock source remains callable after timing host retirement',raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('770Arawretirementreviewgapretained;freshBcorrection/testrequired;Apassesnotpromotedtolifetimeacceptance.')
