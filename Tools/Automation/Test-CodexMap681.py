"""One hidden exact-binary Map Mode input tour, no original process/global input."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time
r=Path.cwd();name,build=sys.argv[1:3];mode=sys.argv[3] if len(sys.argv)==4 else 'town-tour';assert mode in ('town-tour','direct-return','direct-entry') and all(re.fullmatch('[A-Za-z0-9_-]+',s) for s in (name,build))
a=r/'Tools/Artifacts/Frontend576'/name;a.mkdir();b=r/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
prior=read(r/'Tools/Artifacts/Frontend576/CodexWorkshop674PlayerE2/intent.json');cmd=list(prior['command']);cmd[0]=str(b/'Build/KamidoriPort.exe')
cmd.remove('--canonical-workshop-tour');cmd+=['--canonical-map-tour','--canonical-workshop-base-game']
if mode!='town-tour':
 for flag in ('--canonical-field-debug-map','--canonical-debug-town-transition','--canonical-debug-workshop-transition','--canonical-workshop-base-game'):cmd.remove(flag)
 for flag in ('--canonical-debug-field-layer','--canonical-field-debug-objects'):
  at=cmd.index(flag);del cmd[at:at+2]
 cmd+=['--canonical-map-direct']
 if mode=='direct-entry':cmd.remove('--canonical-map-tour')
marker='CANONICAL_MAP681_RETURN_READY' if mode=='direct-return' else 'CANONICAL_MAP681_READY'
for flag,value in (('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins={p:h for p,h in prior['pins'].items() if 'CodexWorkshop674E' not in p};assert all(sha(Path(p))==h for p,h in pins.items())
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
(a/'intent.json').write_text(json.dumps(dict(command=cmd,buildIdentity=identity,pins=pins,timeoutSeconds=600,scope='Authored Field victory, Town World, Map Mode, Town return and Map Mode reentry; isolated development profile, no saves/protected capture'),indent=2),encoding='utf-8')
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
p=None;start=time.monotonic();status='FAIL_TIMEOUT'
try:
 with (a/'stdout.log').open('wb') as out,(a/'stderr.log').open('wb') as err:
  p=subprocess.Popen(cmd,cwd=r,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=out,stderr=err)
  (a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,command=cmd)),encoding='utf-8')
  while time.monotonic()-start<600:
   log=(a/'Player.log').read_text(encoding='utf-8',errors='replace') if (a/'Player.log').exists() else ''
   if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
   if marker in log:
    if mode=='direct-entry':assert 'debug-full-map-idle mode=2' in (a/'Reference/map681-entry-events.txt').read_text(encoding='utf-8')
    else:
     events=(a/'Reference/map681-events.txt').read_text(encoding='utf-8');assert 'Map Mode authored Town return PASS' in events and events.count('Map Mode interactive ALLMAP entry PASS')==(1 if mode=='direct-return' else 2)
    status='PASS';break
   if p.poll() is not None:status='FAIL_EXIT';break
   time.sleep(.25)
finally:
 if p and p.poll() is None:
  x=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20);(a/'owned-cleanup.log').write_bytes(x.stdout+x.stderr);p.wait(timeout=20)
 changed=[p for p,h in pins.items() if not Path(p).is_file() or sha(Path(p))!=h]
 frames=[dict(path=q.relative_to(r).as_posix(),sha256=sha(q)) for q in (a/'Reference').glob('*.png')]
 if changed:status='FAIL_PIN_CHANGED'
 result=dict(status=status,seconds=time.monotonic()-start,ownedProcessRetired=p is None or p.poll() is not None,changedPins=changed,frames=frames)
 (a/'execution.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(dict(status=status,artifacts=str(a))))
sys.exit(0 if status=='PASS' else 1)
