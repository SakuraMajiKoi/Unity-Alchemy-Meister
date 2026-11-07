"""Prepare a fresh component batch and exact guarded player delta for X11."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save768';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
s=(ROOT/'Tools/Automation/Run-Save767B.py').read_text().replace('Save767/HeadlessB','Save768/HeadlessA').replace('frozen767HeadlessB','frozen768HeadlessA').replace('Save767 shared startup component batch','Save768 canonical shared text component batch')
s=s.replace("[('startup767','--native-shared-startup767'),","[('sharedText768','--native-shared-text768'),('workshop677','--workshop677-text'),('startup767','--native-shared-startup767'),")
s=s.replace('767fresh canonical shared-map import;','768canonicalsharedtextvocabulary/glyphplanninginputs;767fresh canonical shared-map import;').replace('PASS767 frozen component binary','PASS768 frozen component binary')
with (ROOT/'Tools/Automation/Run-Save768.py').open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Test-TitleLoad767.py').read_text();old="                    if not re.search(r'CANONICAL_SHARED_STARTUP767"
assert old in s;s=s.replace(old,"                    if not re.search(r'CANONICAL_SHARED_TEXT768 inputs=460 added=[1-9]\\d* beforeFrames=True canonicalTextOwner=True guarded=True shippingLoad=False',log) or not re.search(r'CANONICAL_SHARED_STARTUP767",1)
s=s.replace('Owned hidden767fresh shared-map startup','Owned hidden768canonicalsharedtextplusfresh shared-map startup')
with (ROOT/'Tools/Automation/Test-TitleLoad768.py').open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save767.py').read_text().replace('Save767','Save768').replace('CodexLoad767PlayerA','CodexLoad768PlayerA').replace('CodexLoad767PlayerB','CodexLoad768PlayerB').replace('767UnityA','768UnityA').replace('measured767','measured768')
with (ROOT/'Tools/Automation/Ledger-Save768.py').open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'run-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(scope='Frozen768source batch: allfoursharedmapvalue sets, samecanonicalpreparedtextcandidate alphabet and private-use literal safety;existing767/shared/737/733/764/guardregressionsplusWorkshop677literalplanner on samebinary. ActualUnityrequiredononefreshbuildandno unchanged767failedplayerretry. Guardedinput-onlyTitle/privateB7refusal driver retained;required768numerictextowner marker added. No framecapture/globalinput/focus/sceneadmission/adoption/writing or 2s/33ms waiver.',pins=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (ROOT/'Tools/Automation/Run-Save768.py',ROOT/'Tools/Automation/Test-TitleLoad768.py',ROOT/'Tools/Automation/Ledger-Save768.py')]),f,indent=2)
print('768 fresh batch/player/ledger prepared; frozen component check first, then one fresh Unity build.')
