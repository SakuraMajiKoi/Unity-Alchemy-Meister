"""Seal reached callback/source transition without wider acceptance promotion."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save787'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
execution=read(OUT/'VerifiedA/execution.json');assert execution['status']=='PASS_SCOPED_RESTORATION_CONTROL'
source=read(OUT/'VerifiedA/source787/restore-source787.json');assert source['Opcode']==0x21b and source['ByteOffset']==76
doc=ROOT/'Doc/CanonicalCallbackRestoration787.md'
with doc.open('x',encoding='utf-8') as f:f.write('''# Authored callback return and saved-source entry787

An authentic metadata-ranked Map Mode save now executes the reached CALLBACK_LOAD path through its authored return, enters saved SYSTEM4 at its real entry, and completes canonical Data bookkeeping through the actual owned WinMM/journal transaction. Next concrete boundary is scene-control21B@76. It does not jump straight to the saved PC. L1 remains incomplete: presentation/input/font/resources and the complete session owner graph are not yet joined. L2–L6 remain unaccepted. The music caller observation is explicitly SYNTHETIC; this is not actual Title caller, native preservation or resumed gameplay evidence.

785 batches canonical branches, voice-source setter and SE stops after explicit B7.786 reaches callback return2@1812 through history flag/current-layout writes. Native1BC/4173A0 tests Sound receiver presence, not voice activity: stop channel12, then clear14934/7209C/720A0/7208C.786 binds the exact typed private Sound receiver without inventing a numeric14908 pointer. Earlier785 synthetic null-receiver evidence remains scoped and is not native Sound-availability proof. Ordinary startup SoundSeam receiver binding is still unfinished.

787 requires the actual PC to name opcode2/no operands with an empty subroutine stack. It reuses713/717 source/context/local/return/redirect owners and a retained admitted source catalogue/byte closure; no new VFS lookup occurs. Existing source-boundary hash checks remain. Pinned418360 parent-11 and40F0C0@40F4BF establish source/context restoration before431090 copies the saved reader time and samples a fresh raw uptime. Data's transaction runs outside the interpreter lease, under its owned host observation lease. Failure makes later initialization refuse. Normal StepFrame/adoption stay blocked.

Frozen785/786/787 physical binaries passed scoped callback/source tests outside the sandbox after784 established sandbox HRESULT8876086A.786 also passed typed receiver and old observed750/default-B7 refusal regressions.787 passed all331 immutable preparation cases (329prepared/2protected refusals) and source guards; source/binary pins stayed stable and owned Timing/Sound/device owners retired. No new Unity build, active frame or audible/native parity proof.2s/33ms/C3/user gates remain open.

NEW A19, revealed by V06/A16/R02: reconstruct and verify actual voice Sound receiver identity/presence and channel12 reset/query/settings ownership. Private binding is implemented and component-tested; ordinary canonical startup/actual Title load/playback/persistence integration remains. Input review found no callback-bank snapshot/import API: active restore contexts cannot use root-only attachment. Required bank/action-count/shared-latch/device state and authored initialization must be explicitly joined before input use; these refine retained I01–I04/R02.

Session783 metrics:92 outstanding at start,1 new,0 whole requirements closed,93 now outstanding of133;40 scoped DONE,15 blocked,9 provisional selected-route P0. The known execution boundary moved from B7@228 through authored return to saved SYSTEM4@76. Full dependency completeness is not established; every deferred row and verification stage remains.

Agent test: exact frozen private callback/source/Data/corpus/guard runs. User test optional: existing709C listing/menu checks only; no new playable loader. Next actionable step: execute saved-source initialization through AE and join required canonical services, then verify an ordinary interaction before adoption. Reuse existing canonical handlers and pinned evidence; no adjacent native collection is needed for21B.
''')
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==97
d['document_version']=98;d['session_status']='in progress: authored callback returned; saved-source/session owner join next'
assert not any(r['id']=='A19' for r in d['requirements'])
d['requirements'].append(dict(id='A19',group='audio',state='unfinished',requirement='Typed voice Sound receiver presence/identity and channel12 reset/query/settings ownership; raw14908 default zero is not native absence. Verify private restore and ordinary canonical startup/actual load/playback/persistence.',target_level='integration',stages=dict(implementation='786exact private Sound.PcmSound receiver binding;1BC stops channel12 then resets fields; query/settings use typed presence. No numeric pointer invented. Ordinary startup SoundSeam binding remains',component='786typed receiver/reset/refusal and actual private physical callback tests;787genuine callback return/source entry. Music caller is SYNTHETIC',integration='private restoration only;actual Title/normal startup receiver integration not verified',gameplay='not accepted'),evidence=[doc.relative_to(ROOT).as_posix()],introduced_session=d['session'],revealed_by=['V06','A16','R02'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Demonstrated1BC successful-path receiver dependency;not adjacent voice-content research.'))
for r in d['requirements']:
    if r['id'] in ('V06','V07','R02','R15','A16','I01'):
        r['evidence'].append(doc.relative_to(ROOT).as_posix())
        r['stages']['implementation']+=';785–787canonical control/audio/state continuation, actual callback return into pinned saved SYSTEM4 entry and owned raw Data completion;A19/input attachment explicit, no ordinary execution/adoption'
        r['stages']['component']+=';frozen787genuine Map Mode slot/private Sound/graphics/Timing/callback return/source entry plus331preparation cases/guard. Music caller remains SYNTHETIC;not actual Title/native preservation/L1/L2'
cp=d['critical_path'];cp['first_concrete_failure']='Saved SYSTEM4 scene-control21B@76 after executed callback return and real raw Data completion; full presentation/input/font/resource/session join pending'
cp['outstanding_p0']=sum(r['state']!='done' and r['selected_route_priority']=='P0' for r in d['requirements'])
cp['milestones']['L1']='incomplete;core/callback/source/Data joined,full required services pending'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
failures=[
('receiver-presence-correction','785 called14908zero inactive voice. Native4173A0 tests receiver presence. Physical private Sound has a receiver while raw VM mirror remains0.786adds typed receiver/real StopChannel12;785synthetic null proof retained without native promotion.'),
('source-pcm-path-discovery','Nonexistent Sys4NativePcmSound.cs and Sys4Vm.NativeSaveSource716.cs were attempted. rg found Sys4NativePcmBgmBackend.cs/Sys4NativePcmSoundOwners.cs and Sys4Vm.NativeSaveSources716.cs;corrected paths used.'),
('report-stale-during-followup','Progress --check exited1: Progress report out of date after subsequent source edits changed inputs during report/check sequence. No acceptance;regenerate/check only at stable completed batch.'),
('seal-patch-hunk','First apply_patch for new Seal-Save787.py rejected a missing leading+ on document_version assignment. Atomic patch failed before any file or dependent command. Corrected patch generated with every added line prefixed automatically.')]
for name,raw in failures:
    p=OUT/(name+'.json');p.write_text(json.dumps(dict(status='RETAINED_WORKFLOW_OR_REVIEW_FAILURE',raw=raw)))
    h['record_failure'](ROOT,dict(test='Save787 '+name,build='none',subsystem='native-save-load',classification='Owner/workflow correction',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
log=Path('C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T12-54-06-01a1825c-4187-7f50-bf82-9fb404fc1961.jsonl');models=[];usage=[]
for n,line in enumerate(log.read_text(encoding='utf-8').splitlines(),1):
    v=json.loads(line);p=v.get('payload',{})
    if v['type']=='turn_context':models.append(dict(line=n,model=p.get('model'),effort=p.get('effort')))
    if v['type']=='event_msg' and p.get('type')=='token_count':usage.append(dict(line=n,info=p.get('info')))
assert models and all(v['model']=='gpt-6-luna' and v['effort']=='low' for v in models)
delegation=OUT/'delegation-review-A.json'
with delegation.open('x') as f:json.dump(dict(requestedModel='gpt-6-luna',requestedEffort='low',contextMode='none;focused read-only child follow-ups',observed=models,reportedUsage=usage,source=str(log),limitations='Recorded assignment only;no physical backend/cost claim. No child edits/processes/tests/full history. Primary corrected saved-vs-caller track and reviewed state/input findings.'),f,indent=2)
manifest=OUT/'component-result-A.json'
with manifest.open('x') as f:json.dump(dict(status='PASS_AUTHORED_RETURN_SOURCE_ENTRY_ONLY',scope=doc.relative_to(ROOT).as_posix(),metrics=dict(known=133,done=40,outstandingStart=92,outstandingEnd=93,new=1,closed=0,blocked=15,P0=9),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (doc,OUT/'VerifiedA/execution.json',OUT/'VerifiedA/source787/restore-source787.json',ROOT/'Tools/Artifacts/Save786/VerifiedA/execution.json',ROOT/'Tools/Artifacts/Save785/VerifiedA/execution.json',delegation)]),f,indent=2)
m=read(ROOT/'Doc/ProjectProgress.metadata.json')
scope='785–787genuine Map Mode callback executes authored return,saved SYSTEM4 entry,real owned raw Data completion;next21B@76.133known40DONE93outstanding/1new/0closed/9routeP0;L1/L2unfinished.'
limits='Synthetic music caller;full session/actual Title/input/resources/fonts/sourceAE/outcome/adoption/gameplay/Unity/saving/2s/33ms/C3 open. Full completeness unknown;all retained rows/stages preserved. No new frame/native collection.'
m['boundaries'].append(dict(id='Save787 authored callback return and saved source entry',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing418360/40F0C0/431090/1BC/control/music proof reused',oracle='Saved frame/header/source hashes and independent phase/Data-order expectations',managed='Frozen785/786/787physical private owners,331preparation cases and guard',unity='No newUnity;768A/user709C unchanged',production='Development-only;ordinary execution/adoption/shippingwrites guarded',acceptance=limits),blockers=limits))
m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save787 authored return/source transition',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n')
line='Codex787 (2026-10-28): '+scope+' '+limits+' See Doc/CanonicalCallbackRestoration787.md. Next:batch saved-source initialization through AE and required canonical services;no adjacent native helper collection.'
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n');p.write_text(first+'\n\n'+line+'\n'+rest,encoding='utf-8')
print('SEALED787: authored return/source entry;newA19;93outstanding/1new/0closed/9P0;L1/L2open.')

