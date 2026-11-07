"""Close only M07 at its existing integration target; keep the goal active."""
from pathlib import Path
import datetime,hashlib,json,runpy,shutil,subprocess,sys,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save759';HEAD=OUT/'HeadlessB';BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad759B';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad759PlayerA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    h=read(HEAD/'execution.json');b=read(BUILD/'execution.json');u=read(OUT/'UnityA/execution.json');n=read(OUT/'RefusalsA/execution.json');r=read(PLAYER/'execution.json')
    assert h['status']=='PASS_SCOPED' and b['status']=='PASS' and not b['violations'] and u['status']=='PASS_SCOPED_UNITY_STRING_LIFETIMES' and n['status']=='PASS_SCOPED_REFUSALS' and len(n['cases'])==6 and r['status']=='PASS_OBSERVED_BINDING_PRIVATE_PREFIX'
    assert all(e['ownedProcessRetired'] for e in (u,r)) and not u['changedPins'] and not r['changedPins']
    for stage in (HEAD,BUILD):assert all(sha(ROOT/e['path'])==e['sha256'] for e in read(stage/'intent.json')['sources'])
    assert sha(HEAD/'Build/CombatBoundaryProbe.dll')==h['assemblySha256'];assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==b['assemblySha256']
    ref=read(HEAD/'reference759/reference-result759.json');assert ref['checks']==330 and ref['slots']==331 and ref['prepared']==329 and ref['protectedRefusals']==2 and ref['checkedCells']==36377530
    assert all(u['result'][k]==ref[k] for k in ('slots','prepared','protectedRefusals','checkedCells'))
    return h,b,u,r
def prepare():
    verify();h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json');raw='Exact759BguardedTitle-slot5retainsprivate12instructionprefix/B7@228andouter1A1@2D28refusals. Scopedcallerunchanged/privateownersretired. Expectedunfinishedfullnative load,not M07codec/lifetimefailure.';p=OUT/'expected-native-guard-A.json';create(p,dict(raw=raw));h['record_failure'](ROOT,dict(test='Save759 expected native load guard',build='759UnityB',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==67 and len(d['requirements'])==122;d['document_version']=68;d['session']='20261027-759';row=next(x for x in d['requirements'] if x['id']=='M07');assert row['state']=='unfinished' and row['target_level']=='integration';row['state']='done';row['stages']=dict(implementation='ActualPrepareSlot733canonicalstringowners;independent.NETCodePagesCP932reference,actualI18N.CJK.CP932scalar/bytechecks,wholebank/tail/bound validation,inputbufferzero/otherownermutation/GC andordinaryexecutionrefusal. Explicitbatch/no-graphics fixtureisolatedfromTitle/bootstrap;no native/load/writeadmission',component='FreshHeadlessB6943checks:330reference/wire/lifetime plus6613affectedregressions;331slots/329admitted/2protectedrefusals,36377530stringcells. IndependentUTF16hashesandrawCP932bytes;no stringoutput. Failed759AJsonUtilitybuildretained;boundedbinaryreferencecorrectedwithoutpackagechanges',integration='VerifiedactualUnity6000.5.8f1exact759Bbinaryall329admittednumberedstringbanks/36377530cells;independentcodec/hash/byteequality,clearedtestinputbuffers,otherowner mutation andGC pass. Sixactualplayernegativesrefuse. SamebinaryTitle-slot5privateprefix/B7guard/scopedcallerunchanged/privateownersretired. Scopeisadmittednumberedstringowners;M06/M09/G10/F08separate',gameplay='Notaccepted;actualresumedVisualNovelMode/source/input/render/audio/sessionadoption remainsG06/E01/E04gated. M07integrationpassdoesnotcloseanyotherrow');row['evidence'].append('Doc/NativeSaveStrings759.md')
    d['session_status']='M07closedatitsunchangedintegrationtarget:actual759BUnityadmittednumberedstringowners/codec/lifetimes.122known/39scopedDONE/83outstanding/15blocked;84+0new-1closed=83;allotherstates/targets/discoveryparentsretained. Continuousgoal83start+W10new1-M07closed1=83. Fullgraph/requirementdiscoverynotcomplete;goalcontinues,no routinefinalstop.759AfailedJsonUtilitybuildpreserved/corrected;759Bexactbinary/privateprefix/B7guard;FB0933>=33retained.';p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('PREPAREDv68;M07integrationDONEonly;goalactive,83outstanding.')
def seal():
    h,b,u,r=verify();a={x['id']:x for x in read(OUT/'checklist-before.json')['requirements']};d=read(ROOT/'Doc/SaveLoadChecklist.json');z={x['id']:x for x in d['requirements']};assert d['document_version']==69 and set(a)==set(z) and [k for k in a if a[k]['state']!=z[k]['state']]==['M07']
    assert all(a[k]['target_level']==z[k]['target_level'] and a[k]['introduced_session']==z[k]['introduced_session'] and set(a[k]['revealed_by'])<=set(z[k]['revealed_by']) for k in a)
    for e in read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins']:assert sha(ROOT/e['path'])==e['sha256']
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/e['path'])==e['sha256'] for e in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for e in sth:
        p=ROOT/e['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==e['headerSha256']
        assert p.stat().st_size==e['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='DATfullhash/STH54header+lengthonly/INI+slotpins;no thumbnailpixels.'))
    for directory,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeSaveStrings759.md',))]:
        dest=OUT/directory;dest.mkdir(exist_ok=False)
        for name in names:shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save759')};assert len(failures)==5;create(OUT/'ReviewA/failures759.json',failures)
    scope='759M07DONEatunchangedintegrationtarget:actualUnity6000.5.8f1exact759BPrepareSlot733stringowners.331slots/329admitted/2protectedrefusals;36377530stringcells matchindependent.NETCodePagesCP932scalarhashesandI18Nrawbytes,retainvaluesaftertestinputzero/otherownermutation/GC;normalexecutionstillrefused.6943freshheadlesschecks,sixactualplayerexpectedrefusals;exactsame759BnormalTitle-slot5privateprefix/B7guard/scopedcallerunchanged/privateownersretired.'
    limits='OnlyM07closed;122IDs/targets/discoveryparentsretained,39scopedDONE/83outstanding/15blocked;84+0new-1closed=83. Continuousgoal83+W10new1-M07closed1=83;fullgraph/requirementsnotexhaustive,goalcontinues. M06/M09/G10/F08 andsource/resource/audio/input/callback/B7/AE/outcome/adoption/gameplay/writes/2s/33msgatesremainopen. Failed759AJsonUtilitybuildpreserved/notused;correctedbinaryreferencewithoutpackagechanges. Five759findings/failuresretained includingfirst-snapshotmetricbaselinecorrection;v68historypreserved/v69corrected. Post-seal758prematurepublicationfailurealsopreservedseparately. FB093all4slow/1651rows,3>=33/max96.577ms retained;private375.6237msnotfullload;86.57secondcorpusdiagnosticnotonesavelatency. User709Cunchanged.'
    paths=[p for p in OUT.iterdir() if p.is_file()]
    for folder in ('ChecklistA','ReviewA','MetricsA','MetricsB'):paths+=list((OUT/folder).iterdir())
    paths+=list((OUT/'Before').rglob('*.cs'))+list((OUT/'BeforeBinaryCorrection').rglob('*.cs'))
    for stage in (OUT/'HeadlessA',HEAD,ROOT/'Tools/Artifacts/Frontend576/CodexLoad759A',BUILD,OUT/'UnityA',OUT/'RefusalsA',PLAYER):paths += [stage/n for n in ('intent.json','execution.json')]
    for folder in (HEAD/'reference759',OUT/'RefusalsA'):
        paths+=[p for p in folder.rglob('*') if p.is_file() and p.suffix in ('.json','.bin')]
    paths += [PLAYER/'Player.log',PLAYER/'frame-journal.tsv',OUT/'UnityA/Player.log',OUT/'UnityA/Probe/result.json',ROOT/'Tools/Artifacts/Save758/premature-publication-failure.json',ROOT/'Tools/Artifacts/Save758/component-result-A.json']
    paths+=list((ROOT/'Tools/Automation').glob('*759*.py'))+[ROOT/'Ported Game/Assets/Scripts/Sys4NativeStringLifetime759.cs',ROOT/'Ported Game/Assets/Scripts/Sys4NativeStringUnity759.cs',ROOT/'Tools/Probes/CombatBoundaryProbe/NativeStringReference759Tests.cs']
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_M07_UNITY_STRING_INTEGRATION',scope=scope,limitations=limits,headlessAssemblySha256=h['assemblySha256'],unityAssemblySha256=b['assemblySha256'],metrics=dict(known=122,scopedDone=39,outstandingStart=84,outstandingEnd=83,new=0,closed=1,blocked=15,retainedFailures=5),evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in dict.fromkeys(paths)]));identity=sha(p);rel=p.relative_to(ROOT).as_posix()
    meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta);m['boundaries'].append(dict(id='Save759 M07 actual Unity string owners',manifest=rel,sha256=identity,scope=scope,stages=dict(native='Existing711/756numberedstringcontractsreused;notnewnativeopcodeacceptance',oracle='Independent.NETCodePagesCP932scalarhashes+runtimebyteequality;6943headlesschecks',managed='CanonicalPrepareSlot733owners,inputbuffer/otherowner/GCisolation',unity='Exact759BactualUnityalladmittedbanks/sixnegativeprofiles/normalTitleprivateprefixregression',production='Shippingload/writes/adoptiondisabled;user709Cunchanged',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=rel,sha256=identity,category='Save759 M07 Unity string integration',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8');print('SEALED759M07integration;goalactive.')
def publish():
    p=OUT/'component-result-A.json';d=read(p);assert all(sha(ROOT/e['path'])==e['sha256'] for e in d['evidence']);identity=sha(p);line='Codex759 (2026-10-27): '+d['scope']+' '+d['limitations']+' Agent test:6943headlesschecks+actualUnitystringbanks/sixrefusals/samebinaryTitleprivateprefix. Current User test optional:existing709CWorkshop Mode→System→Save/Loadpages→Return,menusonly. Next:continuebatchedshared/read-text/INI/unsaved-ownergraph auditandnextreachableintegrationbatch;no routinefinalstop. See Doc/NativeSaveStrings759.md/fullDoc/SaveLoadChecklist.md.'
    for rel,title,text in [('Doc/Plan.md','Codex759 (',line),('Doc/Game Systems/ResearchIndex.md','Actual Unity string owners759','[Actual Unity string owners759](../NativeSaveStrings759.md): '+line)]:
        q=ROOT/rel;s=q.read_text(encoding='utf-8-sig');assert title not in s;first,_,rest=s.partition('\n');q.write_text(first+'\n\n'+text+'\n'+rest,encoding='utf-8')
    receipts=[]
    for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
        ident='codex-response-'+uuid.uuid4().hex;draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,disposition='partial',answer=d['scope'],verification_scope='M07onlyclosedatintegration;all122IDs/targets/discoveryparentsretained.6943headlesschecks,actualUnity329banks/36377530cells,twoquarantinerefusals,sixactualnegativeprofiles,same759BTitleprefix/B7guard. Goalcontinues,83outstanding.',unknowns=d['limitations'],evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=identity,scope=d['scope']+' '+d['limitations'])])
        with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
        r=subprocess.run([sys.executable,'-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft.relative_to(ROOT).as_posix()],cwd=ROOT,capture_output=True,timeout=90)
        for suffix,raw in [('stdout',r.stdout),('stderr',r.stderr)]:
            with (OUT/(ident+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
        if r.returncode:raise RuntimeError('Publicationfailed:'+ident)
        receipts.append(dict(response=ident,request=request,exit=r.returncode));print(ident,flush=True)
    create(OUT/'exchange-receipts-A.json',receipts)
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
elif sys.argv[1:]==['publish']:publish()
else:raise ValueError('Use prepare/seal/publish')
