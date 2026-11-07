"""Persist the discovered callback dependency while continuation verification runs."""
from pathlib import Path
import collections,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save910'
read=lambda p:json.loads((ROOT/p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest()
def create(p,d):
    with (ROOT/p).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
assert read('Tools/Artifacts/Save910/VerifiedA/text/restore-text910.json')['checks']==52
positive=read('Tools/Artifacts/Save910/VerifiedA/failedFamily/first907.json')
assert positive['source']=='$3$SC2810.BIN' and positive['status']=='PASS_PRIVATE_GUARDED_FAMILY_FIRST_OUTCOME'
d=read('Doc/SaveLoadChecklist.json');assert d['document_version']==160
rows={r['id']:r for r in d['requirements']}
proof=['Tools/Artifacts/Save907/VerifiedA/execution.json','Tools/Artifacts/Save908/VerifiedA/execution.json','Tools/Artifacts/Save908/FamilyA/families907.json','Tools/Artifacts/Save909/CaseA/failure.json','Tools/Artifacts/Save909/BudgetA/execution.json','Tools/Artifacts/Save910/callback-contract-A.json','Tools/Artifacts/Save910/VerifiedA/text/restore-text910.json','Tools/Artifacts/Save910/VerifiedA/failedFamily/first907.json','Tools/Artifacts/Save910/ReviewA/delegation-A.json']
r=rows['X45']
r['stages']['implementation']+=';907/908 now implements immutable per-preparation10source/hash/day/resource profile,source-aware readiness and early opaque origin before savedresources/SC0000 sharedADV/voice/physicalrecord preparation. User899origin remains strictSC1150 and separate;no new userprofiles.'
r['stages']['component']+=';Frozen908 full331core/form audit admits329existing unregistered forms and refuses2registered sources;original66 guard/policy/ownedcontinuation regressions pass. 906rootPC60 was pre-initialization cursor,not serialized savedPC;genuine frames remain word-table indices resolved by806/815. Earlier erroneous interpretation retained/corrected.'
r['stages']['integration']+=';908serial10family privatefirstframe attempts:9PASS(savedday2/two reloads included),SC2810stopped CALLBACK_LOAD beforeadoption. 909detail reveals1A6@5048 unadmitted. 910narrow knowntext/destination admission:52componentchecks and genuineSAVE61firstoutcome/1A6 execution/independentreceipt/entire ownerretirement nowPASS. Tenordinarycontinuations running;no success inferred before completion. Syntheticconstructorcaller,notactualTitle.'
r['evidence']+=proof
new=dict(id='X46',group='VM execution restoration',state='unfinished',target_level='integration',
    requirement='Execute source-established CALLBACK_LOAD 0x1A6 at byte5048 for originalSC2810 restoration using unchanged VM string bytes and known scalar/string-pointer operands. Refuse unknown operands before mutation;verify callback completion,guarded first outcome and ordinary continuation/retirement on a genuine save,including actualTitle/Unity adoption before offering this new path.',
    stages=dict(implementation='910adds1A6 only to the existing restoration memory/string service. Preflight known scalar destination plus known inline/global/local/string-local-pointer source;numeric conversion/global raw pointer remain refused. Dispatch reuses existing TryTextRuntimeInstruction,no no-op/default.',
        component='52PASS:explicitCP932 byte oracle including mixed/doublebyte/odd/empty values,opaque guard on/off,unchanged VM strings/RNG,and six actual preflight refusal cases. Native427DA0 source and pinned CALLBACK_LOAD LSP0/G4F8 path reused;no new collection. Not full raw-string/native parity.',
        integration='Frozen910genuine currentSAVE61 completes the formerly stopped callback and private firstframe/independentreceipt/GameSession/allretirement. Ordinarycontinuation batch in progress;actualTitle/Unity61notyet verified.',
        gameplay='No new userprofile/physical acceptance. Existing901VisualNovel66confirmation remains scoped;fullnative/corpus/persistence/writing/2s/C3remainopen.'),
    evidence=proof[3:]+['Tools/Artifacts/Save910/test-intent-A.json'],introduced_session=d['session'],revealed_by=['X45','L03'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete908/909genuineSAVE61callbackfailure at1A6@5048,not adjacent investigation. Metadata/private firstframe correction doesnot prove actualUI/adoption path.')
d['requirements'].append(new);r['blocking_dependencies'].append('X46');rows['L03']['blocking_dependencies'].append('X46')
d['document_version']+=1
status='ACTIVE910: nine908familyfirstframes retained;SC2810callback1A6diagnosed/fixed and910genuineprivatefirstoutcome plus52componentchecks PASS. Tenordinarycontinuations in progress. 174known80scopedDONE94outstanding14blocked8P0;session90292start+2new-0closed=94. NEWX45/X46. Fullgraph unknown;actualTitle/newfamilyadoption/native/corpus/writers/restart/2s/C3 open. Userlaunchers899story/four875 unchanged;allpendingprivatecostsFB252-264retained.'
d['session_status']=status;d['critical_path']['outstanding_p0']=8
d['critical_path']['first_concrete_failure']='908/909SC2810CALLBACK_LOAD1A6@5048knownness admission;910component/privatefirstoutcome corrected. Pending ordinary tenfamily continuations and actualTitle/Unity61. No inferred normalperformance/native/wholecorpus closure.'
d['critical_path']['milestones']['L4']+=';907/908per-preparation unregisteredstoryformnow329/2protectedrefused. 908ninefamilyprivatefirstoutcomes;910formerlyfailedSC2810firstoutcomepass. Ordinary tenfamily continuation running;notall329restored.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
manifest='Tools/Artifacts/Save910/progress-result-A.json'
create(manifest,dict(status=status,evidence=[dict(path=p,sha256=sha(p)) for p in proof],scope='Intermediate frozen evidence only;no pendingrun result promoted. Immutable sources/saves,no new userlaunchers or shipping writer grant.'))
groups=collections.defaultdict(lambda:collections.Counter())
for row in d['requirements']:
    groups[row['group']][row['state']]+=1
    groups[row['group']]['new']+=row['introduced_session']==d['session']
table='\n'.join(f'| {g} | {v["done"]} | {v["unfinished"]} | {v["blocked"]} | {v["new"]} |' for g,v in groups.items())
doc='''# Original story restoration families — boundary910

The source-specific restoration capability now uses ten authenticated unregistered families. It preserves actual saved days,resource counts,root/callback/source identities and a per-session opaque text/header-only-image/voice/pre-readback guard. Existing normal user presentation remains a separate strictSC1150 origin; no new user launchers have been adopted.

Frozen908 metadata and original66 guard/policy/owned-continuation regressions passed. Nine of ten representative families constructed private first outcomes and retired,including savedday2 and two secondary reloads. SC2810 stopped in CALLBACK_LOAD;909's second diagnostic attempt located the refusal at1A6/byte5048. Both failures remain retained. The pinned numeric script window and existing427DA0 native listing prove a local-string-pointer byte-length operation. The guard changes presentation reads only,leaving VM string storage unchanged.

910 admits that operation through the existing memory/string service only after known destination/string checks.52 focused checks pass,covering CP932 byte counts,guard on/off unchanged values and refused unknown/malformed operands. The formerly failing genuineSAVE61 now completes its callback,guarded firstframe,nonmutating independent outcome receipt and complete owned retirement. Ten-family ordinary continuation verification is still running;this intermediate report makes no claim about that pending result. ActualTitle/Unity61 remains outstanding.

The read-only Luna review used explicitgpt-6-luna/low/freshcontext;resolved turn_context agrees. Its caution about guard-mutated strings was checked independently. It cited the adjacent full-byte helper rather than the actual half-byte method;primary review used the correct method,actual operand path and native listing. Recorded token counters are retained without savings/backend claims. No new native exports were needed.

All pending907/908complete private firstframe/continuation observations are retained in FB252–264. Private cold maxima above33ms remain separate from normalactive-frame acceptance. Original899/903normal/diagnostic interval failures remain open and unexplained.

The [complete retained checklist](SaveLoadChecklist.md),[JSON](SaveLoadChecklist.json) and[append-only history](SaveLoadChecklist.history.jsonl) retain174known,80scopedDONE,94outstanding,14blocked and8routeP0. Session902started92outstanding,discovered2(X45/X46),closed0sofar. The four stages I/C/G/A remain separate. Nothing was removed or merged.

| Entire retained system | Scoped DONE | Unfinished | BLOCKED | NEW this session |
|---|---:|---:|---:|---:|
'''+table+'''

U01–U06remain explicit completeness-unknown dependencies. The restoration graph has not been audited exhaustively. Fullnative/corpus gameplay,all owner/clock/audio/input/resources,rollback/repeated loads,canonical writing/processrestart,≤2s startup/loads,normalframes<33ms andC3 remain unfinished. Background playtesting remains gated.

Agent test:52focusedchecks and genuineSAVE61private firstoutcome/receipt/retirement PASS. Current User test optional:existing Play Original Saves Visual Novel Mode Development.cmd→Title/Load Data→seventhpage/seventhrowSAVE66→finishline/click→choice;this is the existing confirmed899profile,notnewfamily proof. Next actionable step:finish the tenfamily ordinary-input batch,then verify SC2810 through actualguardedTitle/Unity before broader slot offering. Work continues.
'''
with (ROOT/'Doc/CanonicalRestoreFamilies910.md').open('x',encoding='utf-8') as f:f.write(doc)
meta=read('Doc/ProjectProgress.metadata.json')
meta['boundaries'].append(dict(id='Save910 story family callback and private first outcomes',manifest=manifest,sha256=sha(manifest),scope=status,stages=dict(native='Existing427DA0and pinnednumericcallback window reused,no new native parity claim.',oracle='Source identities and independent CP932 byte arrays;guardedblack hash,not scene/nativevisual oracle.',managed='52focusedchecks plus genuine formerlyfailedSAVE61privatefirstoutcome/receipt/retirement.',unity='No new Unity evidence;actualTitle61pending.',production='Narrow1A6preflight and per-preparation guarded families;currentuserlaunchers unchanged.',acceptance='No new scopedclosures;allnative/corpus/writers/2s/C3gates retained.'),blockers='X45/X46ordinaryfamily and actualTitle verification pending.'))
meta['test_evidence'].append(dict(path=manifest,sha256=sha(manifest),category='Save910 bounded story family progress',scope=status))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ['Doc/Plan.md','Doc/Game Systems/ResearchIndex.md']:
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n');p.write_text(first+'\n\nCodex910 (2026-11-05): '+status+' See Doc/CanonicalRestoreFamilies910.md. Continue bounded familyordinaryactions then actualguardedTitle61;no mandatoryusergate now.\n'+rest,encoding='utf-8')
raw='Read-only wrong path Sys4CanonicalLoadManual836.cs;actual source discovered as Sys4CanonicalFieldDevelopment.Manual836.cs. No runtime/evidence mutation.'
f='Tools/Artifacts/Save910/manual-query-failure-A.json';create(f,dict(raw=raw))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='910manualsourcequery',build='tool-only',subsystem='workflow',classification='Retained wrong filename query',normalized_signature=raw,raw_signature=raw,evidence=dict(path=f,sha256=sha(f))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print(status)
