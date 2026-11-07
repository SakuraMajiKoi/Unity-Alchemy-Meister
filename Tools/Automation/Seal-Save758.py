"""Publish an investigation batch while the autonomous goal continues."""
from pathlib import Path
import datetime,hashlib,json,runpy,shutil,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save758'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
if sys.argv[1:]==['seal']:
    prior=read(ROOT/'Tools/Artifacts/Save757/component-result-A.json');assert all(sha(ROOT/e['path'])==e['sha256'] for e in prior['evidence'])
    a={x['id']:x for x in read(OUT/'checklist-before.json')['requirements']};d=read(ROOT/'Doc/SaveLoadChecklist.json');b={x['id']:x for x in d['requirements']};assert d['document_version']==67 and set(b)-set(a)=={'W10'} and all(a[k]['state']==b[k]['state'] and a[k]['target_level']==b[k]['target_level'] and a[k]['introduced_session']==b[k]['introduced_session'] and set(a[k]['revealed_by'])<=set(b[k]['revealed_by']) for k in a)
    g=read(OUT/'restoration-graph-C.json');review=read(OUT/'native-root-review-A.json');assert review['instructions']==2921 and len(review['functions'])==16 and read(OUT/'ValidationA/result.json')['checks']==2404
    for n in g['nodes']:
        if 'source' in n:assert sha(ROOT/n['source']['path'])==n['source']['sha256']
    for e in g['sourceJobs']:assert sha(ROOT/e['path'])==e['sha256']
    for e in review['functions']:assert sha(ROOT/e['path'])==e['sha256']
    for stage in (ROOT/'Tools/Artifacts/Save757/HeadlessB',ROOT/'Tools/Artifacts/Frontend576/CodexLoad757A'):assert all(sha(ROOT/e['path'])==e['sha256'] for e in read(stage/'intent.json')['sources'])
    for directory,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('SaveLoadInvestigation758.md','SaveLoadRestorationGraph.json','SaveLoadRestorationGraph.history.jsonl'))]:
        dest=OUT/directory;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save758')};assert len(failures)==5;create(OUT/'ReviewA/failures758.json',failures)
    scope='758batchedrestorationgraph/nativeentryaudit:16newfunctions2921instructions,40safetychecks/twofixedjobs/all8processesretired;2404graphconservation/slotbranchchecks32syntheticcases PASS. Persistentgraph1/C264observedentries115pinned1050edges421frontierrecords,notexhaustive. NEW W10nativepairedDAT-STHdelete/copy,returnprecedence/overwrite/transaction/input/rootguard requirement;original121rowsretained.'
    limits='122known/38scopedDONE/84outstanding/15blocked;83+1new-0closed=84. Graphcompleteness/nativevirtual/import/error/owner/lifetime/resource/clock/backend/callback/AE/adoption/gameplay/writes/2s/33msgatesremainopen. Runtime757Asource/binaryunchanged;no newUnity/frames/userbuild. Fiveworkflowfindingsretained:metadatareader,MCPoverlimit,threeunverifiedfilenamequeries;no unchangedretry/nativejob/validationfailure. Goalactive;notroutinefinalstop;nextactualUnityM07codec/lifetimeintegrationbatchandcontinuedrootinvestigation.'
    paths=[p for p in OUT.iterdir() if p.is_file()]+list((OUT/'ValidationA').iterdir())
    for folder in ('ChecklistA','ReviewA'):paths+=list((OUT/folder).iterdir())
    paths += [ROOT/e['path'] for e in review['functions']]+[ROOT/n['source']['path'] for n in g['nodes'] if 'source' in n]+[ROOT/e['path'] for e in g['sourceJobs']]+list((ROOT/'Tools/Automation').glob('*758*.py'))+[ROOT/'Tools/Artifacts/Save757/component-result-A.json']
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_INVESTIGATION_BATCH',scope=scope,limitations=limits,headlessAssemblySha256=prior['headlessAssemblySha256'],unityAssemblySha256=prior['unityAssemblySha256'],metrics=dict(known=122,scopedDone=38,outstandingStart=83,outstandingEnd=84,new=1,closed=0,blocked=15,retainedFailures=5),evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in dict.fromkeys(paths)]));identity=sha(p);rel=p.relative_to(ROOT).as_posix()
    meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta);m['boundaries'].append(dict(id='Save758 batched graph investigation',manifest=rel,sha256=identity,scope=scope,stages=dict(native='16fixedroots2921instructions;notwholegraphclosure',oracle='2404graph/pairedslotbranchchecks;syntheticOScontracts',managed='Runtime757Aunchanged',unity='Notrerun;757pinsstable',production='Shippingload/writes/adoptiondisabled',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save758 graph investigation',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8');print('SEALED758investigation;goalcontinues.')
elif sys.argv[1:]==['publish']:
    p=OUT/'component-result-A.json';d=read(p);assert all(sha(ROOT/e['path'])==e['sha256'] for e in d['evidence']);identity=sha(p);line='Codex758 (2026-10-27): '+d['scope']+' '+d['limitations']+' Userdecision:newpersistentautonomousgoal,noroutinemilestonestops;completeinvestigation/requirementdiscoveryandatleastoneverifiedclosurebeforedone. Agent test:2404numeric/graphchecks+40safetychecks/2staticjobs. Current User test optional:existing709CWorkshop Mode→System→Save/Loadpages→Return,menusonly. Next:actualUnityM07codec/lifetimebatchandcontinuedfrontierinvestigation. See Doc/SaveLoadInvestigation758.md/fullDoc/SaveLoadChecklist.md.'
    for rel,title,text in [('Doc/Plan.md','Codex758 (',line),('Doc/Game Systems/ResearchIndex.md','Batched dependency graph758','[Batched dependency graph758](../SaveLoadInvestigation758.md): '+line)]:
        q=ROOT/rel;s=q.read_text(encoding='utf-8-sig');assert title not in s;first,_,rest=s.partition('\n');q.write_text(first+'\n\n'+text+'\n'+rest,encoding='utf-8')
    receipts=[]
    for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
        ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='16fixedfunctions2921instructions/40safetychecks/all8processesretired;2404numericgraph/slotbranchchecks32cases. Existing121states/targets/discoveryparentsretained,newW10;757runtimeunchanged. Goalcontinues.',unknowns=d['limitations'],evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=identity,scope=d['scope']+' '+d['limitations'])])
        with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
        r=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
        for suffix,raw in [('stdout',r.stdout),('stderr',r.stderr)]:
            with (OUT/(ident+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
        if r.returncode:raise RuntimeError('Publicationfailed:'+ident)
        receipts.append(dict(response=ident,request=request,exit=r.returncode));print(ident,flush=True)
    create(OUT/'exchange-receipts-A.json',receipts)
else:raise ValueError('Use seal/publish')
