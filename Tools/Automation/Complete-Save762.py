"""Seal scoped shared-map transfer without closing complete native-load requirements."""
from pathlib import Path
import hashlib,json,shutil,sys,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save762';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad762PlayerA';BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad762B'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    assert read(OUT/'HeadlessA/execution.json')['status']=='FAIL'
    assert read(OUT/'HeadlessA/shared762/shared762.json')['checks']==12
    assert read(OUT/'HeadlessA/boundary737/boundary737.json')['checks']==30
    assert read(OUT/'RemainingA/execution.json')['status']=='PASS_REMAINING_SCOPED_CHECKS'
    normal=read(OUT/'ObservedNormalA/execution.json');assert normal['status']=='PASS_SCOPED_OBSERVED_GRAPH_NORMAL_CONTEXT' and normal['result']['checks']==2615 and normal['ownedProcessRetired']
    build=read(BUILD/'execution.json');assert build['status']=='PASS' and not build['violations'] and build['buildMarkerVerified'] and build['outputsVerified']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    player=read(PLAYER/'execution.json');assert player['status']=='PASS_OBSERVED_BINDING_PRIVATE_PREFIX' and player['ownedProcessRetired'] and not player['changedPins']
    pins=read(BUILD/'intent.json')['sources']+read(BUILD/'intent.json')['protected']
    assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
    slow=read(OUT/'CodexLoad762PlayerA-slow-frames.json');assert slow['rows']==1523 and len(slow['slowFrames'])==10 and slow['above33']==3 and slow['truncatedRows']==0
    return build,normal,player
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==73 and len(d['requirements'])==124
    assert d['requirements']==read(OUT/'checklist-before.json')['requirements'];d.update(document_version=74,session='20261027-762')
    for r in d['requirements']:
        if r['id'] in ('M09','R02','R04','L03','L06','U03','U04'):
            r['stages']['implementation']+=';762freezeobservedcanonicalcurrent-datamaps beforeVFS;copyintofreshcandidate actualdictionaryowners,one-shot/privateonly;no numberedglobalwrite'
            r['stages']['component']+=';7626632passingchecks onsinglefrozenDLLacrossretainedstages:12packet/30boundary/2615normal-contextobserved/3962preparation/13guards. InterveningVFSmapmutation/refusal,actual1A2/1A9stores,nonalias,budgets;restricteddevicefailure retained'
            r['stages']['integration']+=';exact762BUnityTitle-slot5privatecandidate2017integer/2stringmaps,authored4F1entrypresent/countsmatch;completeobservedcallermapsunchanged throughpreparation/prefix. Same12instructions/B7@228/outer1A1@2D28refusal;notnativepreservation/fullprofileimport/AE/adoption'
            r['evidence'].append('Doc/NativeLoadShared762.md')
        if r['id'] in ('E03','E05'):
            r['stages']['component']+=';762FB094all10slow/1523completerows,3>=33/max106.969ms/0partialretained;private408.7995msnotfullreadiness/2sacceptance'
            r['evidence'].append('Doc/NativeLoadShared762.md')
    d['session_status']='AutonomousgoalACTIVE;762scopedshared-maptransfer,notroutinefinalstop.124known/39scopedDONE/85outstanding/15blocked;85start+0new-0closed=85. Continuousgoal83+W10+R12+L07-M07=85;three discoveries/one scopedclosure. AllIDs/states/targets/discoveryparentsretained. Nativegraph/completeness/sharedfile/history/INI/resource/audio/input/B7/AE/outcome/adoption/writes/2s/33msgatesremain. Currentinternal762B/user709Cunchanged.'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    # Expected test frontier is still a failure of full original-save readiness.
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig');raw='\n'.join(line for line in log.splitlines() if 'CANONICAL_TITLE_LOAD737_PRIVATE' in line or 'Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28' in line)
    assert 'executed=12 opcode=B7 byte=228' in raw and '0x2D28' in raw
    q=OUT/'expected-full-load-refusal.json';create(q,dict(status='EXPECTED_PRIVATE_PREFIX_PASS_FULL_LOAD_STILL_REFUSED',raw=raw,fullLog=dict(path=(PLAYER/'Player.log').relative_to(ROOT).as_posix(),sha256=sha(PLAYER/'Player.log')),scope='KnowninnerB7/outer1A1frontier retained. Scopedtransfer testpasses;fulloriginal-savegoal remainsunfulfilled,no acceptance inferred.'))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
    h['record_failure'](ROOT,dict(test='Save762 known original-load refusal',build='762UnityB',subsystem='native-save-load',classification='Expected guarded frontier;full load remains unsupported',normalized_signature='762sharedtransfer B7@228 outer1A1@2D28',raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    print('Prepared74;124requirements/states retained,85outstanding,0new/0closed in762;goalactive.')
def seal():
    build,normal,player=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');old=read(OUT/'checklist-before.json');assert d['document_version']==74
    assert [(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in d['requirements']]==[(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in old['requirements']]
    # Recheck immutable corpus DAT and STH header/length evidence, never pixels.
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins']
    assert all(sha(ROOT/e['path'])==e['sha256'] for e in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for e in sth:
        p=ROOT/e['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==e['headerSha256']
        assert p.stat().st_size==e['length']
    create(OUT/'fixture-post-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),scope='FullDAT/opaque54byteSTHheader+lengthonly;no pixels.'))
    sources=['Ported Game/Assets/Scripts/Sys4NativeSharedSnapshot762.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeSavedShared762.cs','Ported Game/Assets/Scripts/Sys4NativeLoadBoundary737.cs','Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs']
    binding=OUT/'managed-owner-binding-A.json';create(binding,dict(status='SCOPED_OBSERVED_CANONICAL_MAP_TRANSFER',requirements=['M09','R02','R04','L03','L06','U03','U04'],sourcePins=[dict(path=p,sha256=sha(ROOT/p)) for p in sources],unityBuildSha256=build['assemblySha256'],headlessBuildSha256=normal['assemblySha256'],scope='Actualcaller1A2-current-data presence/maps capturedbeforeVFS;freshcandidate dictionarycopy andfullobservedcallercompare. ActualUnitycounts2017/2andpagepresence;notindependentnativecomparisonofallvalues/nativepreservation/fullrestorationgraph.'))
    q=ROOT/'Doc/SaveLoadRestorationGraph.json';shutil.copyfile(q,OUT/'persistent-graph-v3.json');g=read(q);assert g['document_version']==3
    g.update(document_version=4,requirements_document_version=74,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'))
    g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
    g['managedOwnerBindings']=[dict(path=binding.relative_to(ROOT).as_posix(),sha256=sha(binding),scope='Scoped762observedshared-map join;notnativegraphclosure')]
    q.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8')
    dest=OUT/'ReviewA';dest.mkdir();shutil.copyfile(q,dest/q.name)
    with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:json.dump(dict(document_version=4,path=(dest/q.name).relative_to(ROOT).as_posix(),sha256=sha(dest/q.name),checklist_version=74,previousDocumentSha256=sha(OUT/'persistent-graph-v3.json'),scope='NativegraphHunchanged/managedobservedbinding added;notsemantic/fullgraphclosure'),f);f.write('\n')
    for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.history.jsonl','NativeLoadShared762.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save762')};assert len(failures)==7;create(dest/'failures762.json',failures)
    scope='762observedcanonicalshared-map transfer:immutablebudgetedpacketbeforeVFS,copiedtofreshsamecandidatecurrent-datadictionaries,fullobservedcallermapcompare.6632componentchecks onsinglefrozenDLL;normal-usercontext2615graphicschecks passedafterrestricted-contextrefusal. Exact762BUnityTitle-slot5:2017integer/2stringmaps,authored4F1entry/countsretained;12callbackinstructions/B7guard,callerobservationsunchanged/privateownersretired.'
    limits='124known/39scopedDONE/85outstanding/15blocked;85start+0new-0closed=85. Continuousgoal83+W10+R12+L07-M07=85;goalactive,completegraph/investigationsnotdone. ActualUnitychecksselectedentry/counts/callercompare;notindependentnativecomparisonofall2019values/nativecallerpreservation/sharedfile/history/INI/resource/audio/input/fullcallback/AE/outcome/adoption/gameplay/writes. B7@228/outer1A1@2D28 stillrefused. FB094all10slow/1523rows,3>=33/max106.969ms retained;private408.7995msnotfull2sreadiness. Sevenworkflow/productfindingsretained;user709Cunchanged.'
    paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.py','.cs','.md','.jsonl') and 'Sources' not in p.parts and 'Obj' not in p.parts and 'Build' not in p.parts]
    paths+=list((ROOT/'Tools/Automation').glob('*762*.py'))+[ROOT/p for p in sources]+[ROOT/'Tools/Probes/CombatBoundaryProbe/NativeSharedSnapshot762Tests.cs']
    for stage in (BUILD,PLAYER):paths += [stage/n for n in ('intent.json','execution.json')]
    paths += [PLAYER/'Player.log',PLAYER/'frame-journal.tsv']
    create(OUT/'component-result-A.json',dict(status='PASS_SCOPED_OBSERVED_SHARED_TRANSFER',scope=scope,limitations=limits,headlessAssemblySha256=normal['assemblySha256'],unityAssemblySha256=build['assemblySha256'],metrics=dict(known=124,done=39,outstandingStart=85,outstandingEnd=85,new=0,closed=0,blocked=15,continuousGoalNew=3,continuousGoalClosed=1,retainedFindings=7),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths)]))
    p=OUT/'component-result-A.json';meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save762 observed shared-map transfer',manifest=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=scope,stages=dict(native='760/761handler/callerprovenance reused;nonewfullnativeclosure',oracle='Syntheticstore/VFSintervention/nonalias/budget expectations;nativefullpreservationunproved',managed='Actualcanonicalcurrent-datadictionaries boundinprivatecandidate',unity='Exact762BguardedTitle-slot5/prefix/scopedcallercomparison',production='Opt-indiagnosticonly;shippingload/writes/adoptionguarded',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),category='Save762 observed canonical shared-map integration',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    line='Codex762 (2026-10-27): '+scope+' '+limits+' See Doc/NativeLoadShared762.md/fullSaveLoadChecklist. Next:normal-loaderimage/resourceeffectjoinandclock/audioownership,thenadvanceguardedcallback/AE;separateshared/read-text/INI/fulloutcomegatesretained. No routinefinalstop.'
    for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Observed shared-map transfer762](../NativeLoadShared762.md): ')]:
        p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex762 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
    print('SEALED762;currentinternal762B,checklist74/graph4,85outstanding,goalactive;user709Cunchanged.')
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
