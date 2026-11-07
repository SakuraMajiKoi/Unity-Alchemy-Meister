"""Version/seal the startup and caller batch; no broader acceptance is inferred."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def prepare():
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==72 and len(d['requirements'])==124
    d['document_version']=73
    for r in d['requirements']:
        if r['id'] in ('R12','L07','M09','M12','M13','L02','U01','U02','U03','U04'):
            r['stages']['component']+=';761consolidated327constructor+470fallback+2336sharedcallerchecks/128callercombinations;3930graphchecks. GraphH43roots359entries158pinned1890edges633frontiers,201missingexports. Explicitcalleecontracts/zeroentrycatalogscope;no whole-native/runtime/caller/transaction closure.'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared73;124known/85outstanding,2new,0closed in761;goalactive.')
def seal():
    d=read(ROOT/'Doc/SaveLoadChecklist.json');old=read(OUT/'checklist-before.json');assert d['document_version']==73
    oldrows={r['id']:r for r in old['requirements']};now={r['id']:r for r in d['requirements']};assert set(now)-set(oldrows)=={'R12','L07'}
    assert all((r['state'],r['target_level'],r['introduced_session'],r['revealed_by'])==(now[k]['state'],now[k]['target_level'],now[k]['introduced_session'],now[k]['revealed_by']) for k,r in oldrows.items())
    assert read(OUT/'graph-validation-A.json')['checks']==3930
    for folder,checks in [('DefaultsB',327),('FallbackA',470),('SharedCallerA',2336)]:
        r=read(OUT/folder/'result.json');assert r['status'].startswith('PASS') and r['checks']==checks
    intent=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad759B/intent.json')
    for e in intent['sources']+intent['protected']:assert sha(ROOT/e['path'])==e['sha256']
    create(OUT/'runtime-continuity-A.json',dict(status='PASS_UNCHANGED_759B_SOURCE_INPUT_PINS',sources=len(intent['sources']),protected=len(intent['protected']),scope='Runtime/editor and named protected inputs unchanged;prior759B Unity scope reused,no new player/frame/latency acceptance.'))
    p=ROOT/'Doc/SaveLoadRestorationGraph.json';shutil.copyfile(p,OUT/'persistent-graph-v2.json')
    g=read(OUT/'restoration-graph-H.json');g.update(document_version=3,requirements_document_version=73,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'),artifact=dict(path='Tools/Artifacts/Save761/restoration-graph-H.json',sha256=sha(OUT/'restoration-graph-H.json')))
    g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
    p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8')
    with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:json.dump(dict(document_version=3,path=g['artifact']['path'],sha256=g['artifact']['sha256'],checklist_version=73,previousDocumentSha256=sha(OUT/'persistent-graph-v2.json'),scope='Observedlowerbound;R12/L07new,all124currentIDs retained,no semantic/fullgraphclosure'),f);f.write('\n')
    dest=OUT/'ReviewA';dest.mkdir()
    for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','SaveLoadRestorationGraph.history.jsonl','SaveLoadStartup761.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save761')};assert len(failures)==2;create(dest/'failures761.json',failures)
    scope='761batchedstartup/settings/sharedcaller audit:7freshnativeexports2263instructions/40safetychecks/all8ownedprocessesretired;327constructorchecks103integer+15stringdefaults,470fallbackchecks52cases,2336callerchecks128cases,3930graphchecks. GraphH43roots359entries158pinned1890edges633frontiers/201missingexports. NEW R12fallbacksingleton/registration lifecycle andL07load-initiatedbackupwrite gate.'
    limits='124known/39scopedDONE/85outstanding/15blocked;83start+2new-0closed=85. Continuousgoal83+W10+R12+L07-M07=85;goalactive,fullinvestigations/requirementsgraphnotcomplete. Syntheticcallee/zeroentrycatalogscope,notnativeCRT/OS/alias/wholecaller/candidateintegration. All122oldIDs/states/targets/parentsretained. Runtime759Bsource/protectedpinsunchanged,user709Cunchanged;shippingload/writes/adoptionstillguarded. Callback/B7/AE/resource/audio/input/outcome/gameplay/2s/33msgatesopen;twofailedfixtures/probesretained,correctedfreshstages.'
    paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.py','.md','.jsonl')]+list((ROOT/'Tools/Automation').glob('*761*.py'))
    for ident in ('a91d4fa8d45f408c8cab925ddd1f49a6','dc2e51d0bb9d436f8b6a1a78cf6fe95a','2a22f34b011a409a9c99da5a8e74ca94','983280b87d36412caa72550a868303a4'):
        paths.append(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident/'result.json')
    create(OUT/'component-result-A.json',dict(status='PASS_SCOPED_STARTUP_SHARED_CALLER_AUDIT',scope=scope,limitations=limits,metrics=dict(known=124,done=39,outstandingStart=83,outstandingEnd=85,new=2,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths)]))
    p=OUT/'component-result-A.json';meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save761 startup/shared caller audit',manifest=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=scope,stages=dict(native='7numericexports andretainedsharedcaller;fullsemanticsnotcomplete',oracle='Independentbranchcombination expectations with explicit syntheticcallees',managed='No runtimechange',unity='Reusedunchanged759Bscope only',production='Shippingload/writes/adoptionguarded',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),category='Save761 startup/shared caller investigation',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    line='Codex761 (2026-10-27): '+scope+' '+limits+' See Doc/SaveLoadStartup761.md/fullSaveLoadChecklist. Next:effective settings-source/callerordering andcanonicalshared/read-textownerjoin;continuedresource/audio/input/callback/AE/outcomeaudit. No routinefinalstop.'
    for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Startup/shared caller audit761](../SaveLoadStartup761.md): ')]:
        p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex761 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
    print('SEALED761;checklist73/graph3,85outstanding,goalactive;runtime759Bunchanged.')
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
