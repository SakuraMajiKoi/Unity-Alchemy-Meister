"""Exact-binary input-only VN controls tour; no dialogue-frame captures."""
from pathlib import Path
import sys,json,hashlib,subprocess,time,re
r=Path.cwd();name,build,slot=sys.argv[1:]
assert all(re.fullmatch('[A-Za-z0-9_-]+',s) for s in (name,build,slot))
a=r/'Tools/Artifacts/Frontend576'/name;a.mkdir();b=r/'Tools/Artifacts/Frontend576'/build
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=json.loads((b/'execution.json').read_text());assert identity['status']=='PASS'
prior=json.loads((r/'Tools/Artifacts/Frontend576/CodexWorkshop674PlayerE2/intent.json').read_text());cmd=prior['command'];cmd[0]=str(b/'Build/KamidoriPort.exe')
for switch,value in [('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')]:cmd[cmd.index(switch)+1]=str(value)
cmd+=['--canonical-workshop-state-write',slot,'--canonical-vn-controls679-tour','--canonical-workshop-base-game']
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
pins={p:h for p,h in prior['pins'].items() if 'CodexWorkshop674E' not in p};assert all(sha(Path(p))==h for p,h in pins.items())
(a/'intent.json').write_text(json.dumps(dict(command=cmd,buildIdentity=identity,pins=pins,timeoutSeconds=900,scope='Hidden input-only authored Auto/Hide/all-text skip tour; guarded canonical Workshop follow-up; no dialogue capture; isolated development state'),indent=2))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
start=time.monotonic();status='FAIL_TIMEOUT';p=None
try:
 with (a/'stdout.log').open('wb') as out,(a/'stderr.log').open('wb') as err:
  p=subprocess.Popen(cmd,cwd=r,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=out,stderr=err)
  (a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,command=cmd)))
  while time.monotonic()-start<900:
   log=(a/'Player.log').read_text(errors='replace') if (a/'Player.log').exists() else ''
   if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
   if 'CANONICAL_WORKSHOP676_READY' in log:
    assert (a/'Reference/visual-novel679-events.txt').is_file();status='PASS';break
   if p.poll() is not None:status='FAIL_EXIT';break
   time.sleep(.25)
finally:
 if p and p.poll() is None:
  x=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20);(a/'owned-cleanup.log').write_bytes(x.stdout+x.stderr);p.wait(timeout=20)
 frames=[dict(path=q.relative_to(r).as_posix(),sha256=sha(q)) for q in (a/'Reference').glob('*.png')]
 changed=[p for p,h in pins.items() if not Path(p).exists() or sha(Path(p))!=h]
 result=dict(status=status,seconds=time.monotonic()-start,ownedProcessRetired=p is None or p.poll() is not None,changedPins=changed,frames=frames)
 if changed:result['status']='FAIL_PIN_CHANGED'
 (a/'execution.json').write_text(json.dumps(result,indent=2));print(json.dumps(dict(status=result['status'],artifacts=str(a))))
sys.exit(0 if result['status']=='PASS' else 1)
