"""Publish failed actual frame gate and useful split evidence without promotion."""
from pathlib import Path
import json,hashlib,uuid,datetime,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';d=a/'CodexMovieTiming548Analysis-fce558927105471fb55965534139852d'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p,scope='Exact retained identity; scope as stated in artifact.'):
    return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
analysis=read(d/'result.json');assert analysis['status']=='FAILED_GAMEPLAY_GATE_DIAGNOSTICS_ONLY'
assert read(a/'CodexCompactInput548B/Result/result.json')['checks']==49
assert read(a/'CodexCompactMode548D/Result/result.json')['checks']==365
assert read(a/'CodexLedger548/result.json')['checks']==15
before=a/'CodexMovieTiming548PublicationBefore';before.mkdir()
for name in ['Plan.md','CanonicalGameSessionHost.md','ProjectProgress.metadata.json']:(before/name).write_bytes((r/'Doc'/name).read_bytes())
reports=[d/'result.json',d/'failure-event.json',d/'failure.txt',d/'worker-quota.txt',d/'mode-runner-prelaunch-failure-event.json',
 a/'CodexCompactInput548Integration-1c4018cb91644c63827dc950f24a7f33/result.json',a/'CodexCompactInput548Integration-1c4018cb91644c63827dc950f24a7f33/review.json',
 a/'CodexCompactInput548A/execution.json',a/'CodexCompactInput548B/execution.json',a/'CodexCompactInput548B/Result/result.json',
 a/'CodexBattle548C/identity.json',a/'CodexBattle548C/canonical-session533.json',a/'CodexBattle548C/presentation-timeline.json',a/'CodexBattle548C/frame-budget-ledger-check.txt',
 r/'Tools/Artifacts/Workflow/CodexC020MovieTiming548C/stages.json',r/'Tools/Artifacts/Workflow/CodexC020MovieTiming548C/unity-animated-split-telemetry.log',
 a/'CodexCompactMode548D/execution.json',a/'CodexCompactMode548D/Result/result.json',a/'CodexLedger548/result.json',
 a/'CodexAnimationPreparation548Source-4a2191fe179943a0ae0fe20cf3779f51/result.json',a/'CodexAnimationPreparation548Source-2ad234bf268340708c19379e7f0b4dbe/failure-event.json']
scope='548 actual Unity animated run reached FIELD but FAILED hard frame gate86.5473ms (soundload69.2009ms). Useful diagnostics retained: exact parsed BTL identity,241pre-dispatch numeric schedule points,9battle Run/ack split samples. No native timeline comparison or gameplay acceptance.'
mp=a/'CodexMovieTiming548Manifest.json'
save(mp,dict(status='FAIL_GAMEPLAY_GATE_VALID_SPLIT_DIAGNOSTICS',scope=scope,reports=[pin(p) for p in reports],sourcePlan=pin(r/'Tools/Artifacts/Workflow/Plans/codex-c020-movie-timing-548c.json'),sources=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-movie-timing-548c.json')['source_pins'],
 failureIds=['59dd9b0bb23a1e4217cfb71a','a2b076cdb0b32a468db05ebb','c8d2c595c96021e7b44c4a08'],battleRunStats=analysis['battleRunStats'],
 verification=['548A current managed compilation99warnings/0errors;548B49 synthetic exact-buffer/observer state/clock/RNG/kernel checks, native integer kernel available.',
 '548C6000.5.8f1 ReleaseCode611.1seconds, source/protected pins stable,351captures,11movie loads/Run,FIELD return. Run and frame ledger explicitly FAIL.32over-target observations recorded, new precise FB015, unchanged33ms gate.',
 '548D365checks/56actual numeric mode-selection fragment cases with/without instruction observer. Both methods used zero native-kernel instructions: this is managed trace equivalence, not an independent kernel proof.',
 '15ledger matcher checks cover optional stop offset and unchanged phase/script/loading/driver behavior; actual548 gate remains FAIL.'],
 corrections=['Earlier provisional claim that the pre-preference bypass makes an off-bit preparation skip unsafe was too strong. A0 nonzero chooses operand2, zero operand3; sentinel -1 falls through. Source/548D show off-bit implies selected localFC3=2 on both paths. Downstream meaning/dominance across movie loads still requires proof before policy change.',
 'Readable label syntax was initially assigned operandtag1 in a numeric audit; exact source guard failed before implementation/test. Corrected tag0 words and original failed source retained.',
 'New mode runner shell quoting failed before launcher creation;548D is the first actual mode build/test. Preserved.',
 'Two delegated workers reported usage limits after548 wrapper completed. Primary tools remained available and recovered evidence; no root departure or new worker retry inferred.'],
 limitations=['No same-epoch proof for host submit_ms and helper first_render_ms; never subtract absolute values across those clocks.',
 'Per-call Run/ack endpoints differ from earlier155-186ms presentation-gap endpoints; no total-gap closure or causal attribution to one queue stage.',
 'Compact546 timing still DIFFERENT;548animated report cannot pass comparator admission and was not relabeled. Sound-stall family distinct from movieack.',
 'No native-opcode promotion, shipping/player/factory/persistence/manual acceptance; C3 OPEN/C4 gated.']))
note=r/'Doc/AgentCoordination/codex-c020-measurement-548-20261015.md'
with note.open('x',encoding='utf-8') as f:f.write('''# C-020 cover: measured movie split and failed active frame

The [548 manifest](../../Tools/Artifacts/CombatC3Animated/CodexMovieTiming548Manifest.json) preserves a failed canonical animated run, not a timing correction. Exact parsed BTL8687…/86728bytes/3076instructions and241pre-dispatch D3/D4/D5 points were recorded from the same closure owner. Synthetic observer proof49checks passes; current managed compilation99warnings/0errors. Native opcode coverage is unchanged.

Nine battle calls report COM Run29.993–42.016ms (median34.18), submission-to-reply30.546–53.064ms (median41.679). Per-call difference0.101–14.277ms is not identified with one queue/pipe/continuation component. The post-query triple is unexecuted/unknown, not measured zero. Gain wait precedes submission. Host submission and helper first-render absolute timestamps have no proved common epoch. These endpoints are not the older155–186ms presentation-gap endpoints.

The route reached FIELD, but an active BTL pass failed33ms:86.5473ms at21C@49E8,69.2009ms sound load/222exchanges, main-threadCPU26.564ms. Cause beyond that attribution is unknown; no claim of external descheduling or telemetry causation. Failure59dd9b0bb23a1e4217cfb71a and all32over-target observations remain. New FB015 uses precise stop matching;15matcher checks preserve the hard failure. No unchanged replay, comparator admission bypass or relabeling as loading.

The smaller animation-off gate has a correction: the authored selector bypass does not invalidate off-bit⇒localFC3=2.365checks/56actual numeric fragment cases confirm this conditional result with and without an instruction observer; both used managed execution, so they are not a kernel comparison. Downstream movie-load dominance and lifetime must still be established before skipping preparation. Earlier provisional unsafe inference and wrong raw label-tag assumption are preserved, not promoted.

Next gates in dependency order: identify the actual sound operation/cache or transcript adoption in the failed pass from permitted evidence; finish FB012 event/clock correlation; obtain compact schedule values on a justified corrected run; then FB006 cost and the handed-off readiness/retirement/production items. C013/C019 remain partial at legal string/bank/scratch/lifetime and remaining-tag boundaries;936prepared caller states already cover normal progress/order/inline cleanup, so do not repeat smaller joins. C016/C018 stay next when they unlock input: current keyboard route avoids drag, while real cursor cache epochs, positive constraints and canonical presentation remain open. High queue/owner requests share the following lifetime/publication gate. Published priorities and author acceptance ownership do not change.

Partial answers reflect supplied native owners/helpers, unresolved lifetime/clock/failure domains or missing canonical integration, not a test-count deficit. Replace the first shared missing dependency with permitted primary evidence; retain unknowns and parked restrictions, then verify actual implementation. C020 is ongoing cover; C3 remains OPEN/C4 gated. Worker usage-limit messages were retained; primary tools still worked, so no primary unavailability was inferred and no replacement worker was launched. This is a progress note, not a departure handoff.
''')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Actual movie split with failed active frame (Codex cover)';assert not any(x['id']==ident for x in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'],scope=scope,stages=dict(native='no new engine contract',oracle='49observer/365mode/15ledger scoped checks; older native A0 truth rule reused',managed='current compilation99warnings0errors',unity='548Cactual split captured; hardframe86.5473msFAIL',production='not activated',acceptance='failed/open'),blockers='FB015sound-load operation/adoption cause, FB012event-clock endpoints, compact timing, FB006 and remaining production/persistence/player/manual gates.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
def edit(p,fn):
    s=p.read_bytes().decode('utf-8');nl='\r\n' if '\r\n' in s else '\n';p.write_bytes(fn(s,nl).encode('utf-8'))
entry='Progress548: actual animated Unity route reached FIELD but FAILED86.5473ms active-frame gate (soundload69.2009ms/222exchanges); failure59dd9b0bb23a1e4217cfb71a, all32over-target passes retained/ledgered with precise FB015. Exact parsed BTL identity and241D3/D4/D5 points captured. Nine actual movie Run calls29.993–42.016ms, acknowledgments30.546–53.064ms; no post-query triple, no full-gap correction.49observer/365mode/15ledger focused checks pass within scope. Mode-bypass unsafe hypothesis corrected, downstream movie-load dominance still open. Manifest:Tools/Artifacts/CombatC3Animated/CodexMovieTiming548Manifest.json. No native/player/user acceptance; C3 OPEN/C4 gated.'
def plan(s,nl):
    marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress548:' not in s;s=s.replace(marker,entry+nl*2+marker)
    start=s.index('Next actionable step:');end=s.index(nl,start)
    return s[:start]+'Next actionable step: identify548C BTL sound-load/transcript/adoption cost behind FB015 before another route; retain FAILED86.5473ms result. Correlate FB012 per-call endpoints with presentation events and exact548schedule/input metadata, then corrected compact timing/FB006 and handed-off readiness/lifetime/production gates. Verify downstream mode2 movie-load dominance before skipping compact preparation. Continue primary work while worker usage limits persist; preserve parked restrictions.'+s[end:]
edit(r/'Doc/Plan.md',plan)
section='''
- **548 — actual movie split captured; active frame FAILED (Codex cover, 2026-10-15).** The frozen animated6000.5.8f1 ReleaseCode run reached FIELD after11movie runs,611.1seconds,351capture rows, with all source/protected pins stable. It failed the33ms gate at86.5473ms: BTL21C@49E8,69.2009ms sound load/222exchanges. Failure59dd9b0bb23a1e4217cfb71a remains; no comparator admission bypass or relabeling.32over-target passes ledgered; precise FB015 and15matcher controls retain the same hard failure.
  - Exact parsed BTL buffer8687…/86728bytes/3076instructions and241pre-dispatch D3/D4/D5 points now join the capture owner.49synthetic observer checks pass with actual integer kernel available; live observer cost is not independently isolated. Current managed build99warnings/0errors.
  - Nine battle COM Run durations29.993–42.016ms, acknowledgment30.546–53.064ms; medians34.18/41.679ms. Post-query triple remains unexecuted. Acknowledgment-minus-Run is0.101–14.277ms, not identified with one component. Gain wait excluded. Different absolute helper/host epochs and earlier155–186ms presentation-gap endpoints forbid blind subtraction or full-gap closure.
  - An authored mode-selector audit corrects a premature unsafe inference: off-bit implies localFC3=2 across both selected branches.365checks/56numeric fragment cases, both managed execution, confirm the value flow; downstream load dominance/readiness/lifetime remain unproved. Wrong raw label-tag and launcher quoting assumptions retained as failed preflights.
  - Delegated workers reported usage limits after the owned run completed; primary recovered full FAIL records and remained available. No replacement worker or quota experiment. Manifest:`Tools/Artifacts/CombatC3Animated/CodexMovieTiming548Manifest.json`; exchange note:`Doc/AgentCoordination/codex-c020-measurement-548-20261015.md`. Compact timing, FB015, FB012, FB006, production/persistence/player/user gates remain; C3 OPEN/C4 gated.
'''
edit(r/'Doc/CanonicalGameSessionHost.md',lambda s,nl:s.replace('## Open gate-6 item: isolated live-movie frame stalls',section.replace('\n',nl)+nl+'## Open gate-6 item: isolated live-movie frame stalls'))
ident='codex-response-'+uuid.uuid4().hex
record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope+' FB012 split now measured, full-gap correction remains open. Priority moves to actual sound-load/adoption operation causing FB015, then event-clock correlation/compact timing/FB006. Exact mode-selector correction and partial-request completion priorities recorded in pinned note.',verification_scope='548B49observerchecks,548D365modechecks/56cases(managed both),15ledgerchecks. ActualUnitysource/protectedstable,351captures,11runs,FIELD return but FAIL86.5473ms.32over-target observations retained. No timeline/native/player acceptance.',unknowns='Exact sound operation/cache/transcript cause, per-stage acknowledgment overhead and presentation endpoint relation, compact native intervals, downstream mode2 load dominance, full owner/lifetime/production/persistence/user contracts. Worker quota prevented final agent delivery; primary recovered finished artifacts and remains available.',evidence=[pin(mp,'Failed actual frame gate and valid split diagnostics, identities/failures/scoped tests.'),pin(note,'Exact next gates, correction of provisional mode inference, partial-request priority/completion map.')])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record)
subprocess.run([sys.executable,str(r/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],check=True)
print('Published548 FAIL frame gate with valid split diagnostics; cover continues')
