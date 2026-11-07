"""Opt-in Map Mode Arena trace: authored strongest-roster entry then local input."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(r/'Tools/Artifacts/Arena686/adopted-trace.json')
for pin in adopt['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
build=r/adopt['build'];run=r/adopt['run'];identity=read(build/'execution.json');intent=read(run/'intent.json');result=read(run/'execution.json')
assert identity['status']=='PASS' and result['status']=='PASS' and result['postHandoffRows']>=5 and result['ownedProcessRetired'] and not result['changedPins']
for key in ('assemblySha256','executableSha256'):assert identity[key]==intent['buildIdentity'][key]
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(intent['command']);assert cmd[cmd.index('--canonical-town-tour683')+1]=='arena-trace684'
if '--check-only' in sys.argv:print('PASS exact Arena686 transition launcher admission; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
a=r/'Tools/Artifacts/Frontend576'/('CodexArena686User-'+time.strftime('%Y%m%d-%H%M%S'));a.mkdir()
cmd.remove('--canonical-diagnostic-quiet')
for key,value in (('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')):cmd[cmd.index(key)+1]=str(value)
(a/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Map Mode Arena strongest ready roster through authored entry, then normal local input; passive numeric choice-record trace and frame journal stay active; no scene capture/text/voice export; shipping saves disabled'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('Map Mode Arena transition test launched. Local control begins in FIELD with levels80/64/52 selected. Finish a match and return normally, then close the window. Shipping save/load disabled.')
