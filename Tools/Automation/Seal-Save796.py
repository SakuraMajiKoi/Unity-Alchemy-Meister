"""Seal791–796 scoped source-initialization integration; preserve checklist history."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save796'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
assert read(OUT/'VerifiedA/execution.json')['status']=='PASS_PARTIAL_CANONICAL_RESTORE'
player=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad796PlayerA/execution.json')
assert player['status']=='PASS_ACTUAL_CALLER_PRIVATE_RESTORATION' and player['ownedProcessRetired'] and not player['changedPins']
assert player['boundary']['restore']['offset']=='2080' and player['boundary']['restore']['opcode']=='6'
for p in read(OUT/'HeadlessA/intent.json')['sources']:assert sha(ROOT/p['path'])==p['sha256']
doc=ROOT/'Doc/CanonicalRestoreInitialization796.md'
with doc.open('x',encoding='utf-8') as f:f.write("""# Canonical saved-source initialization791–796

The exact guarded Unity796A actual Title/genuine Town05 load now executes8126source-initialization instructions through SYSTEM4@2080/opcode6. Both temporary setup sources return to their saved root; all nine layouts, shared configuration restore loops, font catalogue queries/subroutine calls/font/layout setters, inline data copy, key/mouse assignment and authored background/edge setup execute. The observed caller stays unchanged and all private owners retire. No ordinary saved frame or adoption is enabled.

791 uses guarded effective VFS packets with source hashes/bounded fresh native local banks. Temporary calls use the existing canonical TryCallScript and RestoreExternalCaller services. The auxiliary capability validates every frame/slot/caller identity and the bottom saved-root local/return/entry aliases; saved activation remains current. Opcode2 returns a child even if its subroutine stack is nonempty. Fresh pointer banks start rawzero/shadowFFFFFFFF; only authored valid local-pointer assignments are admitted. Saved/global pointer meanings are not inferred.

792–795 add existing canonical string/shared-map/pointer/zero-fill/font-catalogue/font/layout/subroutine handlers to this restoration-only executor. Root/general StepFrame remains blocked; command failures quarantine the candidate. Font catalogue semantics reuse canonical native preparation.794also copies the actual caller's immutable ordered ANSI face/pitch vector and flags into an independent catalog; the copy performs zero native API/enumeration calls and records source calls separately. Active font records/GDI/history/graph/source epochs and full native preservation remain X06/A16 requirements. A literal-family graph is prepared from effective config source metadata and observed saved/shared font roles; unsupported profiles stay explicit stops.

796executes the SYSTEM4 inline data copy and captured input owner's authored bindings, action count, native background recreation and edge setting. Existing fresh windowed canonical background preparation is used; no assumed pixel restoration or native display-mode equivalence is claimed. The next demonstrated P0 is opcode6's retained script preloads: recover/bind the observed immutable constructor-key guard to the private candidate, prepare fresh owned contexts and execute authored loads. Do not weaken root-only preloader attachment, skip the opcode or invent constructor words.

Evidence: frozen791A/793A/794A/795A/796A binaries and exact private runs. Each includes affected source transitions717(10315checks/331slots/664frames), initialization718(9889checks/331callback assignments/3276BigInteger cases), callback/source/Sound,37boundary and13guard checks. Scoped component Map Mode uses synthetic fresh caller/shared maps, real owned devices and live font input capture; it is not actual Title/global configuration preservation. Fresh Unity796A(6000.5.8f1) passed context/license/build marker/source/protected/output checks; actual Title slot5 route passed through2080/6 with copied caller catalogue, two returned sources, caller unchanged and clean retirement. L1 remains incomplete; L2–L6 unaccepted.

Retained failure792A: the entry-only fixture assumed current auxiliary source was always the first source. The implementation had progressed into CHECKCONFIG after INITCONFIG returned.793corrects the assertion to use current prepared source/depth and an explicit return count; the failed source, binary, logs and automatic/triage records remain. No runtime outcome or golden was edited to satisfy the stale assertion. Bounded source-level Luna review found no concrete temporary-context ownership defect; it was not a native/gameplay oracle.

Source identity limits: Readable INITCONFIG f56d77d14fd1ac8b25b1b3efcac4fd9bdc1dc546431b089627d29efa4cf0c4c9 differs from effective74fb09712622b2d267f3491258f2b7313e490d5e916a2667d3fe36396f1e08ac. Readable CHECKCONFIG73fb4630a60f7d3e93e9c36e5f618134dfa8de02f5fe3b66edacfd1e40a1624d differs from effective1f18522edd6eebb212dd86a39e7a9e5b64989f48f89e9dc850fcf3ad2cdb72b0. Readable offsets are not used as effective offsets. Runtime preflights read the admitted effective packets. Old NativeOpcodeEvidence's historical “no script-side06” corpus claim is contradicted by pinned effective SYSTEM4's authored06at2080/2100/2120 and is not used for admission.

Existing native419F90/418360/40E6B0/40E380/61/64/6C/192/1AA/1A3/8F/5/font/input/background proofs are reused; no new native collection. The graph stays version22 and incomplete. Metadata-only opcode/raw-file parsing is not a semantic/full-source graph audit.

Frame ledger FB-099:1465complete rows,5over16.67ms,2at/above33ms,max102.063ms,0partial. Private preparation/construction/callback/source-prefix/retirement interval634.7965ms is not total load readiness; startup/2s/33ms gates remain open. No protected frame/text/voice, global input/focus, original writes or unguarded user launch.

Session metrics remain133known/41scopedDONE/92outstanding/15blocked/8selected-routeP0;92start+1new(A22)-1closed(V06)=92. This batch adds0whole rows/closes0whole rows. It advances V07/R02/X06/I01/R15 implementation/integration only. Every prior row and four proof stages is retained. Known critical path shrank from3@1644 to6@2080; no gameplay-readiness claim.

Completeness-unknown dependencies remain explicit: retained contexts/source initialization/AE; warm raw font/catalogue/history and runtime ownership; saved source/resource/device/movie/audio readiness; first full restored frame and input/handover; asynchronous failure/retirement; every producer's persistence; saving/restart reload; full native/Unity/user/performance acceptance. They are not all automatically P0.

Agent test: exact frozen component and actual guarded Unity Title source-prefix integration. User test optional: existing709C listing/menu smoke; no new user-playable loader. Next actionable step: bind the actual observed constructor-key guard and fresh retained contexts, then execute the authored preloads and advance through AE toward an ordinary action before replacement.
""")
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==99
d['document_version']=100
for r in d['requirements']:
    if r['id'] in ('V07','I01','I02','R02','R15','A16','A22','X06'):
        r['evidence'].append(doc.relative_to(ROOT).as_posix())
        r['stages']['implementation']+=';791–796guarded fresh temporary contexts/canonical call-return,typed config/shared strings/local pointers,observed catalog value clone(no fresh enumeration),font/layout/data/input/background initialization;native6retainedpreloads next.'
        r['stages']['component']+=';frozen796A/earlier scoped owner runs;71710315checks/331slots/664frames,7189889checks,actual private MapMode configuration/temporaryreturns/copy/catalog/input/background;synthetic caller/shared profile.792entry-only assertion failure retained/corrected793.'
        r['stages']['integration']+=';fresh exact796Aactual guarded Title/Town05 restoresource8126instructions toSYSTEM4@2080/6,two temporarysources returned,observed catalogue copied,caller unchanged/privateownersretired. No AE/normal saved frame/adoption/gameplay.'
    if r['id'] in ('E02','E03','E05'):
        r['stages']['integration']+=';796FB0991465complete/5slow/2>=33/max102.063ms/0partial;634.7965msprivateinterval not fullreadiness;startup/2s/33ms remain.'
d['critical_path']['first_concrete_failure']='Actual Title/Town05 and scoped MapMode: SYSTEM4 retained script preload6@2080 after setup-source returns/config/fonts/data/input/background; observed constructor-key guard and fresh retained contexts need restore-specific attachment.'
d['critical_path']['milestones']['L1']='incomplete;actual Title/private canonical saved graph and source initialization through2080/6 verified;retained contexts/AE/full GameSession/readiness pending'
d['session_status']='ACTIVE:796actual Title/Town sourceinit8126instructions to2080/6;temporary call/return/config/catalogue/font/data/input/background joined.133known41DONE92outstanding15blocked/8P0;session92start+1new-1closed=92. L1incomplete/L2–L6unaccepted;fullgraphunknown;allrows/stages retained. Continue retained contexts/AE,not routine final.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
log=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T12-54-06-01a1825c-4187-7f50-bf82-9fb404fc1961.jsonl');models=[];usage=[]
for n,line in enumerate(log.read_text(encoding='utf-8').splitlines(),1):
    v=json.loads(line);p=v.get('payload',{})
    if v['type']=='turn_context':models.append(dict(line=n,model=p.get('model'),effort=p.get('effort')))
    if v['type']=='event_msg' and p.get('type')=='token_count':usage.append(dict(line=n,info=p.get('info')))
assert models and all(x['model']=='gpt-6-luna' and x['effort']=='low' for x in models)
delegation=OUT/'delegation-review-A.json'
create(delegation,dict(requestedModel='gpt-6-luna',requestedEffort='low',contextMode='none original spawn;focused existing isolated restoration-session followup,no full history',observed=models,reportedUsage=usage,source=str(log),scope='Read-only source-level791temporary context/root/return guard review;no concrete defect found. Primary owns native contracts/integration/tests. No physical backend, independent native/gameplay oracle or cost/savings claim.'))
proofs=[doc,OUT/'VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save791/VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save792/VerifiedA/failure.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad796A/execution.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad796PlayerA/execution.json',OUT/'CodexLoad796PlayerA-slow-frames.json',delegation]
manifest=OUT/'component-result-A.json'
create(manifest,dict(status='PASS_SOURCE_INIT_TO_AUTHORED_PRELOAD_GATE',scope=doc.relative_to(ROOT).as_posix(),metrics=dict(known=133,done=41,outstandingStart=92,outstandingEnd=92,new=1,closed=1,blocked=15,P0=8,batchNew=0,batchClosed=0),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in proofs]))
m=read(ROOT/'Doc/ProjectProgress.metadata.json')
scope='791–796actual guarded Title/Town05sourceinit8126instructions→SYSTEM4@2080/6;temporarycontexts/returns/sharedconfig/cataloguecopy/font/data/input/background joined.133known41DONE92outstanding/8P0;no newrows/closures thisbatch.'
limits='L1incomplete/L2–L6unaccepted;retainedcontexts/AE/fullsession/nativepreservation/rawfonts/liveinput/frame/adoption/persistence/saving/2s/33ms/C3open;FB0992>=33max102.063ms;graph22unknown. Internal796A,user709Cunchanged.'
m['boundaries'].append(dict(id='Save796 saved-source initialization to retained preloads',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing call/return/local/config/font/input/background/64proof reused;no new native collection',oracle='Authored effective source/phase/owner/return/caller assertions;not independent native resumed-gameplay oracle',managed='Frozen796A component/dependency regressions;792stale entry assumption retained',unity='Fresh796Aexact guarded actualTitle/Town05prefix2080/6;callerunchanged/ownersretired',production='Development-only;ordinary candidate frames/adoption/shippingwrites blocked',acceptance=limits),blockers=limits))
m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save796 source initialization integration',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n')
line='Codex796 (2026-10-28): '+scope+' '+limits+' See Doc/CanonicalRestoreInitialization796.md. Next:observed constructor-key guard/fresh retained contexts;execute06thenAE/ordinaryaction. No routinefinalstop.'
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+line+'\n'+rest,encoding='utf-8')
print('SEALED796: actualTitle source2080/6;100checklist/92outstanding/8P0;no new whole rows/closures.')

