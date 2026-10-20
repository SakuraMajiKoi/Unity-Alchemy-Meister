"""One-shot preservation of583 independently reviewed/reproduced controller failure."""
from pathlib import Path
import hashlib,json,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexStartup583ManagedA';out=a/'CodexStartup583FailureA';out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
intent=json.loads((run/'intent.json').read_text());snap=[]
for x in intent['sources']:
    p=r/x['path'];assert sha(p)==x['sha256'];q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
raw=(run/'test.stdout.log').read_bytes()+(run/'test.stderr.log').read_bytes();assert b'expected refusal: presentation guard exceeded' in raw
(out/'full-diagnostics.bin').write_bytes(raw)
(out/'review.md').write_text('Bounded read-only gpt-6-luna route570_controller_review found final flag-clear transition pass bypasses frame delta/epoch and400presentation guard. Primary independently reproduced with controlled observations: baseline100, pending500 accepted, final501 clears bit8 and erroneously enters idle. Original draft34AB3FA92484A7CDC1D7B640DE145DC0812AA34F5CEB6D35F86D0962815A4352 retained. No native execution, expensive replay or restricted operation. Primary owns tests/fix/integration.\n',encoding='utf-8')
event=dict(test='583 controlled startup controller final-frame guard',build=sha(run/'Build/CombatBoundaryProbe.dll'),subsystem='Development startup controller',classification='Controller guard defect reproduced by independent synthetic observation sequence',normalized_signature='Startup583 final flagclear presentation401 bypasses400guard',raw_signature=raw.decode(errors='replace'),evidence=pin(out/'full-diagnostics.bin'),measurements=dict(nativeExecuted=False),manifests=[])
save(out/'failure-event.json',event)
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],capture_output=True);(out/'registration.txt').write_bytes(p.stdout+p.stderr);assert p.returncode==0
fid=json.loads(p.stdout)['failure_id']
save(a/'CodexStartup583FailureAManifest.json',dict(schema=1,status='SYNTHETIC_CONTROLLER_FAIL',failureId=fid,sourceSnapshots=snap,evidence=[pin(run/'intent.json'),pin(run/'execution.json'),pin(out/'full-diagnostics.bin'),pin(out/'review.md')],scope='Independent review counterexample reproduced; no native/gameplay execution, original guard and failure immutable. Previous failed raw/native gates remain open.'))
print(json.dumps(dict(status='FAILURE_RETAINED',failureId=fid)))
