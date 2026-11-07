"""Persistent opt-in Map Mode session; admitted exact player proof required."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(r/'Tools/Artifacts/MapMode681/adopted.json')
for p in adopt['pins']:assert sha(r/p['path'])==p['sha256'],p['path']
run=r/adopt['run'];build=r/adopt['build'];intent=read(run/'intent.json');result=read(run/'execution.json');identity=read(build/'execution.json')
assert result['status']=='PASS' and result['ownedProcessRetired'] and not result['changedPins'] and identity['status']=='PASS'
for key in ('assemblySha256','executableSha256'):assert identity[key]==intent['buildIdentity'][key]
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
if '--check-only' in sys.argv:print('PASS verified Map Mode launcher; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
a=r/'Tools/Artifacts/Frontend576'/('CodexMap681User-'+time.strftime('%Y%m%d-%H%M%S'));a.mkdir()
cmd=list(intent['command']);cmd.remove('--canonical-diagnostic-quiet')
for key,value in (('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')):cmd[cmd.index(key)+1]=str(value)
(a/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Verified authored TITLE Full Map/DEBUGAM -> Map Mode; same-binary Town return tested separately. Driver detaches for real local input; ordinary Town World event gates retained; no shipping save/load'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('Map Mode development session launched through the authored Full Map recipe. Local control begins at the map. Close its window when finished. Shipping save/load disabled.')
