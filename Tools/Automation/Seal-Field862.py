"""Seal selected Field integration without promoting native or whole-graph gates."""
from pathlib import Path
import hashlib,json,re,subprocess
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save862'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,value):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
proof=read(OUT/'selected-integration-A.json');assert proof['status']=='PASS_SELECTED_FIELD_MAP_TOWN_UNITY_INTEGRATION'
budget=read(OUT/'BudgetA/execution.json');assert budget['activeHardBudgetPassed']
headless=read(OUT/'VerifiedA/execution.json');assert len(headless['stages'])==7 and all(s['exit']==0 for s in headless['stages'])
adopt=read(OUT/'adopted-field-profile-A.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in adopt['pins'])
create('user-launcher-check-A.json',dict(status='PASS_FIELD_CHECK_ONLY_NO_PLAYER_LAUNCHED',checks=[])) if False else None
assert read(OUT/'user-launcher-check-A.json')['status']=='PASS_FIELD_CHECK_ONLY_NO_PLAYER_LAUNCHED'
active=[x for x in budget['records'] if x['name'].endswith(' restoredUpdate')];assert len(active)==3 and all(x['above33']==0 and x['partial']==0 for x in active)
failures=[]
for ident,entry in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items():
    for occurrence in entry['occurrences'].values():
        e=occurrence['evidence'];match=re.search(r'(?:Save|CodexLoad)(\d+)',e['path'])
        if match and 854<=int(match[1])<=862:failures.append(dict(registryId=ident,classification=entry['classification'],signature=entry['normalized_signature'],evidence=e))
create('retained-failure-inventory-A.json',dict(scope='All registry occurrences with Save/CodexLoad854–862 evidence. Occurrences are not independent root causes. Compiler/lookup/source-init/witness failures retained; no unchanged failed gameplay test repeated.',occurrences=failures))
prior={p['path']:p['sha256'] for p in read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad853A/intent.json')['sources']}
current=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad862A/intent.json')['sources']
changed=[p for p in current if prior.get(p['path'])!=p['sha256']]
changed.append(dict(path='Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRestoreField855.cs.meta',sha256=sha(ROOT/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRestoreField855.cs.meta')))
create('changed-runtime-sources-A.json',dict(scope='Current862frozen Unity sources differing from accepted853pins;newmeta explicit. Dirty work preserved;not a git diff or claim that unrelated files were edited this batch.',files=changed))
descriptions={
 'X16':'Normal canonical Field map/minimap/unit preparation reused exactly once;private originalField01 reaches firstnativeFrame and ordinary minimap action on same GameSession;actual Unity Title replacement/normalUpdate verified.',
 'X17':'Reached216query reuses canonical surface registry with known writable destination and source identity/bounds;actual Field source initialization and complete frames pass.',
 'X18':'Reached249dividedloads reuse exact prepared resource/key/divided variant on same loader/source registry;actual Field construction/firstframe/action pass.',
 'X19':'Reached SETOBJ1F4/1F5 use canonical native clock/nesting/progress handler with emptycallback/clock/owner checks and exact continuation;actual Field initialization completes.',
 'X20':'Reached215 query uses canonical raw-record lookup/active-source/missing-1 contract and writable destination;actual Field object initialization completes.',
 'X21':'Source-established DRAWOBJ230/231/1FB/203 operations execute ordinary atlas/draw/color handlers with known integer operands and loaded source checks;complete Field publications/action pass.',
 'X22':'Source-established DRAWCH21D/208/217 reuse canonical copy/metrics/anchor handlers with output knownness and loaded bounded source checks;actual Field firstframe/action pass.',
 'X23':'Exact originalField01 row/hash/exclusive development profile traverses production Title/confirmation/raw receipt before replacement, changedcandidate/duplicate refusal,oldretirement/windowbind,normal Unity minimap toggle/restore and all restored owner retirement.'}
data=read(ROOT/'Doc/SaveLoadChecklist.json');assert data['document_version']==134;data['document_version']+=1
doc=ROOT/'Doc/CanonicalRestoreField862.md'
for row in data['requirements']:
    ident=row['id']
    if ident in descriptions:
        assert row['state']=='unfinished' and row['target_level']=='integration';row['state']='done';row['completed_session']=data['session']
        row['stages']['implementation']=descriptions[ident]
        row['stages']['component']+=';862frozen seven-stage headless batch passes:Field9,Map28,caller240,boundary37 and Town/normalHost/guard regressions.861parser-object witness failure retained/corrected to live authenticated source/offset/opcode;no input/state mutation bypass.'
        row['stages']['integration']='Verified exact Unity6000.5.8f1buildCodexLoad862A;guarded Title/productionLoad/independent mode-day/firstframe before replacement,normalUpdate/minimap togglerestore/unchangedmode4day1/oldandnewretirement/windowbind;Map/Townsame-build regressions pass. Selected evidenced profile only.'
        row['stages']['gameplay']='Physical originalField entry is a current MUST gate. Native pixel/audio/timing/fullgraph/corpus/persistence/writer/2s/C3 acceptance remains separate and open.'
        row['evidence'] += [doc.relative_to(ROOT).as_posix(),'Tools/Artifacts/Save862/selected-integration-A.json','Tools/Artifacts/Save862/VerifiedA/execution.json']
    elif ident in ('E01','L03','L05','I02','V08','X04','X06','A07','A11'):
        row['evidence'].append(doc.relative_to(ROOT).as_posix());row['stages']['integration']+=';862selected originalField01samecanonicalGraph/firstframe/normalUnityminimap toggle-restore/retirement verified.853physicalMapload/Townentry confirmed;Fieldphysicalentry required. Broad native/allprofiles/persistence/writing/2s scope stays unfinished.'
    if ident in ('E02','E03','E05'):
        row['evidence'].append(doc.relative_to(ROOT).as_posix());row['stages']['integration']+=';862Field/Map/Town active complete journals all below33ms/no partialrows;all retained slow samples ledgered. Private/setup/loading costs exceedtargets and remain scoped unaccepted,not hidden.2s/native/whole-game/C3remain open.'
assert len(data['requirements'])==151 and sum(r['state']=='done' for r in data['requirements'])==61
p0=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in data['requirements']);assert p0==5
data['critical_path']['outstanding_p0']=p0
data['critical_path']['milestones']['L1']='Verified selected Town05/Map02/Field01 canonical construction/completefirstframe and one owned GameSession with Sound/Timing/retirement. Otherprofiles/native knownness remain open.'
data['critical_path']['milestones']['L2']='Actual guarded Title/production originalLoad/candidate rawreceipt before replacement/adoption/normalUnity action verified:Town05day0→1,Map02→Town/day0preserved,Field01minimap hide/restore/mode4day1preserved. Town/Mapphysicalentry confirmed;Fieldphysicalentry required.'
data['critical_path']['milestones']['L3']='Partial:selected genuine Town/MapMode/FieldMode ordinary continuation integrated. WorkshopMode STUDIO,VisualNovelMode/story/otherrepresentative states still open;not L3completion.'
data['critical_path']['first_concrete_failure']='None on corrected862selected Field/Map/Town action paths. Mandatory physical Field entry pending;WorkshopMode/VisualNovelMode/wholecorpus/native/persistence/writers and tens-of-seconds loading remain unsupported/unaccepted.'
data['session_status']='USER_ENTRY_GATE862:151known61scopedDONE90outstanding14blocked/5P0;90start+8new-8closed=90. Field01actualUnity/minimapaction and same-build Map/Town regressions pass,allcomplete slow rows ledgered. PhysicalFieldentry MUST;fullgraph/native/corpus/writing/2s/C3open.'
timings=proof['timings'];table='\n'.join('| '+r['name']+' | '+str(r['count'])+' | '+str(r['maximumMs'])+' | '+str(r['slow'])+' |' for r in active)
text=f'''# Original Field Mode restoration862

Authenticated original SAVE01 now resumes into the single canonical Field Mode graph through Title → Load Data, with a complete first Field verified before active replacement. Normal Unity input hides and restores the minimap; raw mode4/day1 remain unchanged. The same exact binary retains original Map02→Town/day0 and Town05day0→1. This is selected integration, not complete Save/Load acceptance.

## Source and implementation

The metadata-ranked save has2frames/292records/zero saved resource reloads; DAT SHAa4796b5146c1fa2357e969efeb403f183a4c96696620ca5855e41b7ec5fa6fdf. Pure854checks42Fieldcases and prepares3distinctcandidates without execution. Effective FIELD0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4 and SYSTEM45849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf prove rawmode4/literalField17735/idleC8@5284/publicfocus19bit8minimap. Prepared resume values are pre-source staging positions, not completed saved redirects.

Reuse existing canonical Field graphics preparation and admitted source/clock/input/movie-empty owner profile. Reached initialization families216/249,atomic1F4/1F5,DRAWOBJ215/230/231/1FB/203 and DRAWCH21D/208/217 now call the ordinary canonical handlers with strict operand knownness/destination/source/preparedvariant/owner/continuation guards. No placeholders, skipped instructions, invented state or new native collection. Existing full native fidelity requirements remain independent. The narrow Field UI profile pins slot1/hash and rejects other modes/rows/pages/profiles as before. Shipping writers remain disabled.

861firstFieldpassed, but action witness used ReferenceEquals with a separately parsed source and could not observe redraw.862matches authenticated live FIELD/offset/opcode;click/bit/newpublication/readiness requirements unchanged. Full failure artifacts are retained. The reviewer’s proposed missing disposal was rejected:using var c already covers exception cleanup. Two read-only reviews used explicitly selected fresh Luna/low; resolved assignment/context/input/cache counters are retained, not inferred cost/savings.

## Verification

Frozen862.NET8.0.403seven-stage batch passes Field9checks,Map28,caller240,boundary37 and Town/normalHost/guard regressions. Unity6000.5.8f1CodexLoad862A built once, then exact guarded Field/Map/Townplayers passed. Each traversed actual manual startup/productionLoad,pre-replacement receipt,candidate mutation and duplicate refusal,oldownerretirement/sameownedwindowdevicebind,normalUpdate and newGameSession/Sound/Timingretirement. Field first raw hash68dbb70c381c73510ece158f97018d41828c9bf66186d33a0256977226ce1bf8;settled4d60145e84744ed84d4c1fe814789af2db677720f4115239abd0afc5736a92c1. Both safe buffers hashed then inspected once: populated map,units,portrait/status,menus,gauges,turn6/30 and minimap. Idle animation phase differs; no native pixel/timing equivalence claim. Map/Town hashes equal prior verified853observations, reused without reinspection.

Every retained complete slow measurement, including failed861action and private/setup/loading, is in BudgetA and the frame ledger. Active measurements are complete journal rows, not an inferred native-present count:

| Run | Complete journal rows | Maximum ms | Above16.67ms |
|---|---:|---:|---:|
{table}

No active row reaches33ms;no partial rows. Private first-frame setup and loading costs exceedtargets. Field startup journal{timings['field']['titleReadyJournalMs']/1000:.2f}s;maximum oldTitle construction frame{timings['field']['maximumOldTitleFrameMs']/1000:.2f}s. These are diagnostics, not exact launch-to-controllability timing;the2srequirement remains open. Neverhide loading in a later active stall.

## Persistent checklist and unresolved dependencies

[Full checklist](SaveLoadChecklist.md), JSON and append-only history retain all151known requirements and separate implementation/component/integration/resumed-gameplay acceptance. Session starts90outstanding,discovers8(X16–X23),closes8atselectedintegration,ends90outstanding/61scopedDONE/14blocked/5P0. Unknown dependency-completeness rows and every older requirement remain; the full restoration graph is not established exhaustive. L3remaining Workshop Mode/Visual Novel Mode/otherstates,L4bounded corpus continuation,L5restart/save roundtrip,L6full UI/persistence/native acceptance,shipping writing/repeated loads/audio/input/resource/native fidelity/2s/C3 remain open. Partial integration does not close those parents.

## Current user entry and next action

Agent test:exact862headless and guarded Unity Field/Map/Townplayers pass;allretained measurements ledgered. Current User test **must**:run Play Original Saves Field Mode Development.cmd,choose Title → Load Data → first-page SAVE01(secondrow),then use the small minus button next to None at upper left to hide and restore the minimap. The loaded Field should be populated,show turn6/30 and remain controllable. Startup/loadstilltake tensofseconds;thisisphysicalentry/input,not2sacceptance. Userowns window/lifetime;agentscheck-only,neverlaunch/read user-only protected output. Existing853Map/Townlaunchers retained. Next actionable step:afterthismandatoryentrycheck,rank the authenticated zero-resource STUDIO saves and reconstruct one original Workshop Mode ordinary interaction through the same canonical graph.
'''
with doc.open('x',encoding='utf-8') as f:f.write(text)
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
paths=[doc,OUT/'selected-integration-A.json',OUT/'adopted-field-profile-A.json',OUT/'user-launcher-check-A.json',OUT/'frame-observation-A.json',OUT/'ViewA/provenance.json',OUT/'BudgetA/execution.json',OUT/'VerifiedA/execution.json',OUT/'retained-failure-inventory-A.json',OUT/'changed-runtime-sources-A.json',ROOT/'Tools/Artifacts/Save860/delegation-review-A.json',ROOT/'Tools/Artifacts/Save854/delegation-review-A.json',ROOT/'Tools/Artifacts/Save854/user-confirmation-A.json']
paths += [ROOT/path/'execution.json' for path in proof['runs']]
create('component-result-A.json',dict(status='PASS_SELECTED_ORIGINAL_FIELD_MAP_TOWN_INTEGRATION',metrics=dict(known=151,scopedDone=61,outstandingStart=90,outstandingEnd=90,new=8,closed=8,blocked=14,P0=5),activeBudgets=active,evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths],limits='Physical originalFieldentry mandatory. Complete restoration dependencygraph not established;native/corpus/WorkshopMode/VisualNovelMode/repeatedLoad/persistence/writers/2s/C3 remain open. OriginalMap physicalentry confirmed byuser.'))
manifest=OUT/'component-result-A.json'
scope='862: originalField01 restored through independently verified candidate before replacement;normalUnity minimap toggle/restore/mode4day1preserved/allownerretirement. SamebinaryMap02→Town andTown05day0→1pass.151known61scopedDONE90outstanding14blocked5P0;session8new8closed.'
limits='Physical Field entry MUST. Fullgraph/native/corpus/WorkshopMode/VisualNovelMode/repeatedUI/persistence/writers/2s/C3open;startup/loadingstilltensofseconds. ActiveField/Map/Townallbelow33ms/allretainedslowrowsledgered.'
meta=read(ROOT/'Doc/ProjectProgress.metadata.json')
meta['boundaries'].append(dict(id='Save862 original Field Mode continuation',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing ordinary native surface/rawrecord/atomic handlers reused within guards;no newcollection/fullnativepromotion.',oracle='Independent saved rawmode4/day1/source/caller/readiness and authored minimapbit/newpublication;changedcandidate/duplicate refusals.',managed='Frozen862seven affected stages;Field9,Map28,caller240,boundary37,Town/normalHost/guard pass.',unity='Exact862A guarded Title/originalField01/minimap toggle-restore and Map/Townregressions/replacement/windowbind/allhostretirement.',production='Persistent Field command pins exact verified862binary/proofs,check-onlypasses;existing853Map/Townwrappers retained. Shippingwriters/unsupportedprofiles refused.',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save862 original Field Mode integration',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n')
    p.write_text(first+'\n\nCodex862 (2026-10-30): '+scope+' '+limits+' See Doc/CanonicalRestoreField862.md. CurrentUsertestMUST:Play Original Saves Field Mode Development.cmd→Title→LoadData/firstpageSAVE01(secondrow)→minimap minus hide/restore. Next:aftermandatoryentrycheck,original Workshop Mode STUDIO rankedfixture and ordinaryinteraction.\n'+rest,encoding='utf-8')
print('SEALED862:151known61scopedDONE90outstanding14blocked5P0;session8new8closed. MandatoryphysicalFieldentry;fullgraph/native/corpus/writing/2s/C3open.')
