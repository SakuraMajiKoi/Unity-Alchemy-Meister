"""Publish the Field-only persistent profile after exact guarded integration."""
from pathlib import Path
import csv,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save862';BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad862A'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,value):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
headless=read(OUT/'VerifiedA/execution.json');assert len(headless['stages'])==7 and all(x['exit']==0 for x in headless['stages'])
budget=read(OUT/'BudgetA/execution.json');assert budget['status']=='PASS_RETAINED_COMPLETE_MEASUREMENTS' and budget['activeHardBudgetPassed']
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert sha(BUILD/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
pins=read(BUILD/'intent.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins['sources']+pins['protected'])
runs=[];outcomes={};timings={}
for mode in ('field','map','town'):
    path='Tools/Artifacts/Frontend576/CodexLoad862'+mode.title()+'PlayerA';run=ROOT/path;runs.append(path)
    result=read(run/'execution.json');intent=read(run/'intent.json')
    assert result['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' and result['ownedProcessRetired'] and not result['changedPins']
    assert all(intent['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
    outcomes[mode]=result['outcome']
    with (run/'frame-journal.tsv').open(encoding='utf-8-sig',newline='') as f:rows=[r for r in csv.DictReader(f,delimiter='\t') if r.get('frameGate') is not None]
    ready=next(r for r in rows if r['name']=='TITLE.BIN' and r['user']=='1')
    timings[mode]=dict(titleReadyJournalMs=float(ready['tMs']),maximumOldTitleFrameMs=max(float(r['updateMs']) for r in rows),ordinaryActionMs=float(result['outcome']['milliseconds']),scope='Diagnostics include setup/candidate construction; not exact launch-to-complete-readiness/native or2s acceptance.')
assert outcomes['field']['before']==outcomes['field']['after']=='1' and outcomes['field']['source']=='FIELD.BIN' and int(outcomes['field']['byte'])==0x5284
assert outcomes['map']['before']==outcomes['map']['after']=='0' and outcomes['map']['source']=='TOWN.BIN'
assert outcomes['town']['before']=='0' and outcomes['town']['after']=='1' and outcomes['town']['source']=='TOWN.BIN'
prior=read(ROOT/'Tools/Artifacts/Save853/selected-integration-A.json')['outcomes']
assert outcomes['map']['firstMapSha256']==prior['map']['firstMapSha256'] and outcomes['map']['sha256']==prior['map']['sha256']
assert outcomes['town']['sha256']==prior['town']['sha256']
assert sha(ROOT/'Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI')=='80572ef02779de243a612401d857843aabfbe45d4f10687b7d291c409f697f50'
view=read(OUT/'ViewA/provenance.json');assert view['status']=='COMPLETED_GUARDED_SAFE_FRAMES_HASHED_BEFORE_VIEW'
create('frame-observation-A.json',dict(status='SAFE_FIELD_FRAMES_HASHED_THEN_INSPECTED_ONCE',provenance=view,observation='Both completed guarded Field buffers inspected once after hash publication: map terrain, unit/enemy markers, selected-unit portrait/status/HP and level, turn6/30, top menus and minimap present. Settled minimap state restored; idle animation phase differs. No blank/partial loading frame or old choice box observed. This is a scoped functional observation, not native pixel/timing equivalence.',priorMapTown='Map first/day0Town and Town day1 hashes compared with853; identical observations reused when equal, no protected user output opened.'))
create('selected-integration-A.json',dict(status='PASS_SELECTED_FIELD_MAP_TOWN_UNITY_INTEGRATION',build=BUILD.relative_to(ROOT).as_posix(),runs=runs,outcomes=outcomes,timings=timings,scope='Genuine originalField01 candidate rawmode4/day1/completefirstField before active replacement;production guarded TitleLoad/candidate+duplicate refusal/oldretirement/sameownedwindowdevice;normalUnity minimap toggle/restore/newpublication/mode-day preserved;newGameSession/Sound/Timingretirement. Samebuild Map02→Town and Town05day0→1 regressions.',limits='Physical originalField entry remains mandatory. Full restoration dependencygraph/native/allcorpus/WorkshopMode/VisualNovelMode/repeatedLoad/persistence/writers/2s/C3 remain open. Legacy guard/refusal/unsupported states unchanged.'))
wrapper=ROOT/'Play Original Saves Field Mode Development.cmd'
with wrapper.open('x',encoding='utf-8',newline='\r\n') as f:f.write('@echo off\npushd "%~dp0"\n"C:\\Python314\\python.exe" -I -S -B -X utf8 "Tools\\Automation\\Launch-FieldSave862.py" %*\nset "launch_status=%errorlevel%"\npopd\nexit /b %launch_status%\n')
command=list(read(ROOT/'Tools/Artifacts/Save853/adopted-user-profiles-A.json')['commands']['town'])
command[0]=str(BUILD/'Build/KamidoriPort.exe');command[command.index('-logFile')+1]=str(OUT/'User-only-placeholder.log');command.append('--canonical-original-field855')
paths=['Tools/Automation/Launch-FieldSave862.py',wrapper.relative_to(ROOT).as_posix(),'Tools/Artifacts/Save862/selected-integration-A.json','Tools/Artifacts/Save862/BudgetA/execution.json']
paths += [path+'/execution.json' for path in runs]
paths += ['Ported Game/Saves/NativeImport710/InputsA/'+p for p in ('SYS4REG.INI','SAVE/SAVE.DAT','SAVE/SAVE.BAK','SAVE/SAVE01.DAT')]
create('adopted-field-profile-A.json',dict(status='VERIFIED_SELECTED_FIELD_PROFILE',build=BUILD.relative_to(ROOT).as_posix(),command=command,verificationRuns=runs,pins=[dict(path=p,sha256=sha(ROOT/p)) for p in paths],scope='Persistent manual835branch with836startup;verified exact862binary,only Field01selected. No test/driver/timedexit args. Agent check-only;user owns physicalinput/lifetime. Existing853Map/Townwrappers retained;shippingwriters disabled.'))
print(json.dumps(dict(status='ADOPTED862_FIELD_PROFILE_NO_USER_PLAYER_LAUNCHED',timings=timings)))
