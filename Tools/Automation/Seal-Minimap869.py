"""Publish corrected visibility scope and retain the complete save/load requirement graph."""
from pathlib import Path
import collections,hashlib,json,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save869'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
proof=read(OUT/'selected-integration-A.json')
assert proof['status']=='PASS_SELECTED_FIELD_VISIBILITY_MAP_TOWN_UNITY_INTEGRATION'
budget=read(OUT/'BudgetA/execution.json');assert budget['activeHardBudgetPassed']
check=read(OUT/'user-launcher-check-A.json');assert check['status']=='PASS_THREE_PERSISTENT_COMMANDS_CHECK_ONLY'
adopt=read(OUT/'adopted-user-profiles-A.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in adopt['pins'])
assert all(proof['priorHashComparisons'].values()),'Changed baseline frame requires investigation, not blind acceptance'
active=[x for x in budget['records'] if x['name'] in [f'CodexLoad869{m}PlayerA restoredUpdate' for m in ('Field','Map','Town')]]
assert len(active)==3 and all(x['above33']==x['partial']==0 for x in active)
failures=[]
for ident,entry in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items():
    for occurrence in entry['occurrences'].values():
        e=occurrence['evidence'];match=re.search(r'(?:Save|CodexLoad)(\d+)',e['path'])
        if match and 863<=int(match[1])<=869:
            failures.append(dict(registryId=ident,classification=entry['classification'],signature=entry['normalized_signature'],evidence=e))
create('retained-failure-inventory-A.json',dict(scope='Registry occurrences pinned to863–869,including reported failure,reproduction,diagnostic assumptions,old oracle,lookup,compiler and all measured setup/diagnostic budget observations. Occurrences are not independent root causes;failed/unused builds remain retained.',occurrences=failures))
prior={p['path']:p['sha256'] for p in read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad862A/intent.json')['sources']}
current=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad869A/intent.json')['sources']
changed=[p for p in current if prior.get(p['path'])!=p['sha256']]
extra=['Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalMinimapWitness863.cs.meta',
    'Tools/Probes/CombatBoundaryProbe/EraseSpan866Tests.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
    'Tools/Probes/CombatBoundaryProbe/RestoreField855Tests.cs']
create('changed-runtime-sources-A.json',dict(scope='Frozen869Unity delta from862 plus explicit affected tests/meta. Dirty tree preserved;not an inventory of unrelated uncommitted work.',files=changed+[dict(path=p,sha256=sha(ROOT/p)) for p in extra]))

data=read(ROOT/'Doc/SaveLoadChecklist.json');assert data['document_version']==137
assert data['session']=='20261104-863' and len(data['requirements'])==153
data['document_version']+=1
doc=ROOT/'Doc/CanonicalRestoreMinimap869.md';docrel=doc.relative_to(ROOT).as_posix()
details={
    'X16':'Canonical Field preparation and saved graphics now retain authored background0 through empty fresh ADV reset;same ordinary minimap input has separately verified visible/hidden/restored output.',
    'X23':'Exact originalField01 Title profile verifies saved background identity/known content before replacement,then ordinary Unity minimap clicks;oldowner/windowbind/newownerSoundTimingretirement retained.',
    'X24':'Before/hidden/restored game-owned buffers are separately hashed;native authored span membership5/0/5 and opaque-background region oracleFalse/True/False verified in guarded headless and actualUnity.',
    'X25':'Direct4843C0counted-owner span separated from opcode1F7count<=1single-key fallback;freshADV/history/digit direct callers corrected,VM/saved-source1F7 unchanged. Read-only selectedField saved-background content/identity check precedes replacement.'}
for row in data['requirements']:
    ident=row['id']
    if ident in details:
        assert row['state']=='unfinished' and row['target_level']=='integration'
        if ident in ('X16','X23'):
            row.setdefault('reverified',[]).append(dict(session=data['session'],previous_completed_session=row.get('completed_session'),reason='862intermediate visibility claim invalidated by physical report/reproduced863;corrected native-owner distinction and independently checked intermediate869pixels.'))
        row['state']='done';row['completed_session']=data['session']
        row['stages']['implementation']+=';869correction: '+details[ident]
        row['stages']['component']+=';Frozen868ten-stage pass:span123,Field13,Map28,caller240,boundary37,ADV336/VN679controls/history/Town/normalHost/guard. Historical336empty-span oracle contradicted native454B72→4843C0andcorrected;other assertions retained.869only Unity-conditional API spelling changed;headless core identity/scope reused explicitly.'
        row['stages']['integration']+=';ExactUnity6000.5.8f1CodexLoad869Abuiltonce;guarded Title/productionLoad/candidate-before-replacement/changedcandidate+duplicate refusal/oldandnewretirement/windowbind pass. Field pixel-diagnostic profile proves intermediate disappearance/restoration;normalField/Map/Town samebinary complete active journals below33ms/allslowledgered.'
        row['stages']['gameplay']='Corrected869physical minimap retest MUST.862physicalentry reached but hiding failed;no actual corrected physical/native/fullgame acceptance inferred from automation. Wholegraph/native/corpus/persistence/writing/2s/C3 remain separate and open.'
        row['evidence'] += [docrel,'Tools/Artifacts/Save869/selected-integration-A.json','Tools/Artifacts/Save868/VerifiedA/execution.json','Tools/Artifacts/Save866/erase-contract-A.json']
    elif ident in ('E01','L03','L05','I02','V08','X04','X06','A07','A11'):
        row['evidence'].append(docrel)
        row['stages']['integration']+=';869selectedFieldintermediate visibility corrected and actualUnitypixels/ordinary input checked before/after;Map/Town samebinary regression. Parent completeness/physical/native/corpus/persistence/writing/2s scope remains unfinished.'
    if ident in ('E02','E03','E05'):
        row['evidence'].append(docrel)
        row['stages']['integration']+=';869normalField/Map/Town active journals below33ms/no partials;all retained863–869slow complete setup/private/diagnostic/active measurements ledgered separately. Explicit GPU pixel diagnostic overhead excluded from normal profile. Startup/load still tensofseconds;2s/native/wholegame/C3 open.'
assert sum(r['state']=='done' for r in data['requirements'])==63
p0=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in data['requirements']);assert p0==5
data['critical_path']['outstanding_p0']=p0
data['critical_path']['milestones']['L2']='Selected actual guarded Title→verified candidate-before-replacement→normalUnity input passes:Town05day0→1;Map02→Town/day0;Field01intermediate minimap visible→hidden→restored/day1.862Fieldvisibility false acceptance corrected869. Town/Map physical entry previously confirmed;correctedFieldphysicalretest MUST.'
data['critical_path']['first_concrete_failure']='Corrected869automated selectedField visibility passes. Physical minimap retest is next mandatory boundary;WorkshopModeSTUDIO/story/corpus/native/repeatedloads/persistence/savewriting and2s remain unaccepted,not inferred complete.'
data['session_status']='USER_RETEST_GATE869:153known63scopedDONE90outstanding14blocked/5P0;session90start+2reopened+2new-4reclosed/closed=90. Two NEW requirements closed(X24/X25);two reopened requirements reverified(X16/X23),not four net-new completions. Corrected physical minimap check MUST. Entire graph remains not established exhaustive.'
grouped=collections.defaultdict(collections.Counter)
for row in data['requirements']:
    grouped[row['group']][row['state']]+=1
    if row['introduced_session']==data['session']:grouped[row['group']]['new']+=1
table='\n'.join('| '+group+' | '+str(c['done'])+' | '+str(c['unfinished'])+' | '+str(c['blocked'])+' | '+str(c['new'])+' |' for group,c in grouped.items())
activeTable='\n'.join('| '+r['name']+' | '+str(r['count'])+' | '+str(r['maximumMs'])+' | '+str(r['slow'])+' |' for r in active)
timing=proof['timings']['field']
text=f'''# Original Field minimap restoration869

The reported862failure is reproduced and corrected. The button/flag and minimap draw records changed correctly, but a fresh dialogue-layout reset had deleted the saved background record0. Old minimap pixels therefore remained on the native preserved backbuffer. No extra clear, guessed color, record injection, source patch or fabricated saved state was added.

## Native contract and corrected proof

Existing same-image native exports prove0041C654→454A80,then454B64..454B72forwards the layout's first/count directly to4843C0. This counted helper removes nothing for an empty interval and retains native unchecked signed-end arithmetic. Opcode1F7wrapper4202A0deliberately calls single-key484370forcount<=1. The managed reset/history/digit owners incorrectly reused the wrapper. Production now exposes the two contracts separately;normalVM/saved-source1F7keeps its existing behavior. [Pinned proof](../Tools/Artifacts/Save866/erase-contract-A.json) includes all source hashes. No new native collection.

Effective FIELD SHA0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4 proves focus19/bit8and the hide50000/count100span at2BCB0. DRAWMAPa117ce9f2fcdeadd02b31e38ef30f4780565c94a689a766223903c05e2567637andSYSTEM45849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf establish authored background0/source3and its initialized opaque-white canvas. DRAWMINIMAPa157ad7c6c3024f4f4f638f531e0074dee019ef6a98904971c23173795077b94contains the repeated67release;that authored behavior remains unchanged. Readable sources were matched to effective VFS. Darkshade's opcode analysis identifies1F7erase and71ADVreset;OpenMaid VirtualMachine.RetainedObjects.cs routes erase through its own model. Neither establishes the distinct Kamidori direct-helper contract;the native evidence resolves it.

The selected originalField01DAT hash a4796b5146c1fa2357e969efeb403f183a4c96696620ca5855e41b7ec5fa6fdf and INI80572ef02779de243a612401d857843aabfbe45d4f10687b7d291c409f697f50 remain immutable. A read-only candidate receipt now checks its actual saved active background0/source identity and defined content before active replacement. This selected profile is not a certificate for every save/record.

## Verification stages and retained failures

Implementation:direct counted-owner erasure/ADV-history-digit call sites/background receipt corrected. Component:exact frozen868.NET ten-stage batch passes,including123span checks,ADV336,VN67957controls+19history,Field13,Map28,caller240,boundary37,Town/normalHost/guard. The old336assertion that a zero glyph range erased0was wrong and is corrected using the native call chain;all other scope/assertions retained.869changes only the Unity-conditional API spelling,with explicit pinned headless reuse.

Integration:Unity6000.5.8f1CodexLoad869Abuilt once and that exact binary tested sequentially in Field-pixel/normalField/Map/Town profiles. Each uses guarded manual startup→production originalLoad→independent receipt before replacement→changedcandidate/duplicate refusal→oldowner retirement/window rebind→normalUpdate/input→newGameSession/Sound/Timing retirement. Field remains rawmode4/day1. Pixel proof separately checks active minimap records5→0→5,background present/defined,uniform hidden-region oracleFalse→True→False and three game-owned raw hashes. Hidden/restored safe images were hash-pinned then viewed once;unchanged firstFieldhash/Map/Townobservations reused. Map02still entersTown/day0;Town05still advances0→1.

Actual resumed-gameplay acceptance:Town/Map prior physical entry remains scoped evidence. CorrectedField physical input/visibility retest is mandatory. Automation does not close native pixels/audio/timing,wholegraph/corpus,savewriting/restart,persistence,2sorC3.

Failures retained:reported862mismatch;863headless/Unityreproduction;864diagnostic assumed missing0was present;865proved saved0/liveabsent/definedwhitecanvas;866old336oracle failed;867built-only and unexecuted;868headless passes but Unity compilation rejected Application.GetCommandLineArgs;869uses System.Environment.GetCommandLineArgs and fresh output. Two CMD-wrapper check harness invocations failed with quoting syntax errors;direct PowerShell invocation and the corrected explicit PowerShell harness pass all three unchanged wrappers. Original harness sources and diagnostics retained. Lookup failures and all slow measurements remain in [failure inventory](../Tools/Artifacts/Save869/retained-failure-inventory-A.json). No unchanged failed gameplay route repeated until green,no stale player offered. Guard/original-save/input/desktop boundaries preserved.

## Frame budget and loading

Extra intermediate GPU readback/hash diagnostics are opt-in guarded-test-only. They are measured/ledgered,including slow samples,but do not run in normal profiles or the persistent user command. All complete retained863–869first/action/private/setup/diagnostic/active slow samples are [ledgered](../Tools/Artifacts/Save869/BudgetA/execution.json). Normal active scopes:

| Profile | Complete journal rows | Maximum ms | Above16.67ms |
|---|---:|---:|---:|
{activeTable}

No normal active row reaches33ms and no partial rows. This does not prove every game frame meets budget. Startup journal {timing['titleReadyJournalMs']/1000:.2f}s;maximum Field construction/loading update {timing['maximumOldTitleFrameMs']/1000:.2f}s. These are diagnostics,not exact launch-to-controllable-readiness;the2srequirement remains open.

## Entire retained checklist and unknown completeness

The [complete persistent checklist](SaveLoadChecklist.md),JSON and append-only history retain all153known requirements,all eleven system groups,and explicit completeness-unknown dependencies. It separates implementation,component,integration and actual resumed-gameplay acceptance. It is not exhaustive:the entire native/restoration dependency graph has not been audited. No older row or revealing parent was removed/merged/closed by an unrelated pass.

Session starts90outstanding. Two older completed rows were reopened;two new requirements(X24/X25) were discovered;all four reach selected integration. End90outstanding/63scopedDONE/14blocked/5P0. Thus two NEW rows closed and two reopened rows reverified;not four net-new completions. `[DONE]`means the row's target scope only;unmarked means previously known unfinished;`[NEW]`retains current discoveries;`[BLOCKED]`names dependencies in the full checklist.

| Retained group | Scoped DONE | Unfinished | BLOCKED | NEW this session |
|---|---:|---:|---:|---:|
{table}

Dependencies whose completeness is not established remain explicit in the checklist:full native/parser/caller closure and graph,other valid gameplay profiles/resources/owners,Visual Novel Mode/story/quarantine,all corpus continuation,repeated loads/rollback,persistence/producer-clock/resource/audio/input completeness,writer/restart/actualUIacceptance and timing. L3WorkshopModeSTUDIO/VisualNovelMode/otherstates,L4boundedcorpus,L5saving/restart,L6fullUI/native/playeracceptance remain open. Known functional Town/Map/Fieldroutes do not discharge those requirements. Shipping writing stays disabled;all output roots remain restricted.

## Current user gate and next work

Agent test:exact868component batch plus869guardedUnity intermediate visibility/normalField/Map/Townreplacement/input/retirement,all retained slow measurements ledgered. All three original-save launchers now point to this exact869binary;prior wrapper bytes retained. Agents checked commands only and did not launch/read the user-only unguarded output.

User test **must**:run Play Original Saves Field Mode Development.cmd;Title→LoadData→first-pageSAVE01(secondrow);click the small minus next to None twice. The minimap must disappear on the first click and return on the second,with the Field controllable/turn6/30. Startup/load still take tensofseconds;this is the corrected physical visibility gate,not loading-time acceptance. Next actionable step:after confirmation,reconstruct a metadata-ranked original Workshop Mode STUDIO save and one ordinary interaction through the same canonical graph.
'''
with doc.open('x',encoding='utf-8') as f:f.write(text)
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
paths=[doc,OUT/'selected-integration-A.json',OUT/'adopted-user-profiles-A.json',OUT/'user-launcher-check-A.json',OUT/'frame-observation-A.json',OUT/'ViewA/provenance.json',OUT/'BudgetA/execution.json',OUT/'test-intent-A.json',OUT/'compiler-failure-A.json',OUT/'retained-failure-inventory-A.json',OUT/'changed-runtime-sources-A.json',ROOT/'Tools/Artifacts/Save868/VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save866/erase-contract-A.json',ROOT/'Tools/Artifacts/Save863/delegation-observation-A.json']
paths += [ROOT/path/'execution.json' for path in proof['runs']]
create('component-result-A.json',dict(status='PASS_SELECTED_FIELD_MINIMAP_CORRECTION_MAP_TOWN_INTEGRATION',
    metrics=dict(known=153,scopedDone=63,outstandingStart=90,outstandingEnd=90,new=2,newlyClosed=2,reopenedReverified=2,blocked=14,P0=5),activeBudgets=active,
    evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths],
    limits='Physical correctedFieldminimap retest MUST. Complete restoration graph not established. Native/wholecorpus/WorkshopMode/VisualNovelMode/repeatedLoad/persistence/writers/2s/C3 open. Headless868core reuse after one Unity-only869API correction is explicit.'))
manifest=OUT/'component-result-A.json'
scope='869corrects862visibleminimap failure:empty native countedADVspan preserves savedbackground0. ExactUnityintermediatepixels/normalField/Map/Towninput,pre-replacement receipt/refusals/allownerretirement verified.153known63scopedDONE90outstanding14blocked5P0;session2new2newlyclosed+2reopenedreverified.'
limits='Physical correctedFieldminimap retest MUST. Full restoration graph/native/corpus/WorkshopMode/VisualNovelMode/repeatedLoad/persistence/writers/2s/C3remainopen;startup/loadingstilltensofseconds. NormalactiveField/Map/Townbelow33ms/allretainedslowledgered;diagnosticreadbacks separatelyscoped.'
meta=read(ROOT/'Doc/ProjectProgress.metadata.json')
meta['boundaries'].append(dict(id='Save869 original Field minimap visibility correction',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,
    stages=dict(native='Existing pinned native454B72→4843C0counted emptyspan contrasted with4202A0opcode wrapper;no newcollection/fullnativepromotion.',
        oracle='Saved0/live0identity-defined-content pre-replacement;authored span5/0/5 and intermediate regionFalse/True/False;changedcandidate/duplicate refusal.',
        managed='Frozen868ten-stage batch plus explicit869Unity-only API delta/headless reuse. Span123,Field13,Map28,caller240,boundary37andADV/VN/Town/normalHost/guard.',
        unity='Exact869AguardedTitle/originalFieldintermediatepixels/ordinarynormalUpdate;Map/Townsamebinary/refusals/replacement/windowbind/allhostretirement.',
        production='Threepersistent original-save commands pin exact869binary,check-onlypasses;oldwrapperbytesretained. No agent unguardedlaunch or shippingwrites.',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save869 original Field minimap correction',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n')
    p.write_text(first+'\n\nCodex869 (2026-11-04): '+scope+' '+limits+' See Doc/CanonicalRestoreMinimap869.md. CurrentUsertestMUST:Play Original Saves Field Mode Development.cmd→Title→LoadData/firstpageSAVE01(secondrow)→minimap minus actually hides/restores. Next:aftermandatoryretest,originalWorkshopModeSTUDIOsave/ordinaryinteraction.\n'+rest,encoding='utf-8')
print('SEALED869:153known63scopedDONE90outstanding14blocked5P0;2new2newlyclosed+2reopenedreverified.PhysicalretestMUST;graph/native/writing/2s/C3open.')
