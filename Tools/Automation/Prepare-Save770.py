"""Snapshot before the opt-in raw Data-clock capability; no source mutation here."""
from pathlib import Path
import hashlib,json,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save770';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
OUT.mkdir(exist_ok=False);pins=[]
for rel in ['Doc/SaveLoadChecklist.json','Doc/SaveLoadRestorationGraph.json',
            'Ported Game/Assets/Scripts/ISys4RecordedHostClock.cs',
            'Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs',
            'Ported Game/Assets/Scripts/Sys4NativeTimingHost.cs',
            'Ported Game/Assets/Scripts/Sys4TimerState.cs',
            'Tools/Probes/CombatBoundaryProbe/Program.cs']:
    p=ROOT/rel;q=OUT/'Before'/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q);pins.append(dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)))
intent=dict(scope='R15component/owned-host foundation only:separate recorded raw DWORD Data sample on existing clock owner,versioned provenance,explicit purpose/order,replay/synthetic/native source distinction and refusal of unavailable/development/rebased resume. Preserve exact policy1 encoding/default clocks and allshipping/candidate/adoption guards. NativeDatafields408/40C/410andcomplete load runtimejoin remainseparate;no auto-close. Narrowtestsrequired;no broadUnityrununtilanactualrouteusescapability.',
    nativeEvidence=['Doc/NativeLoadData766.md','Doc/NativeLoadResources765.md'],
    expectedChanges=['ISys4RecordedHostClock secondary raw interface','WorkspaceHostClockJournal opt-inv2rawprovenance/newData purposes','Sys4NativeTimingHost explicit raw factory','Sys4TimerState sameownerrawsampling'],
    preserved=pins,delegation='Primaryownsclockarchitecture/sourceintegration/tests;priorfocusedLuna769reviewcomplete,separateevidence;no competing clockeditdelegation.',
    acceptance='Do not change legacy Record/Resume behavior for policy1. Opt-in raw journals must refuse generic Resume before sampling/consumption/publication. No reconstruction/adoption/writes/resumedgameplay/performance acceptance.')
# Do not guess an evidence filename: retain only existing selected documentation.
intent['nativeEvidence']=[x for x in intent['nativeEvidence'] if (ROOT/x).is_file()]
with (OUT/'intent.json').open('x',encoding='utf-8') as f:json.dump(intent,f,indent=2);f.write('\n')
print('770snapshots/intentretained;explicitrawclockcapabilityonly;legacy/defaultpathsunchanged.')
