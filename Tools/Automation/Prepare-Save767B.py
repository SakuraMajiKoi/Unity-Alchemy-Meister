"""Retain pre-integration source-selection correction and prepare a fresh frozen batch."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save767'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
old=ROOT/'Tools/Artifacts/Save764/HeadlessA/Sources/Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs'
pins=json.loads((ROOT/'Tools/Artifacts/Save764/HeadlessA/intent.json').read_text())['sources']
assert sha(old)==next(p['sha256'] for p in pins if p['path']=='Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs')
shutil.copyfile(old,OUT/'Before/Sys4CanonicalFieldDevelopment.cs')
p=ROOT/'Tools/Automation/Run-Save767.py';s=p.read_text().replace('Save767/HeadlessA','Save767/HeadlessB').replace('frozen767HeadlessA','frozen767HeadlessB')
start=s.index('    for name in (');end=s.index('    sources=',start);s=s[:start]+s[end:];assert 'uuid.uuid4' not in s
with (ROOT/'Tools/Automation/Run-Save767B.py').open('x',encoding='utf-8') as f:f.write(s)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('guessed-header-argument-paths','Read attempts for Sys4Header.cs and Sys4Argument.cs failed missing paths. Both definitions were subsequently discovered in Sys4ScriptParser.cs. No failed read was retried.','Guessed header/argument filenames'),('inline-preparation-quoting','PowerShell rejected inline Python B-runner preparation before Python execution: Missing expression after comma. No files from that operation were created. Replaced with this file-based script.','Inline preparation shell quoting error'),('source-selection-review','767A component batch passed, but primary review found catch-all InvalidDataException fallback conflated native decode failure with stricter compatibility refusal (unknown dictionary bytes, keys, versions). A successful component test did not prove that semantic claim. Before-integration correction: supplied primary that fails preparation now refuses; only missing/open-failed primary can select backup. Native decode-error fallback remains an explicit unfinished M09/L02/U02 dependency. Full A source/binary/results retained, not acceptance.','Conservative compatibility refusal incorrectly selected backup')]
for key,raw,signature in events:
    name=key+'-failure.json';create(name,dict(raw=raw));p=OUT/name
    h['record_failure'](ROOT,dict(test='Save767 '+key,build='767A component source' if key=='source-selection-review' else None,subsystem='native-save-load' if key=='source-selection-review' else 'workflow',classification='Review defect corrected before integration' if key=='source-selection-review' else 'Retained tooling failure',normalized_signature=signature,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
create('correction-B.json',dict(scope='Fresh-only development map import. No complete native load caller, repeated-load lifecycle, catalog/RT/config, backup write/adoption or M09 closure.',previousBatch='HeadlessA',replacementBatch='HeadlessB',correction='No decode fallback without proved native-failure classification. HeadlessA passed components, not this source-selection contract.',newRuntime='Explicit guarded Title-load750 diagnostic only; user launcher unchanged. Native/shared inputs read-only, no file writes in import service.'))
print('Fresh767B prepared; two tooling failures and reviewed source-selection defect retained.')
