"""Version persistent investigation evidence without closing broader requirements."""
from pathlib import Path
import hashlib,json,sys,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save760'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def prepare():
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==69
    assert d['requirements']==read(OUT/'checklist-before.json')['requirements']
    d.update(document_version=70,session='20261027-760')
    for r in d['requirements']:
        if r['id'] in ('M09','M12','M13','F06','R02','U01','U02','U03'):
            r['stages']['component']+=';760shared/read-text/INI root audit:15native functions1202instructions/40safetychecks/all8processesretired;2538graphchecks+2908handlerchecks. Reader-local integer reset/string update/read-text insertion-before-read and existing canonical owner gaps retained. Notcomplete restoration/semantic closure.'
            r['evidence'].append('Doc/SaveLoadDomains760.md')
    d['session_status']='AutonomousgoalACTIVE;760investigationbatch,notfinalstop.122known/39scopedDONE/83outstanding/15blocked;83start+0new-0closed=83end. Continuousgoal83start+W10new1-M07closed1=83. AllIDs/states/targets/discoveryparentsretained. Graphcompletenessnotestablished;shared/read-text/INI/caller/resource/audio/input/callback/AE/outcome/adoption/gameplay/writes/2s/33msgatesremain. Internal759B/user709Cunchanged.'
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared checklist70; all122states/targets unchanged,83outstanding;goalactive.')
def seal():
    d=read(ROOT/'Doc/SaveLoadChecklist.json');old=read(OUT/'checklist-before.json');assert d['document_version']==70
    assert [(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in d['requirements']]==[(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in old['requirements']]
    for name in ('ValidationA','ValidationB'):assert read(OUT/name/'result.json')['status'].startswith('PASS')
    intent=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad759B/intent.json')
    for e in intent['sources']+intent['protected']:assert sha(ROOT/e['path'])==e['sha256']
    prior=ROOT/'Tools/Artifacts/Save759/component-result-A.json';prior_identity=sha(prior)
    create(OUT/'runtime-continuity-A.json',dict(status='PASS_UNCHANGED_759B_SOURCE_INPUT_PINS',sources=len(intent['sources']),protected=len(intent['protected']),
        priorManifest=dict(path=prior.relative_to(ROOT).as_posix(),sha256=prior_identity),scope='Runtime/editor source and previously named protected inputs unchanged from verified759B. Prior Unity run reused in its exact scope;no new runtime/player/frame test.'))
    # Preserve the previous mutable document before publishing its next version.
    q=ROOT/'Doc/SaveLoadRestorationGraph.json';shutil.copyfile(q,OUT/'persistent-graph-v1.json')
    g=read(OUT/'restoration-graph-F.json');g.update(document_version=2,requirements_document_version=70,
        requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'),artifact=dict(path='Tools/Artifacts/Save760/restoration-graph-F.json',sha256=sha(OUT/'restoration-graph-F.json')))
    g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
    q.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8')
    with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:json.dump(dict(document_version=2,path=g['artifact']['path'],sha256=g['artifact']['sha256'],checklist_version=70,previousDocumentSha256=sha(OUT/'persistent-graph-v1.json'),scope='Observedlowerbound;all122requirementstates retained;no graph/semantic closure'),f);f.write('\n')
    dest=OUT/'ReviewA';dest.mkdir()
    for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','SaveLoadRestorationGraph.history.jsonl','SaveLoadDomains760.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save760')};assert len(failures)==3;create(dest/'failures760.json',failures)
    scope='760batchedshared/read-text/INI/startup/CRTownerinvestigation:15freshnativefunctions1202instructions,40safetychecks,all8ownedprocessesretired;2538graphchecks/10CFGcases+2908checks/40numerichandlercases/163handlerinstructions. GraphF36roots302entries141pinned1227edges452frontiers/161missingexports,notexhaustive. Readermap reset/update/read-text insertion/failureordering andcanonicalowner gaps retained.'
    limits='122known/39scopedDONE/83outstanding/15blocked;83+0new-0closed=83. ContinuousgoalW10new/M07closed;goalactive,allinvestigations/completenessnotdone. No C#runtimechange/newUnity/gameplay/frame acceptance;759Bsource/protectedpinsunchanged,user709Cunchanged. Genericlookup/settingsstartup/backupselection/caller/resource/audio/input/B7/fullcallback/AE/outcome/adoption/writes/2s/33msgatesremain. Threeworkflowfailures retained;GraphEnarrative1302correctedF1202,oldartifactsretained.'
    paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.py','.md','.jsonl')]
    paths+=list((ROOT/'Tools/Automation').glob('*760*.py'))
    for ident in ('fcc3427008c142e09c97fdf28e7bb5de','dc66d4d1089b402bade1d33623591330','d80b44c31d874ac383a9ccf8c9c21a1d','29eff9ad836441429773898ebf746df5'):
        paths.append(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident/'result.json')
    create(OUT/'component-result-A.json',dict(status='PASS_SCOPED_PERSISTENCE_DOMAIN_AUDIT',scope=scope,limitations=limits,
        metrics=dict(known=122,done=39,outstandingStart=83,outstandingEnd=83,new=0,closed=0,blocked=15),
        evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths)]))
    p=OUT/'component-result-A.json';meta=ROOT/'Doc/ProjectProgress.metadata.json';m=read(meta)
    m['boundaries'].append(dict(id='Save760 shared/read-text domain audit',manifest=p.relative_to(ROOT).as_posix(),sha256=sha(p),scope=scope,
        stages=dict(native='15fixednumericexports/staticreceiverandlifetime review;notfullsemantics',oracle='Independentgraphexpectations andsynthetic callee contracts only',managed='No runtime change',unity='Reused unchanged759B scope only',production='Shippingload/writes/adoptionrefused',acceptance=limits),blockers=limits))
    m['test_evidence'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),category='Save760 persistence domain investigation',scope=scope+' '+limits));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    line='Codex760 (2026-10-27): '+scope+' '+limits+' See Doc/SaveLoadDomains760.md/fullSaveLoadChecklist. Next:configuration/startup/genericsharedlookupbatch,thenprivatecanonicalshared/read-textjoin;continueautonomousgoal.'
    for rel,heading in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Shared/read-text domain audit760](../SaveLoadDomains760.md): ')]:
        p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex760 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+heading+line+'\n'+rest,encoding='utf-8')
    print('SEALED760; checklist70/graph2,goalactive83outstanding;759Bunchanged.')
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal')
