"""Sequential remaining checks on the already built706C binary; no rebuild."""
from pathlib import Path
import json,subprocess,sys,time
r=Path.cwd();a=r/'Tools/Artifacts/Enhance706/AcceptanceC';a.mkdir()
read=lambda p:json.loads(p.read_text())
stages=[]
for label,run in [('interactions','CodexEnhance706PlayerC'),('craft','CodexEnhance706PlayerCraftC')]:
 d=read(r/'Tools/Artifacts/Frontend576'/run/'execution.json');assert d['status']=='PASS' and d['ownedProcessRetired'] and not d['changedPins'];stages.append(dict(stage=label,run=run,status=d['status'],seconds=d['seconds'],scope='Previously completed exact706C owned native-input run'))
for label,script,run,extra,reason in [
 ('entry','Test-Enhance705.py','CodexEnhance706PlayerEntryC',[],'Exact manual launcher route, initial board handoff without transaction fixture'),
 ('title','Test-CodexTitle688.py','CodexEnhance706PlayerTitleC',['title'],'Shared canonical Session preparation: default title profile must remain unaffected by Workshop-only movie admission')]:
 cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/'+script,run,'CodexEnhance706C']+extra
 start=time.monotonic()
 with (a/(label+'.log')).open('xb') as f:result=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=1000)
 stages.append(dict(stage=label,command=cmd,run=run,exit=result.returncode,seconds=time.monotonic()-start,reason=reason));(a/'stages.json').write_text(json.dumps(stages,indent=2))
 if result.returncode:sys.exit(result.returncode)
print('PASS all four exact706C native Enhance/Workshop/Title routes')
