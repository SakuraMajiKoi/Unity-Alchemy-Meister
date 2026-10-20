"""Run exact compiled input/observer proof once, no route or native engine."""
from pathlib import Path
import subprocess,json,time,hashlib
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexCompactInput548B';out.mkdir();(out/'Result').mkdir()
assembly=r/'Tools/Artifacts/CombatC3Animated/CodexCompactInput548A/Build/CombatBoundaryProbe.dll'
identity=json.loads((assembly.parent.parent/'execution.json').read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert identity['status']=='PASS' and sha(assembly)==identity['assemblySha256']
intent=json.loads((assembly.parent.parent/'intent.json').read_text(encoding='utf-8'));assert all(sha(r/x['path'])==x['sha256'] for x in intent['sources'])
cmd=['C:/Program Files/dotnet/dotnet.exe',str(assembly),str(r),str(out/'Result'),'--parsed-input548']
start=time.perf_counter();p=subprocess.run(cmd,cwd=r,stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=60)
(out/'stdout.log').write_bytes(p.stdout);(out/'stderr.log').write_bytes(p.stderr)
with (out/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS' if p.returncode==0 else 'FAIL',exit=p.returncode,seconds=time.perf_counter()-start,command=cmd,assemblySha256=sha(assembly),scope='Synthetic exact parsed-input observer and normal timed route trace-on/off proof; no live timing/rendering.'),f,indent=2)
if p.returncode:raise RuntimeError(p.stdout.decode('utf-8',errors='replace')+p.stderr.decode('utf-8',errors='replace'))
print(p.stdout.decode('utf-8').strip())
