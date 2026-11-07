"""Keep failed combat attempt; continue independent bounded routes on same binary."""
from pathlib import Path
import json,subprocess,sys,time
r=Path.cwd();a=r/'Tools/Artifacts/Opcode707/AcceptanceContinueC';a.mkdir();old=json.loads((r/'Tools/Artifacts/Opcode707/AcceptanceC/stages.json').read_text());assert len(old)==4 and old[-1]['exit']!=0
plan=json.loads((r/'Tools/Artifacts/Opcode707/AcceptanceC/plan.json').read_text())['routes'];jobs=[dict(stage='ArenaEntry',runner='Test-CodexArena684.py',run='CodexOpcode707PlayerArenaEntryC',args=['arena-trace684'],reason='Established highest-level roster/admission/Mission/controllable Field entry only. Prior automatic combat input timed out; combat execution remains failed/unverified.')]+plan[4:]
(a/'plan.json').write_text(json.dumps(dict(build='CodexOpcode707C',failedAttemptRetained=old[-1],reusedSuccessfulStages=old[:3],continuation=jobs),indent=2));stages=old[:3]
for row in jobs:
 cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Run-Opcode707Route.py',row['runner'],row['run'],'CodexOpcode707C']+row['args'];start=time.monotonic()
 with (a/(row['stage']+'.log')).open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=1400)
 d=dict(**row,exit=x.returncode,seconds=time.monotonic()-start,command=cmd);stages.append(d);(a/'stages.json').write_text(json.dumps(stages,indent=2));print(row['stage'],x.returncode,round(d['seconds'],1),flush=True)
 if x.returncode:sys.exit(x.returncode)
print('Completed11 successful bounded routes; failed combat-input attempt retained separately, not accepted')
