"""Seal the corrected caller observation boundary without relaxing load gates."""
from pathlib import Path
import datetime,hashlib,json,runpy,shutil,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save757';BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad757A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad757PlayerA';HEAD=OUT/'HeadlessB'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    h=read(HEAD/'execution.json');b=read(BUILD/'execution.json');r=read(PLAYER/'execution.json');assert h['status']=='PASS_SCOPED' and b['status']=='PASS' and not b['violations'] and r['status']=='PASS_OBSERVED_BINDING_PRIVATE_PREFIX' and r['ownedProcessRetired'] and not r['changedPins']
    for stage in (HEAD,BUILD):assert all(sha(ROOT/e['path'])==e['sha256'] for e in read(stage/'intent.json')['sources'])
    assert sha(HEAD/'Build/CombatBoundaryProbe.dll')==h['assemblySha256'];assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==b['assemblySha256']
    prior=read(ROOT/'Tools/Artifacts/Save756/component-result-A.json');assert all(sha(ROOT/e['path'])==e['sha256'] for e in prior['evidence'])
    assert all(sha(ROOT/e['path'])==e['sha256'] for e in read(OUT/'ownership-review-A.json')['sources'])
    return h,b,r
def prepare():
    verify();owner=read(OUT/'ownership-review-A.json');p=ROOT/'Ported Game/Assets/Scripts/Sys4NativeRecordMatrices.cs';s=p.read_text();assert 'record=(uint[])retainedWords.Clone();' in s;owner['sources'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));owner['verification']='6613freshheadlesschecks and exact757AUnityTitle-slot5private12instructionprefix/B7refusal;scopedcallerunchanged/privateownersretired. No fullgraph/nativepreservation/adoptiongrant.';create(OUT/'ownership-review-B.json',owner)
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json');raw='757AexactguardedTitle-slot5:preparation-scoped-observationcheck/private12instructioncallbackprefix retainsB7@228/outer1A1@2D28refusal. Callerunchanged/privateownersretired. Expected unresolved full-load boundary,not gameplay/adoption.';p=OUT/'expected-native-guard-A.json';create(p,dict(raw=raw));h['record_failure'](ROOT,dict(test='Save757 expected native load guard',build='757UnityA',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==65 and len(d['requirements'])==121;d['document_version']=66;d['session']='20261027-757'
    for row in d['requirements']:
        if row['id'] in ('R02','R04','L03','U04'):
            row['stages']['implementation']+=';757 fixes existing caller observation gap:freezeRNG/hostflags/inputslot/framecount withaudio beforeVFSpreparation;checkbeforepublishingboundary. Scope remainsobservedmanagedfields,notfullcallerhash/nativepreservation/rollback. B7/adoption/writes stillguarded'
            row['stages']['component']+=';757freshHeadlessB6613checks pass,includingactualVFSinterveningRNGmutation/refusal. FailedHeadlessAadapteromittedappendmountinterface;retained/correctedwithoutweakeningadmission. Sourcejoin maps756string/treewrites tofreshcandidate dictionaries/recordclones/frameowners;fullgraphunproven'
            row['stages']['integration']+=';757AfreshUnityexactbinaryTitle-slot5private12instructionprefix/B7guard;scopedcallerunchanged/privateownersretired. No resumedgameplay/adoption. FB092:1724rows/7slow/3>=33/max136.621ms retained;private368.9425msnotfullload'
            row['evidence'].append('Doc/NativeLoadCallerBoundary757.md')
    d['session_status']='757callerobservationorderingcorrected andsourceownerjoinnarrowed.6613freshheadlesschecks/exact757AUnityprivateprefix/B7guard;fullnativepreservation/adoption/gameplayunproved.121known/38scopedDONE/83outstanding/15blocked;83+0new-0closed=83;alloldIDs/states/targets/parentsretained;graphunestablished. Sixfindings/failuresretainedincludingfailedtestadapter,twopathlookups,expectedguardandFB092.';p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('PREPARED v66;121retained/83outstanding/0new/0closed.')
def seal():
    h,b,r=verify();a={x['id']:x for x in read(OUT/'checklist-before.json')['requirements']};d=read(ROOT/'Doc/SaveLoadChecklist.json');z={x['id']:x for x in d['requirements']};assert d['document_version']==66 and set(a)==set(z)
    assert all(a[k]['state']==z[k]['state'] and a[k]['target_level']==z[k]['target_level'] and a[k]['introduced_session']==z[k]['introduced_session'] and set(a[k]['revealed_by'])<=set(z[k]['revealed_by']) for k in a)
    for e in read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins']:assert sha(ROOT/e['path'])==e['sha256']
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/e['path'])==e['sha256'] for e in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for e in sth:
        p=ROOT/e['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==e['headerSha256']
        assert p.stat().st_size==e['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='DATfullhash/STH54header+length/INI+slotpins;noSTHpixels.'))
    for directory,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadCallerBoundary757.md',))]:
        dest=OUT/directory;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save757')};assert len(failures)==6;create(OUT/'ReviewA/failures757.json',failures)
    scope='757implementedprecaptureofallscopedcallerobservationsbeforeVFS/preparation andcheckbeforepublication;fixespost-preparationbaselinegap. Sourcejoin maps756string/treewrites tofreshcandidate dictionaries/rowclones/frameowners.6613freshheadlesschecks PASS;exactfresh757AUnityTitle-slot5sameprivateprefix12instructions/B7guard,scopedcallerunchanged/privateownersretired.'
    limits='Notfullcallerhash/nativepreservation/backend/clock/resourcecloneorrollback. Remainingnormalvirtual/image/resourceeffects/fullcallback/B7/AE/outcome/adoption/resumedgameplay/writes/2s/hard33msopen. FB092all7slow/1724rowsretained,3>=33/max136.621ms;private368.9425msnotfullload. HeadlessAadapterfailurecorrectedonlyafterpreservation;tworead-onlysourcepatherrorsandoriginalgap/expectedguard/performance retained,sixrecords. All121IDs/states/targets/discoveryparentsretained;v66:38scopedDONE/83outstanding/15blocked;83+0new-0closed=83;graphunestablished. User709Cunchanged;shippingload/writesdisabled;no subagent.'
    paths=[p for p in OUT.iterdir() if p.is_file()]
    for directory in ('ChecklistA','ReviewA'):paths+=list((OUT/directory).iterdir())
    paths+=list((OUT/'Before').rglob('*.cs'))+[ROOT/e['path'] for e in read(OUT/'ownership-review-B.json')['sources']]
    for stage in (OUT/'HeadlessA',HEAD,BUILD,PLAYER):paths += [stage/n for n in ('intent.json','execution.json')]
    paths += [OUT/'HeadlessA/boundary737.stderr.log',HEAD/'boundary737/boundary737.json',HEAD/'observed750/observed750.json',HEAD/'preparation733/load-preparation733.json',BUILD/'build-success649.txt',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',ROOT/'Tools/Artifacts/Save756/component-result-A.json']
    paths+=list((ROOT/'Tools/Automation').glob('*757*.py'))
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_PREPARATION_OBSERVATION',scope=scope,limitations=limits,checks=6613,headlessAssemblySha256=h['assemblySha256'],unityAssemblySha256=b['assemblySha256'],metrics=dict(known=121,scopedDone=38,outstandingStart=83,outstandingEnd=83,new=0,closed=0,blocked=15,retainedFailures=6),evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in dict.fromkeys(paths)]))
    identity=sha(p);rel=p.relative_to(ROOT).as_posix();meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta);m['boundaries'].append(dict(id='Save757 caller pre-preparation observation',manifest=rel,sha256=identity,scope=scope,stages=dict(native='756normalhelpercontractsreused;sourceownerjoinonly,notnewnativepreservation',oracle='InjectedactualVFSRNGmutationmustrefuse;6613freshheadlesschecks',managed='Callerfieldsfrozenbeforework/checkbeforepublication;B7guardunchanged',unity='Fresh757Aexactbinaryprivateprefix/B7guard/scopedcallerunchanged/privateownersretired',production='Shippingload/writes/adoptiondisabled;user709Cunchanged',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save757 pre-preparation observation',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8');print(json.dumps(dict(status='SEALED_SCOPED',sha256=identity,outstanding=83,new=0)))
def publish():
    p=OUT/'component-result-A.json';d=read(p);assert all(sha(ROOT/e['path'])==e['sha256'] for e in d['evidence']);identity=sha(p)
    line='Codex757 (2026-10-27): '+d['scope']+' '+d['limitations']+' Agent test:6613freshheadlesschecks+exact757AguardedUnity. Current User test optional:existing709C Workshop Mode→System→Save/Loadpages→Return,menusonly. Next:resolveX10normalimage-loadvirtual/resource receivers,candidate/callerresource/backendwrites beforeB7. See Doc/NativeLoadCallerBoundary757.md andfull Doc/SaveLoadChecklist.md.'
    for rel,marker,text in [('Doc/Plan.md','Codex757 (',line),('Doc/Game Systems/ResearchIndex.md','Caller preparation observation757','[Caller preparation observation757](../NativeLoadCallerBoundary757.md): '+line)]:
        path=ROOT/rel;s=path.read_text(encoding='utf-8-sig');assert marker not in s;first,_,rest=s.partition('\n');path.write_text(first+'\n\n'+text+'\n'+rest,encoding='utf-8')
    receipts=[]
    for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
        ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='6613freshheadlesschecks;fresh757AexactUnityprivatecallbackprefix/B7guard;observedcallerunchanged/privateownersretired. Scopeonlyexistingcapturedfields,notwholecallerhash/nativepreservation.121retained/38scopedDONE/83outstanding/0new/0closed.',unknowns=d['limitations'],evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=identity,scope=d['scope']+' '+d['limitations'])])
        with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
        result=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
        for suffix,raw in [('stdout',result.stdout),('stderr',result.stderr)]:
            with (OUT/(ident+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
        if result.returncode:raise RuntimeError('Publicationfailed:'+ident)
        receipts.append(dict(response=ident,request=request,exit=result.returncode));print(ident,flush=True)
    create(OUT/'exchange-receipts-A.json',receipts)
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
elif sys.argv[1:]==['publish']:publish()
else:raise ValueError('Use prepare/seal/publish')
