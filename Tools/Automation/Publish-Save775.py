"""Publish sealed 771/773-775 evidence without closing broad handoff requests."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save775';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
evidence=[]
for number in ('771','773','774','775'):
    p=ROOT/'Tools/Artifacts'/('Save'+number)/'component-result-A.json';d=json.loads(p.read_text());assert all(sha(ROOT/e['path'])==e['sha256'] for e in d['evidence'])
    evidence.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=d['scope']+' '+d['limitations']))
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',
        answer='771 retains native COM/retirement/CRT frontiers and NEW R18.773 adds nullable canonical Data408/40C/410 and numbered header118 staging with opt-in raw-journal helpers/exact clock binding;1968 freshB checks.774 resolves normal settings virtual getter/found-key read-only chain600 numeric checks, not live-config/default permission.775 linearizes owned native-clock anchor/query/journal/Clock.Time/NativeSample against retirement;2021 freshB checks. Outer TimerState/Data/private-candidate publication and full source entry/persistence/B7/adoption remain open. All failures/requirements retained;shipping load/write/adoption disabled.',
        verification_scope='Four sealed scoped milestones; '+' '.join(e['scope'] for e in evidence),
        unknowns='Full restoration graph not audited;753 native frontiers/root/alias/virtual/import/error/async/owner completeness unestablished. R15->R02/R05/R07 remains for outer VM/Data/private-candidate publication;R08->R15 explicit.131 known40 scoped DONE91 outstanding15 blocked;773-775 each91start0new0closed. Verified internal player768A/user709C unchanged;no new Unity/frame/resumed-gameplay/2s/33ms acceptance.776 native audit ongoing is not acceptance evidence.',evidence=evidence)
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    result=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',result.stdout),('stderr',result.stderr)]:
        with (OUT/(ident+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
    assert result.returncode==0,'Publication failed;full logs retained'
    receipts.append(dict(response=ident,request=request,exit=result.returncode));print(ident,flush=True)
with (OUT/'exchange-receipts-A.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
