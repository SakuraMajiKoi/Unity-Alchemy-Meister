"""Publish only Codex-owned responses pinning the sealed740 result."""
from pathlib import Path
import json,uuid,datetime,hashlib,subprocess,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save740'
manifest=OUT/'component-result-A.json';d=json.loads(manifest.read_text())
assert d['status']=='PASS_SCOPED_PREPARED_SOUND_ADMISSION'
assert all(hashlib.sha256((ROOT/x['path']).read_bytes()).hexdigest()==x['sha256'] for x in d['evidence'])
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex
    draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='4530focusedchecks/fresh740UnityAexactbinary actual prepared Soundinput admission beforeprivate devices→prefix12/B7guard;caller observations unchanged/private owners retired. Native602instructions/20safetychecks/4ownedprocessesretired. Fullchecklistv33retains113known/34scopedDONE/79outstanding/15blocked;78+2new-1closed=79. No resumedgameplay/nativepreservation/performanceacceptance.',unknowns=d['limitations']+' Three tooling failures plus expected guard/mixedframe observation registered;private374.618ms notfull load;setupabout35.5s/FB0852intervalsabove33unaccepted.',evidence=[dict(path=manifest.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(manifest.read_bytes()).hexdigest(),scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    p=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,data in [('stdout',p.stdout),('stderr',p.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(data)
    receipts.append(dict(response=ident,request=request,exit=p.returncode,draft=draft.relative_to(ROOT).as_posix()))
    if p.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
