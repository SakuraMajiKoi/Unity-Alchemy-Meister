"""Seal selected original Workshop integration, preserving every older requirement and gate."""
from pathlib import Path
import collections,hashlib,json,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save875'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
proof=read(OUT/'selected-integration-A.json');assert proof['status']=='PASS_SELECTED_ORIGINAL_WORKSHOP_FIELD_MAP_TOWN_INTEGRATION'
budget=read(OUT/'BudgetA/execution.json');assert budget['activeHardBudgetPassed']
assert read(OUT/'user-launcher-check-A.json')['status']=='PASS_FOUR_PERSISTENT_COMMANDS_CHECK_ONLY'
active=[x for x in budget['records'] if x['name'].endswith(' restoredUpdate')];assert len(active)==4 and all(x['above33']==x['partial']==0 for x in active)
adopt=read(OUT/'adopted-user-profiles-A.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in adopt['pins'])
failures=[]
for ident,entry in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items():
    for occ in entry['occurrences'].values():
        e=occ['evidence'];m=re.search(r'(?:Save|CodexLoad)(\d+)',e['path'])
        if m and 870<=int(m[1])<=875:failures.append(dict(registryId=ident,classification=entry['classification'],signature=entry['normalized_signature'],evidence=e))
create('retained-failure-inventory-A.json',dict(scope='All registry occurrences with870–875evidence;not independent root-cause counts. Includes runtime image gap,reference-variant/fixture failures,lookup/context and measured budget observations. Failures retained;no unchanged failed route repeated until green.',occurrences=failures))
prior={p['path']:p['sha256'] for p in read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad869A/intent.json')['sources']}
current=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad875A/intent.json')['sources']
changed=[p for p in current if prior.get(p['path'])!=p['sha256']]
extra=['Tools/Probes/CombatBoundaryProbe/RestoreWorkshopAudit870Tests.cs','Tools/Probes/CombatBoundaryProbe/RestoreWorkshop871Tests.cs','Tools/Probes/CombatBoundaryProbe/SavedWorkshopImages872Tests.cs','Tools/Probes/CombatBoundaryProbe/NativeLoadCaller736Tests.cs','Tools/Probes/CombatBoundaryProbe/RestoreSession788Tests.cs']
create('changed-runtime-sources-A.json',dict(scope='Frozen875Unity delta from869plus affected tests;not unrelated dirty-tree ownership. Existing work preserved.',files=changed+[dict(path=p,sha256=sha(ROOT/p)) for p in extra]))
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==142 and d['session']=='20261104-870' and len(d['requirements'])==157;d['document_version']+=1
doc=ROOT/'Doc/CanonicalRestoreWorkshop875.md';docrel=doc.relative_to(ROOT).as_posix()
descriptions={
    'X26':'Authenticated originalWorkshop32mode6/day0/source17736 reuses the canonical text/image/ADV/frame/GameSession/Sound/Timing owners;source initialization,firstWorkshopframe and ordinary authoredTownreturn verified.',
    'X27':'Only hash-pinned32/page3/row2 admitted;source-established ten-row mapping/live L15C slot identity and absolute L13B32 checked. Actual Title/confirmation/pre-replacement receipt/refusals/windowbind/oldandnewretirement pass.',
    'X28':'Cold image plan follows actual savedG369Bfour-area/25-cell placements to unique authored ITINITG2DBCB8writers,normalkey-1;13base/append variants prepared without state writes or guessed table extent. Missing writers refuse.',
    'X29':'Pure fixture and actual production closure include only mounted appendinitializers through guarded preparation;actualitem759→0x03000374namespace retained. Exact effective/Readable bytes verified;complete originalWorkshop frame inspected. Individual sprite/nativepixel equivalence remains separate.'}
for row in d['requirements']:
    ident=row['id']
    if ident in descriptions:
        assert row['state']=='unfinished' and row['target_level']=='integration';row['state']='done';row['completed_session']=d['session']
        row['stages']['implementation']+=';875: '+descriptions[ident]
        row['stages']['component']+=';Frozen875nine-stage batch passes:images11/source/refusal,caller339,boundary37,Workshop9,Field13,Map28,Town/normalHost/guard. Earlier871–874failures retained;exact VFS variants and mounted appendfixture corrected with pinned evidence.'
        row['stages']['integration']='Verified exactUnity6000.5.8f1CodexLoad875A:guarded actualTitle/page3row2/absolute32/productionLoad/independent firstWorkshop receipt before replacement/candidate+duplicate refusal/oldretirement/windowbind/normalUpdate/ordinaryTownreturn/day0/freshTownframe/allnewGameSessionSoundTimingretirement. SamebinaryField/Map/Townregressions and normalactive33ms gates pass;allretainedslow measurements ledgered.'
        row['stages']['gameplay']='OriginalWorkshop32physicalentry/returntoTown MUST gate remains. This target is selected integration,not full native/allprofiles/allfurniture/gameplay/persistence/writing/2s/C3 acceptance. Userconfirmed869Fieldminimap retest remains scoped evidence.'
        row['evidence'] += [docrel,'Tools/Artifacts/Save875/selected-integration-A.json','Tools/Artifacts/Save875/VerifiedA/execution.json','Tools/Artifacts/Save875/BudgetA/execution.json']
    elif ident in ('E01','L03','L05','I02','V08','X04','X06','A07','A11'):
        row['evidence'].append(docrel);row['stages']['integration']+=';875selectedoriginalWorkshop32firstframe/furniture/nativeinput/Townreturn and actualTitle replacement/windowbind/allretirement verified,samebinaryField/Map/Townregressions. Parent native/allprofiles/persistence/writer/physical completeness remains unfinished.'
    if ident in ('E02','E03','E05'):
        row['evidence'].append(docrel);row['stages']['integration']+=';875four normalactive complete journals all below33ms/no partialrows;allretained870–875slow measurements ledgered. Setup/loading stilltensofseconds;2s/native/wholegame/C3 remain open.'
assert sum(r['state']=='done' for r in d['requirements'])==67
p0=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements']);assert p0==5;d['critical_path']['outstanding_p0']=p0
d['critical_path']['selected_route']='Authenticated originalWorkshop32rawmode6/day0/SYSTEM4→STUDIO17736/cutoff1/zeroresources;actualguardedTitlepage3row2/absolute32/verifiedfirstWorkshopbefore replacement/nativeCityreturnTown/day0/allretirement. Field/Map/Townsamebinary regressions retained.'
d['critical_path']['milestones']['L1']='Selected originalTown05/Map02/Field01/Workshop32canonical construction/completefirstframe and one owned GameSession/Sound/Timing verified. Otherprofiles/fullnativeknownness remain open.'
d['critical_path']['milestones']['L2']='ActualguardedTitle/productionLoad/independentreceipt-before-replacement/ordinarynormalUnityinput:Town05day0→1;Map02→Town/day0;Field01minimap hide/restore/day1;Workshop32firstWorkshop/furniture→Town/day0. PriorTown/Mapphysicalentry and corrected869Fieldminimap confirmed;originalWorkshop32physicalentry MUST.'
d['critical_path']['milestones']['L3']='Partial distinct representative Town/MapMode/FieldMode/WorkshopMode integration. VisualNovelMode/story/otherstate coverage and requirednative/audio/pixel/performance acceptance remain open;not L3completion.'
d['critical_path']['first_concrete_failure']='No remaining failure on verified875selected fourprofiles. OriginalWorkshop32physicalentry is next MUST. VisualNovelMode/story/deepercontexts/resources/corpus/repeatedloads/persistence/writers/2s/C3 remain unsupported or unaccepted;fullgraph not established.'
d['session_status']='USER_ENTRY_GATE875:157known67scopedDONE90outstanding14blocked/5P0;session90start+4new-4closed=90. OriginalWorkshop32actualUnity/furniture/Townreturn and samebinaryField/Map/Town pass. PhysicalWorkshopentry MUST;native/fullgraph/corpus/writing/2s/C3open.'
groups=collections.defaultdict(collections.Counter)
for row in d['requirements']:
    groups[row['group']][row['state']]+=1
    if row['introduced_session']==d['session']:groups[row['group']]['new']+=1
groupTable='\n'.join('| '+g+' | '+str(c['done'])+' | '+str(c['unfinished'])+' | '+str(c['blocked'])+' | '+str(c['new'])+' |' for g,c in groups.items())
frameTable='\n'.join('| '+x['name']+' | '+str(x['count'])+' | '+str(x['maximumMs'])+' | '+str(x['slow'])+' |' for x in active)
timing=proof['timings']['workshop']
with doc.open('x',encoding='utf-8') as f:f.write(f'''# Original Workshop Mode restoration875

Original SAVE32 now reconstructs into the canonical Workshop Mode graph and resumes through Title → Load Data. The complete Workshop frame is verified before replacing Title. Ordinary input on the City control returns to a fresh Town frame with day0 unchanged. The same exact binary retains original Field, Map Mode and Town continuation. This is selected integration; the original Workshop physical entry test remains mandatory.

## Implementation and source authority

The331-slot corpus identifies one current STUDIO save: SAVE32, DAT SHA4f148315df3971b707e2607ddb86c9261509498c4d6f753991965458713f815b, twoframes/144records/no resource reloads. Pure870audit independently proves rawmode6/day0, rootSYSTEM4block8/code15, STUDIO17736/cutoff1. SYSTEM4@1C58 and effectiveSTUDIO4a26757e7c952dce82f650f4f9b45c32adad1096951a280968482b22fc63cf12 establish the route/readiness@10C0. Existing canonical closure/text/image/ADV/input/frame/Sound/Timing preparation is reused; the narrow mode and completed nonmovie admission were missing. No parallel gameplay state or fabricated saved values.

Reached DRAWBUILD needs placed-furniture images. DRAWSTUDIO254/28C iterates four areas; DRAWBUILD85C reads saved G369B[area][25],8E4 maps item through G2DBCB8,91C/938 loads the authored normal key-1 variant. The planner reads actual saved placements and unique literal writers in the admitted initializer closure, preparing13base/append images. It never guesses an adjacent table extent or special-cases resource16378 in production. Saveditem759 maps through mountedAppend3 to0x03000374. Missing,negative or ambiguous mappings refuse before image resolution. This is a selected restored-image profile,not complete furniture placement/collision/remodel/crafting semantics.

Exact VFS precedence matters: DRAWBUILD uses Englishb1e121913a4d0d73a80e259a86614b8a96ef8f628bf7361cac93c40248702034; ITINIT uses patch745d2561eaf1f1bce77b03cf3b210d999c1910bb16c0be50016106ce78a344af. RootEnglish/ALFvariants are retained as distinct evidence. The English numeric furniture sites were independently rechecked. Mounted initializers are admitted through the same guarded source preparation and exact effective/Readable comparisons. Darkshade workshop analysis independently documents the four25-cell placement areas; OpenMaid supplied no matching numeric furniture binding. These are authored dataflow changes using existing native1F9/record contracts; no newnative collection or full opcode/native-fidelity promotion.

SAVE20C8/20E4/2100/211C maps page*10+row through live L15C to absolute L13B;2940 maps tab entry-10 to page. Only hash-pinned slot32/page3/row2 is admitted for this profile. The diagnostic checks the live mapping before input; otherpages/rows/slots and existing Town/Map/Field profiles stay isolated. Shipping writing/unsupported actions remain refused.

## Verification stages

Component: frozen875nine-stage batch passes images11/source/refusal,caller339,boundary37,Workshop9,Field13,Map28,Town/normalHost/guard. Private Workshop reaches a first complete frame, verifies the raw outcome, returns to Town through ordinary input, preserves day0 and retires GameSession/Sound/Timing. Constructor/caller witnesses in these component tests remain synthetic; this scope alone is not Title adoption or actual resumed-gameplay acceptance.

Integration: Unity6000.5.8f1CodexLoad875A built once, then exact guarded Workshop/Field/Map/Town players tested sequentially. Actual Title/manual startup/production Load confirmation/page3row2/absolute32, independent firstWorkshop receipt before replacement, changedcandidate/duplicate refusal,oldowner retirement/window rebind,normalUpdate/native input/freshTown and newowner retirement all pass. Workshop/Town game-owned buffers were hash-pinned then inspected once: populated facility/furniture/characters/status/menu controls and populated Town/day0. FirstField/Map/Town baseline hashes match869; observations reused. Individual sprite/native pixel/audio/timing equivalence is not inferred.

Actual resumed-gameplay acceptance: user confirmed869minimap disappearance/restoration; that reported mismatch gate is cleared. OriginalWorkshop32physical entry/City return is a current MUST. Other native/wholecorpus/persistence/writer/2s/C3 gates remain separate.

Retained failures:871firstordinaryframe lacked image16378 and replaced nothing;872purefixture selected wrong DRAWBUILD reference;873selected rootEnglishITINIT instead of effective patch;874purefixture omitted mountedAppend3item759writer already followed by production.875corrects exact source identity and fixture closure and passes. Guessed VFS definition paths and sandbox tasklist denial/read-only normal-context correction are recorded. The first launchercheck started before adoption completed and found no Workshop command;its source/raw failure are retained,then the check passes after completed publication using fresh B logs. No references/original saves were changed, no stale player substituted and no unchanged failed route repeated until green. See [failure inventory](../Tools/Artifacts/Save875/retained-failure-inventory-A.json).

## Frame budget and loading

Every retained measured slow complete870–875headless/private/setup/diagnostic/active pass is [ledgered](../Tools/Artifacts/Save875/BudgetA/execution.json). Failed871has zero complete passes;872–874stop before ordinary execution. Pixel diagnostic readbacks remain scoped separately from normal active profiles.

| Profile | Complete journal rows | Maximum ms | Above16.67ms |
|---|---:|---:|---:|
{frameTable}

All four normal active profiles stay below33ms with no partial rows. This does not close native/whole-game/C3 performance. Workshop startup journal {timing['titleReadyJournalMs']/1000:.2f}s and construction/loading update {timing['maximumOldTitleFrameMs']/1000:.2f}s still exceed2s. These are diagnostics,not exact launch-to-controllable readiness. Loading remains an explicit unmet requirement before background playtesting.

## Complete retained checklist and unknown completeness

[The complete checklist](SaveLoadChecklist.md), JSON and append-only history retain all157known requirements,eleven system groups,and explicit dependencies whose completeness is not established. I/C/G/A stages remain separate:implementation,component,integration,actual resumed-gameplay acceptance. `[DONE]` is scoped to each row's target; `[NEW]` retains this session's discoveries; unmarked rows are previously known unfinished; `[BLOCKED]` names dependencies. No row,parent or older requirement was removed,merged or completed by an unrelated pass.

Session starts90outstanding,discovers4(X26–X29),closes4at selected integration,and ends90outstanding/67scopedDONE/14blocked/5P0. X29is an applicable append correctness gate(P1),not a speculative newP0. The full restoration graph remains not established exhaustive.

| Retained group | Scoped DONE | Unfinished | BLOCKED | NEW this session |
|---|---:|---:|---:|---:|
{groupTable}

Completeness is still unknown for the full native/parser/caller graph,other valid source/context/resource/gameplay profiles,Visual Novel Mode/story/quarantine,all-corpus bounded continuation,repeated loads/rollback,producer/resource/device/font/view/clock/audio/input persistence,writing/restart/fullUI/native acceptance. L3remains partial;L4broad continuation,L5functional saving/restart,L6full player acceptance,2sandC3remain open. Known working routes do not close those parents. All runtime output stays under permitted save/test roots; shipping writing stays disabled.

One fresh Luna/low read-only review used no inherited conversation history; resolvedturn_context and reported cumulative/last input/cache tokens are retained in Save870/delegation-review-A.json. Primary independently verified the findings and chose simple City return instead of a longer crafting/event route. No backend/cost/savings or child runtime acceptance is inferred.

## Current user entry and next work

Agent test: exact875component batch and four guarded Unity profiles,source/namespace/refusal/firstframe/normalinput/replacement/allretirement,all measured slow frames ledgered. Four persistent commands now pin this exact binary;actual CMD checks use --check-only. Agents never started the user-only unguarded player or read its protected output.

User test **must**: run Play Original Saves Workshop Mode Development.cmd. At Title choose Load Data,fourth page(tab4),third row(SAVE32). The furnished Workshop should appear; click City to return to Town and confirm day0 remains. Startup/load still take tens of seconds. This is the major originalWorkshop entry/input gate,not2s or full native save fidelity. Next actionable step:after entry confirmation,select a safe metadata-ranked original Visual Novel Mode/story representative and audit its source/context/resource restoration requirements before integration.
''')
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
paths=[doc,OUT/'selected-integration-A.json',OUT/'VerifiedA/execution.json',OUT/'adopted-user-profiles-A.json',OUT/'user-launcher-check-A.json',OUT/'frame-observation-A.json',OUT/'ViewA/provenance.json',OUT/'BudgetA/execution.json',OUT/'retained-failure-inventory-A.json',OUT/'changed-runtime-sources-A.json',OUT/'append-fixture-correction-A.json',ROOT/'Tools/Artifacts/Save870/user-confirmation-A.json',ROOT/'Tools/Artifacts/Save870/delegation-review-A.json',ROOT/'Tools/Artifacts/Save874/source-identity-correction-A.json']
paths += [ROOT/p/'execution.json' for p in proof['runs']]
create('component-result-A.json',dict(status='PASS_SELECTED_ORIGINAL_WORKSHOP_AND_FOUR_MODE_INTEGRATION',metrics=dict(known=157,scopedDone=67,outstandingStart=90,outstandingEnd=90,new=4,closed=4,blocked=14,P0=5),activeBudgets=active,
    evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths],limits='Physical originalWorkshop32entry MUST;native/fullgraph/story/wholecorpus/repeatedLoad/persistence/writers/2s/C3open. No exhaustive graph claim.869physicalFieldminimap retest confirmed.'))
manifest=OUT/'component-result-A.json';scope='875originalWorkshop32restores mode6/day0/furniture/Append3throughTitlepage3row2/absolute32,verified firstframe before replacement andordinaryCity→Town/day0/allretirement. SamebinaryField/Map/Townregressionspass.157known67scopedDONE90outstanding14blocked5P0;session4new4closed.'
limits='Physical originalWorkshopentry MUST. Fullgraph/native/story/corpus/repeatedLoad/persistence/writers/2s/C3remainopen;loadingstilltensofseconds. Allnormalactiveframesbelow33ms/allretainedslowledgered.869Fieldphysicalretestconfirmed.'
meta=read(ROOT/'Doc/ProjectProgress.metadata.json');meta['boundaries'].append(dict(id='Save875 original Workshop Mode continuation',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,
    stages=dict(native='Authored mode/readiness/grid/initializer/page-slot dataflow with existingnative owner/1F9contracts;no newcollection/fullnativepromotion.',oracle='Independent original32rawmode6/day0/context/source/furniture/Append3andlivepage/absolute-slotwitness;changedcandidate/duplicate refusals.',managed='Frozen875nine-stage batch:images11,caller339,boundary37,Workshop9,Field13,Map28,Town/normalHost/guard.',unity='Exact875AguardedTitle/page3row2/productionLoad/firstWorkshop-before-replacement/normalCityTownreturn/refusals/windowbind/allretirement;Field/Map/Townsamebinary.',production='Fourpersistent selected original-save profiles pin same875binary,actualCMDcheck-onlypasses;shippingwriters/unsupportedslots refused.',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save875 original Workshop Mode integration',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n');p.write_text(first+'\n\nCodex875 (2026-11-04): '+scope+' '+limits+' See Doc/CanonicalRestoreWorkshop875.md. CurrentUsertestMUST:Play Original Saves Workshop Mode Development.cmd→Title→LoadData→fourthpage/thirdrowSAVE32→CityreturnsTown/day0. Next:afterconfirmation,safeoriginalVisualNovelMode/storyrepresentative metadata/source/context audit.\n'+rest,encoding='utf-8')
print('SEALED875:157known67scopedDONE90outstanding14blocked5P0;4new4closed. OriginalWorkshopphysicalentry MUST;graph/native/writing/2s/C3open.')
