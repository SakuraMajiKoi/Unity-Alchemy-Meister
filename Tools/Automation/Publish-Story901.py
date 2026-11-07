"""Persist the current mandatory story entry gate and all unresolved requirements."""
from pathlib import Path
import collections,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save901'
read=lambda p:json.loads((ROOT/p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest()
def create(path,value):
    with (ROOT/path).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2,ensure_ascii=False);f.write('\n')
assert read('Tools/Artifacts/Save901/CheckOnlyA/execution.json')['status']=='PASS_FIVE_ACTUAL_COMMAND_CHECK_ONLY'
assert read('Tools/Artifacts/Save901/adoption-result-A.json')['existing875Unchanged']
assert read('Tools/Artifacts/Save900/MapTraceReviewA/execution.json')['causeEstablished'] is False
with (OUT/'story-launcher-A.cmd').open('xb') as f:f.write((ROOT/'Play Original Saves Visual Novel Mode Development.cmd').read_bytes())

# Retain an observability mistake; no acceptance depends on the lost read-only
# query output, and no broad scan or player was repeated to obtain a pass.
gap='Tools/Artifacts/Save901/query-observability-A.json'
create(gap,dict(status='RETAINED_QUERY_OUTPUT_GAP',raw='A broad read-only rg file-listing/metadata exec yielded after10s;only its output field was printed,losing the session identifier. Completion/output not recovered.',correction='Subsequent investigation uses actual paths from the pinned875manifest,not guessed paths or another broad traversal. No player,source mutation or acceptance claim depended on that query. Long tool calls must retain/print session metadata.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='900read-only query output retention',build='tool-only',subsystem='workflow',classification='Read-only query observability correction',normalized_signature='Yielded exec session identifier omitted from displayed result',raw_signature=read(gap)['raw'],evidence=dict(path=gap,sha256=sha(gap))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)

d=read('Doc/SaveLoadChecklist.json');assert d['document_version']==157 and len(d['requirements'])==172
rows={r['id']:r for r in d['requirements']}
reports=['Tools/Artifacts/Save900/functional-integration-A.json','Tools/Artifacts/Save900/MapTraceReviewA/execution.json','Tools/Artifacts/Save901/adopted-user-profiles-A.json','Tools/Artifacts/Save901/adoption-result-A.json','Tools/Artifacts/Save901/CheckOnlyA/execution.json']
for ident in ['X31','X35','X36','X39','X42','X44']:
    rows[ident]['stages']['gameplay']='MUST pending:normal user originalVisualNovel66entry/presentation and dialogue-to-choice using new separate899story launcher. Guarded actualUnity input/outcome/adoption/retirement integration passed;no physical normalstory/native pixel/audio/timing acceptance. Four existing launchers stay875;Map899hardfailure remains open. Native/allcorpus/repeatedloads/persistence/writing/2s/C3 retained.'
    rows[ident]['evidence'] += [p for p in reports if p not in rows[ident]['evidence']]
rows['E05']['stages']['integration'] += ';899Story normalguarded max24.332ms/Workshop16.95ms/Town18.286ms/plainFieldB31.62ms. MapAfunctionalPASSbut normalENTERMAP39.917ms failshardgate and remains unexplained. Single existing-hook MapB repeat target17.415ms/observedmax23.799ms,0>=33;not a resolution or normal acceptance. Allcomplete slow samples throughFB246. Full899consolidation refused;only independently scoped story userentry offered.'
rows['E05']['evidence'] += ['Tools/Artifacts/Save899/UnityBudgetB/execution.json','Tools/Artifacts/Save900/MapTraceReviewA/execution.json']
rows['E06']['stages']['gameplay'] += ';901currentmust:test separate originalVisualNovel66 TitleLoadData/page7row7/normalstory,then finish line/click→choice. Four earlier mode entries remain confirmed;newStorynormaloutput has not been agent-run or viewed. Not native/fullC3manualacceptance.'
rows['E06']['evidence'] += reports
d['document_version']+=1
scope='901offers separate originalVisualNovel66userentry on verified899;actual guardedTitle/verifiedoutcome-before-replacement/normalUnity dialogueack/choice/livepre-readbackguard/allretirement PASS;all5actualCMDcheck-only PASS,no userplayer launched. Fourexisting875launchers preserved.'
limits='172known80scopedDONE92outstanding14blocked6P0;session90start+15new-13closed=92. Fullgraph/native/corpus/repeatedload/persistence/writers/2s/C3open. Map899A39.917ms unresolved;single diagnosticB17.415ms target/23.799ms max is not resolution. Fullconsolidation refused;allslow ledgered throughFB246. CurrentUsertestMUST:neworiginalVisualNovel66entry.'
d['session_status']='WAITING_MANDATORY_STORY_ENTRY901: '+scope+' '+limits
cp=d['critical_path'];cp['first_concrete_failure']='Selected guardedstory functionalroute passes;normaluser physicalentry now mandatory and concretely runnable via new901launcher on exact899binary. Separate full899consolidation remains refused:MapENTERMAP39.917ms cause unknown after sole diagnosticrepeat target17.415ms. Existing4launchers875unchanged;X34nondefaultUI/native/corpus/writers/2s remain open.'
cp['milestones']['L2'] += ';901new separate originalVisualNovel66normaluser launcher passesactualCMDcheck-only;required physicalentry pending. This doesnot adopt899Map or close its hardbudget failure.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
metrics=dict(known=172,scopedDone=80,outstandingStart=90,outstandingCurrent=92,new=15,closed=13,blocked=14,P0=6)
manifest='Tools/Artifacts/Save901/selected-story-entry-A.json'
create(manifest,dict(status='VERIFIED_SELECTED_STORY_ENTRY_PENDING_MANDATORY_USER_TEST',metrics=metrics,scope=scope,limits=limits,reports=[dict(path=p,sha256=sha(p)) for p in reports],noAdditionalRequirementsDiscovered=0,userPlayerLaunched=False,full899ConsolidationAccepted=False))
groups=collections.defaultdict(collections.Counter)
for row in d['requirements']:
    groups[row['group']][row['state']]+=1;groups[row['group']]['new']+=row['introduced_session']==d['session']
table='\n'.join('| '+g+' | '+str(c['done'])+' | '+str(c['unfinished'])+' | '+str(c['blocked'])+' | '+str(c['new'])+' |' for g,c in groups.items())
doc='''# Original Visual Novel Mode SAVE66: current user entry901

Run **Play Original Saves Visual Novel Mode Development.cmd**. Choose Title → Load Data → seventh page → seventh row, SAVE66. Normal story presentation should appear; after the line finishes, click to advance to the authored choice. This is the required physical entry check for a newly restored major mode. Startup/loading still take tens of seconds; the guarded automated run took107.9seconds overall, which is not a normal-user loading measurement. The two-second target remains open. Agents must never launch this user profile or inspect its protected output/logs.

The new command uses exact verified build899, which was built once. Its actual guarded Title route independently verifies mode1/day0/firstframe before replacement, rejects forged/duplicate adoption, continues through normal Unity GameSession/input, acknowledges one dialogue and reaches BUNKI's authored choice, then retires all old/new owners. All seventeen managed stages and same-binary four existing mode functional regressions pass. Only this newly verified story entry is offered now; the four existing Workshop, Field, Map and Town launchers remain pinned to875. All five actual CMDs pass --check-only, including quoting, exact binary/helper/input pins and manual profile flags; no user player was agent-launched.

The user-only profile constructs a fresh normal-presentation origin/cache; it never toggles an active agent guard. Agents retain opaque text, header-only black images, suppressed voice and generated-black evidence before real readback, including the adopted live publisher. There was no real scene/CG/voice inspection. Registered/SC5300 admission and shipping writer refusals remain unchanged. Unsupported slots/quick/backup/gameplay load remain refused.

Full899consolidation is still refused. MapA had one39.917ms normal ENTERMAP frame (VM33.297ms,present6.475ms,zeroGC). The sole controlled same-binary repeat with the existing numeric slow-instruction hook completed the identical25252-instruction transition in17.415ms (VM7.841ms,present9.423ms);its largest measured active sample was23.799ms. No ENTERMAP nonkernel instruction exceeded the2ms diagnostic threshold. The original outlier's cause remains unknown:the hook cannot attribute kernel/manager/CPU-versus-wall costs. A passing repeat does not resolve or erase MapA. No further unchanged Map run is planned. Full performance/native/C3 acceptance stays open. The selected Story guarded journal's maximum was24.332ms;normal user presentation performance remains unverified.

Every exported measured complete frame above16.67ms is retained through FB246, with startup/private/diagnostic scopes separate. No performance threshold was changed. Read-only query failures, the original Map hard failure and prior test/oracle/tool corrections remain in WorkflowFailures. [Integration details](CanonicalRestoreStory900.md) and [immutable current entry evidence](../Tools/Artifacts/Save901/selected-story-entry-A.json) retain scope and provenance.

The persistent checklist retains all172 known requirements,80 scoped DONE and92 outstanding (including14 blocked),with6 selected-route P0. This work session started with90outstanding,discovered15and closed13 scoped targets;901adds0new/0closures. Six selected story integration targets closed in900;actual nondefault alpha/UI X34 remains unfinished. Every row keeps independent implementation,component,integration and actual resumed-gameplay acceptance stages. No row was silently removed or merged.

| Entire retained system | [DONE] scoped target | Unfinished | [BLOCKED] | [NEW] this session |
|---|---:|---:|---:|---:|
'''+table+'''

The [complete retained checklist](SaveLoadChecklist.md), [JSON](SaveLoadChecklist.json) and [versioned history](SaveLoadChecklist.history.jsonl) retain every requirement across native file parsing, save-state mapping, VM execution restoration, gameplay, graphics, audio, input, runtime ownership, save writing, load execution and end-to-end acceptance. The separate completeness-not-established group preserves U01–U06: native callers/layouts/constructor state, source/resource/graphics/gameplay dependencies, audio/input/clock/lifetime and independent/adversarial/full-corpus coverage are not established exhaustive. Known requirements are not the fully audited restoration graph.

Original numbered saves, thumbnails/shared/global files/SYS4REG.INI compatibility, full mapping and owner persistence, ordinary gameplay/repeated replacement/rollback, canonical save writing under allowed roots, process-restart reload, deterministic uninterrupted-versus-load equivalence and real Unity save/load acceptance remain separately retained. No functional saving or broad331-save acceptance is claimed. Startup/everyload≤2s,allrepresentative activeframes<33ms,fullnative/C3/manual parity and readiness for background Luna playtesting remain open.

Agent test: seventeen frozen managed stages; actual guarded899storyTitle/candidate/GameSession/input/choice/livecapture/retirement; samebinary Workshop/Field/Map/Town functional proofs and plainFieldB; sole diagnostic Map repeat and complete retained frame audit;all five actual CMD check-only. User test **must**:new Visual Novel Mode launcher → Load Data → page7/row7 SAVE66 → normalstory → finishline/click → choice. Next actionable step: after the physical story entry check, investigate the retained Map transition cost with attributable VM/kernel/manager measurements before attempting full launcher consolidation; retain the native/corpus/save-writing and two-second gates.
'''
with (ROOT/'Doc/CanonicalRestoreStory901.md').open('x',encoding='utf-8') as f:f.write(doc)
meta=read('Doc/ProjectProgress.metadata.json');meta['boundaries'].append(dict(id='Save901 selected original Visual Novel Mode user entry',manifest=manifest,sha256=sha(manifest),scope=scope,
    stages=dict(native='Existing pinned contracts reused;full native/corpus/audio/pixels/timing unresolved.',oracle='Original66metadata/actualTitle caller and source-owned progression;guarded output,not normal-user/native pixel oracle.',managed='Frozen89917stages PASS;no C# changes since build.',unity='Selected guarded899story normalGameSession/input/adoption/choice/allretirement PASS;all4otherprofiles functionalPASS;Maphardfailure retained.',production='One separate userstory launcher899 adopted;four875launchers unchanged;all5actualCMDcheck-only pass. No userpresentation agentrun. Full899consolidation refused.',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest,sha256=sha(manifest),category='Save901 selected original story user entry',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for path in ['Doc/Plan.md','Doc/Game Systems/ResearchIndex.md']:
    p=ROOT/path;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n');p.write_text(first+'\n\nCodex901 (2026-11-04): '+scope+' '+limits+' See Doc/CanonicalRestoreStory901.md/full SaveLoadChecklist. CurrentUsertestMUST:VisualNovel launcher→TitleLoadData→seventhpage/seventhrowSAVE66→normalstory→clickafterline→choice. Next:attributable MapVM/kernel/manager cost investigation before fullconsolidation.\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='PUBLISHED_CURRENT_STORY_ENTRY_MUST_GATE',metrics=metrics)))
