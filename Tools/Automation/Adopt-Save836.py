"""Validate guarded same-manual-branch proof, then pin the corrected user launcher."""
from pathlib import Path
import csv,hashlib,json,runpy,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save836'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad836A'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
runs=[('Tools/Artifacts/Frontend576/CodexLoad836LegacyPlayerA','REPRODUCED_835_MANUAL_STARTUP_STALL'),
    ('Tools/Artifacts/Frontend576/CodexLoad836ManualPlayerA','PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY')]
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert sha(BUILD/'Build/KamidoriPort.exe')==identity['executableSha256']
assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
for path,status in runs:
    run=ROOT/path;e=read(run/'execution.json');i=read(run/'intent.json')
    assert e['status']==status and e['ownedProcessRetired'] and not e['changedPins']
    assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
    assert all(sha(ROOT / x['path'])==x['sha256'] for x in i['sources']+i['protected'])
legacy=ROOT/runs[0][0];fixed=ROOT/runs[1][0]
def rows(path):
    with path.open(encoding='utf-8-sig',newline='') as f:
        return [r for r in csv.DictReader(f,delimiter='\t') if r.get('frameGate') is not None]
oldrows=rows(legacy/'frame-journal.tsv');last=oldrows[-1]
assert last['name']=='LOGO.BIN' and last['offset']=='318' and last['stopLabel']=='native-modal-manager-pass'
assert last['user']=='0' and 'A5198=2000;' in last['frameGate']
newrows=rows(fixed/'frame-journal.tsv')
ready=next(r for r in newrows if r['name']=='TITLE.BIN' and r['user']=='1')
assert not (legacy/'Reference/title688.png').exists()
title=fixed/'Reference/title688.png';header=title.read_bytes()[:24]
assert header[:8]==b'\x89PNG\r\n\x1a\n' and struct.unpack('>II',header[16:24])==(1024,576)
actual=read(fixed/'execution.json');assert actual['outcome']['sha256']=='f1480d810bf825c05d44fd283d64b2b312d87bb26f719f7db99f5fa3c437222f'
budgets=sorted(OUT.glob('*-budget-A.json'));assert len(budgets)==4
active=read(OUT/'CodexLoad836ManualPlayerA restoredUpdate-budget-A.json');assert active['above33']==0
create('manual-startup-verification-A.json',dict(status='PASS_GUARDED_SAME_MANUAL_STARTUP_BRANCH',build='CodexLoad836A',runs=runs,
    cause='Manual835 returned before CanonicalFieldInitialization642.Observe serviced the LOGO/OP modal startup. Same frozen836binary reproduces the missing-call branch: LOGO@0x318/native-modal-manager-pass, A5198=0x2000, initializing/nohandoff/noTitle. Servicing the existing controller reaches visibleTitle, clears the loading overlay and admits normal input/load.',
    legacyTerminal=last,firstTitleUserRow=ready,titleJournalReadyMs=float(ready['tMs']),
    timingScope='Journal elapsed time includes setup; not process-launch or native timing acceptance. Complete launch readiness/2s gate remains open.',
    titleFrame=dict(path=title.relative_to(ROOT).as_posix(),sha256=sha(title),width=1024,height=576,provenance='Guarded game-owned Presenter capture at authored TITLE idle before handoff. Safe Title only.'),
    outcome=actual['outcome'],activeBudget=dict(rows=active['count'],slow=len(active['slow']),above33=active['above33'],maximumMs=active['maximumMs']),
    limits='Agent inputs use deterministic snapshots after the same manual startup/input admission path and bind the real process-owned window. Physical input/manual persistence requires user retest. Selected Town05 only; other slots/repeatednativeLoadUI/native/persistence/writing/2s/C3 remain open.'))
# Retain this controlled reproduction separately from the initial user report.
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'manual-startup-verification-A.json'
h['record_failure'](ROOT,dict(test='Guarded836reproduction of835manualstartup',build='CodexLoad836A',subsystem='native-save-load',
    classification='Confirmed missing startup-controller call; corrected branch passes same frozen binary',
    normalized_signature='Manualoriginalsave black/loadingFieldDevelopment never reaches visibleTitle',
    raw_signature='Legacy opt-in reproduction: LOGO.BIN@0x318 native-modal-manager-pass; host flag0x2000, no handoff or Title. Fixed same-build branch reaches Title/load/ordinaryday/retirement.',
    evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
old=read(ROOT/'Tools/Artifacts/Save835/adopted-user-profile-A.json')
wrapper=ROOT/'Play Original Saves Development.cmd'
prior=next(p for p in old['pins'] if p['path']==wrapper.relative_to(ROOT).as_posix())
assert sha(wrapper)==prior['sha256']
with (OUT/'previous835-launcher.cmd').open('xb') as f:f.write(wrapper.read_bytes())
text=wrapper.read_text();assert text.count('Launch-Save835.py')==1
wrapper.write_text(text.replace('Launch-Save835.py','Launch-Save836.py'))
cmd=list(old['command']);cmd[0]=str(BUILD/'Build/KamidoriPort.exe')
cmd[cmd.index('-logFile')+1]=str(OUT/'User-only-placeholder.log')
pins=[dict(path=rel,sha256=sha(ROOT/rel)) for rel in (
    'Tools/Automation/Launch-Save836.py','Play Original Saves Development.cmd',p.relative_to(ROOT).as_posix(),
    *tuple(path+'/execution.json' for path,_ in runs))]
create('adopted-user-profile-A.json',dict(build=BUILD.relative_to(ROOT).as_posix(),command=cmd,pins=pins,verificationRuns=runs,
    scope='Corrected manual startup, persistent Title/firstpageSAVE05/sixthrow/WorkshopModeTown0Days; no diagnostic autoplay or timed exit. Only originalTown05 admitted; shipping writes/other loads disabled. Same-startup guarded proof passes; physical/manual user retest mandatory. Loading remains slow.'))
print(json.dumps(dict(status='ADOPTED836_EXACT_GUARDED_MANUAL_BRANCH_PROOF',titleReadyJournalMs=float(ready['tMs']),titleSha256=sha(title),activeBudget=active['maximumMs'],outstandingManualRetest=True)))
