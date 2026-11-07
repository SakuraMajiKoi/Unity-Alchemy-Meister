"""Persist selected settled continuation proof, without promoting adoption or other requirements."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save830'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
actual=read(OUT/'independent-settled-outcome-A.json');preview=read(OUT/'actual-town-day1-preview-A.json')
assert actual['status']=='PASS_SETTLED_SELECTED_ORIGINAL_SAVE_ACTION'
assert preview['pngSha256']=='ac8e218e1fa7d8c7b907dec3bc8ed4373594b6b5fea72954511a3675e845fa8d' and sha(ROOT/preview['png'])==preview['pngSha256']
create(OUT/'visual-observation-A.json',dict(status='OBSERVED_SETTLED_TOWN_ONE_DAY',image=preview,
    observation='Primary inspected the new hash once after completed guarded player evidence:populated Town overview,locations and day controls;display reads1Days. No white transition. Firstframehash matches828 and was not re-inspected.',
    limits='Mode/readiness/output coherence only;not native pixel parity,all input readiness,activeSession adoption or subjective user acceptance.'))
doc=ROOT/'Doc/CanonicalRestoreContinuation830.md'
doc.write_text('''# Settled original-save continuation829–830

The actual guarded Unity830A player reconstructs original Town05 from its real Title caller, executes its load callback and saved-source initialization, presents Town, then performs one ordinary authored day action on that same private canonical owner. Pointer movement, the native hit table, press and release produce day0→1. Execution passes the native fade and returns to TOWN C8@0xBAC with a fresh complete owned framebuffer. A single inspection of its new hash shows the populated town overview and1Days. L2 is verified for this selected private continuation. Active Title replacement, normal Unity Update/GameSession adoption and player-ready loading remain unfinished.

R21 closes only at this selected integration scope: the probe requires the existing authored Town input boundary both before arming the outcome witness and after a successful fresh native Present. Native wait logic, clocks, render flags, script state and transitions are unchanged. It does not call the graphics-wait QueryPending observer, which mutates lazy state. R04 still requires a runtime outcome validator and subsequent continuation before transactional replacement;R02/R05/I01/I02/X06/E01 and all other rows are unchanged in state.

The original829 run's PASS input/state/intermediate-Present artifacts remain intact. Its captured frame was an authored white21Ctransition;its former settled/L2 inference is explicitly invalidated in Save830/premature-outcome829-A.json.830corrects probe acceptance,not native rendering. The unchanged828firstframe hash reuses its prior observation. The new settled RGBA hash is f1480d810bf825c05d44fd283d64b2b312d87bb26f719f7db99f5fa3c437222f;lossless PNG hash ac8e218e1fa7d8c7b907dec3bc8ed4373594b6b5fea72954511a3675e845fa8d. All captures are game-owned and guarded;no desktop/focus/global input or protected scene output.

Verification: frozen830headless Town action and unchanged ordinary Town frame cases pass. Exact Unity6000.5.8f1build830A passes,then that exact binary's guarded Title/input/action/frame/unchanged-caller/retirement test passes. An independent standard-library original DAT decoder supplies mode3/day0 expectations,without using runtime parser/state normalization or emitting text/media. Actual input yields exactly+1and sourceC8@2988;complete private passes=2485,action712.7101ms. Step polls and host passes are distinct from rendered frames. This is not an uninterrupted-versus-restored native golden or full outcome equivalence proof.

FB108retains the previously unledgered829headless first-frame/action costs:915complete host passes,2slow/both>=33,max73.5635ms. FB109records830headless1872passes,2slow/both>=33,max61.4002ms. FB110records830actual private first-frame/action2515passes,1slow/>=33,max68.3529ms. FB111records1541complete outer Unity rows,7slow/2>=33,max90.746ms,0partial. All retained slow samples remain unaccepted;the2s total loading,hard33ms gameplay and C3 gates stay OPEN. The712ms action does not establish loading readiness.

Failures retained:829premature white-transition acceptance;830read-only source/index path lookup mistakes;new offline outcome verifier missing a path-join operator (source/error retained,corrected offline without rerunning player). No unchanged failed run occurred more than twice. No failed-build/stale player was tested. No new native collection or delegation occurred in830;previous verified Luna reviews and their unavailable metrics remain as recorded. Primary owns this integration;no independent reviewer acceptance claimed.

Checklist version106retains135known rows,43scopedDONE,92outstanding,15blocked and8outstanding selected-routeP0. Session20261028-783:92start+3new(A22,R20,R21)-3closed(V06,V07,R21)=92. This batch1new/1closed. Selected L1/L2privateconstruction/ordinarycontinuation verified;L3–L6and activeplayer readiness unaccepted. All eleven groups,proof stages,unknown completeness dependencies and nativegraph22remain. The restoration graph is not established as exhaustive.

Agent test: exact830headless and guarded actual Unity Title→Town05→ordinary day input→settled native frame,caller unchanged and private owners retired. Current User test optional: existing709C Play Workshop Mode Development.cmd → System → read-only Save/Load listing → return;it only checks the established visible menu and does not expose original-save restoration. Next actionable step: join the same verified restored owner to a fresh canonical GameSession,verify ordinary continuation through its normal Tick/Present boundary,then implement candidate validation and transactional Title replacement. Continue autonomously.
''',encoding='utf-8')
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==105;d['document_version']=106
for r in d['requirements']:
    if r['id']=='R21':
        r['state']='done';r['completed_session']=d['session'];r['evidence'] += [doc.relative_to(ROOT).as_posix(),'Tools/Artifacts/Save830/independent-settled-outcome-A.json','Tools/Artifacts/Save830/visual-observation-A.json']
        r['stages']=dict(implementation='830selectedTownprobe requires authoredC8@BAC both before witness arm and after freshnativePresent;native waits/clocks/renderflags unchanged.',
            component='Frozen830headless originalTown05 one-day action:ClickComplete/Settled/exact0→1/freshownedframe;plainTownfirstframe regression passes. Syntheticcaller,not nativeparity.',
            integration='DONE for selected admitted privateTown05 actualTitlecaller on exactUnity830A;input-only move/hit/press/release→day1→C8@2988→fresh complete native frame. Newhashinspected once:populatedTown,1Days,notwhite. Callerunchanged/privateownersretired. No general runtimevalidator or activeadoption grant.',
            gameplay='Selected private L2ordinaryinteraction verified;not player-ready Load UI/adoption/wholecorpus/native/user/persistence/2s/33ms acceptance.')
    elif r['id'] in ('R02','R04','R05','I01','I02','X06','L03','E01'):
        r['evidence'].append(doc.relative_to(ROOT).as_posix());r['stages']['integration']+=';830selectedprivateTown05actualTitleordinarydayinput0→1+settledC8@BAC/freshownedTownframe/callerunchanged/retired verified. R21selectedintegrationclosed;normalGameSession/activeadoption/runtimevalidation and this row remaining scope unclosed.'
    if r['id'] in ('E02','E03','E05'):
        r['evidence'].append(doc.relative_to(ROOT).as_posix());r['stages']['integration']+=';FB108–111allslowrowsretained,830actualprivate68.3529msfirstframe/outer90.746ms;total2s/hard33msnotaccepted.'
d['critical_path']['outstanding_p0']=8
d['critical_path']['milestones']['L2']='verified for selected private originalTown05 actualTitlecaller:ordinarydayinput0→1 plus settledC8/freshTownframe;activeGameSession/player-readyadoption notaccepted'
d['critical_path']['first_concrete_failure']='No selected private settled-action blocker remains. Next unverified boundary:normalGameSessionTick/Present with same restored owner,thenruntimeoutcomevalidation/transactionalTitleadoption;R02/R04/R05open.'
d['session_status']='ACTIVE:830selectedprivateL2Town05actualTitleordinarydayaction+settledTownframe verified;R21selectedintegrationclosed.135known43DONE92outstanding15blocked/8P0;92start+3new-3closed=92. Graphunknown/L3–L6unaccepted;continue normalGameSessionjoin/adoption.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
proofs=[doc,OUT/'independent-settled-outcome-A.json',OUT/'visual-observation-A.json',OUT/'VerifiedA/execution.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad830PlayerA/execution.json']+sorted(OUT.glob('*-budget-A.json'))
manifest=OUT/'component-result-A.json';create(manifest,dict(status='PASS_SELECTED_L2_PRIVATE_SETTLED_TOWN_ACTION',metrics=dict(total=135,done=43,outstandingStart=92,outstandingEnd=92,new=3,closed=3,blocked=15,P0=8,batchNew=1,batchClosed=1),
    evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in proofs],limits='Selected private L2 only;normalGameSession/activeTitleadoption/runtimevalidator/wholecorpus/native/persistence/writers/2s/33ms/C3unaccepted. Graphunknown;all retained requirements/stages remain.'))
scope='829–830actual guarded Title→originalTown05ordinarydayinput0→1→settledC8/freshpopulatedTown1Daysframe;callerunchanged/retired. SelectedprivateL2verified;R21scopedintegrationclosed.135known43DONE92outstanding/8P0;batch1new1closed.'
limits='NormalGameSession/activeTitleadoption/runtimevalidator/L3–L6/wholecorpus/native/persistence/writers/2s/33ms/C3open;graph22unknown. FB108–111hardbudgetretained;user709Cunchanged;829prematurewhite-frameacceptanceinvalidated,originalevidencepreserved.'
meta=read(ROOT/'Doc/ProjectProgress.metadata.json');meta['boundaries'].append(dict(id='Save830 settled original-save private continuation',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,
    stages=dict(native='ExistingTown/day/input/nativewait/framecontracts reused;no newnative collection/parity',oracle='IndependentoriginalDATnumeric mode/day plus actualsettledC8/freshownedframe/onevisualinspection;notnativegolden',managed='Frozen830one-dayaction/settledframe+plainTownframe checks',unity='Exact830AactualTitle/privateTowninput/action/settlednativeframe/callerisolation/retirement',production='Private opt-in;publiccandidate/adoption/writersstillblocked',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save830 selected private ordinary continuation',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n');p.write_text(first+'\n\nCodex830 (2026-10-29): '+scope+' '+limits+' See Doc/CanonicalRestoreContinuation830.md. Next:normalGameSessionjoin/outcomevalidation/transactionaladoption;continue implementation.\n'+rest,encoding='utf-8')
print('SEALED830selectedprivateL2/R21scopedclosure;135known43DONE92outstanding8P0. Continue GameSessionjoin/adoption.')
