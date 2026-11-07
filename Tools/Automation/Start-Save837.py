"""Retain confirmation, bounded Map Mode work scope and pre-edit source identities."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save837';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
corpus=json.loads((ROOT/'Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json').read_text())
maps=[c for c in corpus['cases'] if not c['Failure'] and c['LastSource']=='ALLMAP.BIN' and c['Fixture'].startswith('Ported Game')]
selected=min(maps,key=lambda c:(c['Resources'],c['Frames'],c['Records'],c['Bytes'],c['Fixture']))
assert selected['Resources']==0 and selected['DatSha256']==sha(ROOT/selected['Fixture'])
create('selection-A.json',dict(status='SELECTED_BY_AUTHENTICATED_SOURCE_RESOURCE_COMPLEXITY',selected=selected,scope='Metadata rank only; not resumed-gameplay acceptance. Map Mode global and raw state must be independently validated before handover.'))
create('user-confirmation-A.json',dict(status='USER_CONFIRMED836_ENTRY_RETEST',report='Confirmed. Continue.',scope='Confirmation of immediately preceding836manual Title/SAVE05/ordinaryday entry test. Not2s/native/wholecorpus/saving/C3 acceptance.'))
files=['Sys4CanonicalRestoreClient832.cs','Sys4CanonicalRestoreGame831.cs','Sys4CanonicalRestoreOutcome834.cs','Sys4CanonicalRestoreViewDriver834.cs','Sys4CanonicalLoadCaller736.cs','Sys4NativeLoadBoundary737.cs','Sys4CanonicalDevelopmentInput.cs','Sys4CanonicalFieldDevelopment.cs','Sys4CanonicalFieldDevelopment.Manual836.cs','Sys4CanonicalFieldDevelopment.Restore834.cs','Sys4CanonicalRestoreLive835.cs','DevelopmentFixtures/CanonicalTitleLoad736.cs']
pins=[]
for name in files:
    p=ROOT/'Ported Game/Assets/Scripts'/name;dest=OUT/'BeforeA'/name;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes());pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
create('intent-A.json',dict(scope='Extend verified single canonical graph/receipt/transaction to pinned original Map Mode SAVE02. Preserve default Town05 path. Slot-specific production input/caller guard, raw mode/day/source/ready validation, normal Unity interaction and retirement. No shipping writer/other-slot admission.',
    nextAction='Existing source-proven ALLMAP Town-region selector and Town idle/day-unchanged postcondition are an ordinary Map Mode action. Primary corrects Luna suggestion that mode navigation cannot count as ordinary action. Live geometry and saved availability remain required.',
    division='Fresh Luna low read-only action/preparation review; primary owns cross-owner changes, review, frozen headless/Unity integration and acceptance.',
    risk='Client/game/receipt mode validation plus Title slot/input admission and Unity driver change. New headless mode/slot/guard/owned graph checks, exact Unity Map action and Town regression once. Reuse native format/source/audio/retirement proofs within unchanged scope. No new native collection without concrete successful-path blocker.',sourceBefore=pins))
failures=[('failed-path-read-A.json','837source path discovery','Missing Sys4CanonicalSession.Restore820.cs',dict(status='FAILED_SOURCE_PATH_READ',path='Ported Game/Assets/Scripts/Sys4CanonicalSession.Restore820.cs',raw='Get-Content: Cannot find path because it does not exist.',correction='Discovered actual Sys4CanonicalSession.NativeRestoreText820.cs via rg --files; read successfully. No runtime/test run.')),
    ('failed-patch-format-A.json','837preparation patch','apply_patch missing plus on added line',dict(status='FAILED_PATCH_FORMAT',raw="apply_patch verification failed: invalid hunk at line30, d_session assignment is not a valid hunk header",correction='Added missing patch line prefix; no file was changed by rejected patch.'))]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,test,signature,data in failures:
    create(name,data);p=OUT/name
    h['record_failure'](ROOT,dict(test=test,build='pre-edit836',subsystem='workflow',classification='Retained workflow failure; corrected before implementation',normalized_signature=signature,raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==112
d['session']='20261029-837';d['document_version']=113
for r in d['requirements']:
    if r['id'] in ('L08','L05','I02','E01'):
        r['evidence'].append('Tools/Artifacts/Save837/user-confirmation-A.json');r['stages']['gameplay']+=';2026-10-29user confirmed836manual startup/SAVE05/ordinaryday retest. Scoped offered entry/physical input confirmation only;broader native/allprofiles/persistence/writing/performance unchanged.'
d['session_status']='ACTIVE837: user confirmed836entry; extending metadata-selected zero-resource Map Mode SAVE02 through same canonical graph/receipt/adoption/normalUnity input.136known47scopedDONE89outstanding14blocked/5P0;89start+0new-0closed=89. Graph incomplete;all remaining gates retained.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
print('Started837: confirmed836entry; pinned Map02/pre-edit sources; failures retained; checklist113/89outstanding.')
