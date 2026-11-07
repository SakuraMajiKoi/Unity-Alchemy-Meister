"""Version and seal763 scoped evidence, retaining every previous requirement."""
from pathlib import Path
import hashlib,json,shutil,sys,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save763';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def prepare():
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);old=read(OUT/'before-SaveLoadChecklist.json');assert d==old and d['document_version']==74
    review=read(OUT/'native-resource-review-A.json');assert review['status']=='PASS_SCOPED_RESOURCE_TABLE_AND_CALLEE_AUDIT'
    assert review['corpus']['secondarySelectedSlots']==57 and review['corpus']['secondarySelectedEntries']==67
    d.update(document_version=75,session='20261027-763')
    for r in d['requirements']:
        if r['id'] in ('M06','X04','X10','R02','R04','A16','U01','U02','U03','U04','U05','U06'):
            r['stages']['component']+=';763bothresourceprefix tables pinned:727managedmetadata/21882independentnumericloopchecks,331slots/183uniqueprefixes/30synthetic/2errorboundaries. Sixnativeexports644instructions/41safetychecks/8ownedprocessesretired. No nativecallee/OS/renderer/effectclosure;NEW R13patchedlocalopen/globalpathscratch and44EC27continuation retained.'
            r['evidence'].append('Doc/NativeLoadResources763.md')
    d['requirements'].append(dict(id='R13',group='runtime ownership',state='unfinished',requirement='Account for the pinned local-resource open patch630000:bounded process-global path scratch, override-first/fallback ordering, aliases/lifetime/failure isolation and canonical VFS correspondence before native load-effect closure.',target_level='integration',stages=dict(implementation='Not integrated as a verified load-effect contract;canonicalVFSalreadyhaspatchprecedence,notproof of allpatch semantics.',component='763numeric34instructionfragment andfixedsixbytepatchprefix pinned;768byterawsectionwindow.44EAB0calls/jumps recovered;44EC27returncontinuation,OSbehavior/aliases/errors remainunverified.',integration='Not verified for original-save resume or complete caller preservation.',gameplay='Not accepted.'),evidence=['Doc/NativeLoadResources763.md'],introduced_session='20261027-763',revealed_by=['R04','X10','M06','U03','U04'],blocking_dependencies=[]))
    d['session_status']='AutonomousgoalACTIVE;763resource-table/nativecalleeaudit,notroutinefinalstop.125known/39scopedDONE/86outstanding/15blocked;85start+1newR13-0closed=86. Continuousgoal83+W10+R12+L07+R13-M07=86;four discoveries/one scopedclosure. AllpreviousIDs/states/targets/discoveryparents retained. Completegraph/investigations,source/clock/audio/input/callback/B7/AE/outcome/adoption/writes/gameplay/2s/33msgates remain. No runtimeC#change/newUnity/frame acceptance;internal762B/user709C unchanged.'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Preparedchecklist75:125known/39scopedDONE/86outstanding,NEW R13;goalactive.')
def seal():
    d=read(ROOT/'Doc/SaveLoadChecklist.json');old=read(OUT/'before-SaveLoadChecklist.json');assert d['document_version']==75
    assert [(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in d['requirements'][:-1]]==[(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in old['requirements']]
    assert read(OUT/'MetadataA/execution.json')['sourcePinsStable']
    for e in read(OUT/'MetadataA/intent.json')['sources']:assert sha(ROOT/e['path'])==e['sha256']
    for e in read(OUT/'MetadataA/Corpus/result.json')['facts']:assert sha(ROOT/e['path'])==e['sha256']
    # Preserve the previous persistent graph before publishing this lower bound.
    p=ROOT/'Doc/SaveLoadRestorationGraph.json';shutil.copyfile(p,OUT/'persistent-graph-v4.json');g=read(OUT/'restoration-graph-I.json');g.update(document_version=5,requirements_document_version=75,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'))
    g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
    p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8')
    dest=OUT/'ReviewA';dest.mkdir()
    for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
    shutil.copyfile(ROOT/'Doc/NativeLoadResources763.md',dest/'NativeLoadResources763.md')
    scope='763resource-table/nativecalleeaudit:727managedmetadata+21882independentnumericloopchecks;331slots/183uniqueprefixes/30synthetic/2errorboundaries. Sixexports644instructions/41safetychecks/all8ownedprocessesretired. GraphI43roots366entries165pinned1959edges662frontiers/201missingexports. NEW R13patchedlocalopen/globalscratch;125known/39scopedDONE/86outstanding/15blocked,85+1new-0closed=86.'
    limits='No fullgraph/semantic/nativecallee/OS/renderer/clock/audio/input/callback/B7/AE/outcome/adoption/writing/gameplay/2s/33msacceptance. Fiveworkflowfailures retained/corrected;unlauncheddraftpreserved. No runtimeC#change/newUnity/frames;verifiedinternal762B/user709Cunchanged. Goalactive,allinvestigationsnotdone.'
    paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.py','.cs','.md','.jsonl','.txt','.log') and not any(x in p.parts for x in ('Obj','Build','Sources'))]
    paths+=list((ROOT/'Tools/Automation').glob('*763*.py'))+list((ROOT/'Tools/Probes/NativeSaveResources763').glob('*.cs'))+[ROOT/'Tools/Probes/NativeSaveResources763/NativeSaveResources763.csproj']
    for name in ('431502b3d6a147f58541ef5ed6cee07c','2e193ec4cf8e4960be3812d4e99ebcae','4c06e3395d3344c5b67d87fa66d7f0bb','3fdda0791042423f864a464407318ea5'):
        paths += [ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/name/'result.json']
    p=OUT/'component-result-A.json';create(p,dict(status='PASS_SCOPED_RESOURCE_TABLE_AUDIT',scope=scope,limitations=limits,metrics=dict(known=125,done=39,outstandingStart=85,outstandingEnd=86,new=1,closed=0,blocked=15,continuousGoalNew=4,continuousGoalClosed=1),evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in dict.fromkeys(paths)]))
    q=ROOT/'Doc/ProjectProgress.metadata.json';m=read(q);m['boundaries'].append(dict(id='Save763 resource tables and native callees',manifest=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=scope,stages=dict(native='Sixnumericexports;fragment/virtual/continuation/effectclosureunverified',oracle='Pinnedloopinstructions/explicitcalleehooks/signedflags/rawargs',managed='InvestigationDTOonly;no runtimechange',unity='Prior762Bscope only,no newUnity',production='Shippingload/write/adoptionguarded',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),category='Save763 source-resource dependency investigation',scope=scope+' '+limits));q.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    line='Codex763 (2026-10-27): '+scope+' '+limits+' See Doc/NativeLoadResources763.md/fullSaveLoadChecklist. Next:canonicalresource/read-textownerjoinplus44EC27/resourceclockaudit;thenadvanceguardedcallback/AE.No routinefinalstop.'
    for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Resource table/native audit763](../NativeLoadResources763.md): ')]:
        p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex763 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
    print('SEALED763;checklist75/graph5,86outstanding,NEW R13,goalactive;runtime762Bunchanged.')
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
