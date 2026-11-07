"""Exercise the real user launcher, adding only hidden diagnostic isolation; bounded owned process."""
from pathlib import Path
import subprocess,runpy,sys,time,json,hashlib
from unittest.mock import patch
r=Path.cwd();original=subprocess.Popen;owned=[]
def hidden(cmd,**kwargs):
 cmd=list(cmd)+['--canonical-diagnostic-quiet'];log=Path(cmd[cmd.index('-logFile')+1]);a=log.parent
 startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
 kwargs.update(startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=(a/'verify.stdout.log').open('wb'),stderr=(a/'verify.stderr.log').open('wb'))
 p=original(cmd,**kwargs);owned.append((p,a,cmd));return p
try:
 with patch('subprocess.Popen',hidden):
  # Tasklist subprocess.run also uses Popen; only intercept the actual player.
  def only_player(cmd,**kwargs):
   return hidden(cmd,**kwargs) if str(cmd[0]).endswith('KamidoriPort.exe') else original(cmd,**kwargs)
  with patch('subprocess.Popen',only_player):runpy.run_path(str(r/'Tools/Automation/Launch-CodexWorkshop675State.py'),run_name='__main__')
 assert len(owned)==1
 p,a,cmd=owned[0];start=time.monotonic();status='FAIL_TIMEOUT'
 while time.monotonic()-start<150:
  log=(a/'Player.log').read_text(errors='replace') if (a/'Player.log').exists() else ''
  if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
  if 'CANONICAL_WORKSHOP675_READY' in log:status='PASS';break
  if p.poll() is not None:status='FAIL_EXIT';break
  time.sleep(.25)
finally:
 for p,a,cmd in owned:
  if p.poll() is None:subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20)
  p.wait(timeout=20)
if owned:
 frames=[dict(path=q.relative_to(r).as_posix(),sha256=hashlib.sha256(q.read_bytes()).hexdigest()) for q in (a/'Reference').glob('*.png')]
 result=dict(status=status,seconds=time.monotonic()-start,actualCommand=cmd,launcherSha256=hashlib.sha256((r/'Tools/Automation/Launch-CodexWorkshop675State.py').read_bytes()).hexdigest(),ownedProcessRetired=p.poll() is not None,frames=frames)
 (a/'launcher-verification.json').write_text(json.dumps(result,indent=2));print(json.dumps(dict(status=status,artifacts=str(a))))
 sys.exit(0 if status=='PASS' else 1)
