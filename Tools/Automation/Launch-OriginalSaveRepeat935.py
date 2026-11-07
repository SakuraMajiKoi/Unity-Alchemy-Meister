"""User-only original32 -> Workshop System Load05. Agents: --check-only only."""
from pathlib import Path
import argparse,hashlib,json,subprocess,time
ROOT=Path(__file__).resolve().parents[2]
parser=argparse.ArgumentParser();parser.add_argument('--check-only',action='store_true');args=parser.parse_args()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(ROOT/'Tools/Artifacts/Save935/adopted-user-profiles-A.json');assert adopt['status']=='VERIFIED_SELECTED_REPEAT_PROFILE'
build=ROOT/adopt['build'];identity=read(build/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256']
assert sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
for pin in adopt['pins']:assert sha(ROOT/pin['path'])==pin['sha256'],pin['path']
for path in adopt['verificationRuns']:
    run=ROOT/path;e=read(run/'execution.json');i=read(run/'intent.json')
    assert e['status']=='PASS_ACTUAL_SECOND_LOAD_AND_TOWN_GAMEPLAY' and e['ownedProcessRetired'] and not e['changedPins']
    assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
cmd=list(adopt['command']);assert Path(cmd[0])==build/'Build/KamidoriPort.exe'
assert all(x in cmd for x in ('--canonical-field-development','--canonical-title-development','--canonical-title-restore835-manual','--canonical-original-workshop873','--canonical-original-reload933-user'))
assert not any(x.endswith('-test') or x.endswith('-repro') or x in ('--canonical-restore-second-load932','--canonical-original-map837','--canonical-original-field855','--canonical-original-story897','--registered-scene-safety','--canonical-diagnostic-quiet','--canonical-field-report','-batchmode','-nographics') for x in cmd)
fixture=ROOT/'Ported Game/Saves/NativeImport710/InputsA/SAVE'
for slot,digest in [('32','4f148315df3971b707e2607ddb86c9261509498c4d6f753991965458713f815b'),('05','55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e')]:assert sha(fixture/('SAVE'+slot+'.DAT'))==digest
if args.check_only:
    print('PASS935 user-only manual32->05 profile/exact verified binary/immutable inputs;no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
    p=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
    assert p.returncode==0 and name.lower().encode() not in p.stdout.lower(),'Close the existing Unity/player first.'
out=ROOT/'Tools/Artifacts/Frontend576'/('CodexLoad935UserRepeat-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd[cmd.index('-logFile')+1]=str(out/'Quarantined-User-Player.log')
with (out/'launch.json').open('x',encoding='utf-8') as f:json.dump(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Persistent selected development original32 then05;all shipping writes/other slot admissions refused. Loading2s/native/fullacceptance open.',agentMustNotInspect=['Quarantined-User-Player.log','user gameplay/protected output']),f,indent=2)
p=subprocess.Popen(cmd,cwd=ROOT,creationflags=subprocess.DETACHED_PROCESS)
with (out/'owned-process.json').open('x',encoding='utf-8') as f:json.dump(dict(pid=p.pid,userOwnsLifetime=True),f)
print('At Title: Load Data -> fourth tab,third row (SAVE32). In Workshop choose System -> Load -> first tab,sixth row (SAVE05),then confirm. Town should open at0Days;try1Day. The game stays open until you close it. Measured setup is about32seconds and each reconstruction about29seconds;the2second target remains open and shipping saving stays disabled.')
