"""Fresh owned hidden canonical entry on the shared binary; no desktop input/capture."""
from pathlib import Path
import json,hashlib,subprocess,sys,time,re
r=Path.cwd();name,build,mode=sys.argv[1:];assert mode in ('field','dungeon','shina','generated','map-entry','room-title')
assert all(re.fullmatch('[A-Za-z0-9_-]+',x) for x in (name,build))
a=r/'Tools/Artifacts/Frontend576'/name;a.mkdir();b=r/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
pins={str(r/x['path']):x['sha256'] for x in read(b/'intent.json')['protected']}
assert all(sha(Path(p))==h for p,h in pins.items())
cmd=[str(b/'Build/KamidoriPort.exe'),'-screen-fullscreen','0','-screen-width','1024','-screen-height','576','-logFile',str(a/'Player.log'),'--canonical-diagnostic-quiet','--canonical-field-development','--canonical-frame-journal',str(a/'frame-journal.tsv'),'--canonical-field-report',str(a/'Reference'),'--canonical-opcode-audit707']
marker='CANONICAL_FIELD_DEVELOPMENT_READY'
if mode in ('dungeon','generated'):cmd+=['--canonical-field-debug-map']
if mode=='shina':cmd+=['--canonical-field-debug-map-shina']
if mode=='generated':
 gen=[sys.executable,'-I','-S','-B','Tools/DebugField/debugfield.py','--config','Tools/DebugField/debugfield.yaml','--out',str(a/'Layer')]
 with (a/'generator.log').open('xb') as f:x=subprocess.run(gen,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=300)
 assert x.returncode==0,'Generator failed; no player launched'
 cmd+=['--canonical-debug-field-layer',str(a/'Layer')]
if mode=='map-entry':cmd+=['--canonical-map-direct'];marker='CANONICAL_MAP681_READY'
if mode=='room-title':
 cmd+=['--canonical-title-development','--canonical-appends','--canonical-room689','--canonical-appendix691','--canonical-gallery693','--canonical-replay696','--canonical-replay-playback698'];marker='CANONICAL_TITLE688_READY'
assert '--user-room-presentation700' not in cmd
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
with (a/'intent.json').open('x') as f:json.dump(dict(command=cmd,buildIdentity=identity,pins=pins,timeoutSeconds=600,readyMarker=marker,scope='Exact shared-binary '+mode+' entry, guard retained, complete readiness plus five post-handoff journal rows'),f,indent=2)
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
p=None;start=time.monotonic();status='FAIL_TIMEOUT';error=None
try:
 with (a/'stdout.log').open('xb') as out,(a/'stderr.log').open('xb') as err:
  p=subprocess.Popen(cmd,cwd=r,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=out,stderr=err)
  with (a/'owned-process.json').open('x') as f:json.dump(dict(pid=p.pid,command=cmd),f)
  while time.monotonic()-start<600:
   log=(a/'Player.log').read_text(errors='replace') if (a/'Player.log').exists() else ''
   if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
   if marker in log:
    if mode=='map-entry':status='PASS';break # Existing Map handoff closes its diagnostic journal.
    journal=(a/'frame-journal.tsv').read_text(encoding='utf-8-sig',errors='replace')
    import csv,io
    if sum(x.get('user')=='1' and x.get('frameGate') is not None for x in csv.DictReader(io.StringIO(journal),delimiter='\t'))>=5:status='PASS';break
   if p.poll() is not None:status='FAIL_EXIT';break
   time.sleep(.25)
except Exception as e:error=type(e).__name__+': '+str(e);status='FAIL_RUNNER'
finally:
 if p and p.poll() is None:
  try:
   x=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20);(a/'owned-cleanup.log').write_bytes(x.stdout+x.stderr);p.wait(timeout=20)
  except Exception as e:error=type(e).__name__+': '+str(e);status='FAIL_CLEANUP'
 changed=[q for q,h in pins.items() if not Path(q).is_file() or sha(Path(q))!=h]
 if changed:status='FAIL_PIN_CHANGED'
 with (a/'execution.json').open('x') as f:json.dump(dict(status=status,error=error,seconds=time.monotonic()-start,ownedProcessRetired=p is None or p.poll() is not None,changedPins=changed),f,indent=2)
 print(json.dumps(dict(status=status,artifacts=str(a))))
sys.exit(0 if status=='PASS' else 1)
