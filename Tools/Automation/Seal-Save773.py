"""Conserve stable requirements and all graph unknowns at the 773 boundary."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save773';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'before-SaveLoadChecklist.json');assert d['document_version']==88 and before['document_version']==87
assert len(d['requirements'])==len(before['requirements'])==131 and sum(r['state']=='done' for r in d['requirements'])==40
for a,b in zip(before['requirements'],d['requirements']):
    assert all(a[k]==b[k] for k in ('id','state','target_level','introduced_session','revealed_by','requirement','group'))
    assert set(a['blocking_dependencies'])<=set(b['blocking_dependencies'])
review=read(OUT/'component-review-A.json');assert review['checks']==1968
for pin in review['tests']:assert sha(ROOT/pin['path'])==pin['sha256']
for pin in read(OUT/'HeadlessB/intent.json')['sources']+read(OUT/'HeadlessB/intent.json')['fixtures']:assert sha(ROOT/pin['path'])==pin['sha256']
native=read(ROOT/'Tools/Artifacts/Save772/native-review-A.json');assert native['instructions']==63 and native['safetyChecks']==20 and native['ownedProcessesRetired']==4
for pin in native['functions']:assert sha(ROOT/pin['path'])==pin['sha256']
p=ROOT/'Doc/SaveLoadRestorationGraph.json';prior=read(p);assert prior['document_version']==13;previous=sha(p);create(OUT/'persistent-graph-v13.json',prior)
g=read(ROOT/'Tools/Artifacts/Save772/restoration-graph-V.json');assert g['indexStats']['acceptedJobs']==65
g.setdefault('managedRequirementDependencies',[]).append(dict(requirement='R08',dependsOn=['R15'],discoveredSession='20261028-773',scope='NativeData completion needs same recorded raw uptime owner;component helpers/header staging do not install privatecandidate clock or sourceentry.'))
g.setdefault('managedOwnerBindings',[]).append(dict(requirements=['R08','R15'],nativeReceiver='VM+4D7C',nativeFields=['408','40C','410'],canonicalOwner='Sys4Vm alongside existing _currentDataIntegers/_currentDataStrings',source=dict(path='Ported Game/Assets/Scripts/Sys4Vm.NativeDataClock773.cs',sha256=sha(ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeDataClock773.cs')),state='partial-component-binding-not-native-lifecycle-or-sourceentry-acceptance'))
g.update(document_version=14,session='20261028-773',requirements_document_version=88,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'),artifact='Tools/Artifacts/Save773/ReviewA/SaveLoadRestorationGraph.json')
g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
nodes={n['address']:n for n in g['nodes']};check(len(nodes)==len(g['nodes']),'unique nodes')
check({r['address'] for r in prior['roots']}<={r['address'] for r in g['roots']},'retain roots')
check({x['path'] for x in prior['sourceJobs']}<={x['path'] for x in g['sourceJobs']},'retain accepted jobs')
for e in g['edges']:
    check(e['function'] in nodes,'edge source')
    if e['kind'] in ('direct-call','tail-call'):check(e['target'] in nodes,'direct target inventory')
for n in g['nodes']:
    check(n['semanticState'] in ('requires-contract-review','unassessed'),'no semantic promotion')
    if 'source' in n:check(sha(ROOT/n['source']['path'])==n['source']['sha256'],'stable listing')
for pin in g['sourceJobs']:
    q=ROOT/pin['path'];check(sha(q)==pin['sha256'],'accepted job pin');job=read(q);check(job['status']=='PASS' and job['process']['active_processes_after']==0,'job complete/no live owned process')
check('source' in nodes['0044c8b0'],'newly pinned callback body retained without semantic promotion')
check(len(g['unresolvedExternalCallCandidates'])==4,'raw COM candidates retained')
create(OUT/'graph-verification-A.json',dict(status='PASS_SCOPED_GRAPH_CONSERVATION',checks=checks,stats=g['indexStats'],scope='Retainedpins/roots/requirements/callbacks/unknowns only;not semantic/import/virtual/alias/error/async/runtime completeness.'))
p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8');dest=OUT/'ReviewA';dest.mkdir()
for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeDataOwner773.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:f.write(json.dumps(dict(document_version=14,path='Tools/Artifacts/Save773/ReviewA/SaveLoadRestorationGraph.json',sha256=sha(dest/'SaveLoadRestorationGraph.json'),checklist_version=88,previousDocumentSha256=previous,scope='772fournewexports63instructions;773partialmanagedDataowner/R08->R15edge;65jobs292listings58roots435entries228pinned2285edges752frontiers/notcomplete.'))+'\n')
scope='773partialcanonicalDataowner:nullable408/40C/410statealongsidesharedmaps,allnumberedcandidateconstructorheader118stagingonly,explicitrawjournalinit/completion/save-numerichelpers/exactclockbinding/storeorder/terminalfault/threadlease/replay/refusal. FreshB1968checks(572Data54cases+1396affected),A545retained.772fourfixedexports63instructions/20safetychecks/all4ownedprocessesretired.131known40scopedDONE91outstanding15blocked;91start+0new-0closed=91.'
limits='No sourceentryactivation/nativeconstructor/versionwordlifecycle/privatecandidateclockinstallation/fullsnapshotpersistence/rawresume/authentication/atomicretirement/nativecallerclosure/Unity/resumedgameplay/adoption/writing/2s/33msacceptance. Graph14native752frontiers/notexhaustive;65jobs292listings58roots435entries228pinned2285edges. ExplicitR08->R15edgeandmanagedownerbindingretained. Threefailedlookupsandprimaryexact-clockreviewgapretained;no component/build failure. FreshobservedLunaLow/freshcontext/readonlysource/review/counters,primarycorrectedhistorical749unknownswith765proof;no backend/costclaim. Internal768A/user709Cunchanged;no frames. GoalACTIVE,fullgraphnotaudited;priorX11integrationclosuredoesnotcompletegoal.'
paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.jsonl','.py','.md','.cs','.csproj','.log')]+list((ROOT/'Tools/Automation').glob('*773*.py'))+list((ROOT/'Tools/Automation').glob('*772*.py'))+[ROOT/'Tools/Artifacts/Save772/native-review-A.json',ROOT/'Tools/Artifacts/Save772/restoration-graph-V.json']
manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_CANONICAL_DATA_OWNER773',scope=scope,limitations=limits,metrics=dict(known=131,done=40,outstandingStart=91,outstandingEnd=91,new=0,closed=0,blocked=15),graphChecks=checks,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths)]))
p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Save773 canonical Data owner and fixed772 dependencies',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='772fixed4exports63instructions20safetychecks;765unchangedDataarithmetic/receiverproofreused',oracle='765normalnumericDataclockproofplusindependentheader/uncheckedarithmetic/order/unknownnessfixtures',managed='1968freshfrozenBchecks;VMheaderstagingandoptinhelpers/exactclockbindingonly',unity='No newUnity/frame;verified768Aretainedwithpriorlimits',production='Defaultbootstrap/developmentclockselection/shippingload/write/adoptionunchanged',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save773 canonical Data owner',scope=scope+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
line='Codex773 (2026-10-28): '+scope+' '+limits+' See Doc/NativeDataOwner773.md/fullSaveLoadChecklist. Next:successfulB7audio/clockpreservationandprivatecandidateclockinstallationaudit,thenbindData completiononlyatprovedsourceentry.Noroutinefinalstop.'
for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Canonical Data owner773](../NativeDataOwner773.md): ')]:
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex773 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='SEALED773',checklist=88,graph=14,checks=1968,graphChecks=checks,outstanding=91,new=0,closed=0,goal='ACTIVE')))
