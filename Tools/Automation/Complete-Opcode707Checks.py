"""After shared-build matrix: exact default-off user entry and guard regressions."""
from pathlib import Path
import subprocess,json,time,sys
r=Path.cwd();a=r/'Tools/Artifacts/Opcode707/FinalChecksC';a.mkdir()
stages=json.loads((r/'Tools/Artifacts/Opcode707/AcceptanceContinueC/stages.json').read_text());assert len(stages)==11 and all(s['exit']==0 for s in stages)
commands=[('manual',['Tools/Automation/Test-Enhance705.py','CodexOpcode707PlayerManualC','CodexOpcode707C']),('deferred',['Tools/Automation/Run-ProbeRoute.py','--mode','scenario-deferred683','--out','Tools/Artifacts/Opcode707/DeferredC','--synthetic','--no-build','--timeout','90']),('strict',['Tools/Automation/Run-ProbeRoute.py','--mode','scenario-stages606','--out','Tools/Artifacts/Opcode707/StrictC','--synthetic','--no-build','--timeout','90'])]
results=[]
for name,args in commands:
 cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8']+args;start=time.monotonic()
 with (a/(name+'.log')).open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=1000)
 results.append(dict(name=name,exit=x.returncode,seconds=time.monotonic()-start,command=cmd));(a/'stages.json').write_text(json.dumps(results,indent=2))
 print(name,x.returncode,flush=True)
 if x.returncode:sys.exit(x.returncode)
print('PASS default-off manual route and opt-in/default strict source guards')
