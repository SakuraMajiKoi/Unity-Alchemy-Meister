"""Version and seal the bounded native receiver/clock audit; no adoption permit."""
from pathlib import Path
import hashlib,json,runpy,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    reports=[read(OUT/n/'result.json') for n in ('PatchA','ErrorLogA','ConstructorsA','DataClockA')]
    assert sum(r['checks'] for r in reports)==1938 and all(r['status'].startswith('PASS_SCOPED_') for r in reports)
    reviews=[read(OUT/('native-review-'+s+'.json')) for s in ('AB','C','D','E')]
    assert sum(r['instructions'] for r in reviews)==3470 and sum(r['safetyChecks'] for r in reviews)==100 and sum(r['ownedProcessesRetired'] for r in reviews)==20
    g=read(OUT/'restoration-graph-M.json');assert g['indexStats']['acceptedJobs']==56
    for r in reviews:
        for f in r['functions']:assert sha(ROOT/f['path'])==f['sha256']
    route=read(OUT/'delegation-review-A.json');assert route['contextInheritance']=='none' and all(x['model']=='gpt-6-luna' and x['reasoningEffort']=='low' for x in route['observed'])
    return g
def prepare():
    verify();p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==77
    create(OUT/'checklist-v77.json',d);d['document_version']=78
    for r in d['requirements']:
        if r['id'] in ('R08','R13','R14','R02','R04','X04','X10','U03','U04','M09'):
            r['stages']['component']+=';765completed23exports3470instructions/100safetychecks/all20ownedprocessesretired;1938syntheticchecks(240patch/128log/756constructors/814Dataclock). Dataheader118->410/commit40C/fresh408/writerDWORDelapsed,resetpreservesmaps;graphicsprocessglobalcounters/depth/partialchildren/error/virtualfrontiers retained. No canonicalclock/journal/lifecycle/nativeOS/GPU/fullcallback/AE/adoption acceptance.'
            if 'Doc/NativeLoadReceivers765.md' not in r['evidence']:r['evidence'].append('Doc/NativeLoadReceivers765.md')
    d['session_status']='GoalACTIVE;765boundedreceiver/Data-clockaudit completed,autonomousworkcontinues.126known/39scopedDONE/87outstanding/15blocked;86start+1newR14-0closed=87. Fullrestorationgraph/investigationsnotcomplete.52roots/390entries/188pinned/2106edges/695frontiers,notsemanticclosure. Runtime764A/user709Cunchanged;allnative/runtime/B7/AE/outcome/adoption/write/gameplay/2s/33msgates retained. VerifiedfreshLunaLowrouting/read-onlyreview;input/cache/identityrecords retained.'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared checklist78:126known/39scopedDONE/87outstanding;1new/0closed,goalactive.')
def seal():
    g=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json');old=read(OUT/'before-SaveLoadChecklist.json');assert d['document_version']==78
    assert [(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in d['requirements'][:-1]]==[(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in old['requirements']]
    assert d['requirements'][-1]['id']=='R14' and len(d['requirements'])==126
    p=ROOT/'Doc/SaveLoadRestorationGraph.json';previous=sha(p);assert read(p)['document_version']==6;create(OUT/'persistent-graph-v6.json',read(p))
    g.update(document_version=7,requirements_document_version=78,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'));g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
    g['artifact']='Tools/Artifacts/Save765/ReviewA/SaveLoadRestorationGraph.json';p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8')
    dest=OUT/'ReviewA';dest.mkdir()
    for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeLoadReceivers765.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
    with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:f.write(json.dumps(dict(document_version=7,path='Tools/Artifacts/Save765/ReviewA/SaveLoadRestorationGraph.json',sha256=sha(dest/'SaveLoadRestorationGraph.json'),checklist_version=78,previousDocumentSha256=previous,scope='Observed lower bound,23newexports/6fixedsurfacebindings/3Data lifecycle roots. Fullgraph/semanticclosure unestablished. Earlierhistoryhas4then7;versions5/6retainedasartifacts,notfabricatedhistoryrecords.'))+'\n')
    scope='765resource/error/Data-clock audit:23exports3470numericinstructions,100safetychecks/all20ownedprocessesretired;1938syntheticchecks. Header118->410/complete40C/freshtick408/writerDWORDelapsed joins;surfaceconstructor/creation/destruction/counter/partial-childeffects retained. NEW R14globalerrorreporter;126known/39scopedDONE/87outstanding/15blocked;86start+1new-0closed=87. Graph7:52roots/390entries/188pinned/2106edges/695frontiers,notexhaustive.'
    limits='No C#runtimechange/newUnity/build/frames/fullnativecallee/lifecycle/OS/GPU/clockjournal/replay/callback/B7/AE/outcome/adoption/writing/resumedgameplay/2s/33msacceptance. Internal764A/user709Cunchanged. Twofailedsourcepathreadsretained;vtableadjacent-wordlabelcorrectedbeforeuse. VerifiedexplicitfreshLunaLowreview;requested/observedidentity/input/cache counters separate,no physicalbackend/costclaim. GoalACTIVE,investigationscontinue.'
    paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.jsonl','.py','.md')]+list((ROOT/'Tools/Automation').glob('*765*.py'))
    for j in g['sourceJobs'][-5:]:paths.append(ROOT/j['path'])
    manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_NATIVE_RECEIVER_CLOCK_AUDIT',scope=scope,limitations=limits,metrics=dict(known=126,done=39,outstandingStart=86,outstandingEnd=87,new=1,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths)]))
    p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Save765 native receiver and Data clock audit',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Fivefixedreviewedoperations,23numericexports3470instructions',oracle='Pinnednumericnormalpathsplusindependentbyte/field/arithmeticexpectations',managed='No C#runtimechange',unity='No newUnity;764Aretained withinpreviousscope',production='Shippingload/write/adoptiondisabled',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save765 receiver and Data-clock audit',scope=scope+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    line='Codex765 (2026-10-27): '+scope+' '+limits+' See Doc/NativeLoadReceivers765.md/fullSaveLoadChecklist. Next:canonicalData-clock lifecycle/recording plus remaining surfaceeffects,thenverifiedownerbatchandguardedloadtransaction. No routinefinalstop.'
    for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Resource receivers and Data clock765](../NativeLoadReceivers765.md): ')]:
        p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex765 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
    print('SEALED765/checklist78/graph7:87outstanding,1new/0closed;goalactive,workcontinues.')
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
