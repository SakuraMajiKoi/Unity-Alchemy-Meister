"""Publish scoped913 functional closures and retain the next genuine failure."""
from pathlib import Path
import collections,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save913'
read=lambda p:json.loads((ROOT/p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest()
def create(p,d):
    with (ROOT/p).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
build=read('Tools/Artifacts/Frontend576/CodexLoad913A/execution.json');assert build['status']=='PASS' and not build['violations']
u61='Tools/Artifacts/Frontend576/CodexLoad913Story61PlayerA/execution.json';u66='Tools/Artifacts/Frontend576/CodexLoad913Story66PlayerA/execution.json'
for p in (u61,u66):
    x=read(p);assert x['status'].startswith('PASS_ACTUAL_GUARDED') and x['ownedProcessRetired'] and not x['changedPins']
assert read('Tools/Artifacts/Save913/UnityBudgetA/execution.json')['activeHardBudgetPassed']
matrix=read('Tools/Artifacts/Save910/VerifiedA/families/families907.json');assert sum(x['status']=='PASS' for x in matrix['results'])==9
trace=read('Tools/Artifacts/Save912/VerifiedA/failedFamily/image-trace911.json')
assert any(x['Opcode']==0x249 and x['resource']==16977 and x['prepared'] for x in trace)
assert all(x['prepared'] for x in trace)
retired=read('Tools/Artifacts/Save913/VerifiedA/failedFamily/failure-retirement911.json');assert retired['Complete'] and retired['Retired729'] and retired['NativeRestoreFaulted817'] and retired['failedDay']==1
for stage in ('request','caller','text','guard','userPolicy'):assert read('Tools/Artifacts/Save912/VerifiedA/'+stage+'-completed.json')['exit']==0
d=read('Doc/SaveLoadChecklist.json');assert d['document_version']==161
rows={r['id']:r for r in d['requirements']}
proof=['Tools/Artifacts/Save910/VerifiedA/families/families907.json','Tools/Artifacts/Save910/VerifiedA/families/case9/first907.json','Tools/Artifacts/Save911/VerifiedA/failedFamily/image-trace911.json','Tools/Artifacts/Save912/VerifiedA/failedFamily/image-trace911.json','Tools/Artifacts/Save912/VerifiedA/failedFamily/failure-retirement911.json','Tools/Artifacts/Save913/VerifiedA/failure.json','Tools/Artifacts/Save913/VerifiedA/failedFamily/failure-retirement911.json','Tools/Artifacts/Frontend576/CodexLoad913A/execution.json',u61,u66,'Tools/Artifacts/Save911/BudgetB/execution.json','Tools/Artifacts/Save913/BudgetA/execution.json','Tools/Artifacts/Save913/UnityBudgetA/execution.json','Tools/Artifacts/Save913/production-delta-vs903-A.json']
r=rows['X46'];r['state']='done';r['completed_session']=d['session']
r['stages']['component']+=';912focused510checks PASS:request23/caller408/text52/guard13/userpolicy14.913onlyadds numericexceptiondetail;those unchanged successful-path checks reused by reviewed source delta.'
r['stages']['integration']+=';ExactoncebuiltUnity6000.5.8f1/CodexLoad913A:actualguardedTitlepage6row1/SAVE61,pinnedSC2810source/hash and callbackHalfLengthCount>0,independent firstoutcome before replacement,oldcallerunchanged/rejection/duplicate/retirement/windowrebind,normalGameSession/Unity input oneack0to1/nextdialogue/generatedblackpre-readback/allnewownersretired PASS. SamebinarySAVE66dialogue-to-choice regression PASS. Normalguarded active maxima15.146/15.267ms;allslowsetup/privatecostsFB292–297 retained. Closure is selectedfunctional integration,not native/corpus/user/actualscene/persistence/writers/2s/C3 acceptance.'
r['stages']['gameplay']+=';No new manual-userprofile offered;current901VisualNovel66physicalconfirmation remains scoped. Agents never launched unguarded userpresentation.'
r['evidence']+=proof
x47=dict(id='X47',group='graphics',state='done',target_level='integration',completed_session=d['session'],introduced_session=d['session'],revealed_by=['X45','X46'],blocking_dependencies=[],selected_route_priority='P0',
 requirement='Preserve the immutable guarded restored-story origin through authored divided-image loads0x249 as well as ordinary1F9:prepare only image headers/generatedblack variants before resolution,retain actual key/mode/tile-edge ownership and safe retirement. Verify the reached genuine commands independently of later continuation failures.',
 stages=dict(implementation='912handles both1F9and249 before ordinary command execution. Opaque loader stores actual(key,divided)variant;tile edge comes from the same canonical imagepreparer Division property. Black source cache keys width/height/edge;one physical-black registration per dimensions. Defaultordinary false variant unchanged;no pixeldecode/voice/capture bypass.',
  component='911numericimage trace proves guard missed SETMAPTEX249@1728/resource16977/key0;allphysical owners stillretired. Pinnedsource window and existing sharedloader mode contract reused,no guessed IDs/tileconstants or nativecollection.',
  integration='912/913genuineSAVE00 normalGameSession continuation executes prepared dividedvariants16977/16978/16991/16981/17003/16984/16983/17007/17008/17009 and DRAWCHP14172 through sameowned loader/registry;tracepreparedtrue,then reaches distinctSYSTEM4callfailure. CompleteSession/Sound/Timingretirement is explicit afterfailure. ActualUnity91361and66 prove guardedpublication/defaultordinary path and fullretirement;this closes reachedguardvariant integration only,not SC0000continuation/nativepixel or performance.',
  gameplay='No new userprofile or protectedpresentation acceptance. FailedSC0000latercall is retained asX48;private44.4957/51.9811ms samples retained FB288/290,not normalactive acceptance.'),
 evidence=proof[2:]+['Tools/Artifacts/Save912/test-intent-A.json'],priority_scope='Concrete910/911genuineSC0000one-ack failure at missing16977 dividedimage. Reachedguardvariant dependency is independently fixed/verified even though a subsequent rootcall remains unaccepted.')
x48=dict(id='X48',group='VM execution restoration',state='unfinished',target_level='integration',introduced_session=d['session'],revealed_by=['X45','L03','V08','X47'],blocking_dependencies=[],selected_route_priority='P0',
 requirement='Diagnose and complete the genuineSC0000 restored-session continuation after its first acknowledgement and map-image setup,through SYSTEM4opcode3/globalG4F6 at byte5088. Establish actual called source/admission/caller ownership and authored day/mode outcome;keep immutable guard and registered/SC5300 refusal. Do not force savedday0 after the authored day1 transition.',
 stages=dict(implementation='No guessed dispatch/source/default/skip change. Existing guarded resolver accepts only alreadyprepared eligible closure;actual calltarget/failure subtype still must be established. Numericdriver exception now includes status/ordinal/pending/source/reason/opcode/PC.',
  component='Source-pinnedSYSTEM4byte0x13E0 calls G4F6;913trace statusTerminal/ordinal193to194/pendingFalse/reasonInvalidOperand/opcode3/byte5088/resume5088. Knownmode1/day1 retained and allownersretired. This is a call-resolution stop,not evidence of an inputordinal mismatch;target/subtype not yet proven.',
  integration='SC0000privatefirstoutcome passes,but its one-ack continuation still fails after image setup. Nineotherfamily ordinaryacks pass;allten broadcontinuation/actualTitleSC0000/user acceptance remain open. 912firstgenericfailure and913detailedsecondattempt retained;no thirdunchanged rerun without a fix or decisiveinspection.',
  gameplay='Unverified;no new source-family userprofile/admission offered. Existingfivephysicalmodeentries are distinct earlier scoped proofs.'),
 evidence=['Tools/Artifacts/Save913/test-intent-A.json']+proof[2:7]+['Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SYSTEM4.BIN'],priority_scope='Concrete912/913successful-path blocker in one selected SC0000family after realone-ack progression. Not a universal prerequisite for the separately verifiedSC2810/SC1150routes.')
d['requirements'] += [x47,x48]
r=rows['X45'];r['blocking_dependencies']+=['X47','X48']
r['stages']['integration']+=';910alltenfamily privatefirstoutcomes pass;9ordinary productionbridge/GameSessionacks settle(nextchoice/nextdialogue) andretire. SC0000failed249isfixed/scopedX47;thenrootG4F6call at5088fails/X48. Exact913actualTitle61callback/adoption/normalUnityoneack/nextdialogue/allretirement andsamebinary66choice PASS. X45stays unfinished because SC0000ordinarycontinuation is not complete.'
r['evidence']+=proof
for ident in ('L03','V08'):
    rows[ident]['blocking_dependencies'].append('X48');rows[ident]['evidence']+=proof[5:10]
rows['L03']['stages']['integration']+=';913actualTitle61and66 selected guardedstory reconstruction/replacement/normalUnityoneack/retirement pass. BroaderSC0000rootcall/newsource/caller closure remainsX48;parent notclosed.'
rows['V08']['stages']['integration']+=';913genuineSC0000returns toSYSTEM4G4F6call afterday1 thenInvalidOperand;actualtarget/caller/source readiness unknown/X48. No generalstack/caller lifecycle closure inferred from otherfamilies.'
rows['E01']['evidence']+=proof
rows['E01']['stages']['integration']+=';913selectedactualTitle61/66 guardedfirstoutcome-before-replacement/normalUnityoneack/retirement PASS;9/10metadata-rankedfamily continuations pass,SC0000rootcall X48open. Fullcorpus gameplay/graph remains unaccepted.'
rows['E05']['evidence']+=proof[10:13]
rows['E05']['stages']['integration']+=';913normalguarded story61/66activejournals max15.146/15.267ms,0slow/0>=33,1430/277rows. Setup/privateallslow FB252–297,including private33.5357ms91366firstframe and private44.4957/51.9811msSC0000,retained separately. No closure of original899/903Mapfailures,actualscene raster,wholegame/2s/C3performance.'
d['document_version']+=1
total=len(d['requirements']);done=sum(x['state']=='done' for x in d['requirements']);outstanding=total-done;p0=sum(x['state']!='done' and x.get('selected_route_priority')=='P0' for x in d['requirements'])
assert (total,done,outstanding,p0)==(176,82,94,8)
status='ACTIVE913: originalSC2810SAVE61 actualguardedTitle/verifiedcandidate-before-replacement/normalUnityoneack/nextdialogue/allretirement PASS;samebinarySAVE66choice regression PASS. Nineof10privatefamilycontinuations pass;alltenfirstoutcomes pass. X46callback1A6andNEWX47dividedguard scopedintegrationclosed;NEWX48SC0000SYSTEM4G4F6call@5088/day1 stillfails.176known82scopedDONE94outstanding14blocked8P0;session90292start+4new-2closed=94. Fullgraph unknown;native/corpus/writers/restart/2s/C3open. Userlaunchers899story/four875 unchanged;allslowthroughFB297retained.'
d['session_status']=status;cp=d['critical_path'];cp['outstanding_p0']=p0
cp['first_concrete_failure']='SC0000genuineone-ack continuation reachesSYSTEM4opcode3/G4F6@5088 afterday1,thenInvalidOperand. Actualtarget/admission/caller-preparation subtype unknown/X48. Otherninefamily boundedacks pass;SC2810actualTitle/Unity61 is now verified. No wholegraph/native/corpus/writing/2s/C3 acceptance.'
cp['milestones']['L3']+=';913adds genuineSC2810two-reload actualTitle/normalUnity dialogue continuation on samecanonical graph,plusnineprivatefamilyacks. SC0000rootreturncall remains open;not all save variants.'
cp['milestones']['L4']+=';910tenrepresentative familyfirstoutcomes/9ordinaryacks;913actualTitle61and66 integration verified. No331-case reconstruction/boundedcontinuation acceptance;SC0000X48unfinished,registered2refusals unchanged.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
manifest='Tools/Artifacts/Save913/integration-result-A.json'
create(manifest,dict(status=status,metrics=dict(total=176,done=82,outstanding=94,blocked=14,P0=8,sessionStart=92,new=4,closed=2),closed=['X46','X47'],new=['X47','X48'],evidence=[dict(path=p,sha256=sha(p)) for p in proof],scope='Selected guarded functional integration,not native/actualscene/user/fullcorpus/persistence/writers/2s/C3 acceptance. Source/protectedpins unchanged;userlaunchers untouched.'))
groups=collections.defaultdict(lambda:collections.Counter())
for row in d['requirements']:
    groups[row['group']][row['state']]+=1;groups[row['group']]['new']+=row['introduced_session']==d['session']
table='\n'.join(f'| {g} | {v["done"]} | {v["unfinished"]} | {v["blocked"]} | {v["new"]} |' for g,v in groups.items())
doc='''# Original story save restoration — integration913

OriginalSC2810/SAVE61 now loads through actual guardedTitle,verifies its first outcome before replacing the old session,and advances one dialogue through normalGameSession/Unity input. The callback now executes its source-established1A6operation with known unchanged VM string values. Old-caller preservation,invalid-candidate rejection,duplicate rejection,window rebind,generatedblack publication before real scene readback,and complete old/newSession/Sound/Timing retirement all pass. The same once-builtUnity6000.5.8f1 binary passes originalSAVE66dialogue-to-choice regression. Current userlaunchers remain separate899story/four875profiles.

[DONE] X46 closes only that selectedcallback/actualTitle/Unity functional integration. Existingnative427DA0 plus the exactCALLBACK_LOADoperand window were reused;no native code collection was needed.52focusedbyte-state/knownness checks and the912focused510-checkadmission/caller/guard/policy chain pass. Nineof10metadata-ranked authenticated storyfamilies also pass private firstframe/independentreceipt/normalproductionbridge acknowledgement/settlednextwait/retirement. Alltenfirstoutcomes pass. These are representative witnesses,not53storyfiles or331gameplaystates.

[NEW][DONE] X47 records the divided-image dependency exposed by SC0000.911identified SETMAPTEX249@1728/resource16977,which the ordinary1F9-only guard missed.912now prepares only headers/generatedblack(key,divided)variants before resolution,using the samecanonical tile edge;blackcache distinguishes dimensions/edge and registers physicalblack once per dimensions. Genuinecommands now load tenmapvariants andDRAWCHP14172 and retire allowners. ActualUnity61/66 also preserves the normalordinaryguard path. This scopedguard integration does not complete SC0000continuation or nativepixel/performance acceptance.

[NEW] X48 retains the next actualSC0000failure. After its first acknowledgement,image setup and authored day1 transition,it reachesSYSTEM4opcode3/G4F6 atbyte5088 and returnsInvalidOperand.913's seconddiagnostic attempt shows statusTerminal,ordinal193→194,pendingFalse,resume5088. The calltarget/admission/caller subtype is not yet established;it is not an inputordinal mismatch. AllownedSession/Sound/Timing are explicitly retired. X45,L03 andV08 remain open;the savedday must not be forced backto0 and no source/guard may be bypassed.

The resolved Luna review is gpt-6-luna/low/freshcontext,with requested/observed routing and reported cumulative/last-turn input/cache counters retained. The review's guard-versus-string-state caution was checked independently;its adjacentfull-bytehelper citation was corrected during primaryreview. No cost saving or physicalbackend identity is claimed. CurrentMCPidentity remained the pinned read-only20functioncatalog,not a live debugger or complete graph.

Every retained measuredslow completepass is ledgered throughFB297. NewnormalguardedUnity61/66activejournals have1430/277rows,max15.146/15.267ms,0above16.67ms and0atleast33ms. Private/setupcosts remain distinct,including91366firstpublication33.5357ms andSC0000private44.4957/51.9811ms. Title/load intervals still take tensofseconds. Original89939.917ms and90339.08msMapfailures remain open/unexplained. Opaque generatedblack performance is not actualscene raster/native timing/wholegame/2s/C3acceptance.

The [complete retained checklist](SaveLoadChecklist.md),[versionedJSON](SaveLoadChecklist.json) and[append-onlyhistory](SaveLoadChecklist.history.jsonl) retain176known,82scopedDONE,94outstanding,14blocked and8selected-routeP0. Session902started92outstanding,discovered4(X45–X48),and closed2scopedrequirements(X46/X47):92+4−2=94. I/C/G/Aremain separate;no row was removed or merged.

| Entire retained system | Scoped DONE | Unfinished | BLOCKED | NEW this session |
|---|---:|---:|---:|---:|
'''+table+'''

Dependencies whose completeness is not established: U01–U06 remain unfinished. Native caller/context/bank/source/resource/constructor/service ownership,gameplay/graphics/audio/input/clock/lifetime coverage,adversarial/independent/native/wholecorpus acceptance are not audited exhaustively. This known checklist is a lower bound. Canonical savewriting/reload-after-processrestart,rollback/repeated loads,deterministic replay/nativefidelity,all≤2sloading andC3remain unfinished. Shippingwriters,unsupportedslots/quick/backup/actions and backgroundplaytesting remain gated.

Agent test:exact913guardedTitle61and66/normalUnityinput/outcome-before-replacement/retirement PASS;912focused510checks and nine910familyacks scopedPASS. Current User test optional:existing Play Original Saves Visual Novel Mode Development.cmd→Title/LoadData→seventhpage/seventhrowSAVE66→finishline/click→choice. That existingconfirmeduserprofile is unchanged;agents did not launch its unguarded presentation. Next actionable step:establish SC0000's exact G4F6calltarget and source/caller-preparation refusal,then verify that genuine continuation under the immutableguard. Work continues.
'''
with (ROOT/'Doc/CanonicalRestoreStory913.md').open('x',encoding='utf-8') as f:f.write(doc)
meta=read('Doc/ProjectProgress.metadata.json');meta['boundaries'].append(dict(id='Save913 originalSC2810 actualTitle integration and dividedguard',manifest=manifest,sha256=sha(manifest),scope=status,stages=dict(native='Pinned427DA0andcallback/sourcewindows reused,no new nativefidelity closure.',oracle='ExplicitCP932bytes,authenticatedsource/DAT/INI,independentreadyreceipt/generatedblackguard;notnativeimage/timingoracle.',managed='912focused510checks,910tenfirstoutcomes/9ordinaryacks,912/913reacheddividedvariants/retirement;SC0000rootcallfailure retained.',unity='Exactoncebuilt913actualguardedTitle61and66/pre-replacementreceipt/rejection/duplicate/windowbind/normalinput/nextwait/allretirement PASS;allnormalguardedactiveframes<16.67ms.',production='Guardedfamilyprofile/1A6knownness/dividedblackvariant/guardedTitle61only.Userlaunchers899story/four875unchanged.',acceptance='X46/X47selectedintegrationclosed;176known82scopedDONE94outstanding14blocked8P0;native/wholegraph/corpus/writers/restart/2s/C3open.'),blockers='X48SC0000SYSTEM4G4F6call@5088/day1InvalidOperand;actualtarget/subtype unknown. EarlierMapbudgetfailures/2s/writer/nativegates retained.'))
meta['test_evidence'].append(dict(path=manifest,sha256=sha(manifest),category='Save913 guardedoriginalstory integration',scope=status))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ['Doc/Plan.md','Doc/Game Systems/ResearchIndex.md']:
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n');p.write_text(first+'\n\nCodex913 (2026-11-05): '+status+' See Doc/CanonicalRestoreStory913.md. Continue exactSC0000G4F6calltarget/source/caller investigation and ordinarycontinuation;no mandatoryusergate now.\n'+rest,encoding='utf-8')
raw='Retained read-only wrong-path queries: Sys4CanonicalFieldDevelopment.Load736.cs (master contains it); native-caller736.json queried silently (consumed completed caller.stdout.log instead). No runtime/evidence mutation.'
f='Tools/Artifacts/Save913/query-failures-A.json';create(f,dict(raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='913readonlypathqueries',build='tool-only',subsystem='workflow',classification='Retained wrong-path queries',normalized_signature=raw,raw_signature=raw,evidence=dict(path=f,sha256=sha(f))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print(status)
