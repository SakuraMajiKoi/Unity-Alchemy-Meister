"""Reviewed existing guarded input driver plus explicit shared-map result marker."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save762'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Tools/Automation/Test-TitleLoad753.py';s=p.read_text()
mark="                    if not re.search(r'CANONICAL_TITLE_LOAD750_OBSERVED"
assert mark in s
s=s.replace(mark,"                    if not re.search(r'CANONICAL_TITLE_LOAD762_SHARED integers=[1-9]\\d* strings=\\d+ authoredPagePresent=True canonicalMapsBound=True nativePreservation=False guarded=True shippingLoad=False',log) or not re.search(r'CANONICAL_TITLE_LOAD750_OBSERVED",1)
s=s.replace('Owned hidden canonical TITLE->populated SAVE diagnostic; retain the existing effect guard.','Owned hidden762canonicalTitle-load shared-maptransfer and existingprivateprefix;allguardsretained.')
s=s.replace('No frame exports.','762samecanonicalcandidatecurrent-datamapsboundfromobservedcallerbeforeVFS;actualauthored4F1storepresent;no nativepreservationgrant. No frame exports.')
q=ROOT/'Tools/Automation/Test-TitleLoad762.py'
with q.open('x',encoding='utf-8') as f:f.write(s)
p=ROOT/'Tools/Automation/Ledger-Save759.py';s=p.read_text().replace('Save759','Save762').replace('CodexLoad759PlayerA','CodexLoad762PlayerA').replace('CodexLoad759PlayerB','CodexLoad762PlayerB').replace('759UnityB','762UnityB').replace('measured759','measured762')
with (ROOT/'Tools/Automation/Ledger-Save762.py').open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'player-operation-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='REVIEWED_FIXED_DRIVER_DELTA',
    delta='Existing753hidden/background/in-player input/read-onlyTitle-slot5/registered-source guards/ownedtimeout/freshbuild andpinchecks retained.762addsone numericsharedmapmarker;no newinputpath/capture/voice/sourceadmission/adoption. Dedicatedledgerpreservesallcomplete>16.67msrows;>=33unaccepted.',
    pins=[dict(path=x.relative_to(ROOT).as_posix(),sha256=sha(x)) for x in (q,ROOT/'Tools/Automation/Ledger-Save762.py')]),f,indent=2);f.write('\n')
print('Prepared762sameinput-onlyTitle-load/privateprefix test + full slow-frame ledger;build completion required.')
