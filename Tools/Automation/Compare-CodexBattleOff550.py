"""Run existing PTS comparator with explicit installed dependency root, no site hooks."""
from pathlib import Path
import subprocess,sys,json,time,hashlib
r=Path.cwd();run=r/'Tools/Artifacts/CombatC3Animated/CodexBattleOff550C';out=r/'Tools/Artifacts/CombatC3Animated/CodexBattleOffTimeline550C'
assert not out.exists()
site=Path('C:/Users/patri/AppData/Roaming/Python/Python314/site-packages')
assert (site/'numpy').is_dir() and (site/'PIL').is_dir()
script=r/'Tools/Automation/Compare-C3BattleOffTimeline.py'
code="import sys,runpy; sys.path.insert(0,sys.argv.pop(1)); script=sys.argv.pop(1); sys.argv[0]=script; runpy.run_path(script,run_name='__main__')"
cmd=[sys.executable,'-I','-S','-c',code,str(site),str(script),str(r),str(run),str(out)]
start=time.perf_counter();p=subprocess.run(cmd,cwd=r,capture_output=True,timeout=180)
(run/'native-comparison.stdout.log').write_bytes(p.stdout);(run/'native-comparison.stderr.log').write_bytes(p.stderr)
identity=dict(exit=p.returncode,seconds=time.perf_counter()-start,command=cmd,comparatorSha256=hashlib.sha256(script.read_bytes()).hexdigest(),scope='Existing actualPTS/fixed event-band comparator only; user visual/timing acceptance still required. Explicit numpy/PIL installed root, no automatic site/.pth hooks or original process.')
with (run/'native-comparison-execution.json').open('x',encoding='utf-8') as f:json.dump(identity,f,indent=2)
if p.returncode:raise RuntimeError(p.stdout.decode('utf-8',errors='replace')+p.stderr.decode('utf-8',errors='replace'))
result=json.loads((out/'battle-off-timeline-comparison.json').read_text(encoding='utf-8'))
print(result['status']);print(json.dumps([x for x in result.get('durations',[]) if x.get('status')=='DIFFERENT']))
