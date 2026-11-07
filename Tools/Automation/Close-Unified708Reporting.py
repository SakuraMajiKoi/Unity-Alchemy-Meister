"""Retain a reporting-order failure and run dependent report steps sequentially."""
from pathlib import Path
import hashlib,json,runpy,subprocess
r=Path.cwd();a=r/'Tools/Artifacts/Unified708/Reporting';a.mkdir()
def create(p,d):
 with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
p=a/'ordering-failure.json'
create(p,dict(status='FAIL',command='Update-ProjectProgress.py --check',exit=1,stdout='Progress report out of date\n',stderr='',cause='Primary launched the dependent read-only check while the generation command was still running. Generator subsequently exited0: Progress report generated.',correction='Wait for generation completion before checking. No game/source/build effect.'))
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json');sig='Progress check launched before report generation completed'
h['record_failure'](r,dict(test='708-report-order',subsystem='Unified708',build=None,classification='workflow',normalized_signature=sig,raw_signature='Progress report out of date',evidence=dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
stages=[]
for label,args in [('generate',[]),('check',['--check'])]:
 cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Update-ProjectProgress.py']+args
 with (a/(label+'.stdout.log')).open('xb') as out,(a/(label+'.stderr.log')).open('xb') as err:
  x=subprocess.run(cmd,cwd=r,stdout=out,stderr=err,timeout=600)
 stages.append(dict(stage=label,command=cmd,exit=x.returncode));assert x.returncode==0,(label,x.returncode)
create(a/'result.json',dict(status='PASS',stages=stages,scope='Sequential reporting verification only; original ordering failure retained in WorkflowFailures. Game verification and adopted708G binary unchanged.'))
print('PASS sequential progress generation/check; ordering failure retained')
