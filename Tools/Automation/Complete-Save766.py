"""Seal bounded Data/error/platform audit; preserve incomplete graph and every gate."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766';read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
reviews=[read(OUT/('native-review-'+s+'.json')) for s in ('A','B','C','D')];assert sum(r['instructions'] for r in reviews)==1036 and sum(r['safetyChecks'] for r in reviews)==80 and sum(r['ownedProcessesRetired'] for r in reviews)==16
for r in reviews:
    for f in r['functions']:assert sha(ROOT/f['path'])==f['sha256']
clock=read(OUT/'ClockB/execution-report-repair.json');assert clock['checks']==74 and clock['cases']==12 and clock['sourcePinsUnchanged']
for pin in read(OUT/'ClockB/intent.json')['sources']:assert sha(ROOT/pin['path'])==pin['sha256']
assert sha(OUT/'ClockB/Build/NativeClockEpoch766.dll')==clock['probeAssemblySha256']
reporter=read(OUT/'ReporterB/result.json');assert reporter['status']=='PASS_SCOPED_REPORTER_CHAIN' and reporter['checks']==202 and reporter['cases']==18
for pin in reporter['sources']:assert sha(ROOT/pin['path'])==pin['sha256']
d=read(ROOT/'Doc/SaveLoadChecklist.json');before=read(OUT/'before-SaveLoadChecklist.json');assert d['document_version']==80 and before['document_version']==78
identity=lambda rows:[(r['id'],r['state'],r['target_level'],r['introduced_session'],r['revealed_by']) for r in rows]
assert identity(d['requirements'][:-2])==identity(before['requirements']) and [r['id'] for r in d['requirements'][-2:]]==['R15','R16']
assert len(d['requirements'])==128 and sum(r['state']=='done' for r in d['requirements'])==39
p=ROOT/'Doc/SaveLoadRestorationGraph.json';assert read(p)['document_version']==7;previous=sha(p);create(OUT/'persistent-graph-v7.json',read(p));g=read(OUT/'restoration-graph-Q.json');assert g['indexStats']['acceptedJobs']==60
g.update(document_version=8,requirements_document_version=80,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'));g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']];g['artifact']='Tools/Artifacts/Save766/ReviewA/SaveLoadRestorationGraph.json';p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8')
dest=OUT/'ReviewA';dest.mkdir()
for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeLoadData766.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:f.write(json.dumps(dict(document_version=8,path='Tools/Artifacts/Save766/ReviewA/SaveLoadRestorationGraph.json',sha256=sha(dest/'SaveLoadRestorationGraph.json'),checklist_version=80,previousDocumentSha256=previous,scope='Observedlowerbound:19newexports/onesingle-slotDatabinding/3reporterroots;20supplementalolderwindowsnotfullfunctionpromotion. No semantic/fullgraphclosure.'))+'\n')
scope='766Data/map/error/dynamicgraphics audit:19exports1036numericinstructions/80safetychecks/all16ownedprocessesretired;276checks(74frozen764managedclock/12cases,202numericreporter/18cases). Existingrawtickserialization/replayprovedwithinscope;Dataoperation/nativeprovenance/lifecyclemissing. Reporterdefaultinvalidhandle/flag0andcallback/lognormalchainnarrowed;fullR14unclosed. NEW R15rawData-clockprovider/R16dynamicd3d9DebugSetMutemodule/config/callbackownership.128known/39scopedDONE/89outstanding/15blocked;87start+2new-0closed=89.'
limits='Graph8:56roots/404entries/207pinned/2153edges/707frontiers;notexhaustive. Wideracceptedmetadata/windowinventorymatches20missingtargets,keptscoped/unpromoted. Fiveretainedfixture/inventoryharnessfailurescorrected;no newruntimeC#change/Unity/frame/nativeOS/DLLcallback/registry/adoption/writer/resumedgameplay/2s/33msacceptance. Runtime764A/user709Cunchanged,shippingload/write/adoptiondisabled. GoalACTIVE;fullinvestigationsnotcomplete,no outstandingrequirementclosed.'
paths=[p for p in OUT.rglob('*') if p.is_file() and p.suffix in ('.json','.jsonl','.py','.md','.cs','.csproj','.log') and not any(x in p.parts for x in ('Obj','Packages','CliHome'))]+list((ROOT/'Tools/Automation').glob('*766*.py'))+list((ROOT/'Tools/Probes/NativeClockEpoch766').glob('*'))
for job in g['sourceJobs'][-4:]:paths.append(ROOT/job['path'])
manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SCOPED_DATA_ERROR_PLATFORM_AUDIT',scope=scope,limitations=limits,metrics=dict(known=128,done=39,outstandingStart=87,outstandingEnd=89,new=2,closed=0,blocked=15,currentGoalStart=88,currentGoalNew=1,currentGoalClosed=0),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in dict.fromkeys(paths) if p.is_file()]))
p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Save766 Data/error/platform ownership audit',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Fourfixedreviewedoperations19exports1036instructions',oracle='Pinnednormalnumericchain/field/ABIexpectations;raw-virtualepochcounterexample',managed='Frozen764journalreflectionprobeonly,no runtimechanges',unity='No newUnity;764Aretainedwithpreviousscope',production='Shippingload/write/adoptionguarded',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save766 Data/error/platform audit',scope=scope+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
line='Codex766 (2026-10-27): '+scope+' '+limits+' See Doc/NativeLoadData766.md/fullSaveLoadChecklist. Next:reuseexistingnativewindowsandbatchremainingData/clock/source/error/platformfrontiers,thenimplementverifiedowner/providerbatchandadvanceguardedloadonlywithitsprerequisites. Workcontinues;no routinefinalstop.'
for rel,label in [('Doc/Plan.md',''),('Doc/Game Systems/ResearchIndex.md','[Data/error/platform ownership766](../NativeLoadData766.md): ')]:
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex766 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+label+line+'\n'+rest,encoding='utf-8')
print('SEALED766/checklist80/graph8:89outstanding,2new/0closed;goalACTIVE,workcontinues.')
