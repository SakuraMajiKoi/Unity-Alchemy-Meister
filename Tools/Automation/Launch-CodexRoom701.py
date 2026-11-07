"""MANUAL USER ONLY. Agents may run --check-only, never launch this profile."""
from pathlib import Path
import json,hashlib,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
d=read(r/'Tools/Artifacts/Room701/adopted-room.json')
for pin in d['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
b=r/d['build'];identity=read(b/'execution.json');assert identity['status']=='PASS'
for key in ('repeatRun','galleryRun','musicRun','appendixRun','titleRun','extraRun'):
 e=read(r/d[key]/'execution.json');i=read(r/d[key]/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert '--user-room-presentation700' not in i['command']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(read(r/d['titleRun']/'intent.json')['command'])
cmd.remove('--canonical-diagnostic-quiet')
at=cmd.index('--canonical-field-report');del cmd[at:at+2]
cmd.append('--user-room-presentation700')
allowed={'--canonical-field-development','--canonical-title-development','--canonical-appends','--canonical-room689','--canonical-appendix691','--canonical-gallery693','--canonical-replay696','--canonical-replay-playback698','--canonical-frame-journal'}
assert not any(s.startswith('--canonical-') and s not in allowed for s in cmd)
assert all(s in cmd for s in allowed-{'--canonical-appends','--canonical-frame-journal'})
assert '--canonical-field-report' not in cmd and '--canonical-room689-test' not in cmd
if '--check-only' in sys.argv:
 print('PASS exact701 user-only launcher configuration; guarded evidence verified; no unguarded process launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
out=r/'Tools/Artifacts/Frontend576'/('CodexRoom701User-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
for flag,value in (('-logFile',out/'Quarantined-User-Player.log'),('--canonical-frame-journal',out/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
(out/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,userPresentation=True,agentMayRead=['launch.json','owned-process.json','numeric projection from Project-UserFrames700.py'],agentMustNotInspect=['Quarantined-User-Player.log','raw frame-journal.tsv labels','screen pixels','scene text','voices'],scope='Manual user normal Room presentation. Only the already admitted first Replay scene; other registered roots and shipping persistence remain refused. No diagnostic frame export.'),indent=2),encoding='utf-8')
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(out/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)),encoding='utf-8')
print('User Room player launched with normal presentation. Test Gallery/Appendix and the first Replay preview; other Replay entries remain unsupported. Agents must use the separate guarded automation.')
