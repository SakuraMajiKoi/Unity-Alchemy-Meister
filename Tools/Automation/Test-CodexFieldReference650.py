from pathlib import Path
import subprocess,time,json,hashlib,sys
r=Path.cwd();a=r/'Tools/Artifacts/Frontend576/CodexFieldDevelopment650ReferenceA';a.mkdir();b=r/'Tools/Artifacts/Frontend576/CodexFieldDevelopment650A';identity=json.loads((b/'execution.json').read_text(encoding='utf-8'));assert identity['status']=='PASS'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
exe=b/'Build/KamidoriPort.exe';assert sha(exe)==identity['executableSha256'];cmd=[str(exe),'-screen-fullscreen','0','-screen-width','1024','-screen-height','576','-logFile',str(a/'Player.log'),'--canonical-field-development','--canonical-field-reference','--canonical-field-report',str(a/'Reference')]
(a/'intent.json').write_text(json.dumps(dict(scope='Single paired canonical reference FIELD diagnostic on exact650A player; no user preview, no original process/global input/desktop capture',command=cmd,buildIdentity=identity,timeoutSeconds=600),indent=2),encoding='utf-8')
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
p=subprocess.Popen(cmd,startupinfo=startup,stdout=subprocess.PIPE,stderr=subprocess.PIPE,creationflags=subprocess.CREATE_NO_WINDOW);start=time.monotonic();status='TIMEOUT';reason=''
while p.poll() is None and time.monotonic()-start<600:
 log=(a/'Player.log').read_text(encoding='utf-8',errors='replace') if (a/'Player.log').exists() else ''
 if 'CANONICAL_FIELD_DEVELOPMENT_READY' in log:status='FIELD_READY';break
 if 'Exception:' in log or 'Exception ' in log:status='FAIL';reason='Retained player exception';break
 time.sleep(.25)
if p.poll() is None:
 cleanup=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20);(a/'owned-cleanup.log').write_bytes(cleanup.stdout+cleanup.stderr)
stdout,stderr=p.communicate(timeout=20);(a/'stdout.log').write_bytes(stdout);(a/'stderr.log').write_bytes(stderr)
(a/'execution.json').write_text(json.dumps(dict(status=status,reason=reason,seconds=time.monotonic()-start,exit=p.returncode,pid=p.pid,ownedProcessRetired=p.poll() is not None),indent=2),encoding='utf-8');print(json.dumps(dict(status=status,seconds=time.monotonic()-start)))
