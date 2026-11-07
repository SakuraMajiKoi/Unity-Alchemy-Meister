"""Sequential exact-binary Save709 integration; no concurrent GPU workloads."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time
r=Path.cwd();build=sys.argv[1];assert re.fullmatch('CodexSave709[A-Z]',build);tag=build[-1]
a=r/'Tools/Artifacts/Save709'/('Final'+tag);a.mkdir();b=r/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text());sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
identity=read(b/'execution.json');assert identity['status']=='PASS'
frozen=read(b/'intent.json')['sources'];assert all(sha(r/x['path'])==x['sha256'] for x in frozen)
saved=r/'Tools/Artifacts/Frontend576'/('CodexSave709PlayerSave'+tag)
assert read(saved/'execution.json')['status']=='PASS'
assert all(read(saved/'intent.json')['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
py=['C:/Python314/python.exe','-I','-S','-B','-X','utf8']
jobs=[('Arena',py+['Tools/Automation/Run-Opcode707Route.py','Test-CodexArena684.py','CodexSave709PlayerArena'+tag,build,'arena684'],800),('Modes',py+['Tools/Automation/Run-Save709Acceptance.py',build],5000),('Manual',py+['Tools/Automation/Test-Enhance705.py','CodexSave709PlayerManual'+tag,build],1100),('Deferred',py+['Tools/Automation/Run-ProbeRoute.py','--mode','scenario-deferred683','--out','Tools/Artifacts/Save709/Deferred'+tag,'--synthetic','--no-build','--timeout','90'],150),('Strict',py+['Tools/Automation/Run-ProbeRoute.py','--mode','scenario-stages606','--out','Tools/Artifacts/Save709/Strict'+tag,'--synthetic','--no-build','--timeout','90'],150)]
with (a/'plan.json').open('x') as f:json.dump(dict(build=build,sourceFrozen=True,scope='New native cutoff owner/shared VM requires the complete same-binary cross-mode/entry regression before all11 launchers move together; guards retained, no native/shipping persistence acceptance.',saveExecution=read(saved/'execution.json'),jobs=jobs),f,indent=2)
stages=[]
for label,cmd,bound in jobs:
 start=time.monotonic()
 with (a/(label+'.log')).open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=bound)
 row=dict(stage=label,exit=x.returncode,seconds=time.monotonic()-start,command=cmd);stages.append(row);(a/'stages.json').write_text(json.dumps(stages,indent=2));print(label,x.returncode,round(row['seconds'],1),flush=True)
 if x.returncode:raise SystemExit(x.returncode)
assert all(sha(r/x['path'])==x['sha256'] for x in frozen)
with (a/'result.json').open('x') as f:json.dump(dict(status='PASS',build=build,stages=stages,scope='Save709 native cutoff census/read-only screens and same-binary guarded regression; no writer/adoption or native/C3/performance acceptance.'),f,indent=2)
print('PASS709 frozen shared verification complete')
