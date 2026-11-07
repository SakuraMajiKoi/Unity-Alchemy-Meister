"""Pin the observed live shared-map transfer gap before the guarded source change."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save762';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
paths=['Ported Game/Assets/Scripts/Sys4NativeLoadBoundary737.cs','Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs',
       'Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4CanonicalLoadCaller736.cs',
       'Tools/Probes/CombatBoundaryProbe/NativeLoadBoundary737Tests.cs','Tools/Probes/CombatBoundaryProbe/Program.cs']
pins=[]
for rel in paths:
    p=ROOT/rel;dest=OUT/'Before'/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dest);pins.append(dict(path=rel,sha256=sha(p)))
shutil.copyfile(ROOT/'Doc/SaveLoadChecklist.json',OUT/'checklist-before.json')
with (OUT/'owner-audit-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='OBSERVED_SHARED_TRANSFER_GAP',sourcePins=pins,
    native='Catalog1A2=42DFE0 stores current global integer intoVM+5190;736effectiveSAVE@2D1C usesglobal4F1 immediatelybefore1A1@2D28.760nativehandlerproof and761startupsharedcaller retained.40FAA0numberedload does not itself reload sharedfiles;fulltransitive/nativecaller preservation remainsunproved.',
    gap='737freezesnamedaudio/RNG/flags/input/frame fields butnotcurrent-data maps.733freshcandidate maps remainempty. Re-reading SAVE.DAT cannot substitute foractualcurrentcaller maps afterauthored1A2. Existing preference import also writes numberedglobals and mustnotbeused.',
    intendedChange='Capture bounded immutablecloneofactualcanonicalcurrent-data maps atowning1A1boundary beforeVFS;copyinto samefreshblockedcandidate dictionaries;checkcaller mapsunchanged beforepublicationandafterprefix. Preserve allunknown native/caller/read-text/INI/B7/adoption/writergates. Read-text canonicalownerjoinremainsseparateunfinishedM12work.',
    requirements=['M09','R02','R04','L03','L06','U03','U04'],newRequirement=False,
    verification='Next freshheadlessbuild withinterveningmapmutation/nonalias/budget/guardchecks,thenexactfreshUnitynormalTitleloadprivateprefix. No userplayerchangeoradoption.'),f,indent=2);f.write('\n')
p=OUT/'source-lookup-failure.json';raw="Get-Content: Cannot find path 'D:\\Downloads\\Kamidori Alchemy Meister (Aroduc 1.1 plus tweaks)\\Kamidori Alchemy Meister - Copy\\Tools\\Automation\\Test-NativeLoadObserved750.py' because it does not exist."
with p.open('x',encoding='utf-8') as f:json.dump(dict(status='RETAINED_FAILURE',raw=raw,correction='rg --files returned Run-ObservedAudio750.py;no unchanged retry. Guessed filename read is a workflow failure,not a native/runtime failure.'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save762 source discovery',build='762tooling',subsystem='workflow-discovery',classification='Guessed nonexistent automation filename',normalized_signature='Test-NativeLoadObserved750.py missing',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
print('762beforepins/actualshared-ownertransfer audit retained;implementation next,no new requirement yet.')
