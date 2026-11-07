"""Persist797–810 actual source-AE integration without closing gameplay gates."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save810'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,data):
    with p.open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
assert read(OUT/'VerifiedA/execution.json')['status']=='PASS_PARTIAL_CANONICAL_RESTORE'
player=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad810PlayerA/execution.json')
assert player['status']=='PASS_ACTUAL_CALLER_PRIVATE_RESTORATION' and player['ownedProcessRetired'] and not player['changedPins']
assert player['boundary']['restore']['offset']=='108' and player['boundary']['restore']['opcode']=='61'
for pin in read(OUT/'HeadlessA/intent.json')['sources']:assert sha(ROOT/pin['path'])==pin['sha256']
log=(ROOT/'Tools/Artifacts/Frontend576/CodexLoad810PlayerA/Player.log').read_text(encoding='utf-8-sig')
assert 'CANONICAL_RESTORE806_MARKERS count=1 appendQueued=3 appendActivated=3 appendPending=0 phase=InitializingFrame' in log
doc=ROOT/'Doc/CanonicalRestoreSourceMarkers810.md'
with doc.open('x',encoding='utf-8') as f:f.write('''# Canonical saved-source markers797–810

The exact guarded Unity810A actual Title/Town05 route executes103607 saved-source initialization instructions, drains all three actual mounted append callbacks, crosses SYSTEM4's actually reached AE marker and enters TOWN at its authored entry. It now stops at TOWN@108/opcode61's string-pointer operation. The observed Title caller remains unchanged and private owners retire. The genuine Map Mode fixture separately reaches ALLMAP@2456/opcode85 after its root AE, pointer setup, stable key sort, voice activity update and authored BGM change. Its canonical constructor/shared-map/music caller is synthetic; this component result is not actual Title preservation.

797–798 copy only the observed constructor key/encoded-zero/static callback kind into an independent guard. A rejected guard is checked exactly once before retained-source VFS/cache/local allocation. The failed candidate is terminal. Three authored opcode6 helper contexts retain native parent/entry/history/local ownership. Unknown guards remain refused.799–801 reuse shared-canvas/image/fill/index/copy services; saved/global raw pointers stay unadmitted.

802 snapshots actual mounted namespaces and an explicitly observed idle host scheduler. Unknown/nonidle packets refuse. The canonical host dispatcher queues the complete batch, loads positive callbacks in slot37 and dispatches the next immediately at each -10 return. Fresh local owners and exact external-frame chains are joined to the same saved VM. Nested ordinary calls return through the existing canonical service; the final host context remains retained.803/804 admit bounded known-scalar bit operations using existing native contracts/handlers. No native error/default is invented.

806 executes only an actually reached zero-operand AE in the current saved source, with no auxiliary frames or pending callbacks.713/717 perform source-bound saved code-before-block redirection and next-source entry. Each next source's Data/431090 completion uses the existing owned raw clock transaction outside the integer-execution lease. Final sequence completion has a distinct blocked diagnostic result; StepFrame/adoption remain refused.807 joins authored pointers in the already-proved fresh local pointer bank of each saved source.808 reuses the canonical stable signed unchecked pair-key sort after known bounded/disjoint-range admission.809–810 reuse the native pure72098/72094 activity gate and private canonical nonforced BGM/voice-volume service. No protected voice playback is added.

Evidence includes successful frozen798/799/801/802/804/806/807/808/809/810 component runs.806–808 retain full affected717/718/source/boundary/guard regressions.809/810 focus on the reached route, rejected/missing guards, callback/voice/raw clock and quarantine; unchanged broad dependency evidence is reused by scope, not reported as fresh810 tests. Actual Unity810A uses6000.5.8f1 and the guarded build/license/source/protected/binary checks; actual caller catalogue copy has0fresh native calls and487observed calls. Three helper loads,116ordinary prepared sources and one root marker are logged. It does not prove resumed gameplay, full warm native ownership or a GameSession adoption permit.

Retained failures:797preload preparation-before-guard review defect corrected798;800wrong helper signature and verifier invoked after failed build corrected801;803host retention test wrongly used the opcode006-preload accessor, corrected804 without runtime change;805original INIT2 Readable hash correctly refused, matching patched source used in fresh805B;807artifact parent absent before any compiler launch, created by807B before first compilation. All read-only failed filename/path lookups are recorded. Failed source/build/log/oracle artifacts remain. No unchanged failed execution ran more than twice.

Native85's existing legacy counter/comment is insufficient for canonical history clearing. Reused455130 shows the text/history vectors, not render queues; Darkshade/OpenMaid's history label is closer but not proof. The selected empty-text-history branch can reuse the canonical ADV owner; nonempty text-record cleanup remains conditional/unproved. Actual TOWN61@108 uses destination14 and base5, a string pointer, not a missing global-integer allocation.715 already proves the fresh string/pointer owner; extend admission rather than invent values. These are refinements of V07/X06/R02, not new whole checklist rows.

Native evidence is reused from the admitted historical/current inventory, with source/image/file/manifest checks. No new native collection or graph-completeness claim. Effective INIT2 a60b27687b52d51c06ecfb1371e3aea7393b45a21612bb3715992ef2970925f8 matches ENG_Patched/patch; original5e493218... is not used for effective offsets. TOWN entry metadata matches a1e9acb0fdb07b5bc9bd1b1b3fdfed967eb6cf2e1b42f3253cc528fde6412c0e. MCP identity remains catalog1d3687d9.../image977923a7.... Bounded read-only review's recorded model remains explicit Luna/low; no concrete append alias/order defect was found. Input/cache counters and model provenance are retained; no backend/cost claim.

FB-100 contains1924complete rows,6over16.67ms,3at/above33ms,max108.743ms,0partial. This is mixed guarded Title/setup/terminal diagnostic evidence, not representative resumed-gameplay or complete2s readiness. No protected captures/text/voices, global input/focus, original writes or unguarded user launch.

Checklist version101 retains133known/41scopedDONE/92outstanding/15blocked/8selected-routeP0. Session92start+1new(A22)-1closed(V06)=92; this batch adds0/closes0whole requirements. L1 remains incomplete; L2–L6 unaccepted. The known critical path shrank from root6@2080 to next saved-source initialization. Completeness unknown: remaining source initialization/markers, full session/readiness/frame/input ownership, warm font/history/device/audio preservation, asynchronous failure/retirement, producer persistence, canonical writing/restart reload and full native/Unity/user/performance acceptance. These remain explicit and are not all automaticP0.

Agent test: exact frozen component routes plus actual guarded Unity Title/Town05 to61@108, caller unchanged/owners retired. Current User test optional: existing709C Workshop Mode System Save/Load listing and return only; no new user-playable loader. Next actionable step: batch fresh local string pointers/assignments and pristine ADV history clearing, then advance TOWN/Map Mode initialization through their next actually reached markers before ordinary gameplay/adoption.
''')
check=read(ROOT/'Doc/SaveLoadChecklist.json');assert check['document_version']==100
check['document_version']=101
for row in check['requirements']:
    if row['id'] in ('V07','I01','I02','R02','R15','A16','A22','X06'):
        row['evidence'].append(doc.relative_to(ROOT).as_posix())
        row['stages']['implementation']+=';797–810observed constructor guard before preparation,three retained helpers,actual mounted append FIFO/slot37 return,fresh saved-source local pointers,bounded sort/activity/BGM and actually reached AE/source/Data transitions. Normal frames/adoption remain blocked.'
        row['stages']['component']+=';frozen810 genuine Map Mode source initialization crosses root AE toALLMAP@2456/85;constructor/shared-map/music caller synthetic. Full806–808dependency proofs reused;810affected guard/callback/source/quarantine checks pass.'
        row['stages']['integration']+=';exact guarded Unity810AactualTitle/Town05:103607source instructions,three helper/append callbacks,one actual rootAE→TOWN@108/61(string pointer),callerunchanged/privateownersretired. No full source sequence/frame/gameplay/adoption acceptance.'
    if row['id'] in ('E02','E03','E05'):row['stages']['integration']+=';810FB1001924complete/6slow/3>=33/max108.743ms/0partial;not fullreadiness or resumed-gameplay acceptance.'
check['critical_path']['first_concrete_failure']='Actual Title/Town05 crosses rootAE;TOWN@108/61 string-pointer destination14/base5 requires fresh local string-address admission. Map component separatelyALLMAP@2456/85 requires native ADV history clear;legacy render-counter comment is insufficient.'
check['critical_path']['milestones']['L1']='incomplete;actual Title/private saved graph,three helper/append callbacks and rootAE→TOWN verified;remaining saved-source initialization/full GameSession/readiness pending'
check['session_status']='ACTIVE:810actualTitle/Town05rootAE→TOWN108/61;Map component→ALLMAP2456/85.133known41DONE92outstanding15blocked/8P0;session92start+1new-1closed=92;batch0new/0closed. L1incomplete/L2–L6unaccepted/fullgraphunknown. Continue strings/history/next markers.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(check,indent=2)+'\n')
proofs=[doc,OUT/'VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save806/VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save807/VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save808/VerifiedA/execution.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad810A/execution.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad810PlayerA/execution.json',OUT/'CodexLoad810PlayerA-slow-frames.json',OUT/'delegation-review-A.json',OUT/'native-085-reuse-A.json',OUT/'native-085-children-reuse-A.json',OUT/'town-entry-metadata-A.json']
manifest=OUT/'component-result-A.json'
create(manifest,dict(status='PASS_ACTUAL_ROOT_AE_TO_NEXT_SAVED_SOURCE',metrics=dict(known=133,done=41,outstandingStart=92,outstandingEnd=92,new=1,closed=1,blocked=15,P0=8,batchNew=0,batchClosed=0),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in proofs]))
meta=read(ROOT/'Doc/ProjectProgress.metadata.json')
scope='797–810actual guarded Title/Town05 executes103607source instructions,three helper/append callbacks and actual rootAE→TOWN108/61;Map component→ALLMAP2456/85.133known41DONE92outstanding/8P0;batch0new/0closed.'
limits='L1incomplete/L2–L6unaccepted;strings/history/remainingAE/fullsession/warmownership/input/frame/adoption/persistence/writing/2s/33ms/C3open. FB1003>=33max108.743ms;graph22unknown. Internal810A,user709Cunchanged.'
meta['boundaries'].append(dict(id='Save810 actual source marker into TOWN',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing retained preload/call/return/pointer/bit/sort/audio/AE/Data proofs reused;no new collection',oracle='Reached actual authored markers/queue/alias/caller/retirement assertions;not independent native resumed-gameplay oracle',managed='Frozen810 selected route/guard/callback;full806–808dependencies reused;failed803oracle retained',unity='Fresh810Aexact guarded actualTitle/Town05rootAE→TOWN108/61;callerunchanged/ownersretired',production='Development-only;candidate ordinary frames/adoption/shippingwrites blocked',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save810 actual source marker integration',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n');p.write_text(first+'\n\nCodex810 (2026-10-28): '+scope+' '+limits+' See Doc/CanonicalRestoreSourceMarkers810.md. Next:batch string pointers/pristine ADV history,then saved-source AE/ordinary action. No routine final stop.\n'+rest,encoding='utf-8')
raw='Additional read-only lookups guessed Sys4NativeRenderQueue.cs and Doc/CombatNativeAdvText.md;both absent and rejected. Correct ADV owner found through rg in Sys4NativeAdvLayouts.cs and admitted455130/454D50/453890 evidence. No source/test/original effects.'
p=OUT/'additional-lookup-failures-A.json';create(p,dict(status='RETAINED_LOOKUP_FAILURES',raw=raw))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save810 ADV owner lookup',build='810A',subsystem='native-save-load',classification='Read-only guessed-path failures',normalized_signature='810-ADV-owner-lookup-paths',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('SEALED810 actual root AE into next saved source;101checklist/92outstanding/8P0;0new/0closed this batch.')
