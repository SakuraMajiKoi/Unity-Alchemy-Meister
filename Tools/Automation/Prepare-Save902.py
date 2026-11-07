"""Record the physical story confirmation and prepare bounded Map attribution."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save902';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(name,value):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
create('user-confirmation-A.json',dict(status='USER_CONFIRMED_ORIGINAL_STORY_ENTRY_AND_CHOICE',answer='Story appeared and advanced to the choice',
    source='User reply to call_fcbe2cb8458e429e8a9cf26d133122a9',
    scope='Physical normal-presentation SAVE66 entry and dialogue-to-choice on901launcher/exact899binary. No measured loading/native pixel/audio/timing/fullgameplay/corpus/writing acceptance.',
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in ['Play Original Saves Visual Novel Mode Development.cmd','Tools/Artifacts/Save901/adopted-user-profiles-A.json','Tools/Artifacts/Save901/selected-story-entry-A.json']]))
sources=['Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4CanonicalRestoreUnity834.cs','Ported Game/Assets/Scripts/Sys4CanonicalRestoreViewDriver834.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj']
pins=[]
for p in sources:
    src=ROOT/p;dest=OUT/'Before'/p;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(src.read_bytes());pins.append(dict(path=p,sha256=sha(src)))
create('test-intent-A.json',dict(status='PLANNED_BOUNDED_DIAGNOSTIC',changedComponents='New opt-in VM wall/pre-loop/nativeinteger/managedbody/loop-overhead attribution and calling-thread CPU counters,with numeric-only guarded driver export. Off by default,never enabled in userlaunchers.',
    invariants='Do not change instructions/budgets/waits/clock/RNG/input/state/presentation/ownership or native resource/source admission. Capture before sessionreplacement and quarantine remain mandatory. Diagnostics are not native or normal performance acceptance.',
    reason='899MapA ENTERMAP0x6E0 normal39.917ms,VM33.297ms;single902predecessor controlledrepeatMapB target17.415ms,VM7.841ms. Existing slow hook sees only nonkernel handlers,so nativekernel/pre-loop/loop overhead and CPU-versus-wall remain unattributed. No third unchanged run.',
    reusable='89917stage and all5profile functional/ownership proofs remain pinned for unchanged contracts;user confirmed originalVisualNovel entry. A fresh diagnostic build is required because VM measurement paths change. Focused on/off VM equivalence and self-thread counter tests before one actual guardedMap route.',
    reachability='Same original SAVE02 Title→Load→Map→Town route and production input;new probe must cover the identical25252instruction ENTERMAP0x6E0 slice.',
    acceptance='Retain source/build identities,all CPU availability/error/precision limits,full diagnostics/failures and every slow complete measured frame. No source/native behavior is guessed or prewarmed.',
    delegation='Primary owns the small cross-cutting diagnostic. Previous related Luna child accumulated substantial reported context;do not resume it. A fresh bounded read-only review may be used only after explicit model verification.',
    nativeApiSources=['https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-getthreadtimes','https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-getcurrentthread'],
    sourcesBefore=pins))
create('api-query-failure-A.json',dict(status='RETAINED_UNUSED_WEB_QUERY_FAILURE',raw='Internal Error: QueryThreadCycleTime Microsoft Learn page was not accessible through web open.',scope='No query retry or unverified cycle API use;GetThreadTimes/GetCurrentThread docs were available and reviewed.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'api-query-failure-A.json'
h['record_failure'](ROOT,dict(test='902optional cyclecounter documentation lookup',build='research-only',subsystem='workflow',classification='Unused API documentation query failure',normalized_signature='QueryThreadCycleTime official page inaccessible',raw_signature=read(p)['raw'],evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==158
d['document_version']+=1;d['session']='20261104-902'
for r in d['requirements']:
    if r['id'] in ['X31','X35','X36','X39','X42','X44']:
        r['stages']['gameplay']='2026-11-04 user confirmed901normaloriginalVisualNovel66story appeared and advanced to the choice. Selected physicalentry only;not nativepixels/audio/timing/nondefaultUI/allcorpus/repeatedloads/persistence/writing/2s/C3acceptance.'
        r['evidence'].append('Tools/Artifacts/Save902/user-confirmation-A.json')
    if r['id']=='E06':
        r['stages']['gameplay']+=';902userconfirmed VisualNovel66normalstoryentry/dialogue-to-choice,clearing that currentmajorentrygate. Fullnative/manualsubjectiveacceptance remains blocked.'
        r['evidence'].append('Tools/Artifacts/Save902/user-confirmation-A.json')
d['session_status']='ACTIVE902:901originalVisualNovel66normalentry/dialogue-to-choice physicallyconfirmed.172known80scopedDONE92outstanding14blocked6P0;newworksession92start/0new/0closures. Map89939.917ms remains unexplained;prepare opt-in VM/kernel/pre-loop/managed/CPU attribution. No current mandatoryusercheck;fullgraph/native/corpus/writing/2s/C3open.'
d['critical_path']['first_concrete_failure']='No remaining currentstory physicalentry blocker:901SAVE66normalstory→choice confirmed. Map899A39.917ms VM33.297ms remains unresolved;single diagnosticrepeat didnot establishcause. New opt-in attribution planned,no guessed optimization or further unchangedrun. X34nondefaultUI and native/corpus/writers/2s remain open.'
d['critical_path']['milestones']['L2']+=';902userconfirmed901originalVisualNovel66normalstoryappearance and advancementtochoice. Allfive selected physicalmodeentry gates are now confirmed;fullnative/corpus/gameplayacceptance not inferred.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ['Doc/Plan.md','Doc/Game Systems/ResearchIndex.md']:
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n');p.write_text(first+'\n\nCodex902 (2026-11-04): '+d['session_status']+' Sources freeze after instrumentation;focus on/off logic proof and one fresh guardedMap route with numeric attribution. Userlaunchers899story/four875unchanged.\n'+rest,encoding='utf-8')
print('Recorded story physicalconfirmation;172known80DONE92outstanding;newsession902starts92;Mapattribution planned.')
