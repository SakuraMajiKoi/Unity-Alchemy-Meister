"""Retain failed seal and correct the new requirement's colliding ID."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save787'
doc=ROOT/'Doc/CanonicalCallbackRestoration787.md';source=ROOT/'Tools/Automation/Seal-Save787.py'
for p,name in [(doc,'failed-seal-doc-A.md'),(source,'failed-seal-source-A.py')]:
    with (OUT/name).open('xb') as f:f.write(p.read_bytes())
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==97
ids={r['id'] for r in d['requirements']};assert 'A21' in ids and 'A22' not in ids
s=source.read_text().replace("doc.open('x',encoding='utf-8')","doc.open('w',encoding='utf-8')").replace('A19','A22')
with (ROOT/'Tools/Automation/Seal-Save787B.py').open('x',encoding='utf-8') as f:f.write(s)
raw='Seal-Save787.py line28 assertion A19 absent failed: A19 already belongs to prior Title caller profile requirement; A20/A21 also exist. Only new doc was written; JSON/history/metadata untouched. Failed doc/source retained verbatim, corrected new ID is available A22 after full audio-ID enumeration; no existing row overwritten.'
p=OUT/'seal-id-collision-A.json';p.write_text(json.dumps(dict(status='RETAINED_SEAL_FAILURE',raw=raw)))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save787 seal requirement ID collision',build='none',subsystem='save-load-checklist',classification='Retained metadata preflight failure',normalized_signature='seal-A19-already-owned',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Retained sealA; new requirement corrected toA22, all prior audio rows unchanged.')
