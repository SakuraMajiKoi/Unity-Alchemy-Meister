"""Close only the selected saved-source initialization integration target."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save814'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
assert read(OUT/'VerifiedA/execution.json')['status']=='PASS_PARTIAL_CANONICAL_RESTORE'
for pin in read(OUT/'HeadlessA/intent.json')['sources']:assert sha(ROOT/pin['path'])==pin['sha256']
for mode in ('preloads797','town811'):
    row=read(OUT/'VerifiedA'/mode/'restore-calls791.json')
    assert row['stop']=='SequenceComplete806' and row['NativeRestoreMarkers806']==2 and row['CompletionWrite59398'] and row['sequencePhase']=='Complete'
playerRoot=ROOT/'Tools/Artifacts/Frontend576/CodexLoad814PlayerA';player=read(playerRoot/'execution.json')
assert player['status']=='PASS_ACTUAL_CALLER_PRIVATE_RESTORATION' and player['ownedProcessRetired'] and not player['changedPins']
assert player['boundary']['restore']['offset']=='1844' and player['boundary']['restore']['executed']=='304123'
log=(playerRoot/'Player.log').read_text(encoding='utf-8-sig')
assert 'CANONICAL_RESTORE806_MARKERS count=2 appendQueued=3 appendActivated=3 appendPending=0 phase=Complete' in log
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T19-14-37-01a183b8-9fc7-7ee2-898b-4f7f5b157173.jsonl')
models=[];usage=None
for n,line in enumerate(rollout.open(encoding='utf-8'),1):
    item=json.loads(line);p=item.get('payload',{})
    if item['type']=='turn_context':models.append(dict(line=n,model=p.get('model'),effort=p.get('effort')))
    if item['type']=='event_msg' and p.get('type')=='token_count' and p.get('info'):usage=dict(line=n,info=p['info'])
assert models and all(p['model']=='gpt-6-luna' and p['effort']=='low' for p in models)
create(OUT/'delegation-review-A.json',dict(requestedModel='gpt-6-luna',requestedEffort='low',contextInheritance='none original spawn;focused same-task followup',session=str(rollout),observed=models,usage=usage,scope='Read-only normal/restore owner comparison and concrete missing ordinary caller frame chain. Primary independently read relevant source. No edits/tests/native/backend or cost/savings claim.'))
doc=ROOT/'Doc/CanonicalRestoreSourceCompletion814.md'
with doc.open('x',encoding='utf-8') as f:f.write('''# Saved-source initialization completion811–814

The exact guarded Unity814A actual Title/Town05 route completes both actually reached saved-source AE markers: SYSTEM4 initialization, saved root redirect, TOWN initialization and saved TOWN redirect. It executes304123initialization instructions,129prepared ordinary sources,three retained helpers and all three append callbacks. It finishes at TOWN@1844/opcode71 with phaseComplete, no auxiliary frames and native completion59398 written. The observed Title caller stays unchanged; all private owners retire. This closes V07 only at its selected integration target. It is not ordinary resumed gameplay, all-corpus/native fidelity or active-session replacement.

The frozen814 component separately completes the genuine metadata-ranked Map Mode save at ALLMAP@2468/opcode71 and Town05 at1844/71. Both have two markers, exact cutoff/current-context agreement, drained append queues and retained final callback context. Caller constructor/shared-map/music state is synthetic in these component cases. The actual Unity case uses the real Title caller/catalogue/input/audio observation. L1 remains incomplete because complete interactive owner/caller readiness is still unproved; L2–L6 remain unaccepted.

811 extends the already-proved fresh local banks to authored string-pointer creation and assignment: destinations14 only within the current owned bank, bases5/B or already-authored14 and known string targets. Global/saved raw pointer tags6/8 do not gain inferred addresses. Native61/12C/63 dispatch still uses existing canonical pointer handlers, preserving aliases.812 adds bounded known integer-array fills through existing2D8 and actual native1AD save-frame publication; no writer is enabled.813/814 join same-kind authored pointer copies with the existing715contract.

For native85, admitted historical455130/454D50/453890 prove the empty-D24 path clears the D24/D34 vectors, preserving cursor/group/layout/glyph fields and allocation capacity. The restoration executor now mutates the actual ADV history owner. It does not use the legacy render-queue-counter interpretation. Nonempty D24 requires unproved453240/4532D0 cleanup and refuses before mutation. Separate post-boundary component checks prove empty-history cursor/group preservation and nonempty-text refusal using only opaque synthetic text; no protected text is emitted. Ordinary legacy opcode85 remains outside this new scoped integration.

Native source and helper evidence is reused, not newly collected.715already proves same-kind fresh string/integer aliases;42B9C0 proves native fill order and marker7;4172F0 proves actual current-context save-cutoff publication and marker1. Darkshade/OpenMaid labels/paths are consulted as hypotheses. Effective TOWN and INIT2 metadata identities remain as810; no Readable mismatch is used for execution. Failed813build CS0841 inserted a test assertion before entry declaration;814moves only that assertion after source execution. Frozen runtime813/814is unchanged. Full failed source/stdout/stderr/automatic and correction records remain. No verifier ran after the failed build.

Concrete next owner dependency exposed by V07: ordinary StepFrame opcode2 consults _externalFrames, not NativeLoadParent57FEC/SavedResumeByte717. The completed restore currently leaves that external stack empty at slot1, so it would finish rather than return to saved root. V08 is promoted fromP1 toP0 with this exact source-established safety dependency. The original requirement is retained, not replaced. A complete ordinary caller chain must bind the already recovered script/resume/local/entry/input aliases through the existing canonical return mechanism; unknown flags or wait modes must not be invented.

The other immediate R02 dependency is the same interactive canonical owner/movie/frame contract: restore already owns VM/core/device/range/queue/wait/input/clock/Sound/fonts/Frames, but no full GameSession owner or Movies attachment. The ordinary movie attachment is root-only; add a separately proved restore attachment rather than weakening it or assuming false movie/copy signals. First-frame resource/script/text preparation, input/audio/movie readiness, complete VM pass before publication, clock epochs, final verification and retirement remain required. These are refinements of existing V08/R02/X06/I01 requirements; no new whole row is invented.

The fresh-context explicit Luna/low read-only reviewer identified these owner gaps; all recorded child turn_context identities remainLuna/low. Requested/observed model, fresh context mode and reported input/cache counters are retained separately. Review is source-level, not native/runtime acceptance. The primary owns integration and independently verified the actual source branches.

FB-101 records1413complete rows,8over16.67ms,3at/above33ms,max102.631ms,0partial. This is mixed Title/setup/terminal diagnostic evidence, not representative resumed-gameplay or full2s readiness. All thresholds remain open. No protected captures/text/voices, original writes, global input/focus or unguarded player launch.

Checklist version102 preserves all133rows/four stages:42scopedDONE/91outstanding/15blocked/8selected-routeP0. Session92start+1new(A22)-2closed(V06,V07)=91. This batch0new/1closed; V08promotion offsets the P0 reduction. V07closure is actual selected Title/Town05 complete source initialization, with Map Mode component confirmation; unsupported profiles/full corpus/native/gameplay acceptance remain explicit. The full restoration graph remains version22 and completeness unknown. Remaining unknown families include ordinary caller/control lifecycle, first full frame/resource/history/font/device/audio/movie/input readiness, asynchronous errors/retirement, all producer persistence, saving/restart reload, full corpus and native/Unity/user/performance acceptance.

Agent test: frozen814 genuine Map Mode/Town05 source completion and affected pointer/history/guard tests; exact Unity814AactualTitle/Town05 complete source sequence/caller unchanged/retirement. Current User test optional: existing709C Workshop Mode System Save/Load listing and return only; no new playable loader. Next actionable step: join the proved saved caller chain and restore-specific canonical movie/interactive owners, verify the complete candidate outcome, then attempt its first ordinary frame without replacing the Title session.
''')
data=read(ROOT/'Doc/SaveLoadChecklist.json');assert data['document_version']==101;data['document_version']=102
scope='814actual guarded Title/Town05completes both saved-source AE/redirects,304123instructions/129ordinary sources;Map component complete. No ordinary frame/adoption.'
for row in data['requirements']:
    if row['id'] in ('V07','V08','R02','I01','I02','R15','M05','M06','X06','A16','A22'):
        row['evidence'].append(doc.relative_to(ROOT).as_posix())
        row['stages']['implementation']+=';811–814owned fresh local string pointers/assignment/copy,bounded fill,actual1AD and proved empty-text native85history clear;raw pointers/nonempty cleanup remain refused.'
        row['stages']['component']+=';frozen814metadata-rankedMap and pinnedTown05eachcomplete2actualAEwithcutoff/current-context/completionwrite agreement;33selected checks each plus affected guards/callback/source. Synthetic caller/shared profile;not gameplay/adoption.'
        row['stages']['integration']+=';'+scope
    if row['id']=='V07':
        row['state']='done';row['completion_scope']='Selected integration target:actual Unity814ATitle/Town05complete2saved-source initializations/AE/redirects;genuineMapcomponentcomplete. Not whole-corpus/native fidelity/ordinary gameplay;all later stages and unsupported profiles retained.'
    if row['id']=='V08':
        row['selected_route_priority']='P0';row['priority_scope']+=';814source-established blocker:ordinary opcode2requires_externalFrames;restored cutoff1hasempty stack and wouldfinishinstead ofreturning to savedroot. Reconstruct exact evidenced caller chain before ordinary execution.'
        if 'V07' not in row['revealed_by']:row['revealed_by'].append('V07')
        row['stages']['implementation']+=';Concrete814audit:NativeLoadParent57FEC/SavedResumeByte717 are not read by ordinary opcode2. Full saved caller chain still missing.'
    if row['id']=='R02':
        if 'V07' not in row['revealed_by']:row['revealed_by'].append('V07')
        row['stages']['implementation']+=';814actual source sequence complete;full interactive owner and restore-specific movie attachment/root guard,first-pass readiness/outcome/retirement remain P0 dependencies.'
    if row['id'] in ('E02','E03','E05'):row['stages']['integration']+=';814FB1011413complete/8slow/3>=33/max102.631ms/0partial;no gameplay/2s/33ms acceptance.'
data['critical_path']['first_concrete_failure']='Both source initializers complete. Ordinary StepFrame opcode2needs missing saved external caller chain(V08promotedP0);full interactive/movie attachment/readiness(R02)also required before any candidate ordinary frame/adoption. Current StepFrame correctly refuses.'
data['critical_path']['milestones']['L1']='incomplete;actual Title/Town05 complete saved-source sequence and Map component verified;ordinary caller/interactive/movie/readiness owner join still pending'
data['session_status']='ACTIVE:814actualTitle/Town05complete2saved-sourceAE;Mapcomponentcomplete. V07selectedintegrationclosed;133known42DONE91outstanding15blocked/8P0(V08promoted). Session92start+1new-2closed=91;batch0new/1closed. L1incomplete/L2–L6unaccepted/fullgraphunknown;continue caller/movie/frame ownership.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(data,indent=2)+'\n')
proofs=[doc,OUT/'VerifiedA/execution.json',OUT/'VerifiedA/preloads797/restore-calls791.json',OUT/'VerifiedA/town811/restore-calls791.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad814A/execution.json',playerRoot/'execution.json',OUT/'CodexLoad814PlayerA-slow-frames.json',OUT/'delegation-review-A.json',ROOT/'Tools/Artifacts/Save813/HeadlessA/failure.json',OUT/'oracle-placement-correction-A.json']
manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SELECTED_SOURCE_SEQUENCE_INTEGRATION',metrics=dict(total=133,done=42,outstandingStart=92,outstandingEnd=91,new=1,closed=2,blocked=15,P0=8,batchNew=0,batchClosed=1),closed=['V07 selected integration'],evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in proofs]))
meta=read(ROOT/'Doc/ProjectProgress.metadata.json');limits='L1incomplete/L2–L6unaccepted;ordinarycaller/movie/interactive readiness/firstframe/outcome/adoption/persistence/saving/native/2s/33ms/C3open;graph22unknown. FB1013>=33max102.631ms;internal814A/user709Cunchanged.'
headline=scope+' V07selectedintegrationclosed;133known42DONE91outstanding/8P0;batch0new/1closed,V08promotedP0.'
meta['boundaries'].append(dict(id='Save814 complete saved-source initialization',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=headline,stages=dict(native='Existing pointer/fill/history/1AD/AE/Data proofs reused;no new collection',oracle='Actual source-marker count/order/cutoff/current aliases/caller/retirement;not independent resumed-gameplay oracle',managed='Frozen814Map/Townsourcecomplete;813test compile error corrected without runtime change',unity='Fresh814AactualTitle/Town05complete2AE,304123instructions;callerunchanged/ownersretired',production='Development-only;ordinary candidate frames/adoption/shippingwrites blocked',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save814 complete saved-source sequence',scope=headline+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n');p.write_text(first+'\n\nCodex814 (2026-10-28): '+headline+' '+limits+' See Doc/CanonicalRestoreSourceCompletion814.md. Next:saved caller chain+restore movie/interactive owner/readiness,then first ordinary frame;no routine final stop.\n'+rest,encoding='utf-8')
print('SEALED814 V07selected integration closed;102checklist/91outstanding/8P0;session1new/2closed. Continue ordinary owner integration.')
