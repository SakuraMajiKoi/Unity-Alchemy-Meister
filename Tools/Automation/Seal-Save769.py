"""Seal the bounded audit; retain all requirements and the unaudited graph frontier."""
from pathlib import Path
import json,hashlib,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
reviews=[read(OUT/('native-review-'+x+'.json')) for x in ('A','B','C')]
assert sum(x['instructions'] for x in reviews)==760 and sum(x['safetyChecks'] for x in reviews)==60 and sum(x['ownedProcessesRetired'] for x in reviews)==12
for r in reviews:
    for pin in r['functions']:assert sha(ROOT/pin['path'])==pin['sha256']
for rel,checks in [('BranchesB/result.json',1135),('RegistrationA/result.json',236),('ManagedGuardA/execution.json',461)]:assert read(OUT/rel)['checks']==checks
for pin in read(OUT/'ManagedGuardA/intent.json')['sources']:assert sha(ROOT/pin['path'])==pin['sha256']
assert sha(OUT/'ManagedGuardA/Build/NativeStartupGuard769.dll')==read(OUT/'ManagedGuardA/execution.json')['probeAssemblySha256']
d=read(ROOT/'Doc/SaveLoadChecklist.json');old=read(OUT/'before-SaveLoadChecklist.json');assert d['document_version']==84 and old['document_version']==82
for a,b in zip(old['requirements'],d['requirements']):
    assert all(a[k]==b[k] for k in ('id','state','target_level','introduced_session','revealed_by','blocking_dependencies','requirement','group'))
assert len(d['requirements'])==130 and d['requirements'][-1]['id']=='R17' and sum(r['state']=='done' for r in d['requirements'])==40
p=ROOT/'Doc/SaveLoadRestorationGraph.json';prior=read(p);assert prior['document_version']==10;previous=sha(p);create(OUT/'persistent-graph-v10.json',prior)
g=read(OUT/'restoration-graph-T.json');assert g['indexStats']['acceptedJobs']==63
g.update(document_version=11,session='20261027-769',requirements_document_version=84,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'),artifact='Tools/Artifacts/Save769/ReviewA/SaveLoadRestorationGraph.json')
g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
nodes={n['address']:n for n in g['nodes']};check(len(nodes)==len(g['nodes']),'unique graph nodes')
check({r['address'] for r in prior['roots']}<={r['address'] for r in g['roots']},'all prior roots retained')
check({x['path'] for x in prior['sourceJobs']}<={x['path'] for x in g['sourceJobs']},'all prior source jobs retained')
for e in g['edges']:
    check(e['function'] in nodes,'edge source exists')
    if e['kind'] in ('direct-call','tail-call'):check(e['target'] in nodes,'direct target inventoried')
for n in g['nodes']:
    check(n['semanticState'] in ('requires-contract-review','unassessed'),'numeric collection never promotes semantic acceptance')
    if 'source' in n:check(sha(ROOT/n['source']['path'])==n['source']['sha256'],'selected listing pin stable')
for pin in g['sourceJobs']:
    q=ROOT/pin['path'];check(sha(q)==pin['sha256'],'accepted job identity');job=read(q)
    check(job['status']=='PASS' and job['process']['active_processes_after']==0,'completed accepted job/no live process')
for root in g['roots']:check(set(root['requirements'])<={r['id'] for r in d['requirements']},'root requirement exists')
create(OUT/'graph-verification-A.json',dict(status='PASS_SCOPED_GRAPH_CONSERVATION',checks=checks,stats=g['indexStats'],scope='Pins/indices/retained roots/source jobs/missingdirecttargets/requirementjoins;not semantic/root/alias/virtual/async/error/runtime completeness.730frontiersremainunclosed.'))
p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8');dest=OUT/'ReviewA';dest.mkdir()
for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeStartupDependencies769.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:f.write(json.dumps(dict(document_version=11,path='Tools/Artifacts/Save769/ReviewA/SaveLoadRestorationGraph.json',sha256=sha(dest/'SaveLoadRestorationGraph.json'),checklist_version=84,previousDocumentSha256=previous,scope='13fixedexports/VMretirementroot;63acceptedjobs283listings415entries219pinned2215edges730frontiers/lowerboundnotcomplete.'))+'\n')
scope='769startup/shared/error/platform audit:13fixedexports760instructions/60safetychecks/all12ownedprocessesretired;1832scopedchecks(1135numericstatus/config,236numericregistration,461actualfrozen768Bmanagedguard). KERNEL32.IsDebuggerPresentidentity/constructorrawlocal/711logicalcodecprojectionandexistingguard/preloaderreused;noextraRNGdraw/encoding. CRTvectornullcallbackcanappendwithzero-return,alignmentprecondition/HeapSize/retry/locking/VMretirementfrontiersretained. NEW R17ownership/caller/lifecyclegate.130known/40scopedDONE/90outstanding/15blocked;89start+1new-0closed=90.'
limits='Graph11:63acceptedjobs283listings415entries219pinned2215edges730frontiers/notexhaustive. Nativecaller/mutablealiases/virtual/import/error/CRT/heap/refcount/exit/resource/audio/input/clock/sharedfallback/backuptransaction/fullcallback/AE/outcome/adoption/writer/gameplay/2s/33msgatesremain. Runtime768A/user709Cunchanged;no newrenderedframes;shippingload/write/adoptiondisabled. FreshobservedLunaMedium/focusedfollowup/countersretained;primaryreviewedresults,nobackend/costclaim. GoalACTIVE;X11priorclosuredoesnotestablishfullgraphaudit.'
paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.jsonl','.py','.md','.cs','.csproj','.log') and not any(x in p.parts for x in ('Obj','Packages','CliHome'))]+list((ROOT/'Tools/Automation').glob('*769*.py'))+list((ROOT/'Tools/Probes/NativeStartupGuard769').glob('*'))
manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_STARTUP_SHARED_PLATFORM_AUDIT',scope=scope,limitations=limits,metrics=dict(known=130,done=40,outstandingStart=89,outstandingEnd=90,new=1,closed=0,blocked=15,currentGoalStart=88,currentGoalNew=3,currentGoalClosed=1),graphChecks=checks,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths) if p.is_file()]))
p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Save769 startup shared platform dependency audit',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Threefixedreviewedoperations13exports760instructions/60safetychecks',oracle='PinnednumericinstructionswithsyntheticAPI/allocatorcontracts;independentbit-stringguardexpectation',managed='Actualfrozen768Bguard461checks115cases;runtimeunchanged',unity='NonewUnity/frame;768Aretainedwithinpreviousscope',production='Shippingload/write/adoptionguarded;user709Cunchanged',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save769 startup/shared/platform audit',scope=scope+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
line='Codex769 (2026-10-27): '+scope+' '+limits+' See Doc/NativeStartupDependencies769.md/fullSaveLoadChecklist. Next:implementprovenrawData-clockrecordingcapabilityandcontinueboundedretirement/consumer/ownerinvestigation.Noroutinefinalstop.'
for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Startup/shared/platform dependency769](../NativeStartupDependencies769.md): ')]:
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex769 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='SEALED769',checklist=84,graph=11,graphChecks=checks,outstanding=90,new=1,closed=0,goal='ACTIVE')))
