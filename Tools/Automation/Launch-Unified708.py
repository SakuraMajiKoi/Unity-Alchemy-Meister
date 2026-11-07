"""Verified shared development binary. Agents may use --check-only, never user Room presentation."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2]
assert len(sys.argv)>=2,'Expected a named development entry'
mode=sys.argv[1];args=sys.argv[2:];check='--check-only' in args
extra=[x for x in args if x!='--check-only']
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(r/'Tools/Artifacts/Unified708/adopted.json');profile=adopt['profiles'][mode]
assert not extra or mode=='generated','Only Generated Field Mode accepts generator parameters'
for pin in adopt['pins']:assert sha(r/pin['path'])==pin['sha256'],pin['path']
b=r/adopt['build'];identity=read(b/'execution.json');assert identity['status']=='PASS'
for path in profile['verificationRuns']:
 e=read(r/path/'execution.json');i=read(r/path/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
assert sha(b/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=list(profile['command']);assert Path(cmd[0])==b/'Build/KamidoriPort.exe'
assert '--canonical-opcode-audit707' not in cmd and '--canonical-diagnostic-quiet' not in cmd
if mode in ('title','room'):
 assert '--user-room-presentation700' in cmd and '--canonical-field-report' not in cmd
else:assert '--user-room-presentation700' not in cmd
generator=[sys.executable,'-I','-S','-B',str(r/'Tools/DebugField/debugfield.py'),'--config',str(r/'Tools/DebugField/debugfield.yaml')]
if mode=='generated':
 x=subprocess.run(generator+extra+['--check-only'],cwd=r,capture_output=True,text=True,encoding='utf-8',timeout=120)
 assert x.returncode==0,x.stderr
if check:print('PASS shared '+Path(adopt['build']).name+' '+mode+' command; no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the existing Unity/player first.'
a=r/'Tools/Artifacts/Frontend576'/('CodexUnified708User-'+mode+'-'+time.strftime('%Y%m%d-%H%M%S'));a.mkdir()
if mode=='generated':
 with (a/'generator.log').open('xb') as f:x=subprocess.run(generator+extra+['--out',str(a/'Layer')],cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=300)
 assert x.returncode==0,'Generator refused the configuration; no player launched'
 cmd[cmd.index('--canonical-debug-field-layer')+1]=str(a/'Layer')
for flag,value in (('-logFile',a/'Quarantined-User-Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')):
 if flag in cmd:cmd[cmd.index(flag)+1]=str(value)
with (a/'launch.json').open('x',encoding='utf-8') as f:json.dump(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope=profile['scope'],agentMustNotInspect=['Quarantined-User-Player.log','protected scene/Room/Gallery/Replay presentation','raw user frame-journal labels'],shippingSaveLoad='disabled'),f,indent=2)
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
with (a/'owned-process.json').open('x') as f:json.dump(dict(pid=p.pid,userOwnsLifetime=True),f)
print(profile['message']+' Close the window when finished. Shipping Save/Load remains disabled.')
