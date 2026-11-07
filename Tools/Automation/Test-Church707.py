"""Exact-binary named Workshop recipe capture/reconstruction; one hidden owned player."""
from pathlib import Path
import sys,json,hashlib,subprocess,time,re
r=Path.cwd();name,build=sys.argv[1:];action="write";slot="unused705"
assert all(re.fullmatch('[A-Za-z0-9_-]+',s) for s in (name,build,slot)) and action in ('write','read','refuse','read-base')
a=r/'Tools/Artifacts/Frontend576'/name;a.mkdir();b=r/'Tools/Artifacts/Frontend576'/build
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=json.loads((b/'execution.json').read_text());assert identity['status']=='PASS'
base=r/'Tools/Artifacts/Frontend576/CodexWorkshop674PlayerE2'
prior=json.loads((base/'intent.json').read_text());cmd=prior['command'];cmd[0]=str(b/'Build/KamidoriPort.exe')
for switch,value in [('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')]:cmd[cmd.index(switch)+1]=str(value)
cmd+=['--canonical-workshop-church707-tour','--canonical-workshop-base-game','--canonical-opcode-audit707']
if action=='read-base':cmd+=['--canonical-workshop-base-game','--canonical-opcode-audit707']
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
pins={p:h for p,h in prior['pins'].items() if 'CodexWorkshop674E' not in p}
assert all(sha(Path(p))==h for p,h in pins.items())
(a/'intent.json').write_text(json.dumps(dict(command=cmd,buildIdentity=identity,pins=pins,timeoutSeconds=1200,scope='Native input complete Enhance interaction audit; no recipe read/write, no gameplay injection; hidden owned process'),indent=2))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
start=time.monotonic();status='FAIL_TIMEOUT';p=None
try:
 with (a/'stdout.log').open('wb') as out,(a/'stderr.log').open('wb') as err:
  p=subprocess.Popen(cmd,cwd=r,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=out,stderr=err)
  (a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,command=cmd)))
  while time.monotonic()-start<1200:
   log=(a/'Player.log').read_text(errors='replace') if (a/'Player.log').exists() else ''
   if 'Exception:' in log or 'Exception ' in log:
    status='PASS_REFUSAL' if action=='refuse' and 'Workshop reconstruction refused before local control:' in log and 'CANONICAL_CHURCH707_READY' not in log else 'FAIL_EXCEPTION';break
   if 'CANONICAL_CHURCH707_READY' in log:status='FAIL_ACCEPTED_CORRUPT' if action=='refuse' else 'PASS';break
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
sys.exit(0 if result['status'] in ('PASS','PASS_REFUSAL') else 1)
