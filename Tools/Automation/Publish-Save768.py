"""Publish sealed integration progress without claiming the broad handoff complete."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save768';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=OUT/'component-result-A.json';d=json.loads(p.read_text());assert all(sha(ROOT/e['path'])==e['sha256'] for e in d['evidence'])
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer='767implements opt-in development fresh native shared maps in existing canonical owners before root;768joins their actual strings to existing prepared text/glyph owner. New reachable SAVE204650C vocabulary failure retained and corrected;onlyX11closed at original integration target. No numbered-global seeding or shipping load/write/adoption enabled.',verification_scope=d['scope']+' '+d['limitations'],unknowns='Full restoration graph remains unaudited. Native shared caller/repeat lifetime/decode-fallback classification/catalog/read-text/INI/backup refresh, clocks/audio/input/resources/completecallback/AE/outcome/adoption/writing/resumedgameplay/2s/33ms remain separate. Autonomous work continues with four fixed missing startup/shared/error/platform helpers after full accepted-entry/interior/window reuse checks;no new native result claimed by this response.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    result=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',result.stdout),('stderr',result.stderr)]:
        with (OUT/(ident+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
    assert result.returncode==0,'Publication failed;full logs retained'
    receipts.append(dict(response=ident,request=request,exit=result.returncode));print(ident,flush=True)
with (OUT/'exchange-receipts-A.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
