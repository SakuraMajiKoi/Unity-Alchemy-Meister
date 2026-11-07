"""Frozen exact-binary final verification, sequential player/GPU ownership."""
from pathlib import Path
import hashlib,json,subprocess,sys,time,re
r=Path.cwd();build=sys.argv[1];assert re.fullmatch('CodexUnified708[A-Z]',build);tag=build[-1]
a=r/'Tools/Artifacts/Unified708'/('Final'+tag);a.mkdir();b=r/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert read(b/'execution.json')['status']=='PASS'
assert all(sha(r/x['path'])==x['sha256'] for x in read(b/'intent.json')['sources'])
py=['C:/Python314/python.exe','-I','-S','-B','-X','utf8']
jobs=[
 ('Arena',py+['Tools/Automation/Run-Opcode707Route.py','Test-CodexArena684.py','CodexUnified708PlayerArena'+tag,build,'arena684'],800),
 ('Modes',py+['Tools/Automation/Run-Unified708Acceptance.py',build],5000),
 ('Manual',py+['Tools/Automation/Test-Enhance705.py','CodexUnified708PlayerManual'+tag,build],1100),
 ('Deferred',py+['Tools/Automation/Run-ProbeRoute.py','--mode','scenario-deferred683','--out','Tools/Artifacts/Unified708/Deferred'+tag,'--synthetic','--no-build','--timeout','90'],150),
 ('Strict',py+['Tools/Automation/Run-ProbeRoute.py','--mode','scenario-stages606','--out','Tools/Artifacts/Unified708/Strict'+tag,'--synthetic','--no-build','--timeout','90'],150)]
with (a/'plan.json').open('x') as f:json.dump(dict(build=build,sourceFrozen=True,scope='One actual Arena exchange/Field return, cross-mode and all entry recipes, default-off Workshop entry, unchanged source guards. Protected presentation always guarded; not native semantics/performance/save acceptance.',jobs=jobs),f,indent=2)
stages=[]
for label,cmd,bound in jobs:
 start=time.monotonic()
 with (a/(label+'.log')).open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=bound)
 d=dict(stage=label,exit=x.returncode,seconds=time.monotonic()-start,command=cmd);stages.append(d)
 (a/'stages.json').write_text(json.dumps(stages,indent=2));print(label,x.returncode,round(d['seconds'],1),flush=True)
 if x.returncode:sys.exit(x.returncode)
with (a/'result.json').open('x') as f:json.dump(dict(status='PASS',build=build,stages=stages,scope='Scoped frozen-binary integration; open native/opcode/persistence/loading/performance gates remain separate'),f,indent=2)
print('PASS shared-build verification complete')
