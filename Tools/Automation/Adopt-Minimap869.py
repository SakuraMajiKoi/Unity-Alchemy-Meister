"""Adopt three profiles of one verified binary, preserving previous launcher bytes."""
from pathlib import Path
import csv,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save869';BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad869A'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
reuse=read(OUT/'test-intent-A.json');assert reuse['status']=='FROZEN_UNITY_ONLY_API_CORRECTION'
assert sha(ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalRestoreViewDriver834.cs')==reuse['afterDriverSha256']
headless=read(ROOT/reuse['reusedHeadless']['path'])
assert sha(ROOT/reuse['reusedHeadless']['path'])==reuse['reusedHeadless']['sha256']
assert len(headless['stages'])==10 and headless['sourcePinsStable'] and all(x['exit']==0 for x in headless['stages'])
budget=read(OUT/'BudgetA/execution.json');assert budget['status']=='PASS_RETAINED_COMPLETE_MEASUREMENTS' and budget['activeHardBudgetPassed']
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert sha(BUILD/'Build/KamidoriPort.exe')==identity['executableSha256']
assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
pins=read(BUILD/'intent.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins['sources']+pins['protected'])
runs=[];outcomes={};timings={}
for mode in ('field','map','town','pixels'):
    path='Tools/Artifacts/Frontend576/CodexLoad869'+('FieldPixelsA' if mode=='pixels' else mode.title()+'PlayerA')
    run=ROOT/path;runs.append(path);result=read(run/'execution.json');intent=read(run/'intent.json')
    assert result['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'
    assert result['ownedProcessRetired'] and not result['changedPins']
    assert all(intent['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
    outcomes[mode]=result['outcome']
    with (run/'frame-journal.tsv').open(encoding='utf-8-sig',newline='') as f:rows=[r for r in csv.DictReader(f,delimiter='\t') if r.get('frameGate') is not None]
    ready=next(r for r in rows if r['name']=='TITLE.BIN' and r['user']=='1')
    timings[mode]=dict(titleReadyJournalMs=float(ready['tMs']),maximumOldTitleFrameMs=max(float(r['updateMs']) for r in rows),
        ordinaryActionMs=float(result['outcome']['milliseconds']),scope='Setup/construction journal diagnostics;not exact launch-to-controllability/native/2s acceptance.')
assert outcomes['pixels']['intermediatePixelsVerified'] and outcomes['pixels']['pixelDiagnostic']
assert not outcomes['field']['pixelDiagnostic']
assert outcomes['field']['before']==outcomes['field']['after']=='1'
assert outcomes['map']['before']==outcomes['map']['after']=='0'
assert outcomes['town']['before']=='0' and outcomes['town']['after']=='1'
prior=read(ROOT/'Tools/Artifacts/Save862/selected-integration-A.json')['outcomes']
comparisons=dict(mapFirstUnchanged=outcomes['map']['firstMapSha256']==prior['map']['firstMapSha256'],
    mapTownUnchanged=outcomes['map']['sha256']==prior['map']['sha256'],townUnchanged=outcomes['town']['sha256']==prior['town']['sha256'],
    fieldFirstUnchanged=outcomes['field']['firstFieldSha256']==prior['field']['firstFieldSha256'])
view=read(OUT/'ViewA/provenance.json');assert view['status']=='COMPLETED_GUARDED_SAFE_FIELD_HASHED_BEFORE_VIEW'
observation=read(OUT/'frame-observation-A.json');assert observation['status']=='SAFE_HIDDEN_AND_RESTORED_FIELD_INSPECTED'
create('selected-integration-A.json',dict(status='PASS_SELECTED_FIELD_VISIBILITY_MAP_TOWN_UNITY_INTEGRATION',build=BUILD.relative_to(ROOT).as_posix(),
    runs=runs,outcomes=outcomes,timings=timings,priorHashComparisons=comparisons,
    scope='Native counted-owner empty-range correction preserves original saved background0. Guarded Title/production original load/candidate verified before replacement/changedcandidate and duplicate refusal/oldretirement/windowbind;normalUnity Field hide/restore with intermediate pixel oracle,Map02→Town/day0,Town05day0→1;new GameSession/Sound/Timing retirement.',
    limits='Physical Field retest mandatory. Fullgraph/native/allcorpus/WorkshopMode/VisualNovelMode/repeatedLoad/persistence/writers/2s/C3 remain open. Diagnostic readbacks separate from normal active frame budget.'))
old=OUT/'PreviousLaunchers';old.mkdir(exist_ok=False)
wrappers={'field':'Play Original Saves Field Mode Development.cmd','map':'Play Original Saves Map Mode Development.cmd','town':'Play Original Saves Development.cmd'}
for mode,name in wrappers.items():
    p=ROOT/name
    with (old/name).open('xb') as f:f.write(p.read_bytes())
    text='@echo off\npushd "%~dp0"\n"C:\\Python314\\python.exe" -I -S -B -X utf8 "Tools\\Automation\\Launch-Save869.py" --profile '+mode+' %*\nset "launch_status=%errorlevel%"\npopd\nexit /b %launch_status%\n'
    with p.open('w',encoding='utf-8',newline='\r\n') as f:f.write(text)
base=list(read(ROOT/'Tools/Artifacts/Save853/adopted-user-profiles-A.json')['commands']['town'])
base[0]=str(BUILD/'Build/KamidoriPort.exe');base[base.index('-logFile')+1]=str(OUT/'User-only-placeholder.log')
commands={mode:base+(['--canonical-original-field855'] if mode=='field' else ['--canonical-original-map837'] if mode=='map' else []) for mode in wrappers}
paths=['Tools/Automation/Launch-Save869.py','Tools/Artifacts/Save869/selected-integration-A.json','Tools/Artifacts/Save869/BudgetA/execution.json','Tools/Artifacts/Save869/frame-observation-A.json']
paths+=list(wrappers.values())+[path+'/execution.json' for path in runs]
paths+=['Ported Game/Saves/NativeImport710/InputsA/'+p for p in ('SYS4REG.INI','SAVE/SAVE.DAT','SAVE/SAVE.BAK','SAVE/SAVE01.DAT','SAVE/SAVE02.DAT','SAVE/SAVE05.DAT')]
create('adopted-user-profiles-A.json',dict(status='VERIFIED_SELECTED_PROFILES',build=BUILD.relative_to(ROOT).as_posix(),commands=commands,
    verificationRuns=runs,pins=[dict(path=p,sha256=sha(ROOT/p)) for p in paths],
    scope='Same exact869binary for all three persistent manual profiles. No diagnostic driver/test/timed-exit args. Agent check-only;user owns physical input/lifetime and protected output. Prior wrapper bytes retained. Shipping writes/unsupported profiles refused.'))
print(json.dumps(dict(status='ADOPTED869_NO_USER_PLAYER_LAUNCHED',timings=timings,priorHashComparisons=comparisons)))
