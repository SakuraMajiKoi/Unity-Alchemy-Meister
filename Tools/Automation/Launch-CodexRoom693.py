"""Verified693D Room/Gallery black-source profile; Replay still refused."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(r/'Tools/Artifacts/Room693/adopted-room.json')
for pin in adopt['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
b=r/adopt['build'];identity=read(b/'execution.json');assert identity['status']=='PASS'
for name in ('titleRun','musicRun','appendixRun','galleryRun','extraRun'):
 q=r/adopt[name];result=read(q/'execution.json');intent=read(q/'intent.json')
 assert result['status']=='PASS' and result['ownedProcessRetired'] and not result['changedPins']
 assert all(identity[k]==intent['buildIdentity'][k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(read(r/adopt['titleRun']/'intent.json')['command'])
assert all(flag in cmd for flag in ('--canonical-title-development','--canonical-room689','--canonical-appendix691','--canonical-gallery693'))
assert '--canonical-room689-test' not in cmd and '--canonical-title-extra688-test' not in cmd
if '--check-only' in sys.argv:print('PASS exact693D Room/Gallery/Music/Appendix launcher admission; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
out=r/'Tools/Artifacts/Frontend576'/('CodexRoom693User-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd.remove('--canonical-diagnostic-quiet')
for flag,value in (('-logFile',out/'Player.log'),('--canonical-field-report',out/'Reference'),('--canonical-frame-journal',out/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
(out/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Canonical Title/Room/Gallery source-excluded black destinations/Music/Appendix profile. Replay refused; no collection exports; shipping Save/Load disabled.'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(out/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('Room development player launched. Open Gallery (first Room button): safe menu controls and black thumbnails. Right click returns to Room. Music and background-only Appendix remain available. Replay remains refused; shipping Save/Load disabled.')
