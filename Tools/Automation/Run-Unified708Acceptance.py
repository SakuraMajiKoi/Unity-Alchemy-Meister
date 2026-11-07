"""Sequential guarded routes on one frozen build; stop and retain every failure."""
from pathlib import Path
import json,subprocess,sys,time,re
r=Path.cwd();build=sys.argv[1];assert re.fullmatch('CodexUnified708[A-Z]',build)
a=r/'Tools/Artifacts/Unified708'/('Acceptance'+build[-1]);a.mkdir()
prior=json.loads((r/'Tools/Artifacts/Opcode707/AcceptanceC/plan.json').read_text())['routes']
jobs=[x for x in prior if x['stage']!='Arena']
jobs.insert(3,dict(stage='ArenaEntry',runner='Test-CodexArena684.py',args=['arena-trace684'],reason='Highest roster, admission, Mission and controllable Field entry'))
for row in jobs:row['run']='CodexUnified708Player'+row['stage']+build[-1]
with (a/'plan.json').open('x') as f:json.dump(dict(build=build,routes=jobs,guards='Always black/ID-only/voice-suppressed for protected content; never user Room presentation',scope='Same-binary bounded execution; not full native437 opcode semantics or performance acceptance'),f,indent=2)
stages=[]
for row in jobs:
 cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Run-Opcode707Route.py',row['runner'],row['run'],build]+row['args'];start=time.monotonic()
 with (a/(row['stage']+'.log')).open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=1400)
 d=dict(**row,exit=x.returncode,seconds=time.monotonic()-start,command=cmd);stages.append(d)
 (a/'stages.json').write_text(json.dumps(stages,indent=2));print(row['stage'],x.returncode,round(d['seconds'],1),flush=True)
 if x.returncode:sys.exit(x.returncode)
print('PASS all shared-build guarded routes')
entries=[('Field','field'),('Dungeon','dungeon'),('Shina','shina'),('Generated','generated'),('MapEntry','map-entry'),('RoomTitle','room-title')]
for label,mode in entries:
 run='CodexUnified708Player'+label+build[-1]
 cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Test-Unified708Entry.py',run,build,mode];start=time.monotonic()
 with (a/(label+'.log')).open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=1000)
 d=dict(stage=label,runner='Test-Unified708Entry.py',run=run,args=[mode],reason='Complete controllable '+mode+' entry on shared binary',exit=x.returncode,seconds=time.monotonic()-start,command=cmd);stages.append(d)
 (a/'stages.json').write_text(json.dumps(stages,indent=2));print(label,x.returncode,round(d['seconds'],1),flush=True)
 if x.returncode:sys.exit(x.returncode)
slot='reference708'+build[-1]
for action in ('write','read'):
 label='State'+action.title();run='CodexUnified708Player'+label+build[-1]
 cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Test-Unified708State.py',run,build,action,slot];start=time.monotonic()
 with (a/(label+'.log')).open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=1100)
 d=dict(stage=label,runner='Test-Unified708State.py',run=run,args=[action,slot],reason='Fresh build-specific named recipe; outcome equality before local input, not arbitrary current progress persistence',exit=x.returncode,seconds=time.monotonic()-start,command=cmd);stages.append(d)
 (a/'stages.json').write_text(json.dumps(stages,indent=2));print(label,x.returncode,round(d['seconds'],1),flush=True)
 if x.returncode:sys.exit(x.returncode)
print('PASS all shared development entry recipes; one exact binary')
