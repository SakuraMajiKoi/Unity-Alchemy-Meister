"""Preserve the failed767 state before joining canonical shared text to preparation."""
from pathlib import Path
import json,hashlib,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save768';OUT.mkdir(exist_ok=False);before=OUT/'Before';before.mkdir()
paths=['Ported Game/Assets/Scripts/Sys4CanonicalDirectText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeSharedStartup767.cs','Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Probes/CombatBoundaryProbe/NativeSharedStartup767Tests.cs','Doc/SaveLoadChecklist.json','Doc/SaveLoadRestorationGraph.json']
pins=[]
for rel in paths:
    p=ROOT/rel;q=before/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q);pins.append(dict(path=rel,sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
with (OUT/'before-pins.json').open('x',encoding='utf-8') as f:json.dump(pins,f,indent=2)
with (OUT/'owner-audit-A.json').open('x',encoding='utf-8') as f:json.dump(dict(scope='X11/M09:canonical sharedstrings already restored exactly;SAVE1AA pointer banks0/210 ->local2/12->204650C numericcopy proof pinned767. Existingdirecttextplannerpreparesliteraldataflow only. Capture immutable currentcanonicalmap values while owneridle/thread-owned;feedexisting Plan beforeglyph/profile sealing, after internalnumerictemplateclassification so realCP932private-useIntegerSlotbytevalues stay literal. No runtime draw skipping, placeholders, map mutation, foreign owner, scene admission or guard bypass.',acceptance='Allfourinputmap/rawstring candidates/byteprovenance plus adversarial private-use marker/alias/budget/thread tests;existingdirectplannerregression;exactfreshUnityTitle/shared+privatecandidateguardroute. X11 staysunfinished untilintegrationverified. M09/fullnativegraph/performance/adoption/writers remainseparate.'),f,indent=2)
print('768 baseline retained; X11 existing canonical text-owner integration next,90outstanding.')
