"""Adopt four profiles on one exact verified binary after visual and budget gates."""
from pathlib import Path
import csv,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save875';BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad875A'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
headless=read(OUT/'VerifiedA/execution.json');assert len(headless['stages'])==9 and all(s['exit']==0 for s in headless['stages']) and headless['sourcePinsStable']
budget=read(OUT/'BudgetA/execution.json');assert budget['status']=='PASS_RETAINED_COMPLETE_MEASUREMENTS' and budget['activeHardBudgetPassed']
assert read(OUT/'frame-observation-A.json')['status']=='SAFE_WORKSHOP_AND_TOWN_INSPECTED'
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
pins=read(BUILD/'intent.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins['sources']+pins['protected'])
runs=[];outcomes={};timings={}
for mode in ('workshop','field','map','town'):
    path='Tools/Artifacts/Frontend576/CodexLoad875'+mode.title()+'PlayerA';runs.append(path);run=ROOT/path;e=read(run/'execution.json');i=read(run/'intent.json')
    assert e['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' and e['ownedProcessRetired'] and not e['changedPins']
    assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'));outcomes[mode]=e['outcome']
    with (run/'frame-journal.tsv').open(encoding='utf-8-sig',newline='') as f:rows=[r for r in csv.DictReader(f,delimiter='\t') if r.get('frameGate') is not None]
    ready=next(r for r in rows if r['name']=='TITLE.BIN' and r['user']=='1')
    timings[mode]=dict(titleReadyJournalMs=float(ready['tMs']),maximumOldTitleFrameMs=max(float(r['updateMs']) for r in rows),ordinaryActionMs=float(e['outcome']['milliseconds']),scope='Journal/setup diagnostics,not exact launch-to-controllable readiness or2s acceptance.')
assert outcomes['workshop']['before']==outcomes['workshop']['after']=='0' and outcomes['workshop']['firstWorkshopSha256']
assert outcomes['field']['before']==outcomes['field']['after']=='1' and outcomes['map']['before']==outcomes['map']['after']=='0'
assert outcomes['town']['before']=='0' and outcomes['town']['after']=='1'
prior=read(ROOT/'Tools/Artifacts/Save869/selected-integration-A.json')['outcomes']
same=dict(fieldFirst=outcomes['field']['firstFieldSha256']==prior['field']['firstFieldSha256'],mapFirst=outcomes['map']['firstMapSha256']==prior['map']['firstMapSha256'],mapTown=outcomes['map']['sha256']==prior['map']['sha256'],town=outcomes['town']['sha256']==prior['town']['sha256'])
assert all(same.values()),'Changed baseline requires investigation before acceptance'
create('selected-integration-A.json',dict(status='PASS_SELECTED_ORIGINAL_WORKSHOP_FIELD_MAP_TOWN_INTEGRATION',build=BUILD.relative_to(ROOT).as_posix(),runs=runs,outcomes=outcomes,timings=timings,unchangedPriorFrames=same,
    scope='OriginalWorkshop32rawmode6/day0/source/furniture dataflow and mountedAppend3namespace;complete firstWorkshop before verified replacement;productionpage3row2/absolute32guard;ordinaryTownreturn/day0/newpublication/oldandnewretirement/windowbind. Exactsamebinary Field/Map/Town regressions.',limits='Physical originalWorkshopentry MUST. Fullgraph/native/corpus/story/repeatedLoad/persistence/writers/2s/C3 remain open.'))
wrappers={'workshop':'Play Original Saves Workshop Mode Development.cmd','field':'Play Original Saves Field Mode Development.cmd','map':'Play Original Saves Map Mode Development.cmd','town':'Play Original Saves Development.cmd'}
previous=OUT/'PreviousLaunchers';previous.mkdir(exist_ok=False)
for mode,name in wrappers.items():
    p=ROOT/name
    if p.exists():
        with (previous/name).open('xb') as f:f.write(p.read_bytes())
    text='@echo off\npushd "%~dp0"\n"C:\\Python314\\python.exe" -I -S -B -X utf8 "Tools\\Automation\\Launch-OriginalSaveProfiles.py" --manifest Tools/Artifacts/Save875/adopted-user-profiles-A.json --profile '+mode+' %*\nset "launch_status=%errorlevel%"\npopd\nexit /b %launch_status%\n'
    with p.open('w',encoding='utf-8',newline='\r\n') as f:f.write(text)
base=list(read(ROOT/'Tools/Artifacts/Save869/adopted-user-profiles-A.json')['commands']['town']);base[0]=str(BUILD/'Build/KamidoriPort.exe');base[base.index('-logFile')+1]=str(OUT/'User-only-placeholder.log')
flags=dict(workshop='--canonical-original-workshop873',field='--canonical-original-field855',map='--canonical-original-map837')
commands={m:base+([flags[m]] if m in flags else []) for m in wrappers}
paths=['Tools/Automation/Launch-OriginalSaveProfiles.py','Tools/Artifacts/Save875/selected-integration-A.json','Tools/Artifacts/Save875/BudgetA/execution.json','Tools/Artifacts/Save875/frame-observation-A.json']+list(wrappers.values())+[p+'/execution.json' for p in runs]
paths+=['Ported Game/Saves/NativeImport710/InputsA/'+p for p in ('SYS4REG.INI','SAVE/SAVE.DAT','SAVE/SAVE.BAK','SAVE/SAVE01.DAT','SAVE/SAVE02.DAT','SAVE/SAVE05.DAT','SAVE/SAVE32.DAT')]
create('adopted-user-profiles-A.json',dict(status='VERIFIED_SELECTED_PROFILES',build=BUILD.relative_to(ROOT).as_posix(),commands=commands,verificationRuns=runs,pins=[dict(path=p,sha256=sha(ROOT/p)) for p in paths],scope='Persistent four selected profiles on exact875binary;no test/driver/timed-exit args. Agent check-only;user owns input/lifetime/protected output. Prior launcher bytes preserved. Unsupportedslots/shippingwritesrefused.'))
print(json.dumps(dict(status='ADOPTED875_FOUR_PROFILES_NO_USER_PLAYER_LAUNCHED',timings=timings)))
