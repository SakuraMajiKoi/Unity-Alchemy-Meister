"""Publish scoped748results through Codex-owned records and discovery links."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save748'
p=OUT/'component-result-A.json';d=json.loads(p.read_text(encoding='utf-8'))
assert d['status']=='PASS_SCOPED_NATIVE_TRANSFORM_AUDIT'
assert all(hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()==r['sha256'] for r in d['evidence'])
digest=hashlib.sha256(p.read_bytes()).hexdigest()
paragraph='Codex748 (2026-10-26): '+d['scope']+' '+d['limitations']+' No failedtest/nativecollection/toolingerror thismilestone. CurrentUsertestoptional709CWorkshopModeSystemSave/Loadpages→Return. Next:resolve42FE20/42F560temporarydestructorbodies andcallbackresource/clock effects beforeproven callerstatebinding/B7. See Doc/NativeLoadTransforms748.md and full Doc/SaveLoadChecklist.md.'
plan=ROOT/'Doc/Plan.md';text=plan.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n')
if 'Codex748 (' in text:assert paragraph in text
else:plan.write_text(first+'\n\n'+paragraph+'\n'+rest,encoding='utf-8')
index=ROOT/'Doc/Game Systems/ResearchIndex.md';text=index.read_text(encoding='utf-8-sig');first,sep,rest=text.partition('\n');assert 'Save-reader transforms748' not in text
index.write_text(first+'\n\n[Save-reader transforms748](../NativeLoadTransforms748.md):twofixednativecollections15functions541instructions/40safetychecksPASS,all8ownedprocessesretired.19bounded numericCRCchecks/512entries agreewith independentbitwise/zlibchecks. Temporaryconstructor/checksum/transport/LZSS/ASCIIcomparison effects narrowed;destructorbodies/locale/CRT/error/callbackresource/clock dependenciesexplicit,not callerpreservation. No runtimechange;746source/binarypinsunchanged. [Full checklistv49](../SaveLoadChecklist.md)117known/38scopedDONE/79outstanding/15blocked;79+0new-0closed=79,graphunestablished. No newUnity/gameplay/performance/adoption/writes;user709Cunchanged.\n'+rest,encoding='utf-8')
note=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra/Save748.md'
with note.open('a',encoding='utf-8') as f:f.write('\n748A safety4a2d409295d84d5cb9f706c7621df84a/live5abd8e6a87a04ee1b84187d90485e970 and748B safetyc5408a5fc511409b8c01b0b7cc473c7a/livec906465ab9bb43168f4c1951f2373ecd passed40checks/15functions541instructions/twiceequaldecompilerhashes/stablepins/all8ownedprocessesretired. Directreceiver/numericCRC review only;42FE20/42F560destructorbodies,locale/TLS/error/CRT/callback effects remain explicit. No nativecallerpreservation/B7/adoption/gameplay grant. See [748](../../../NativeLoadTransforms748.md) and Tools/Artifacts/Save748/native-review-A.json.\n')
receipts=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='40nativeoperation safetychecks;19numericCRCchecks/512entries;twofreshcollections15functions541instructions/directreceiver review. No runtimechange;746source/binarypinsunchanged only. Checklistv49 retainsall117IDs/38scopedDONE/79outstanding/15blocked;0new/0closed.',unknowns=d['limitations']+' No newfailure/frameperformance sample/delegation/originalexecution.',evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=digest,scope=d['scope']+' '+d['limitations'])])
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    run=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
    for suffix,raw in [('stdout',run.stdout),('stderr',run.stderr)]:
        with (OUT/(ident+'-publish.'+suffix+'.log')).open('xb') as f:f.write(raw)
    receipts.append(dict(response=ident,request=request,exit=run.returncode))
    if run.returncode:raise RuntimeError('Publication failure retained:'+ident)
    print(ident,flush=True)
with (OUT/'exchange-receipts.json').open('x',encoding='utf-8') as f:json.dump(receipts,f,indent=2);f.write('\n')
