"""Retain sandbox device failure; run exact frozen606binary in approved context."""
from pathlib import Path
import json,hashlib,subprocess,sys,time
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexScenarioStages606A'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
original=read(out/'execution.json');assert original['status']=='FAIL'
assert [x['exit'] for x in original['stages']]==[0,0,1]
pins=read(out/'intent.json')['sources'];assert all(sha(r/x['path'])==x['sha256'] for x in pins)
assembly=out/'Build/CombatBoundaryProbe.dll';before=sha(assembly)
raw=(out/'test.stdout.log').read_bytes()+(out/'test.stderr.log').read_bytes()
assert b'initialization stage3 HRESULT0x8876086A' in raw
event=out/'device-failure-event.json'
save(event,dict(test='606 initial device construction',build=before,subsystem='Focused scenario fixture device',classification='Sandbox device construction failure before scenario preparation; no scenario assertion executed',normalized_signature='606initial hidden D3D initialization stage3 HRESULT0x8876086A',raw_signature=raw.decode(),evidence=dict(path=(out/'test.stderr.log').relative_to(r).as_posix(),sha256=sha(out/'test.stderr.log'),scope='Complete original device failure'),measurements=original,manifests=[]))
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(event)],capture_output=True)
(out/'device-failure-registration.txt').write_bytes(p.stdout+p.stderr);assert p.returncode==0
stages=[]
for name,option in [('ResultB','--scenario-stages606'),('RegressionB','--canonical-budget562-regression'),('GuardRegressionB','--canonical-guard567')]:
    target=out/name;target.mkdir()
    command=['C:/Program Files/dotnet/dotnet.exe',str(assembly),str(r),str(target),option]
    start=time.perf_counter();p=subprocess.run(command,cwd=r/'Tools/Probes/NativeMovieTimingProbe',capture_output=True,timeout=120)
    (out/(name+'.stdout.log')).write_bytes(p.stdout);(out/(name+'.stderr.log')).write_bytes(p.stderr)
    stages.append(dict(stage=name,exit=p.returncode,seconds=time.perf_counter()-start,command=command))
    if p.returncode:
        save(out/'remaining-execution.json',dict(status='FAIL',stages=stages));raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
stable=sha(assembly)==before and all(sha(r/x['path'])==x['sha256'] for x in pins)
save(out/'remaining-execution.json',dict(status='PASS' if stable else 'FAIL',stages=stages,assemblySha256=before,sourcePinsStable=stable,originalFailureRetained=True))
assert stable
print(json.dumps(dict(status='PASS_SCOPED',stages=stages)))
