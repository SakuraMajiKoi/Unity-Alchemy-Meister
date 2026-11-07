"""One bounded exact-player reproduction/verification, no global input."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time
r=Path.cwd();name,build,mode=sys.argv[1:];assert mode in ('repeat-shop','arena') and all(re.fullmatch('[A-Za-z0-9_-]+',s) for s in (name,build))
a=r/'Tools/Artifacts/Frontend576'/name;a.mkdir();b=r/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
prior=read(r/'Tools/Artifacts/Frontend576/CodexMap681EntryE/intent.json');cmd=list(prior['command']);cmd[0]=str(b/'Build/KamidoriPort.exe');cmd+=['--canonical-town-tour683',mode]
for flag,value in (('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=prior['pins'];assert all(sha(Path(p))==h for p,h in pins.items())
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
(a/'intent.json').write_text(json.dumps(dict(command=cmd,buildIdentity=identity,pins=pins,timeoutSeconds=600,scope='Source-derived input-only '+mode+'; guards unchanged; safe menu frames only, no transactions.'),indent=2),encoding='utf-8')
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
p=None;start=time.monotonic();status='FAIL_TIMEOUT'
try:
 with (a/'stdout.log').open('wb') as out,(a/'stderr.log').open('wb') as err:
  p=subprocess.Popen(cmd,cwd=r,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=out,stderr=err)
  (a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,command=cmd)),encoding='utf-8')
  while time.monotonic()-start<600:
   log=(a/'Player.log').read_text(encoding='utf-8',errors='replace') if (a/'Player.log').exists() else ''
   if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
   if 'CANONICAL_TOWN683_READY' in log:
    events=(a/'Reference/map681-events.txt').read_text(encoding='utf-8')
    expected=('Shop Mode authored cancel/Town return PASS visit=2' if mode=='repeat-shop' else 'Arena cancel/Town return PASS');assert expected in events
    status='PASS';break
   if p.poll() is not None:status='FAIL_EXIT';break
   time.sleep(.25)
finally:
 if p and p.poll() is None:
  x=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20);(a/'owned-cleanup.log').write_bytes(x.stdout+x.stderr);p.wait(timeout=20)
 changed=[p for p,h in pins.items() if not Path(p).is_file() or sha(Path(p))!=h]
 if changed:status='FAIL_PIN_CHANGED'
 frames=[dict(path=q.relative_to(r).as_posix(),sha256=sha(q)) for q in (a/'Reference').glob('*.png')]
 result=dict(status=status,seconds=time.monotonic()-start,ownedProcessRetired=p is None or p.poll() is not None,changedPins=changed,frames=frames)
 (a/'execution.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(dict(status=status,artifacts=str(a))))
sys.exit(0 if status=='PASS' else 1)
