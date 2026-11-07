"""Verified Room player: Replay navigation, registered playback still refused."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
d=read(r/'Tools/Artifacts/Room699/adopted-room.json')
for p in d['pins']:assert sha(r/p['path'])==p['sha256'],p['path']
b=r/d['build'];identity=read(b/'execution.json');assert identity['status']=='PASS'
for key in ('repeatRun','titleRun'):
 q=r/d[key];e=read(q/'execution.json');i=read(q/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(read(r/d['titleRun']/'intent.json')['command']);assert '--canonical-room689-test' not in cmd and '--canonical-replay696' in cmd and '--canonical-replay-playback698' in cmd
if '--check-only' in sys.argv:print('PASS exact699 Room repeated guarded Replay launcher admission; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20);assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
out=r/'Tools/Artifacts/Frontend576'/('CodexReplay699User-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir();cmd.remove('--canonical-diagnostic-quiet')
for flag,value in (('-logFile',out/'Player.log'),('--canonical-field-report',out/'Reference'),('--canonical-frame-journal',out/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
(out/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='First Replay entry only; retained black/voice guard. Held native skip/release/reentry verified; other registered entries and shipping persistence refused.'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS);(out/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('Room player ready to launch. Select only the first Replay preview. Hold Ctrl to skip, release to pause at the next message, then hold to finish. Repeat the same entry; right-click returns from the menu to Room. Presentation stays black and scene voices suppressed. Other entries remain refused.')
