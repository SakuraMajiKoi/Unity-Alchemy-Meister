"""Publish stronger normal-array evidence without changing earlier751 records."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751'
p=OUT/'component-result-B.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['status']=='PASS_SCOPED_NATIVE_BUFFER_AND_NORMAL_ARRAY'
assert all(hashlib.sha256((ROOT/x['path']).read_bytes()).hexdigest()==x['sha256'] for x in d['evidence']);digest=hashlib.sha256(p.read_bytes()).hexdigest()
entry='Codex751D (2026-10-26): '+d['scope']+' '+d['limitations']+' Agent test:normalhelper numericprojection3360assertions/560cases plus prior buffer/profile suites and3fixednativejobs. Current User test optional:existing709CWorkshopMode→System→Save/Loadpages→Return,menuonly. Next:collect558230unwindwalker/registered560620handler andtestpartialconstruction/destruction/failingcallbacks beforeR09closure/B7preservation. See Doc/NativeBufferEffects751.md and full Doc/SaveLoadChecklist.md.'
for relative,marker,line in [('Doc/Plan.md','Codex751D (',entry),('Doc/Game Systems/ResearchIndex.md','Normal compiler array follow-up751D','[Normal compiler array follow-up751D](../NativeBufferEffects751.md):'+d['scope']+' '+d['limitations'])]:
    path=ROOT/relative;text=path.read_text(encoding='utf-8-sig');assert marker not in text
    first,_,rest=text.partition('\n');path.write_text(first+'\n\n'+line+'\n'+rest,encoding='utf-8')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='273367synthetic component assertions/54560cases cumulative,60pre-job safetychecks/3fixednativejobs17exports970rows/15distinctfinal838/all12ownedprocessesretired. Additional20rejected751Boperation safetychecks separately scoped. Newnormalarray tests3360checks/560cases/80of90normal/helperinstructions,10unwind-forwarding instructions deliberatelyuncovered. Checklistv56all118oldIDs+NEW R09retained:119known/38scopedDONE/81outstanding/15blocked;80+1new-0closed=81.',unknowns=d['limitations']+' Five751tooling/preflightfailures retained;no newfailure inDcollection/normal suite. No subagent or nativeCPU/originalgame/newUnity/frame sample.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    result=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',result.stdout),('stderr',result.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(response=ident,request=request,exit=result.returncode))
    if result.returncode:raise RuntimeError('Publication failed;full diagnostics retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts-B.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
