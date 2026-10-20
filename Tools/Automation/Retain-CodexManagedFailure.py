"""Preserve a fresh failed managed run before edits. Never overwrites evidence."""
from pathlib import Path
import hashlib,json,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/sys.argv[1];out=a/sys.argv[2];out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope='Immutable failed managed run; no stale binary or acceptance')
assert read(run/'execution.json')['status']=='FAIL';snap=[]
for x in read(run/'intent.json')['sources']:
    p=r/x['path'];assert sha(p)==x['sha256'];q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
raw=b''
for p in sorted(run.glob('*.log')):raw+=('\nCOMPLETE '+p.name+'\n').encode()+p.read_bytes()
(out/'full-diagnostics.bin').write_bytes(raw)
event=dict(test=sys.argv[1],build=None,subsystem='Focused managed controller fixture',classification=sys.argv[4],normalized_signature=sys.argv[3],raw_signature=raw.decode(errors='replace'),evidence=pin(out/'full-diagnostics.bin'),measurements=dict(nativeOrUnityExecuted=False),manifests=[])
save(out/'failure-event.json',event);p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],capture_output=True);(out/'registration.txt').write_bytes(p.stdout+p.stderr);assert p.returncode==0
fid=json.loads(p.stdout)['failure_id'];save(a/(sys.argv[2]+'Manifest.json'),dict(schema=1,status='MANAGED_FAIL',scope=sys.argv[4],failureId=fid,sourceSnapshots=snap,evidence=[pin(run/'intent.json'),pin(run/'execution.json'),pin(out/'full-diagnostics.bin')],nativeOrUnityExecuted=False));print(json.dumps(dict(failureId=fid,status='FAILURE_RETAINED')))
