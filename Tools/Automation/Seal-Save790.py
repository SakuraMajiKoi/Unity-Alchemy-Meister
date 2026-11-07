"""Seal scoped788-790 integration; retain every checklist row and proof level."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save790'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
head=read(OUT/'VerifiedA/execution.json');unity=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad790A/execution.json');player=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad790PlayerA/execution.json')
assert head['status']=='PASS_PARTIAL_CANONICAL_RESTORE' and unity['status']=='PASS' and player['status']=='PASS_ACTUAL_CALLER_PRIVATE_RESTORATION'
assert player['ownedProcessRetired'] and not player['changedPins'] and player['boundary']['restore']['offset']=='1644'
for p in read(OUT/'HeadlessA/intent.json')['sources']:assert sha(ROOT/p['path'])==p['sha256']
doc=ROOT/'Doc/CanonicalRestoreSession790.md'
with doc.open('x',encoding='utf-8') as f:f.write("""# Canonical restore session integration788–790

The actual guarded Unity Title-load caller now creates a private canonical session around the genuine saved VM, registry and graphics manager. It executes the complete authored CALLBACK_LOAD, returns normally into saved SYSTEM4 and advances its initialization through byte1644/opcode3. The caller's observed state remains unchanged; private Sound, Timing, device and input alias owners retire. No candidate is adopted or allowed ordinary StepFrame.

788 clones all40×33callback targets, per-context scans/counts, shared mask/latch and the existing versioned pure device packet. It joins the saved VM/records/view state to the existing canonical physical device, range, queue, creator, writer, ADV and wait owners. The configured matrix comes from a caller witness, never an assumed restore identity. Entering callback/source banks are individually cleared. Sound uses the same recorded clock and typed real PCM voice receiver. The old default B7/ordinary-execution guards remain.

789 reuses canonical UI image/font preparation and handlers to execute authored source image load, nine layout resets, wait indicator, font state and record ranges through1604/1A3. The font constructor profile is fresh and explicit; this is not proof of warm native font preservation.790 joins observed shared-map restore/store operations and the actual Title snapshot. After shared configuration selection, the next concrete P0 is authored call-script3 at1644; no source initialization or saved PC was skipped.

Agent tests: frozen788A reached644/1F9;789A reached1604/1A3;790A repeats affected private graph/callback/Sound/input/terminal/boundary/guard checks. The snapshot fixture verifies1369logical state checks, not gameplay. Actual Unity6000.5.8f1 build CodexLoad790A passed context/license, fresh marker/output and unchanged source/protected pins. Its hidden guarded input-only Title slot5 run reached1644/3 with actual caller, executed callback return and nine block resets; owners retired and no saved input changed. Component Map Mode uses a canonical-constructor/SYNTHETIC music caller witness; actual Title integration uses the genuine TOWN save05 and actual running caller. These scopes are distinct.

Verified scoped closure V06: complete CALLBACK_LOAD and its authored return at its original integration target for the selected admitted route. This does not close V07(saved-source AE/init), R02(whole session), A16(native preservation), I01–I04(live input/handover), X06/X09(font/frame), R15(full clock persistence), gameplay, saving or C3/native equivalence. All other requirements and stages remain. L1 remains incomplete; L2–L6 unaccepted.

Retained failures:788runner spelled the boundary mode incorrectly after two successful physical stages; fresh verificationB corrected only the option and ran remaining checks on the same binary. All failed logs/source/binaries remain. Path-discovery mistakes are recorded. A Luna review found that partial construction failure could leave the VM referencing retired device owners:790 marks failed/retired candidates terminal before device retirement. Its regression covers terminal construction refusal and post-retirement execution rejection; it is not full allocation/error/native cleanup proof. Duplicate construction refuses before quarantining an existing graph.

Frame ledger FB-098 records1774complete rows,5over16.67ms,3at/above33ms,max143.167ms,0partial rows. The measured private preparation/construction/callback/source-prefix/retirement interval was520.526ms; it is not total load readiness. Startup, full load/jingle-transition2s, hard33ms and C3 remain unaccepted. No new saved-frame pixels or protected capture; no user launcher changed.

Dependencies whose completeness remains unknown: full saved-source initialization/temporary call contexts/preload hooks and AE; warm font/catalog/history and raw device preservation; actual first saved-frame resource/movie/queue/audio readiness; GameSession/input/publication handover; failure/retirement under asynchronous work; full producer persistence and writer/restart reload. The existing restoration graph stays version22 and explicitly incomplete; generic adjacent frontiers are not automatic P0. No native collection was run.

Session783 cumulative metrics:92outstanding at start +1new(A22) −1closed(V06)=92outstanding;133known/41scopedDONE/15blocked/8selected-routeP0. This788–790batch discovers0new whole rows and closes1. The known execution boundary moved from21B@76 to3@1644; the demonstrated critical path shrank, but one successful load/gameplay is still pending.

User test optional: existing verified709C listing/menu smoke only; there is no new user-playable loader. Next actionable step: implement the actual setup-script calls from the restored source using canonical temporary context/local-bank/return ownership, then reach AE and verify an ordinary interaction before replacement.
""")
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==98
d['document_version']=99
for r in d['requirements']:
    if r['id'] in ('V06','V07','I01','I02','R02','R15','A16','A22','X06','X09'):
        r['evidence'].append(doc.relative_to(ROOT).as_posix())
        r['stages']['implementation']+=';788–790same saved VM/registry canonical device/input/ADV/UI/font/recorded Sound/raw-clock graph,complete callback return,shared configuration throughSYSTEM4@1644/3;failed/retired graph terminal. No normal frame/adoption.'
        r['stages']['component']+=';frozen788A/789A/790A physical private graph/input/callback/source/37boundary/13guard checks;1369snapshot checks;constructor/music witness synthetic for Map Mode;terminal refusal/retirement guarded.'
        r['stages']['integration']+=';790Aactual guarded Unity Title→genuine Town05 private canonical graph/callback return/source@1644/3,nineblockresets,observedcallerunchanged,privateownersretired. Not full restored frame, warm native font/caller preservation or adoption.'
    if r['id']=='V06':
        assert r['state']=='unfinished' and r['target_level']=='integration'
        r['state']='done'
        r['stages']['implementation']+=';complete selected CALLBACK_LOAD executes existing canonical handlers throughactualreturn;historical12instruction/B7frontier superseded within this route.'
        r['stages']['integration']+=';DONE at original callback integration target for selected admitted Town route;Map Mode component path also reaches return. V07/R02/A16/X06/I01/R15 and full native/gameplay acceptance remain independent.'
    if r['id'] in ('E02','E03','E05'):
        r['stages']['integration']+=';790FB0981774complete/5slow/3>=33/max143.167ms/0partial;520.526msprivateinterval not totalreadiness;2s/33msgates remain.'
d['critical_path']['first_concrete_failure']='Actual Title/genuine Town05: saved SYSTEM4 authored external call3@1644 after complete callback return,real canonical device/input/ADV/UI/font/Sound/Data/shared prefix; temporary call/local-bank/return owners not yet admitted.'
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['milestones']['L1']='incomplete;actual Title→private saved canonical owner graph and callback/source prefix through1644/3 verified;temporary calls/AE/readiness and full GameSession join pending'
d['session_status']='ACTIVE critical-path implementation:790closesV06callback integration for selected actual Title/Town route;133known41scopedDONE92outstanding15blocked/1newA22-1closedV06/8P0. L1incomplete;L2–L6unaccepted. Fullgraphcompletenessunknown,allpriorrequirements retained. Continue source call contexts/AE,then ordinary action before adoption. No routine final.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,raw in [
('lookup-final','788–790 attempted nonexistent Sys4Vm.NativeSaveValueAliases714.cs and rg literal Tools/Automation/* under PowerShell (OS123). Correct existing files discovered with rg --files; no reference writes or implementation inference.'),
('retired-owner-review','Luna identified construction-failure disposal leaving incomplete candidate references to retired device graph. Primary confirmed mutation-before-construction-completion.790 adds terminal failure and retirement before disposal;duplicate factory admission refuses before touching existing graph. Old789evidence retained,not promoted to failure-path acceptance.')]:
    p=OUT/(name+'-A.json');create(p,dict(status='RETAINED_WORKFLOW_OR_REVIEW_FAILURE',raw=raw))
    h['record_failure'](ROOT,dict(test='Save790 '+name,build='789A source review/790 correction',subsystem='native-save-load',classification='Workflow or ownership correction',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
log=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T12-54-06-01a1825c-4187-7f50-bf82-9fb404fc1961.jsonl')
models=[];usage=[]
for n,line in enumerate(log.read_text(encoding='utf-8').splitlines(),1):
    v=json.loads(line);p=v.get('payload',{})
    if v['type']=='turn_context':models.append(dict(line=n,model=p.get('model'),effort=p.get('effort')))
    if v['type']=='event_msg' and p.get('type')=='token_count':usage.append(dict(line=n,info=p.get('info')))
assert models and all(x['model']=='gpt-6-luna' and x['effort']=='low' for x in models)
delegation=OUT/'delegation-review-A.json'
create(delegation,dict(requestedModel='gpt-6-luna',requestedEffort='low',contextMode='none at original spawn;focused continuation of same verified isolated restoration session;no full primary history',observed=models,reportedUsage=usage,source=str(log),scope='Isolated788callback snapshot implementation(no child build/test), then boundedread-only789owner review;primary reviewed child edits and corrected terminal lifetime finding. No model self-report/routing/backend/cost inference.'))
manifest=OUT/'component-result-A.json'
proofs=[doc,OUT/'VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save789/VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save788/VerifiedB/execution.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad790A/execution.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad790PlayerA/execution.json',OUT/'CodexLoad790PlayerA-slow-frames.json',delegation]
create(manifest,dict(status='PASS_SELECTED_CALLBACK_INTEGRATION_SOURCE_PREFIX',scope=doc.relative_to(ROOT).as_posix(),metrics=dict(known=133,done=41,outstandingStart=92,outstandingEnd=92,new=1,closed=1,blocked=15,P0=8),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in proofs]))
m=read(ROOT/'Doc/ProjectProgress.metadata.json')
scope='788–790actual guarded Title/Town05→same saved VM/registry canonical device/input/ADV/UI/font/Sound/rawData;complete callback return/sourceprefix1644/3;V06selectedintegration closed.133known41DONE92outstanding/1new-1closed/8P0.'
limits='L1incomplete/L2–L6open;temporarysetupcalls/AE/fullsession/nativepreservation/fonts/liveinput/frame/adoption/persistence/writing/2s/33ms/C3unaccepted;FB0983>=33max143.167ms;fullgraphunknown. Internal790A,user709Cunchanged.'
m['boundaries'].append(dict(id='Save790 canonical callback integration/source initialization',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing canonical layout/font/image/input/callback/Data/source proofs reused;no new native collection',oracle='Authored source sequencing,phase/owner/caller unchanged assertions;no independent native resumed-gameplay oracle',managed='Frozen790A physical private graph/terminal/input/callback/boundary/guard',unity='Fresh790Aexactguarded actualTitle caller/Town05 prefix1644/3;ownersretired',production='Development-only;incomplete candidates terminal onretirement;ordinaryexecution/adoption/shippingwrites blocked',acceptance=limits),blockers=limits))
m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save790 selected callback integration',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n')
line='Codex790 (2026-10-28): '+scope+' '+limits+' See Doc/CanonicalRestoreSession790.md. Next:canonical temporary call contexts/localbanks/returns for actual source3@1644,thenAE/ordinaryaction before replacement. No routinefinalstop.'
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+line+'\n'+rest,encoding='utf-8')
print('SEALED790: V06 selected integration closed;92outstanding/1new-1closed/8P0;actualTitle source3@1644;L1stillopen.')

