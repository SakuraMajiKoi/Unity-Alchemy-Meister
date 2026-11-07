"""Exact-player Gallery694 background-only entry/cancel and Room regressions; no protected exports."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time
r=Path.cwd();name,build,mode=sys.argv[1:]
assert mode in ('title','music','gallery','galleryviewer','appendixtour') and all(re.fullmatch('[A-Za-z0-9_-]+',s) for s in (name,build))
a=r/'Tools/Artifacts/Frontend576'/name;a.mkdir();b=r/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
prior=read(r/'Tools/Artifacts/Frontend576/CodexTitle688PlayerTitleC/intent.json');cmd=list(prior['command'])
cmd[0]=str(b/'Build/KamidoriPort.exe')
cmd+=['--canonical-room689','--canonical-appendix691','--canonical-gallery693']
if mode!='title':cmd+=['--canonical-room689-test',mode]
for flag,value in (('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=prior['pins'];assert all(sha(Path(p))==h for p,h in pins.items())
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
(a/'intent.json').write_text(json.dumps(dict(command=cmd,buildIdentity=identity,pins=pins,timeoutSeconds=600,scope='Gallery694 background-only first choice wait/right cancel and unaffected Music/Return/Title; Gallery/Replay cold-refused',capturePolicy='TITLE688 only; no scene frames, text or voices'),indent=2),encoding='utf-8')
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
p=None;start=time.monotonic();status='FAIL_TIMEOUT';cleanup_error=None
marker=('CANONICAL_GALLERY694_READY' if mode=='galleryviewer' else 'CANONICAL_GALLERY693_READY') if mode in ('gallery','galleryviewer') else 'CANONICAL_APPENDIX692_READY' if mode=='appendixtour' else 'CANONICAL_ROOM689_READY' if mode!='title' else 'CANONICAL_TITLE688_READY'
try:
 with (a/'stdout.log').open('wb') as out,(a/'stderr.log').open('wb') as err:
  p=subprocess.Popen(cmd,cwd=r,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=out,stderr=err)
  (a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,command=cmd)),encoding='utf-8')
  while time.monotonic()-start<600:
   log=(a/'Player.log').read_text(encoding='utf-8',errors='replace') if (a/'Player.log').exists() else ''
   if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
   if marker in log:
    if mode!='title':
     events='\n'.join(q.read_text(encoding='utf-8') for q in a.glob('Reference*/'+(('gallery694-events.txt' if mode=='galleryviewer' else 'gallery693-events.txt') if mode in ('gallery','galleryviewer') else 'appendix692-events.txt' if mode=='appendixtour' else 'room689-events.txt')))
     expected=('Gallery694 authored right cancel clean ROOM return PASS' if mode=='galleryviewer' else 'Gallery693 authored right cancel clean ROOM return PASS') if mode in ('gallery','galleryviewer') else 'Appendix692 opaque outcomes/repeat/top and nested Cancel/RMB PASS' if mode=='appendixtour' else 'ROOM Return engine reset reached fresh TITLE; Music tour PASS'
     if expected not in events:status='FAIL_EVENTS';break
    status='PASS';break
   if p.poll() is not None:status='FAIL_EXIT';break
   time.sleep(.25)
finally:
 if p and p.poll() is None:
  try:
   x=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20);(a/'owned-cleanup.log').write_bytes(x.stdout+x.stderr);p.wait(timeout=20)
  except Exception as error:cleanup_error=type(error).__name__+': '+str(error);status='FAIL_CLEANUP'
 changed=[q for q,h in pins.items() if not Path(q).is_file() or sha(Path(q))!=h]
 if changed:status='FAIL_PIN_CHANGED'
 frames=[dict(path=q.relative_to(r).as_posix(),sha256=sha(q)) for q in a.glob('Reference*/*.png')]
 if any(Path(f['path']).name!='title688.png' for f in frames):status='FAIL_CAPTURE_POLICY'
 result=dict(status=status,cleanupError=cleanup_error,seconds=time.monotonic()-start,ownedProcessRetired=p is None or p.poll() is not None,changedPins=changed,frames=frames,expectedMarker=marker)
 (a/'execution.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(dict(status=status,artifacts=str(a))))
sys.exit(0 if status=='PASS' else 1)
