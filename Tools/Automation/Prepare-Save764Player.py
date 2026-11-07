"""Add exact observed read-text/resource marker to existing guarded input driver."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save764';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Tools/Automation/Test-TitleLoad762.py';s=p.read_text();mark="                    if not re.search(r'CANONICAL_TITLE_LOAD762_SHARED"
assert mark in s
s=s.replace(mark,"                    if not re.search(r'CANONICAL_TITLE_LOAD764_OWNERS readTextScripts=\\d+ queue=\\d+ capacity=[1-9]\\d* primaryResources=0 secondaryResources=0 canonicalReadText=True independent=True metadataOnly=True nativePreservation=False guarded=True shippingLoad=False',log) or not re.search(r'CANONICAL_TITLE_LOAD762_SHARED",1)
s=s.replace('Owned hidden762canonicalTitle-load shared-maptransfer and existingprivateprefix;allguardsretained.','Owned hidden764canonicalTitle-load sameReadTextDB/privatecopy/resource-metadata diagnostic;allguardsretained.')
p=ROOT/'Tools/Automation/Test-TitleLoad764.py'
with p.open('x',encoding='utf-8') as f:f.write(s)
q=ROOT/'Tools/Automation/Ledger-Save764.py';s=(ROOT/'Tools/Automation/Ledger-Save762.py').read_text().replace('Save762','Save764').replace('CodexLoad762PlayerA','CodexLoad764PlayerA').replace('CodexLoad762PlayerB','CodexLoad764PlayerB').replace('762UnityB','764UnityA').replace('measured762','measured764')
with q.open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'player-operation-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='REVIEWED_FIXED_DRIVER_DELTA',delta='Existing762hiddenowning-process/input-onlyguardedTitle-slot5/privateSound+graphics/prefix/B7refusal andcompleteframejournal retained.764requiresoneadditionalnumericcanonicalReadTextownership andresource-metadata marker;no newinputpath/sourceadmission/audiooutput/capture/adoption. Allslowframes ledgered,>=33remainunaccepted.',pins=[dict(path=x.relative_to(ROOT).as_posix(),sha256=sha(x)) for x in (p,q)]),f,indent=2)
print('764guardedplayerdriver+fullslowframeledger prepared;waitforfreshbuildsuccess beforeexecution.')
