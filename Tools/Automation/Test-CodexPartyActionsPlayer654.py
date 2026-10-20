"""One owned hidden player diagnostic; never used for normal interactive lifetime."""
from pathlib import Path
import subprocess, time, json, hashlib, sys, re

r=Path.cwd()
if len(sys.argv)!=4 or any(not re.fullmatch(r'[A-Za-z0-9_-]+',x) for x in sys.argv[1:3]) or sys.argv[3] not in ('reference','party','actions','mission','info','controls','config','save','debugmap'):
    raise ValueError('Expected fresh artifact name, verified build name, reference|party|actions|mission|info|controls|config')
a=r/'Tools/Artifacts/Frontend576'/sys.argv[1];a.mkdir()
b=r/'Tools/Artifacts/Frontend576'/sys.argv[2];mode=sys.argv[3]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,v):
    with (a/n).open('x',encoding='utf-8') as f:json.dump(v,f,indent=2)
identity=json.loads((b/'execution.json').read_text(encoding='utf-8'));assert identity['status']=='PASS'
exe=b/'Build/KamidoriPort.exe';assembly=b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
pins={str(exe):identity['executableSha256'],str(assembly):identity['assemblySha256']}
build_intent=json.loads((b/'intent.json').read_text(encoding='utf-8'))
for item in build_intent['protected']:pins[str(r/item['path'])]=item['sha256']
assert all(sha(Path(p))==h for p,h in pins.items())
cmd=[str(exe),'-screen-fullscreen','0','-screen-width','1024','-screen-height','576','-logFile',str(a/'Player.log'),'--canonical-diagnostic-quiet','--canonical-field-development',*({'reference':['--canonical-field-reference'],'debugmap':['--canonical-field-debug-map'],'actions':['--canonical-field-party-actions'],'mission':['--canonical-field-party-actions','--canonical-field-mission'],'info':['--canonical-field-party-actions','--canonical-field-mission','--canonical-field-info'],'controls':['--canonical-field-party-actions','--canonical-field-mission','--canonical-field-info','--canonical-field-controls'],'config':['--canonical-field-party-actions','--canonical-field-mission','--canonical-field-info','--canonical-field-config','--canonical-field-controls'],'save':['--canonical-field-party-actions','--canonical-field-mission','--canonical-field-info','--canonical-field-config','--canonical-field-save','--canonical-field-controls']}.get(mode,['--canonical-field-party-smoke'])),'--canonical-field-report',str(a/'Reference')]
limit=600 if mode=='reference' else 360 if mode=='debugmap' else 480 if mode=='save' else 420 if mode=='config' else 360 if mode=='controls' else 300 if mode in ('mission','info') else 240
marker='CANONICAL_FIELD_REFERENCE_READY' if mode=='reference' else 'CANONICAL_FIELD_DEVELOPMENT_READY'
save('intent.json',dict(scope='Owned diagnostic only; game-owned input/frames, no focus/global input/desktop capture; explicit retirement is not normal user close acceptance',command=cmd,buildIdentity=identity,pins=pins,timeoutSeconds=limit,readyMarker=marker,runnerSha256=sha(Path(__file__).resolve())))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
status='FAIL_LAUNCH';reason='';p=None;start=time.monotonic();cleanup_error=None;stdout=b'';stderr=b''
try:
    p=subprocess.Popen(cmd,startupinfo=startup,stdout=subprocess.PIPE,stderr=subprocess.PIPE,creationflags=subprocess.CREATE_NO_WINDOW)
    save('owned-process.json',dict(pid=p.pid,command=cmd,startedUnix=time.time()))
    while True:
        log=(a/'Player.log').read_text(encoding='utf-8',errors='replace') if (a/'Player.log').exists() else ''
        if 'Exception:' in log or 'Exception ' in log:status='FAIL';reason='Retained player exception';break
        if p.poll() is not None:status='FAIL_EARLY_EXIT';reason='Player exited before ready marker';break
        if marker in log:status='REFERENCE_READY' if mode=='reference' else 'PARTY_READY';break
        if time.monotonic()-start>=limit:status='FAIL_TIMEOUT';reason='Owned diagnostic deadline';break
        time.sleep(.25)
except Exception as error:
    status='FAIL_RUNNER';reason=type(error).__name__+': '+str(error)
finally:
    if p is not None:
        try:
            if p.poll() is None:
                cleanup=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20)
                (a/'owned-cleanup.log').write_bytes(cleanup.stdout+cleanup.stderr)
            stdout,stderr=p.communicate(timeout=20)
        except subprocess.TimeoutExpired as error:
            stdout=error.output or b'';stderr=error.stderr or b''
            cleanup_error=type(error).__name__+': '+str(error)
        except Exception as error:cleanup_error=type(error).__name__+': '+str(error)
    (a/'stdout.log').write_bytes(stdout);(a/'stderr.log').write_bytes(stderr)
    changed=[q for q,h in pins.items() if not Path(q).is_file() or sha(Path(q))!=h]
    if changed:status='FAIL_PIN_CHANGED'
    if cleanup_error:status='FAIL_CLEANUP'
    frames=[dict(path=q.relative_to(r).as_posix(),sha256=sha(q)) for q in sorted((a/'Reference').glob('*.png'))]
    save('execution.json',dict(status=status,reason=reason,seconds=time.monotonic()-start,exit=p.returncode if p else None,pid=p.pid if p else None,ownedProcessRetired=p is None or p.poll() is not None,cleanupError=cleanup_error,changedPins=changed,frames=frames))
print(json.dumps(dict(status=status,seconds=time.monotonic()-start,artifacts=str(a))))
sys.exit(0 if status in ('REFERENCE_READY','PARTY_READY') else 1)
