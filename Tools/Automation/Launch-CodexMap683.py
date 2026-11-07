"""Persistent Map development player with verified repeat Shop and Arena menus."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(r/'Tools/Artifacts/TownMenus683/adopted.json')
for pin in adopt['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
run=r/adopt['run'];build=r/adopt['build'];intent=read(run/'intent.json');identity=read(build/'execution.json')
assert identity['status']=='PASS' and read(run/'execution.json')['status']=='PASS'
for key in ('assemblySha256','executableSha256'):assert identity[key]==intent['buildIdentity'][key]
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
if '--check-only' in sys.argv:print('PASS verified Map Mode683 launcher; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
a=r/'Tools/Artifacts/Frontend576'/('CodexMap683User-'+time.strftime('%Y%m%d-%H%M%S'));a.mkdir()
cmd=list(intent['command']);cmd.remove('--canonical-diagnostic-quiet')
assert all(flag not in cmd for flag in ('--canonical-shop-tour','--canonical-map-tour','--canonical-town-tour683'))
for key,value in (('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')):cmd[cmd.index(key)+1]=str(value)
(a/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Verified Full Map local control, repeated Church/Shop visits and Arena menu cancel; native story/scene guards retained; shipping saves disabled'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('Map Mode development session launched. Local control begins at the map. Close its window when finished. Shipping save/load disabled.')
