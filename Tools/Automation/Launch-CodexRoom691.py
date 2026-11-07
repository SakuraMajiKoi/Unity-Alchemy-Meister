"""Verified691 Room/Music/Appendix background-only profile; Gallery/Replay refused."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(r/'Tools/Artifacts/Room691/adopted-room.json')
for pin in adopt['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
b=r/adopt['build'];a=r/adopt['titleRun'];e=r/adopt['musicRun'];appendix=r/adopt['appendixRun'];identity=read(b/'execution.json')
assert identity['status']=='PASS'
for q in (a,e,appendix):
 result=read(q/'execution.json');intent=read(q/'intent.json')
 assert result['status']=='PASS' and result['ownedProcessRetired'] and not result['changedPins']
 assert all(identity[k]==intent['buildIdentity'][k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(read(a/'intent.json')['command']);assert '--canonical-title-development' in cmd and '--canonical-title-extra688-test' not in cmd
assert '--canonical-room689' in cmd and '--canonical-appendix691' in cmd and '--canonical-room689-test' not in cmd and '--canonical-direct-index-verify690' not in cmd
if '--check-only' in sys.argv:print('PASS exact Room691 overview/Music/Appendix launcher admission; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
out=r/'Tools/Artifacts/Frontend576'/('CodexRoom691User-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd.remove('--canonical-diagnostic-quiet')
for flag,value in (('-logFile',out/'Player.log'),('--canonical-field-report',out/'Reference'),('--canonical-frame-journal',out/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
(out/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Canonical Title/Room overview/Music/Return profile; normal local input; Gallery/Replay cold-refused; Appendix background-only entry/cancel. Only safe Title captures; no collection exports; shipping Save/Load disabled'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(out/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('Room development player launched. Select Eushully Room, then Music; right click returns to Room. Return restarts to Title. Appendix (fourth Room button) shows only the background; right click returns. Gallery/Replay remain refused. Shipping Save/Load disabled.')
