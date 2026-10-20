"""Publish the FIELD keyboard approach past the 0x086 drag frontier (526); retain failures and exploratory runs."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeFieldKeys526Acceptance';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json'),pin(run/'synthetic/native-operand-text-tests.json')]
deterministic=['field-keys526.json','native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-title499-selection.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'field-keys526.json')
 assert g['status']=='PASS_SCOPED_FIELD_KEY_APPROACH_TO_NEXT_PLAYER_WAIT' and g['acceptedTarget']==24 and g['actorCell']==[2,3] and g['opcode086']==0
 assert g['lastScript']=='FIELD.BIN' and g['lastOffset']==0x5284
 assert all(x in g['scriptsAfterMove'] for x in ('SC3000.BIN','LOOK.BIN','CHECKCONTRACT.BIN','MPINIT.BIN','STINIT.BIN','MVRTN.BIN','ATSEEK.BIN','MVSEEK.BIN','STAGEROUND.BIN'))
 kp=g['keyPlan'];assert kp['keyTargets']==[24,23] and kp['keyCells']==[[2,3],[2,2]] and kp['actor']==[2,1]
 steps=[e for e in g['keyEvents'] if e.get('phase') in ('step','confirm')];assert steps[-1]['phase']=='confirm' and steps[-1]['virtualKey']==13 and steps[-1]['focus']==24
 assert {e['virtualKey'] for e in steps if e['phase']=='step'}<={37,38,39,40}
 assert g['clockObservations']>100000
 sl=read(d/'native-gamestart506-scenario.json')['scenarioLoads'];assert [x['name'] for x in sl]==['SC2000.BIN','SC2500.BIN','SC3000.BIN'] and sl[2]['id']==11685 and sl[2]['refused']==0 and sl[2]['rubyRefused']==0
 reports+=[pin(d/n) for n in deterministic+['native-gamestart506-scenario.json','native-title364-menu.json','native-title364-frame-budget.json']]
 b=read(d/'native-title364-frame-budget.json');assert b['status']=='PASS' and b['frameMaxMs']<=16.67
reg=a/'NativeSelect523With526Binary';ri=read(reg/'identity.json');assert ri['status']=='PASS' and ri['probeSha256']==i['probeSha256']
for k in (0,1):assert (reg/f'stdout-{k}.log').read_bytes()==(a/'NativeModVfs525Route'/f'stdout-{k}.log').read_bytes()
reports+=[pin(reg/'identity.json'),pin(reg/'stdout-0.log'),pin(reg/'stdout-1.log')]
u=read(a/'UnityQueueHost526Frame/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost526Frame/identity.json')]
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/FieldKeyDriver.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeFieldKeys526.ps1',
 'Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs','Ported Game/Assets/Scripts/Sys4NativeDeviceInput.cs','Ported Game/Assets/Scripts/Sys4InputState.cs','Doc/CanonicalFieldInteraction.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
# Exploratory runs (failed, stopped and stale included) are retained, not evidence.
failures=[pin(p) for p in sorted(a.glob('NativeFieldKeys526Explore*/stderr.log'))]
REQUESTS=['claude-request-96a724733d784afcb50cdd5832dffc61']
RESPONSES=['codex-response-5e00fda6bac2448aa59feddf662eca17','codex-response-3031e227e10649d09deaa473d5fcb1bc','codex-response-e5f0a0a1ac3c4f12906985419fe177bf']
sources+=[pin(r/'Doc/AgentCoordination/requests'/(q+'.json')) for q in REQUESTS]+[pin(r/'Doc/AgentCoordination/responses'/(q+'.json')) for q in RESPONSES]
mp=a/'NativeFieldKeys526Manifest.json';assert not mp.exists()
scope=('Canonical route as 523 to the FIELD selection wait (every enemy-adjacent entry clipped), then FIELD own keyboard path instead of the 0x086 drag: native virtual keys through Sys4NativeDeviceInput '
 '(00465F70 defaults arrows->0..3,Enter->4) held until FIELD own 0xFF/0x100 dispatch of its 0xFB joy callbacks;its free cell cursor (locals 0x2F77/0x2F78) and geometric step 0x1B91 scroll the view;'
 'Enter on entry 24 (2,3) passes 0x483B (mode 0:nonzero low nibble of the 27-wide map local 0x40CD;cells from 0x4B68->0x467F/0x48F0) and the actor moves from (2,1) without executing 0x086;'
 'FIELD then raises SC3000 (11685,third scenario load,0 refused),CHECKCONTRACT,MPINIT/STINIT stage re-init,the enemy phase (MVRTN/CALCSCOPE/ATSEEK/MVSEEK/RTN_M001/M002/M005/M006) and STAGEROUND,'
 'and returns to its controllable selection wait 0xC8@0x5284 (bounded 3000 passes after the move). Twice byte-identical;523 drag route regression on the same binary byte-identical to 525;'
 'Unity Tier2 PASS (UnityQueueHost526Frame). Host-clock journal resource bound raised 100000->4000000 (per-frame observations exhausted it after the move). No battle yet.')
limitations=['0x086 itself stays fail-closed (worker 0048D710 unrecovered;claude-request-96a72473 partial);only the drag is avoided','Managed 0x087 ignores the VM+0x462C/0048C7D0 condition (pre-existing)',
 'No battle reached:the enemy phase did not attack;next player turn not driven yet','Keyboard-to-action mapping uses the native default bindings;SYSTEM4 0x10C rebinding observed only through VirtualKeyBinding',
 'Host-clock journal grows with play time (4M bound);run-length compression is a follow-up','Headless probe only:no Unity player frames for the keyboard route']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_FIELD_KEY_APPROACH_TO_NEXT_PLAYER_WAIT',scope=scope,reports=reports,binaries=binaries,sources=sources,protected=[dict(path=p,sha256=h) for p,h in zip(i['protectedPaths'],i['protectedHashes'])],
 retainedFailures=failures,failureIds=[],delegation='X-002/X-003 Codex tool-control diffs reviewed by a claude-haiku-5-5 native-reviewer subagent and re-checked by Claude (coordination only, not this route)',
 productionFactoryInstalled=False,limitations=limitations,coordinationRequests=REQUESTS,coordinationResponsesIntegrated=RESPONSES),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='FIELD keyboard approach past the drag frontier'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='FIELD keyboard/joy-callback/cursor/0x483B control flow from authentic patched FIELD bytes;native key binding defaults 00465F70;0x086 contract partial (C-016)',
 oracle='none independent (route evidence only)',
 managed='Canonical route twice byte-identical through the keyboard move,SC3000,enemy phase and STAGEROUND to the next FIELD wait;523 regression identical',
 unity='UnityQueueHost526Frame Tier2 PASS',production='not integrated',acceptance='open'),
 blockers='First battle not reached (next player turn to drive);0x086 worker 0048D710 (C-016);type3 consumer;GameSession integration;user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress526:' not in s
s=s.replace(marker,'Progress526: FIELD keyboard path (native virtual keys -> 0xFF/0x100 joy callbacks,free cursor,0x483B destination rule) moves the actor without the 0x086 drag;SC3000,stage re-init,enemy phase and STAGEROUND run and FIELD returns to its selection wait. Evidence:Tools/Artifacts/CombatC3Animated/NativeFieldKeys526Manifest.json. Next:drive the next player turn to the first battle.\n\n'+marker)
p.write_text(s,encoding='utf-8');print('PASS published FIELDKEYS526;C3 open')
