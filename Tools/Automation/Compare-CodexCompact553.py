"""Correct off-comparator CLI; preserve the earlier argument-preflight logs."""
from pathlib import Path
import subprocess,sys,json,time,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexBattleOff553F';out=a/'CodexBattleOffTimeline553G'
assert not out.exists()
assert json.loads((run/'canonical-session533.json').read_text(encoding='utf-8-sig'))['status']=='PASS'
assert json.loads((run/'identity.json').read_text(encoding='utf-8-sig'))['status']=='PASS'
native=a/'NativeBattleOffDense544/native-dense.json';baseline=json.loads((a/'BattleOff544Manifest.json').read_text(encoding='utf-8'))
ref=next(x for x in baseline['reports'] if x['path']==native.relative_to(r).as_posix())
assert hashlib.sha256(native.read_bytes()).hexdigest()==ref['sha256'].lower()
script=r/'Tools/Automation/Compare-C3BattleOffTimeline.py'
cmd=[sys.executable,'-I','-S',str(script),str(r),'--native-dir','Tools/Artifacts/CombatC3Animated/NativeBattleOffDense544','--port-dir',run.relative_to(r).as_posix(),'--output',out.relative_to(r).as_posix()]
start=time.perf_counter();p=subprocess.run(cmd,cwd=r,capture_output=True,timeout=90)
with (run/'compact-comparison.stdout.log').open('xb') as f:f.write(p.stdout)
with (run/'compact-comparison.stderr.log').open('xb') as f:f.write(p.stderr)
with (run/'compact-comparison-execution.json').open('x',encoding='utf-8') as f:json.dump(dict(exit=p.returncode,seconds=time.perf_counter()-start,command=cmd,comparatorSha256=hashlib.sha256(script.read_bytes()).hexdigest(),nativeDenseSha256=ref['sha256'].lower(),scope='Original fixed scalar thresholds and actual recorded PTS intervals; no pixel/image/voice viewing, no parity claim from broad intervals.'),f,indent=2)
if p.returncode:raise RuntimeError(p.stdout.decode('utf-8',errors='replace')+p.stderr.decode('utf-8',errors='replace'))
result=json.loads((out/'battle-off-timeline-comparison.json').read_text(encoding='utf-8'));print(result['status']);print(json.dumps([x for x in result['durations'] if x['status']=='DIFFERENT']))
