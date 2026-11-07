"""Publish only Codex-owned partial responses pinning sealed742 evidence."""
from pathlib import Path
import json,uuid,datetime,hashlib,subprocess,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save742'
manifest=OUT/'component-result-A.json';d=json.loads(manifest.read_text())
assert d['status']=='PASS_SCOPED_FRESH_TIMED_ORIGIN'
assert all(hashlib.sha256((ROOT/x['path']).read_bytes()).hexdigest()==x['sha256'] for x in d['evidence'])
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='Pre-fix742Afailed14/25conditions;fixedB1016checksincluding27fresh-originchecksPASS. Fresh742UnityAactualTitleLoadprelude samplesonefreshD5origin across42dispatches→coherentprivateprefix12/B7guard,observedcallerunchanged/privateownersretired. Native20safetychecks/1108instructions selectivelyreviewed;all4ownedprocessesretired. Fullchecklistv37retains114known/35scopedDONE/79outstanding/15blocked;79+1newA21-1closedA21=79.',unknowns=d['limitations']+' ExistingSleepOrigincodec reused;no oldmissing-originhistory silently normalized. Pre-fix regression,two workflowincidents,expectedguard/frameobservationsretained. No new mandatory user test;currentuser709Cpages/return only.',evidence=[dict(path=manifest.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(manifest.read_bytes()).hexdigest(),scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    p=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,data in [('stdout',p.stdout),('stderr',p.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(data)
    receipts.append(dict(response=ident,request=request,exit=p.returncode,draft=draft.relative_to(ROOT).as_posix()))
    if p.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
