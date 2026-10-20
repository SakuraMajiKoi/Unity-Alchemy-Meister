from pathlib import Path
import json,hashlib,subprocess,time,sys,re,runpy
r=Path.cwd()
if len(sys.argv)!=2 or not re.fullmatch(r'[A-Za-z0-9_-]+',sys.argv[1]):raise ValueError('Fresh simple artifact name required')
a=r/'Tools/Artifacts/Frontend576'/sys.argv[1];a.mkdir()
guard=runpy.run_path(str(r/'Tools/Automation/UnityBuildGuard649.py'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,x):
 with (a/n).open('x',encoding='utf-8') as f:json.dump(x,f,indent=2)
assert 'm_EditorVersion: 6000.5.8f1' in (r/'Ported Game/ProjectSettings/ProjectVersion.txt').read_text(encoding='utf-8')
sources=sorted([*(r/'Ported Game/Assets/Scripts').rglob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs')])
protected=[r/x for x in ['Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll','Ported Game/Assets/Scenes/Bootstrap.unity','Ported Game/Packages/manifest.json','Ported Game/Packages/packages-lock.json']]+list((r/'Ported Game/ProjectSettings').glob('*'))
protected=[p for p in protected if p.is_file()]
sources += [Path(__file__).resolve(),r/'Tools/Automation/UnityBuildGuard649.py']
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources];before=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in protected]
for x in pins:
 p=r/x['path'];q=a/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
cmd=['C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe','-batchmode','-quit','-releaseCodeOptimization','-projectPath',str(r/'Ported Game'),'-executeMethod','Kamidori.Editor.CanonicalFrontend576Build.Build','-canonicalFrontend576Build',str(a/'Build/KamidoriPort.exe'),'-canonicalFieldDevelopmentBuild','-logFile',str(a/'build.log')]
save('intent.json',dict(scope='Canonical FIELD development player build only; guarded normal-context/active-license preflight, no activation/retries or player acceptance.',sources=pins,protected=before,command=cmd,editorSha256=sha(Path(cmd[0])),timeoutSeconds=360))
start=time.perf_counter();status='FAIL_LAUNCH';code=None;timed_out=False;exception=None;launched=False;cleanup_error=None;process_still_running=False
try:
 preflight=guard['preflight']();save('preflight.json',preflight)
 if preflight['status']!='READY':status=preflight['status']
 else:
  launched=True;p=subprocess.Popen(cmd,stdout=subprocess.PIPE,stderr=subprocess.PIPE,creationflags=subprocess.CREATE_NO_WINDOW)
  try:stdout,stderr=p.communicate(timeout=360)
  except subprocess.TimeoutExpired as timeout:
   timed_out=True
   (a/'build.stdout.log').write_bytes(timeout.output or b'');(a/'build.stderr.log').write_bytes(timeout.stderr or b'')
   try:
    cleanup=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=20)
    (a/'owned-timeout-cleanup.log').write_bytes(cleanup.stdout+cleanup.stderr);stdout,stderr=p.communicate(timeout=20)
   except Exception as failure:
    cleanup_error=type(failure).__name__+': '+str(failure);process_still_running=p.poll() is None;raise
  code=p.returncode;(a/'build.stdout.log').write_bytes(stdout);(a/'build.stderr.log').write_bytes(stderr)
except Exception as error:exception=type(error).__name__+': '+str(error)
finally:
 violations=[x['path'] for x in pins+before if not (r/x['path']).is_file() or sha(r/x['path'])!=x['sha256']]
 assembly=a/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll';exe=a/'Build/KamidoriPort.exe';marker=a/'build-success649.txt'
 marker_ok=marker.is_file() and marker.read_text(encoding='utf-8-sig').splitlines()==['result=Succeeded','editor=6000.5.8f1','target='+str(exe)]
 latest=max(((r/x['path']).stat().st_mtime for x in pins if x['path'].endswith('.cs') and (r/x['path']).is_file()),default=float('inf'))
 outputs_ok=assembly.is_file() and exe.is_file() and assembly.stat().st_mtime>=latest
 log=(a/'build.log').read_text(encoding='utf-8-sig',errors='replace') if (a/'build.log').exists() else ''
 if launched and exception is None:status=guard['classify'](code,log,marker_ok,outputs_ok,not violations,timed_out)
 if timed_out:status='FAIL_TIMEOUT'
 if violations:status='FAIL_PIN_CHANGED'
 save('execution.json',dict(status=status,exit=code,seconds=time.perf_counter()-start,editorLaunched=launched,timedOut=timed_out,exception=exception,cleanupError=cleanup_error,ownedProcessStillRunning=process_still_running,violations=violations,buildMarkerVerified=marker_ok,outputsVerified=outputs_ok,assemblySha256=sha(assembly) if assembly.is_file() else None,executableSha256=sha(exe) if exe.is_file() else None))
print(json.dumps(dict(status=status,exit=code,artifacts=str(a))))
sys.exit(0 if status=='PASS' else 1)
