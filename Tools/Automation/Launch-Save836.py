"""Corrected persistent original Town05 profile. Agents may run --check-only only."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
ROOT=Path(__file__).resolve().parents[2]
check=sys.argv[1:]==['--check-only'];assert check or not sys.argv[1:]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(ROOT/'Tools/Artifacts/Save836/adopted-user-profile-A.json')
build=ROOT/adopt['build'];identity=read(build/'execution.json')
assert identity['status']=='PASS' and not identity['violations']
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256']
assert sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
for pin in adopt['pins']:assert sha(ROOT / pin['path'])==pin['sha256'],pin['path']
for path,status in adopt['verificationRuns']:
    run=ROOT/path;e=read(run/'execution.json');i=read(run/'intent.json')
    assert e['status']==status and e['ownedProcessRetired'] and not e['changedPins']
    assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
cmd=list(adopt['command']);assert Path(cmd[0])==build/'Build/KamidoriPort.exe'
assert '--canonical-title-restore835-manual' in cmd and '--canonical-title-development' in cmd
assert not any(x.endswith('-test') or x.endswith('-repro') or x in ('-batchmode','-nographics','--canonical-field-report','--canonical-diagnostic-quiet') for x in cmd)
fixture=ROOT/'Ported Game/Saves/NativeImport710/InputsA'
assert sha(fixture/'SAVE/SAVE05.DAT')=='55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e'
assert all((fixture/p).is_file() for p in ('SYS4REG.INI','SAVE/SAVE.DAT','SAVE/SAVE.BAK'))
if check:
    print('PASS836manualpersistentcommand/exactverifiedbinary/same-startup-branch/fixtures; no player launched')
    raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
    p=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
    assert p.returncode==0 and name.lower().encode() not in p.stdout.lower(),'Close the existing Unity/player first.'
out=ROOT/'Tools/Artifacts/Frontend576'/('CodexLoad836User-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd[cmd.index('-logFile')+1]=str(out/'Quarantined-User-Player.log')
with (out/'launch.json').open('x') as f:
    json.dump(dict(command=cmd,identity=identity,userOwnsLifetime=True,
        scope='Persistent development-only Title/firstpageSAVE05/sixthrow/WorkshopModeTown. Only selected original slot admitted; shipping writers and other loads disabled. Loading target2s still unmet.',
        agentMustNotInspect=['Quarantined-User-Player.log','user gameplay/protected output']),f,indent=2)
p=subprocess.Popen(cmd,cwd=ROOT,creationflags=subprocess.DETACHED_PROCESS)
with (out/'owned-process.json').open('x') as f:json.dump(dict(pid=p.pid,userOwnsLifetime=True),f)
print('Opening original-save development profile. Startup still takes about35-45seconds; it should now reach Title. Load: firstpage,SAVE05(sixthrow),confirm; Town starts at0Days. Try1Day. Selected load still takes about15seconds. Close the window when finished; shipping saving remains disabled.')
