"""Verified native Enhance entry. Agents use guarded automation or --check-only."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2];assert sys.argv[1:] in ([],['--check-only'])
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
d=read(r/'Tools/Artifacts/Opcode707/adopted-workshop.json')
for p in d['pins']:assert sha(r/p['path'])==p['sha256']
b=r/d['build'];identity=read(b/'execution.json');assert identity['status']=='PASS'
for path in d['runs'].values():
 e=read(r/path/'execution.json');i=read(r/path/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(read(r/d['runs']['entry']/'intent.json')['command']);cmd.remove('--canonical-diagnostic-quiet')
assert '--canonical-opcode-audit707' not in cmd
assert '--user-room-presentation700' not in cmd and '--canonical-workshop-enhance705-tour' in cmd
if '--check-only' in sys.argv:print('PASS exact707C Workshop Enhance entry launcher; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
a=r/'Tools/Artifacts/Frontend576'/('CodexOpcode707User-'+time.strftime('%Y%m%d-%H%M%S'));a.mkdir()
for switch,value in [('-logFile',a/'Quarantined-User-Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')]:cmd[cmd.index(switch)+1]=str(value)
(a/'launch.json').write_text(json.dumps(dict(command=cmd,identity=identity,userOwnsLifetime=True,agentMustNotInspect=['Quarantined-User-Player.log','raw frame journal labels','protected scene/Room/Gallery/Replay output'],scope='Authored Workshop reconstruction -> native Enhance board, diagnostic inputs detach before local control; no arbitrary progress loading or shipping saves.'),indent=2))
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS);(a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)))
print('Reconstructing Workshop Mode and opening Enhance. Local control begins at the board. Close the window when finished. Save/Load disabled.')
