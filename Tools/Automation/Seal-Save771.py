"""Seal bounded retirement/allocator/lock investigation, retaining R18 and all gates."""
from pathlib import Path
import json,hashlib,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'before-SaveLoadChecklist.json');assert d['document_version']==87 and before['document_version']==85
for a,b in zip(before['requirements'],d['requirements']):
    assert all(a[k]==b[k] for k in ('id','state','target_level','introduced_session','revealed_by','blocking_dependencies','requirement','group'))
assert len(d['requirements'])==131 and d['requirements'][-1]['id']=='R18' and sum(r['state']=='done' for r in d['requirements'])==40
review=read(OUT/'component-review-A.json');assert review['checks']==1288
for pin in review['tests']:
    p=ROOT/pin['path'];assert sha(p)==pin['sha256']
    for source in read(p)['sources']:assert sha(ROOT/source['path'])==source['sha256']
native=read(OUT/'native-review-A.json');assert native['instructions']==415 and native['safetyChecks']==20 and native['ownedProcessesRetired']==4
for f in native['functions']:assert sha(ROOT/f['path'])==f['sha256']
p=ROOT/'Doc/SaveLoadRestorationGraph.json';prior=read(p);assert prior['document_version']==12;previous=sha(p);create(OUT/'persistent-graph-v12.json',prior)
g=read(OUT/'restoration-graph-V.json');assert g['indexStats']['acceptedJobs']==64
g.update(document_version=13,session='20261027-771',requirements_document_version=87,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'),artifact='Tools/Artifacts/Save771/ReviewA/SaveLoadRestorationGraph.json')
g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
nodes={n['address']:n for n in g['nodes']};check(len(nodes)==len(g['nodes']),'unique graph nodes')
check({r['address'] for r in prior['roots']}<={r['address'] for r in g['roots']},'all prior roots retained')
check({x['path'] for x in prior['sourceJobs']}<={x['path'] for x in g['sourceJobs']},'all prior accepted jobs retained')
for e in g['edges']:
    check(e['function'] in nodes,'edge source exists')
    if e['kind'] in ('direct-call','tail-call'):check(e['target'] in nodes,'direct target inventoried')
for n in g['nodes']:
    check(n['semanticState'] in ('requires-contract-review','unassessed'),'no numeric-to-semantic promotion')
    if 'source' in n:check(sha(ROOT/n['source']['path'])==n['source']['sha256'],'selected listing pin stable')
for pin in g['sourceJobs']:
    q=ROOT/pin['path'];check(sha(q)==pin['sha256'],'accepted job identity');job=read(q);check(job['status']=='PASS' and job['process']['active_processes_after']==0,'completed job/no live process')
for root in g['roots']:check(set(root['requirements'])<={r['id'] for r in d['requirements']},'root requirement joins')
check(nodes['0044c8b0']['state']=='missing-native-export','array callback retained unknown,not silently discharged')
check(len(g['unresolvedExternalCallCandidates'])==4,'unvalidated COM call candidates retained separately from function proof')
create(OUT/'graph-verification-A.json',dict(status='PASS_SCOPED_GRAPH_CONSERVATION',checks=checks,stats=g['indexStats'],scope='Pins/indices/retainedroots/sourcejobs/requirementjoins/callbackandrawcandidateconservationonly;not root/semantic/alias/virtual/import/error/async/runtime completeness.'))
p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8');dest=OUT/'ReviewA';dest.mkdir()
for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeRetirementDependencies771.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:f.write(json.dumps(dict(document_version=13,path='Tools/Artifacts/Save771/ReviewA/SaveLoadRestorationGraph.json',sha256=sha(dest/'SaveLoadRestorationGraph.json'),checklist_version=87,previousDocumentSha256=previous,scope='5newexports415instructions/explicitarraycallbackroot/R18COMrawcandidates;64acceptedjobs288listings435entries224pinned2282edges755frontiers/lowerboundnotcomplete.'))+'\n')
scope='771VMretirement/CRTregistrationaudit:5fixedexports415instructions/20safetychecks/all4ownedprocessesretired;1288scopednumericchecks(950retirement4cases/232allocator22cases+wrapprefix/106lock8cases+2prefixes). Module593B4FreeLibrary/COMteardown/membervirtualarrays/actualEHnormalframes/lockcold-warmfailure-recheck/allocatorinner-outerretry/order/writesnarrowedwithsyntheticcalleecontracts. Reviewwrap-terminationclaimfalsified/retained;conditionalwrapcounterexamplenotnativeOOMrun. NEW R18COMthread/apartment/count/teardown/message-reentrancyownership;44C8B0callbackrootand4rawCOMcandidatesexplicit.131known/40scopedDONE/91outstanding/15blocked;batch90start+1new-0closed=91.'
limits='Graph13:64acceptedjobs288listings58roots435entries224pinned2282edges755frontiers;notexhaustive. APIidentity67imports276sitesnotcontractclosure;coverage85/12snapshotretained,untaggedmanaged/UIrowsnotautomaticmissingnativeentries. NativeCOM/heap/CRTbootstrap/lock10/finally/error/alias/virtual/source/audio/input/clock/resource/callback/AE/outcome/adoption/writer/gameplay/2s/33msgatesremain. Runtime770Bsource/internalplayer768A/user709Cunchanged;nonewUnity/frame/OSAPI/COM/originalexecution. FreshobservedLunaLowlockreviewandpriorLunaMediumallocatorreview/countersretained,primarycorrectedwrapclaim;nobackend/costclaim. Current2026-10-28continuationstarts91andends91outstanding/0newrows/0closed;R18discoverybelongstoretained771batch. GoalACTIVE;priorX11closuredoesnotcompletefullgraphaudit.'
paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.jsonl','.py','.md','.cs','.csproj','.log')]+list((ROOT/'Tools/Automation').glob('*771*.py'))
manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_RETIREMENT_ALLOCATOR_LOCK_AUDIT',scope=scope,limitations=limits,metrics=dict(known=131,done=40,outstandingStart=90,outstandingEnd=91,new=1,closed=0,blocked=15,currentContinuation=dict(date='2026-10-28',outstandingStart=91,outstandingEnd=91,new=0,closed=0),priorGoalScopedClosure='X11integrationonly'),graphChecks=checks,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths) if p.is_file()]))
p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Save771 VM retirement allocator lock dependency audit',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Onefixed5function415instructionbatch/20safetychecks;exactknowncallback/datapointerandCOMAPIidentity',oracle='Pinnednumericcallerbranches/independentwrapcounterexample/explicitopaqueAPIandcalleecontracts',managed='NonewruntimeC#change;1288numericcallerchecks,not CLR/nativeOS/threadacceptance',unity='NonewUnity/frame;verified768Aretainedwithinpreviousscope',production='Defaultbootstrap/shippingload/write/adoptionunchanged/refused',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save771 retirement allocator lock dependency audit',scope=scope+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
line='Codex771 (2026-10-28): '+scope+' '+limits+' See Doc/NativeRetirementDependencies771.md/fullSaveLoadChecklist. Next:batch44C8B0/remainingregistrationhelpersafteraccepted/windowreuseadmission;separatenormalB7/Datarequirementsfromcold/errorclosureandcontinuethecanonicalrawDataownerjoin.Noroutinefinalstop.'
for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[VM retirement and registration771](../NativeRetirementDependencies771.md): ')]:
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex771 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='SEALED771',checklist=87,graph=13,checks=1288,graphChecks=checks,outstanding=91,batchNew=1,batchClosed=0,currentContinuationNew=0,currentContinuationClosed=0,goal='ACTIVE')))
