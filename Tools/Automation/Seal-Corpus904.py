"""Publish bounded903 attribution and904 corpus gaps without gameplay inflation."""
from pathlib import Path
import collections,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save904'
read=lambda p:json.loads((ROOT/p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest()
assert read('Tools/Artifacts/Save904/VerifiedA/execution.json')['status']=='PASS_BATCHED_CORPUS_PROFILE_AUDIT'
corpus=read('Tools/Artifacts/Save904/VerifiedA/corpus/profile-audit904.json')
assert (corpus['total'],corpus['coreJoined'],corpus['profileFormAdmitted'],corpus['profileFormRefused'],corpus['protectedSourceRefusals'])==(331,329,282,47,2)
reports=['Tools/Artifacts/Save902/user-confirmation-A.json','Tools/Artifacts/Save902/ReviewA/delegation-A.json','Tools/Artifacts/Save903/VerifiedA/execution.json','Tools/Artifacts/Save903/UnityDiagnosticA/execution.json','Tools/Artifacts/Save903/BudgetA/execution.json','Tools/Artifacts/Save904/VerifiedA/execution.json','Tools/Artifacts/Save904/VerifiedA/corpus/profile-audit904.json','Tools/Artifacts/Save904/VerifiedA/corpus/profile-cases904.json','Tools/Artifacts/Save905/story-families-A.json']
d=read('Doc/SaveLoadChecklist.json');assert d['document_version']==159
rows={r['id']:r for r in d['requirements']}
rows['E05']['stages']['implementation']+=';902opt-in immutableper-VMwall/preloop/nativeinteger/managed/overhead/current-threadCPUobserver,numeric-only guardedMaptest export;default/userprofiles unchanged.'
rows['E05']['stages']['component']+=';903790controlledaccounting/nesting/sensorfailure/actualself-threadAPI/on-off VM/nativekernel/clock/RNG/retirement assertions+existinghost/input/publication/guard/policy pass.902fixtureheaderprefixfailure retained,full-filevaliditycorrected only in903test.'
rows['E05']['stages']['integration']+=';903exactoncebuiltUnityMapfunctionalinput/firstsettledhash/allretirement pass,12421numericVMpasses/dropped0. Target10.7887ms=preloop0.0042+kernel0.2702+managed10.4663+overhead0.048;largesthandlerTOWN BFmusic8.9935. Separate39.08msinterval(update8.592/VM0.029/present8.559/zeroGC) remains unattributed outsideupdate. Original899VM33.297ms cause unknown;no normal903/consolidation acceptance. Allslow FB247–251 retained;CPU15.625ms quantization/boundaryskew cannot explain scheduling.'
rows['E05']['evidence'] += reports[2:5]
rows['E01']['stages']['component']+=';904single331-file immutablecore/currentmode-sourceformaudit:329corejoin,282formadmitted,47unregisteredstoryprofilerefusals,2registeredscenerefusals. No ordinary execution or resumed-gameplay proof for those282.'
rows['E01']['evidence'] += reports[5:]
d['requirements'].append(dict(id='X45',group='load execution',state='unfinished',target_level='integration',
    requirement='Generalize the selected original story restoration identity/resource/readiness capability across the authenticated unregistered source families exposed by904. Preserve each actual saved day and expected resource count,immutable per-session opaque text/header-only-image/voice/pre-readback guard,caller/root/source identities and candidate-before-replacement verification. Verify bounded genuine-save firstframes/ordinarycontinuation/retirement per family before offering it;registered-scene and SC5300 admission must remain unchanged.',
    stages=dict(implementation='Not implemented. Current891staticSC1150/source10225/day0 and892exactone-reload assumptions refuse47genuine unregistered story files.905pinned10-family metadata/reference inventory prepared;9additionalfamilies require context-driven binding.',
        component='904single331-case parse/admission/core pass verified:allmode/dayknown,282existingformsadmitted/47storyformsrefused/2registeredprotectedrefusals. SC1160id10241/d193b0b3574d2f80aac8876c4c16b6eb49ca628bb63d87198975effcd095272e spans28files,days0or3,one secondaryreload;otherfamiliesinclude day1/day2andtwo secondaryreloads. Metadata is not execution.',
        integration='Only existing SC1150original66actualTitle/GameSession/adoption/input/choice/allretirement is verified. Additionalfamilies not yet admitted/executed;per-case firstfailure must not stop other safe cases.',
        gameplay='Existing901VisualNovel66entry/choice physicallyconfirmed;no new source-family userprofile offered. Fullnative/corpus/persistence/writers/2s/C3 remain open.'),
    evidence=reports[5:],introduced_session=d['session'],revealed_by=['X31','L03','E01'],blocking_dependencies=[],selected_route_priority='P0',
    priority_scope='Actual904firstrefusals:47otherwise-core-admitted genuine unregistered story files fail the narrow mode/source profile. This is a demonstrated broader-load blocker,not speculative native adjacency. Newguard/source/day/resource integration must precede their ordinary execution.'))
rows['L03']['blocking_dependencies'].append('X45');rows['E01']['blocking_dependencies'].append('X45')
d['document_version']+=1
metric=dict(known=173,scopedDone=80,outstandingStart=92,outstandingCurrent=93,new=1,closed=0,blocked=14,P0=7)
assert len(d['requirements'])==173 and sum(r['state']=='done' for r in d['requirements'])==80
scope='903boundedVMcostattribution+904single331filecore/profileaudit PASS;901originalVisualNovel66normalentry/choice physicallyconfirmed. Metadata282admitted/47unregisteredstoryrefused/2protectedrefused;noneof282promotedtogameplay.'
limits='173known80scopedDONE93outstanding14blocked7P0;session90292start+1new-0closed=93. NEWX45source/day/resourcefamily binding. Original89939.917ms and903diagnostic39.08msinterval failures retained/unexplained,allslowthroughFB251. Userlaunchers899story/four875unchanged. Fullgraph/native/corpus/writers/restart/2s/C3open.'
d['session_status']='ACTIVE904: '+scope+' '+limits
cp=d['critical_path'];cp['outstanding_p0']=7
cp['selected_route']='Broaden the now physically confirmed five selected original-mode entries toward safe corpus restoration:authenticated unregistered story source families first,with per-case construction/guard/firstframe/outcome-before-replacement;then complete savewriting/restart. Retain all native/performance/wholegraph gates.'
cp['first_concrete_failure']='904actual47unregisteredstorymode/sourceprofile refusals,largestSC116028files/day0or3. ExistinghardcodedSC1150/day0/one-resource profile must become per-preparation identity/resource/readiness before furthergenuinecontexts. Two registeredsource refusals stay separate;no SC5300widening. Mapcostcauses remain unknown;bounded903probecompleted,no guessed audio/timing change.'
cp['milestones']['L4']='904single331immutable-file parse/sourceadmission/core join/currentform audit:329core,282mode-sourceformadmitted,47unregisteredstoryformrefused,2registeredprotectedrefused;allrawmode/dayknown. No callback/firstframe/continuation/replacement for those282 inferred. Additional source families X45 and resource/knownness variants require genuine bounded tests;fullcorpus gameplay unaccepted.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
manifest='Tools/Artifacts/Save904/component-result-A.json'
with (ROOT/manifest).open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_SCOPED_ATTRIBUTION_AND_CORPUS_PROFILE_AUDIT',metrics=metric,discovered=['X45'],closed=[],scope=scope,limits=limits,evidence=[dict(path=p,sha256=sha(p)) for p in reports]),f,indent=2)
groups=collections.defaultdict(collections.Counter)
for row in d['requirements']:
    groups[row['group']][row['state']]+=1;groups[row['group']]['new']+=row['introduced_session']==d['session']
table='\n'.join('| '+g+' | '+str(c['done'])+' | '+str(c['unfinished'])+' | '+str(c['blocked'])+' | '+str(c['new'])+' |' for g,c in groups.items())
doc='''# Save/load: bounded Map attribution and corpus profile audit902–904

The user confirmed original Visual Novel Mode SAVE66:story appeared and advanced to the choice. That clears its physical major-mode entry gate;allfive selected mode entries are now confirmed. It does not establish full native pixels/audio/timing,allgameplay,persistence,writing or two-second loading acceptance. The901story launcher stays on exact899;the four existing launchers stay875.

902adds an explicit guarded-test-only VM observer,off by default and unavailable to userpresentation profiles. It measures pre-loop/native-integer/managed-handler/loop-overhead wall cost and calling-thread CPU counters,without supplying native clocks/state,budgets,RNG or input. A fresh Luna/Low/no-history read-only review found no concrete issue;recorded routing and input/cache counters are retained. The first902fixture incorrectly parsed only60bytes of a full-file header;the native parser correctly refused its later table offsets.903corrects only that fixture using881's full immutable callback parser. The failedrun and reviewer limitation remain recorded.

903passes790 observer/accounting/self-thread/on-off numeric VM/nativekernel/clock/RNG/retirement assertions and existing GameSession/input/publication/clock/guard/userpolicy regressions. ExactUnity6000.5.8f1903was built once,then its guarded actualTitle→Map→Town route passed with unchanged firstMap/settledTown hashes and allowner retirement. The observer recorded12421VMpasses(9838private,2583active),dropped0. Target ENTERMAP0x6E0/25252instructions took10.7887ms:preloop0.0042,kernel0.2702,managed10.4663,overhead0.048. TOWN BF@71C music start was the largest handler at8.9935ms. This does not establish the cause of899's33.297ms VMoutlier.

A separate903interval was39.08ms while update8.592/VM0.029/present8.559ms andzeroGC. Its outside-update portion remains unattributed. Neither failure was removed,reclassified as harmless or closed. Every measured complete slow journal/probe observation is retained through FB251,with setup/private/VM-only/active-diagnostic scopes distinct. No music/timing/state optimization was guessed. CPU counters can quantize beyond the sampled wall span:15.625ms reportedCPU versus10.7887ms wall is not scheduler proof. APIs:[GetThreadTimes](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-getthreadtimes),[GetCurrentThread](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-getcurrentthread).

904runs one existing331-file immutable parse/admission/core pass with a read-only current-profile observer.329corejoins pass;282pass mode/source-form checks,47unregisteredstoryfiles are refused by the narrow SC1150profile,and2registeredscene files remain safely refused. All329examinedrawmode/day values are known. The190distinctDAT hashes count applies to those329examinedfiles;331fixturefiles are not331unique gameplay states. Form-admission is not callback execution,rendered readiness,ordinary interaction or resumed-gameplay acceptance.

NEW X45 records the concrete additional-family dependency revealed by X31/L03/E01. SC1160alone covers28files,including day3instead of0. Other current families include days1/2 and two secondary reloads. The ten authenticated unregistered story families use zero primary reloads;that observation doesnotprove the unobserved primary-reload contract. Guard/source/root/caller identities,exact saved days,resource counts and independent readiness must become per-preparation values;registration/SC5300 quarantine remains unchanged. No broader user slot admission is offered until bounded genuine-case verification succeeds.

The [complete retained checklist](SaveLoadChecklist.md),[JSON](SaveLoadChecklist.json) and[history](SaveLoadChecklist.history.jsonl) now retain173known/80scopedDONE/93outstanding,including14blocked and7routeP0. This work session started92outstanding,discovered1,and closed0. Each requirement retains independent implementation,component,integration and actualgameplay stages. No row was removed or merged.

| Entire retained system | Scoped DONE | Unfinished | BLOCKED | NEW this session |
|---|---:|---:|---:|---:|
'''+table+'''

U01–U06remain explicit unknown-completeness dependencies. Native caller/layout/constructor/resource/source/gameplay/graphics/audio/input/clock/lifetime coverage and independent/adversarial/full-corpus acceptance are not established exhaustive. Canonical savewriting/processrestart,repeatedloads/rollback,deterministic replay/nativefidelity,allstartup/load paths≤2s and allnormalframes<33ms remain unfinished. Backgroundplaytesting and shipping writers stay disabled.

Agent test:903focusedcomponent+actualguardedMapwithallownerretirement;904single331-case metadata/core audit. User test optional:existing901VisualNovel66launcher→seventhpage/seventhrow→finishline/click→choice,repeating the nowconfirmed entry. No new mandatoryusergate is pending. Next actionable step:parameterize immutable guarded story source/day/resource/readiness bindings from the904authenticated family inventory,then run bounded firstframe/continuation cases in a batch retaining independent refusals. Work continues.
'''
with (ROOT/'Doc/CanonicalRestoreCorpus904.md').open('x',encoding='utf-8') as f:f.write(doc)
meta=read('Doc/ProjectProgress.metadata.json');meta['boundaries'].append(dict(id='Save904 bounded Map attribution and corpus profile admission',manifest=manifest,sha256=sha(manifest),scope=scope,
    stages=dict(native='Pinned contracts reused;no new nativecollection or behaviorclaim.CPUAPI isdiagnostic,not nativeclock.',oracle='Originalmetadata/source identities/unchanged firstsettledhashes;no nativeimage/timing/fullcorpus oracle.',managed='903790observer+host/guard/policy;904existing63503corechecks plus7profilechecks/331cases pass.',unity='Exactoncebuilt903Mapfunctionalinput/hashes/allretirement PASS,12421VMsamples;39.08msdiagnosticinterval hardfailure retained.',production='Measurementonly,defaultoff.Guardedtestrole;userlaunchers899story/four875unchanged;no broadened story admission yet.',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest,sha256=sha(manifest),category='Save904 Map attribution and corpus profiles',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ['Doc/Plan.md','Doc/Game Systems/ResearchIndex.md']:
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n');p.write_text(first+'\n\nCodex904 (2026-11-05): '+scope+' '+limits+' See Doc/CanonicalRestoreCorpus904.md. Continue X45per-preparation immutable source/day/resource/guardedreadiness,then batchedgenuinefirstframe/continuation. No current mandatoryusergate.\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='PUBLISHED_SCOPED904_AUDIT',metrics=metric,newRequirement='X45')))
