"""Seal canonical observed read-text/resource metadata integration, without adoption."""
from pathlib import Path
import json,hashlib,shutil,runpy,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save764';BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad764A';PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad764PlayerA';read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    head=read(OUT/'HeadlessA/execution.json');assert head['status']=='PASS_SCOPED_READTEXT_METADATA_OWNERS'
    assert all(sha(ROOT/e['path'])==e['sha256'] for e in read(OUT/'HeadlessA/intent.json')['sources'])
    results=[read(p) for p in (OUT/'HeadlessA').glob('*/*.json') if 'checks' in read(p)];assert sum(d['checks'] for d in results)==506926 and all(d['status'].startswith('PASS') for d in results)
    normal=read(OUT/'NormalA/execution.json');assert normal['status']=='PASS_SCOPED_NORMAL_CONTEXT_OWNERS' and normal['assemblySha256']==head['assemblySha256'] and sum(s['result']['checks'] for s in normal['stages'])==2666 and all(s['ownedProcessRetired'] for s in normal['stages'])
    build=read(BUILD/'execution.json');assert build['status']=='PASS' and not build['violations'] and build['buildMarkerVerified'] and build['outputsVerified']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    assert all(sha(ROOT/e['path'])==e['sha256'] for e in read(BUILD/'intent.json')['sources']+read(BUILD/'intent.json')['protected'])
    player=read(PLAYER/'execution.json');assert player['status']=='PASS_OBSERVED_BINDING_PRIVATE_PREFIX' and player['ownedProcessRetired'] and not player['changedPins']
    slow=read(OUT/'CodexLoad764PlayerA-slow-frames.json');assert slow['rows']==1721 and len(slow['slowFrames'])==4 and slow['above33']==2 and slow['truncatedRows']==0
    return head,build,player
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);old=read(OUT/'Before/Doc/SaveLoadChecklist.json');assert d==old and d['document_version']==75
    d.update(document_version=76,session='20261027-764')
    for r in d['requirements']:
        if r['id'] in ('M12','R02','R04','L03','L06','U03','U04'):
            r['stages']['implementation']+=';764VMownsoneReadTextDB/layoutrequiresreferenceidentity. Fullobservedqueue/maps snapshot beforeVFS,one-shotcopyinto samefreshcandidateDB andwholeobservedcallercompare;no diskRTreapply/nativepreservation/adoptiongrant.'
            r['stages']['component']+=';764506926headless+2666normal-contextsameDLLassertions:grown/compactedqueue/rawflags/staleslots/cursor/counters/nonalias/budget andactualVFSintervention/foreignlayoutownerrefusal;existingSkip/controls/history/timers/guardsregressions.'
            r['stages']['integration']+=';exact764AUnityTitle-slot5independentmatchingReadTextDB,0scripts/0queue/capacity256. NonzeroDBcoveragecomponentonly. Same12callbackinstructions/B7@228/outer1A1@2D28refusal/callerobservedunchanged/privateownersretired. FullRTstartup/merge/nativepreservation/gameplayremainunverified.'
            r['evidence'].append('Doc/NativeLoadOwners764.md')
        if r['id'] in ('M06','X04'):
            r['stages']['implementation']+=';764sameSlot710/Preparation733immutabletyped100/1000resource tables;allwords/rawparameters retained,selectedcountsexposed. Metadataonly,no textures/surfaces restored.'
            r['stages']['component']+=';764all331slots/all1100resource rows checked against rawwords and763independentloop selection evidence;decoded-input mutation cannotalterpacket.'
            r['evidence'].append('Doc/NativeLoadOwners764.md')
        if r['id']=='R13':
            r['stages']['component']+=';764CORRECTION:alreadyaccepted102instruction630000export includes44EC27..44ED26;GraphIselectedit. Earlier763missing-continuation claim withdrawn,new34instructionfragment wasredundant. Reuse largerexport;nativeOS/alias/error/VFS effects stillunverified.'
            r['evidence'].append('Doc/NativeLoadOwners764.md')
        if r['id'] in ('E03','E05'):
            r['stages']['component']+=';764FB095all4slow/1721complete rows,2>=33/max100.314ms/0partial retained.381.6553msprivateintervalnotfullload2sacceptance.';r['evidence'].append('Doc/NativeLoadOwners764.md')
    d['session_status']='AutonomousgoalACTIVE;764canonicalobservedReadTextDB/resource-metadataintegration,notroutinefinalstop.125known/39scopedDONE/86outstanding/15blocked;86start+0new-0closed=86. Continuousgoal83+W10+R12+L07+R13-M07=86;four discoveries/one scopedclosure. AllIDs/states/targets/discoveryparents retained. Nativegraph/completeness/RTstartup/INI/resource/clock/audio/input/B7/AE/outcome/adoption/writing/gameplay/2s/33msgates remain. Currentinternal764A/user709Cunchanged.'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig');raw='\n'.join(l for l in log.splitlines() if 'CANONICAL_TITLE_LOAD737_PRIVATE' in l or 'Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28' in l);assert 'executed=12 opcode=B7 byte=228' in raw and '0x2D28' in raw
    q=OUT/'expected-full-load-refusal.json';create(q,dict(status='EXPECTED_PRIVATE_PREFIX_PASS_FULL_LOAD_STILL_REFUSED',raw=raw,fullLog=dict(path=(PLAYER/'Player.log').relative_to(ROOT).as_posix(),sha256=sha(PLAYER/'Player.log')),scope='Observedownerintegrationpasses;full original-save readiness stillrefused.'))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save764 known original-load refusal',build='764UnityA',subsystem='native-save-load',classification='Expected guarded frontier;full load unsupported',normalized_signature='764ownerjoin B7@228 outer1A1@2D28',raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print('Prepared76;125requirements retained,86outstanding,0new/0closed;goalactive.')
def seal():
    head,build,player=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');old=read(OUT/'Before/Doc/SaveLoadChecklist.json');assert d['document_version']==76
    assert [(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in d['requirements']]==[(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in old['requirements']]
    for e in read(ROOT/'Tools/Artifacts/Save763/MetadataA/Corpus/result.json')['facts']:assert sha(ROOT/e['path'])==e['sha256']
    binding=OUT/'managed-owner-binding-A.json';create(binding,dict(status='SCOPED_OBSERVED_CANONICAL_READTEXT_AND_METADATA_JOIN',requirements=['M12','M06','X04','R02','R04','L03','L06','U03','U04'],headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],scope='SingleVMReadTextDB/layoutreference;fullobservedDBsnapshot/callercompare,independentcopyinprivatecandidate. ActualUnity0scripts/0queue;populatedcoveragecomponentonly. ImmutabletypedSlotresourcesmetadata,notinstallation/nativepreservation/gameplay.'))
    q=ROOT/'Doc/SaveLoadRestorationGraph.json';shutil.copyfile(q,OUT/'persistent-graph-v5.json');g=read(q);assert g['document_version']==5
    g.update(document_version=6,requirements_document_version=76,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'));g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']];g['managedOwnerBindings'].append(dict(path=binding.relative_to(ROOT).as_posix(),sha256=sha(binding),scope='Scoped764read-text owner/metadatajoin;notfullnativegraphclosure'));q.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8')
    dest=OUT/'ReviewA';dest.mkdir()
    for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeLoadOwners764.md','NativeLoadResources763.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
    scope='764singlecanonicalVMReadTextDB/layoutidentity;immutablefullobservedDBbeforeVFS/privateone-shotcopy/noninterference;typedimmutableSlotresource metadata.506926headless+2666normalcontextsameDLLchecks. Exact764AUnityTitle-slot5:0read-textscripts/0queue/capacity256,independentmatchingDB,zeroresource reloadselections;12callbackinstructions/B7guard/callerobservedunchanged/privateownersretired.125known/39scopedDONE/86outstanding/15blocked;86+0new-0closed=86.'
    limits='No nativefullpreservation/completegraph/RTstartupfilemerge/INI/resources/clock/audio/input/fullcallback/AE/outcome/adoption/writes/gameplay/2s/33msacceptance. Corrected763missing44EC27claim:existing102instructionexportalreadyincludesit,new34fragmentredundant. Threeworkflowfailures+FB095+knownfullloadrefusal retained. FB095all4slow/1721rows,2>=33/max100.314ms/0partial;381.6553msprivateintervalnotfullreadiness. User709Cunchanged;goalactive.'
    paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.py','.cs','.md','.jsonl','.txt','.log') and not any(x in p.parts for x in ('Obj','Build','Sources'))]
    paths+=list((ROOT/'Tools/Automation').glob('*764*.py'))+[ROOT/'Tools/Probes/CombatBoundaryProbe/NativeOwners764Tests.cs']
    for stage in (BUILD,PLAYER):paths += [stage/n for n in ('intent.json','execution.json')]
    paths += [PLAYER/'Player.log',PLAYER/'frame-journal.tsv']
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_CANONICAL_READTEXT_METADATA_OWNERS',scope=scope,limitations=limits,metrics=dict(known=125,done=39,outstandingStart=86,outstandingEnd=86,new=0,closed=0,blocked=15,continuousGoalNew=4,continuousGoalClosed=1),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths)]))
    q=ROOT/'Doc/ProjectProgress.metadata.json';m=read(q);m['boundaries'].append(dict(id='Save764 canonical read-text/resource metadata owners',manifest=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=scope,stages=dict(native='760/761/763provenance reused;larger630000export correction,no newnativeclosure',oracle='763native-loop resource evidence;explicitmanagedDBinvariants/negativefixtures',managed='SameVMDB/layout;one-shotprivatecopy/fullobservedcallercompare',unity='Exact764AguardedTitle-slot5/privateprefix;0script/0queue scope',production='Opt-indiagnostic,shippingload/write/adoptionguarded',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),category='Save764 canonical owner integration',scope=scope+' '+limits));q.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    line='Codex764 (2026-10-27): '+scope+' '+limits+' See Doc/NativeLoadOwners764.md/fullSaveLoadChecklist. Next:reusefullpatchedopenexport;batchsecondaryresourceconstructors/virtualreceivers/clockeffects,thenadvanceguardedcallback/AEwhenprerequisitesmet. No routinefinalstop.'
    for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Canonical read-text/resource metadata owners764](../NativeLoadOwners764.md): ')]:
        p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex764 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
    print('SEALED764;internal764A/checklist76/graph6,86outstanding,goalactive;user709Cunchanged.')
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
