"""Publish scoped actual-Title construction, retain every requirement, then continue."""
from pathlib import Path
import collections,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save891'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
actual='Tools/Artifacts/Frontend576/CodexLoad891StoryConstructionA/execution.json'
assert read(ROOT/actual)['status']=='PASS_ACTUAL_TITLE_STORY_CONSTRUCTION_ONLY'
assert read(OUT/'VerifiedA/execution.json')['status']=='PASS_ACTUAL_STORY_SOURCE_PROFILE'
assert read(ROOT/'Tools/Artifacts/Save888/VerifiedA/execution.json')['status']=='PASS_STORY_CONSTRUCTION_AND_SHARED_REGRESSIONS'
assert read(OUT/'BudgetA/execution.json')['status']=='PASS_RETAINED_MEASURED_TITLE_SCOPE'
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==153 and len(d['requirements'])==169
rows={r['id']:r for r in d['requirements']}
closed=['X30','X32','X37','X38','X40','X41']
reports=[actual,'Tools/Artifacts/Frontend576/CodexLoad891A/execution.json','Tools/Artifacts/Save891/VerifiedA/execution.json','Tools/Artifacts/Save888/VerifiedA/execution.json','Tools/Artifacts/Save891/BudgetA/execution.json','Tools/Artifacts/Save890/BudgetA/execution.json','Tools/Artifacts/Save891/delegation-review-A.json','Tools/Artifacts/Save876/user-confirmation-A.json']
for ident in closed:
    r=rows[ident];assert r['state']=='unfinished' and r['target_level']=='integration'
    r['state']='done';r['stages']['implementation']='Implemented canonical selected-route owner/handler/profile path;not general native opcode/source/save coverage.'
    r['stages']['integration']='Exact891actualTitle/LoadData/zero-basedpage6row6/absolute66/confirmation: private graph,239callbackinstructions,103784sourceinstructions,twoAEredirects,one saved global caller,next71@84728;selected resource4/68/rawkey0;indexed reset and allSession/Sound/Timing retirement;caller unchanged. Zero ordinary restored frames/adoption. Scoped construction requirement complete;broader parents retained.'
    r['stages']['gameplay']='Unverified originalVisualNovelMode restored frame/input/user acceptance;this integration-level closure grants none.'
    r['evidence']+= [x for x in reports[:4] if x not in r['evidence']]
for ident in ('X31','X34','X35','X36','X39'):
    r=rows[ident];r['stages']['integration']+=';891actualTitlebounded construction/caller observations complete,alpha8,11regions/tracking1;ordinary restored UI/input/physical/native parity still unverified. This row remains unfinished.'
    r['evidence']+=[actual,'Tools/Artifacts/Save891/VerifiedA/execution.json']
d['requirements'].append(dict(id='X42',group='graphics',state='unfinished',target_level='integration',
    requirement='Prepare selected originalSC1150story text/glyph/direct/image closure under a separate immutable guarded restoration capability before ordinary execution. Preserve existing registered-source/SC5300 admission;use opaque presentation text,voice suppression,header-only black image variants and pre-readback black frame evidence without changing gameplay state. Prove the guard before any restored story frame/movie/adoption.',
    stages=dict(implementation='Not implemented. Existing Replayopaque preparation is origin-specific;normal restored text820prepares menu closure,not selected story event.',component='Existing provenReplayguard services are possible reusable dependencies,not originalstory restoration evidence.',integration='Not verified;existing VM/movie route rejectsSC1150and saved resource reloads before first frame.',gameplay='No restoredstoryframe/normaluserprofile yet.'),
    evidence=['Ported Game/Assets/Scripts/Sys4CanonicalAdvText.cs','Ported Game/Assets/Scripts/Sys4CanonicalSession.NativeRestoreText820.cs','Ported Game/Assets/Scripts/Sys4CanonicalSession.NativeRestoreWitness828.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreMovie817.cs',actual],introduced_session=d['session'],revealed_by=['X31','X30','L04'],blocking_dependencies=[],selected_route_priority='P0',
    priority_scope='Source-established first-frame safety/preparation dependency exposed after X31/X41construction. Existing witness reads real framebuffer;Replayopaque preparation requires its own origin. Neither can be borrowed blindly for a genuine restoredstory.'))
d['document_version']+=1
metrics=dict(known=170,scopedDone=73,outstandingStart=90,outstandingCurrent=97,new=13,closed=6,blocked=14,P0=11)
assert len(d['requirements'])==metrics['known'] and sum(r['state']!='done' for r in d['requirements'])==metrics['outstandingCurrent']
d['session_status']='ACTIVE891:170known73scopedDONE97outstanding14blocked/11P0;session90start+13new-6closed=97. ActualTitle66privateconstruction/retirement complete;no ordinary restoredstoryframe/adoption. Fullgraph/native/corpus/persistence/writing/2s/C3open;continue guardedstorypreparation.'
cp=d['critical_path'];cp['selected_route']='Authenticated originalSAVE66mode1/day0,CALLBACK_LOAD plus SYSTEM4/SC1150two saved frames,26records/one secondaryresource4/68/key0. ActualTitleconstruction through saved continuation71@84728complete;ordinary storyframe/readiness/adoption not admitted.'
cp['first_concrete_failure']='891actualTitleconstruction passes;ordinary movie/frame source/resource admission and guarded scenario preparation remain explicit unimplemented P0 gates. No ordinary storyframe test yet.';cp['outstanding_p0']=11
cp['milestones']['L1']+=';891originalVisualNovel66private source/resource/caller construction reaches preframe boundary;first complete outcome still pending,not additional fullL1acceptance.'
manifest=OUT/'component-result-A.json'
with manifest.open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_SELECTED_STORY_ACTUAL_TITLE_CONSTRUCTION_ONLY',metrics=metrics,closed=closed,discovered=['X42'],reports=[dict(path=p,sha256=sha(ROOT/p)) for p in reports],
    retainedFailures=['Tools/Artifacts/Save889/lifetime-review-A.json','Tools/Artifacts/Frontend576/CodexLoad889StoryConstructionA/failure.json','Tools/Artifacts/Frontend576/CodexLoad889StoryConstructionB/failure.json','Tools/Artifacts/Frontend576/CodexLoad890StoryConstructionA/failure.json','Tools/Artifacts/Save891/path-errors-A.json','Tools/Artifacts/Save891/python-invocation-error-A.json'],
    scope='Six exact selected construction-level requirements closed by actualTitle integration,not by component agreement. X31/config-restoredUI/nativeinput and allbroaderparents remainunfinished. No ordinary restoredstoryframe/adoption/writer;four875launchers unchanged. Fullgraph/native/corpus/repeatedLoad/persistence/writers/2s/C3open.'),f,indent=2)
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
groups=collections.defaultdict(collections.Counter)
for r in d['requirements']:
    groups[r['group']][r['state']]+=1
    if r['introduced_session']==d['session']:groups[r['group']]['new']+=1
table='\n'.join('| '+g+' | '+str(c['done'])+' | '+str(c['unfinished'])+' | '+str(c['blocked'])+' | '+str(c['new'])+' |' for g,c in groups.items())
doc=ROOT/'Doc/CanonicalRestoreStory891.md'
with doc.open('x',encoding='utf-8') as f:f.write('''# Original Visual Novel Mode: actual Title construction891

Original SAVE66 now reconstructs privately from the actual guarded Title LoadData menu,zero-based page6/row6,absolute66 and production confirmation. Its mode1/day0,two saved frames plus CALLBACK_LOAD,source hashes and saved resource4/68/rawpackedkey0 are authenticated. The actual Title caller supplies alpha8 and the required host/message/input/catalog values independently. Full callback239instructions,source initialization103784instructions/twoAEredirects,saved global caller1,mouse regions11/tracking1 and continuation71@84728 complete with zero ordinary restored frames. The private Session,Sound,Timing and indexed owner retire in order;Title remains unchanged. The expected pre1A1observer guard then refuses authored load effects. That deliberate terminal is not gameplay continuation or shipping load.

The frozen891headless binary passes caller408/guard13/physicalresource6/fullsource8checks. Frozen88813-stage shared regression remains applicable by unchanged shared runtime identities;Workshop,Field,Map,Town continuation and native-host boundaries retain their scoped proof. A fresh6000.5.8f1Unity891binary was built once and tested exactly. No scene frame was captured or voice auditioned;only the preexisting safe Title image may be emitted and it was not re-opened. Agents did not launch user-only unguarded profiles.

Failures remain retained:889source review corrected dependency retirement before Unity execution;889first runner failed its prelaunch batchmode assertion;889batchmode then proved no owned client HWND;890hidden rendered player reached the selected slot but its new guard confused source identities with saved frames.891uses the shared metadata-only profile,which authenticates CALLBACK_LOAD as a third source and is exercised against the authentic fixture before Unity. No source/hash guard was weakened. Read-only path and Python invocation mistakes are also registered. Original evidence and failed binaries are preserved;no unchanged failure loop or overwritten artifact.

Six selected integration requirements close:X30secondaryresource reconstruction,X32reached137reset,X37mirrored source-slot initialization,X38source entry registration,X40saved global-call continuation,X41actualTitleconstruction/retirement. Their component/native/gameplay scopes stay separate. Native137fullfamily/error/allocator closure is not inferred;C009still needs follow-up. X34/X35observed configuration,X36message/inputclose andX39nativepointer fidelity remain unfinished for their outstanding restoredUI/input/physical scope. X31ordinaryframe/readiness/interaction/outcome/replacement remains open. Every broader parent and discovery is retained.

NEW X42 records the newly exposed first-frame safety/preparation dependency:menu-only restored text closure is insufficient forSC1150;existing Replayopaque preparation has a different source origin;the current frame witness reads real pixels. Establish a separate guarded story preparation/capture capability before admitting the source/resource profile to frame/movie execution. Black agent evidence proves guarded state/presentation only,never normal scene pixels or user acceptance. SC5300and registered-source restrictions remain unchanged.

Session20261104-876 starts90outstanding,discovers13,closes6,and now has97outstanding/73scopedDONE/14blocked/11P0 of170known requirements. The graph is not exhaustive:U01–U06retain unknown completeness of native callers/formats/runtime-onlyfields,resource/audio/input/clock lifetimes,all gameplay families and independent/Unity/adversarial coverage. No requirement was removed or merged. Full versioned checklist preserves implementation,component,integration and gameplay stages.

| Group | Scoped DONE | Unfinished | BLOCKED | NEW this session |
|---|---:|---:|---:|---:|
'''+table+'''

[Full persistent checklist](SaveLoadChecklist.md),[JSON](SaveLoadChecklist.json),[history](SaveLoadChecklist.history.jsonl). This is the complete retained known list,not a claim that the restoration dependency graph has been fully audited. Native parsing/global saves,whole-corpus continuation,repeated loads/failure rollback,fullproducer/input/audio/graphics/font persistence,canonical writers/restart and final actual resumed-gameplay acceptance remain open.

All exported measured complete slow regression/Title rows are ledgered atFB212–215 with cold/private/diagnostic scopes. Existing normal875active gameplay remains below33ms within its measured scope.891total automation67.73s includes startup/UI/construction/retirement,not complete story-load readiness;the final deliberate failing observer has no emitted per-frame measurement. No ordinary restoredstoryframe exists,so no story gameplay performance claim. Loading2s/native/C3/backgroundplaytesting gates stay open.

Fresh-context Luna/low review was verified from resolved turn_context,not self-report. Recorded cumulative input56094/cached17792 and last input22600/cached17792 are retained with line/source provenance;no physicalbackend/cost/savings claim. Primary independently resolved the review uncertainty through Dispose's retention catch and owns acceptance.

Agent test:exact891actualTitleprivateconstruction/retirement PASS plus focused headless/source and reused888shared regressions above. User test optional:existing verified Play Original Saves Workshop Mode Development.cmd→Title/LoadData/fourthpage/thirdrowSAVE32→City→Town0Days. This repeats the already confirmed875regression,not the unfinished story route. Next actionable step:implement the guardedSC1150scenario/image/text/capture capability,then verify first resumedframe and an ordinary storyinput before replacement. Work continues autonomously.
''')
scope='891actualTitle66privatecanonical savedresource/callback/source/caller/input/configconstruction+orderedretirement PASS;zero ordinary restoredstoryframes. Six scoped integration requirements closed;X42guardedstorypreparation/capture newly explicit.'
limits='170known73scopedDONE97outstanding14blocked11P0;session90start+13new-6closed=97. Fullgraph/native/corpus/persistence/writing/2s/C3open;four875userprofilesunchanged. OriginalWorkshopentry/CityTown0Days confirmed.'
meta=read(ROOT/'Doc/ProjectProgress.metadata.json');meta['boundaries'].append(dict(id='Save891 original Visual Novel Mode actual Title construction',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Pinned successful-path image/reset/config/source/input contracts reused;fullnative unknown.',oracle='Independent original66metadata/source rows;headless nondefaultalpha16/actualTitleobserved8;no story gameplay oracle.',managed='891caller408/guard13/resource6/source8pass;888shared13-stage regressions reused by unchanged source.',unity='Exact891actualTitleLoad66privateconstruction/completecallback+source+caller/retirement and retained pre1A1guard PASS.',production='Selected construction-only diagnostic;ordinarymode1movie/frame/adoption and writers remain refused.',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save891 actual Title story construction only',scope=scope+' '+limits));(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n');p.write_text(first+'\n\nCodex891 (2026-11-04): '+scope+' '+limits+' See Doc/CanonicalRestoreStory891.md/full SaveLoadChecklist. No current mandatory usertest;continue guardedSC1150firstframe/preparation and ordinaryinput before any newuserprofile.\n'+rest,encoding='utf-8')
print('Published891scoped actualTitleconstruction;170known73DONE97outstanding13new6closed;continue guardedstoryframe.')
