"""Run only the missing603regression on its existing frozen build; retain A."""
from pathlib import Path
import json,hashlib,subprocess,sys,time
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexBattleMusic603A'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
original=read(out/'execution.json');assert original['status']=='FAIL'
assert [x['exit'] for x in original['stages']]==[0,0,0,0,1]
assert original['stages'][-1]['command'][-1]=='--loop-music571'
pins=read(out/'intent.json')['sources'];assert all(sha(r/x['path'])==x['sha256'] for x in pins)
assembly=out/'Build/CombatBoundaryProbe.dll';before=sha(assembly)
raw=(out/'loop-regression.stdout.log').read_bytes()+(out/'loop-regression.stderr.log').read_bytes()
event=out/'runner-failure-event.json'
save(event,dict(test='603loop regression option',build=before,subsystem='Test orchestration',classification='Wrong option rejected by probe admission; focused603and selected562passed, missing571stage not run',normalized_signature='603used --loop-music571 instead of --canonical-loop-music571',raw_signature=raw.decode(),evidence=dict(path=(out/'loop-regression.stderr.log').relative_to(r).as_posix(),sha256=sha(out/'loop-regression.stderr.log'),scope='Complete emitted probe argument failure; outer Python wrapper retained in conversation and original source'),measurements=original,manifests=[]))
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(event)],capture_output=True)
(out/'runner-failure-registration.txt').write_bytes(p.stdout+p.stderr);assert p.returncode==0
target=out/'LoopRegressionB';target.mkdir()
command=['C:/Program Files/dotnet/dotnet.exe',str(assembly),str(r),str(target),'--canonical-loop-music571']
start=time.perf_counter();p=subprocess.run(command,cwd=r/'Tools/Probes/NativeMovieTimingProbe',capture_output=True,timeout=120)
(out/'loop-regression-B.stdout.log').write_bytes(p.stdout);(out/'loop-regression-B.stderr.log').write_bytes(p.stderr)
stable=sha(assembly)==before and all(sha(r/x['path'])==x['sha256'] for x in pins)
save(out/'remaining-regression.json',dict(status='PASS' if p.returncode==0 and stable else 'FAIL',exit=p.returncode,seconds=time.perf_counter()-start,command=command,assemblySha256=before,sourcePinsStable=stable,originalFailureRetained=True))
print((p.stdout+p.stderr).decode(errors='replace'));assert p.returncode==0 and stable
