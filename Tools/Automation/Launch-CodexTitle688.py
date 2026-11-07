"""Verified opt-in canonical Title local control; shipping saves remain guarded."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(r/'Tools/Artifacts/MajorModes688/adopted-title.json')
for pin in adopt['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
b=r/adopt['build'];a=r/adopt['titleRun'];e=r/adopt['extraRun'];identity=read(b/'execution.json')
assert identity['status']=='PASS'
for q in (a,e):
 result=read(q/'execution.json');intent=read(q/'intent.json')
 assert result['status']=='PASS' and result['ownedProcessRetired'] and not result['changedPins']
 assert all(identity[k]==intent['buildIdentity'][k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(read(a/'intent.json')['command']);assert '--canonical-title-development' in cmd and '--canonical-title-extra688-test' not in cmd
if '--check-only' in sys.argv:print('PASS exact Title688 / Extra Stories launcher admission; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
out=r/'Tools/Artifacts/Frontend576'/('CodexTitle688User-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd.remove('--canonical-diagnostic-quiet')
for flag,value in (('-logFile',out/'Player.log'),('--canonical-field-report',out/'Reference'),('--canonical-frame-journal',out/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
(out/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Canonical Title with shipped append01..03; normal local input; Extra Stories entry verified, deeper choices/return unverified; only safe Title capture, no scene exports; shipping Save/Load disabled'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(out/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('Title development player launched. Select Extra Stories with normal mouse input. Shipping Save/Load disabled.')
