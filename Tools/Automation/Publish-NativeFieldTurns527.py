"""Publish the keyboard player turns to the first battle entry (527); retain failures and exploratory runs."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeFieldTurns527Acceptance2';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json'),pin(run/'synthetic/native-operand-text-tests.json')]
deterministic=['native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-title499-selection.json','native-title362-prefix.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
# field-turns527.json: identical except the live host-clock journal size (compared by the test script; recorded below).
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'field-turns527.json')
 assert g['status']=='PASS_SCOPED_FIELD_TURNS_TO_BTL_ENTRY' and g['opcode086']==0 and g['gsErrorAt']['script']=='BTL.BIN' and g['gsErrorAt']['ByteOffset']==0x3E0C and g['gsErrorAt']['Opcode']==0x1F9
 assert g['gsError']=='NotSupportedException:Reached image source is not prepared.'
 assert all(x in g['scriptsAfterMove'] for x in ('SC3000.BIN','SC3500.BIN','SC4000.BIN','SELBOMB.BIN','MES.BIN','SELACT.BIN','CALCBTPARAM.BIN','BUNKI.BIN','BTL.BIN'))
 # turn 4's confirm on enemy entry 31 opened SELACT; the settle check saw G538C2 (then the target) on the target cell first, so it is recorded as accepted, not AttackEntered.
 assert [t['AcceptedTarget'] for t in g['turns']]==[24,28,31]
 assert g['bunkiRows'][-1][2]==1 and g['onDemandAllocations']>=1 and g['engageEvents'][-1]['phase']=='done'
 sl=read(d/'native-gamestart506-scenario.json')['scenarioLoads'];assert [x['name'] for x in sl]==['SC2000.BIN','SC2500.BIN','SC3000.BIN','SC3500.BIN','SC4000.BIN'] and all(x['refused']==0 and x['rubyRefused']==0 for x in sl)
 reports+=[pin(d/n) for n in deterministic+['field-turns527.json','native-gamestart506-scenario.json','native-title364-menu.json','native-title364-frame-budget.json']]
 b=read(d/'native-title364-frame-budget.json');assert b['status']=='PASS' and b['frameMaxMs']<=16.67
clock=read(run/'clock-journal-repeats.json');reports+=[pin(run/'clock-journal-repeats.json')]
fail1=a/'NativeFieldTurns527Acceptance';assert (fail1/'FAILED.txt').exists()
k526=a/'NativeFieldKeys526With527Binary';ki=read(k526/'identity.json');assert ki['status']=='PASS' and ki['probeSha256']==i['probeSha256'];reports+=[pin(k526/'identity.json')]
cc=read(a/'NativeConcat193Tests/native-concat193-tests.json');assert cc['status']=='PASS' and cc['checks']==10;reports+=[pin(a/'NativeConcat193Tests/native-concat193-tests.json')]
reg=a/'NativeSelect523With527BinaryB';regFail=a/'NativeSelect523With527Binary';assert (regFail/'FAILED.txt').exists();ri=read(reg/'identity.json');assert ri['status']=='PASS' and ri['probeSha256']==i['probeSha256']
reports+=[pin(reg/'identity.json'),pin(reg/'stdout-0.log'),pin(reg/'stdout-1.log')]
u=read(a/'UnityQueueHost527Frame/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost527Frame/identity.json')]
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/FieldKeyDriver.cs','Tools/Probes/CombatBoundaryProbe/NativeConcatTests.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeFieldTurns527.ps1','Ported Game/Assets/Scripts/Sys4Vm.cs','Doc/NativeOpcodeEvidence.md',
 'Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs','Ported Game/Assets/Scripts/Sys4NativeDeviceInput.cs','Ported Game/Assets/Scripts/Sys4InputState.cs','Doc/CanonicalFieldInteraction.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
# Exploratory runs (failed, stopped and stale included) are retained, not evidence.
failures=[pin(p) for p in sorted(a.glob('NativeTurns527Explore*/stderr.log'))+sorted(a.glob('NativeTurn3Explore*/stderr.log'))]+[pin(fail1/'FAILED.txt'),pin(fail1/'repeat-0/field-turns527.json'),pin(fail1/'repeat-1/field-turns527.json')]+[pin(regFail/'FAILED.txt'),pin(regFail/'repeat-0/native-gamestart523-select.json')]
REQUESTS=['claude-request-96a724733d784afcb50cdd5832dffc61','claude-request-5a1f58a5cad44b3e81c9881412c736da','claude-request-8ae43c8f46ff417392d23b63d3099405']
RESPONSES=['codex-response-632baa08b6fc417ba61ff6684147b870','codex-response-0c3db45121b042f9841e1a3ca44fce9b','codex-response-be330506572340009d4c2c175f4018c8']
sources+=[pin(r/'Doc/AgentCoordination/requests'/(q+'.json')) for q in REQUESTS]+[pin(r/'Doc/AgentCoordination/responses'/(q+'.json')) for q in RESPONSES]
mp=a/'NativeFieldTurns527Manifest.json';assert not mp.exists()
scope=('527: the 526 route continued by keyboard through later player turns: Space/Enter actor selection (FIELD 0x1A8C/0x24DF, lock local 0x2F5A), moves judged by the settled participant cell, '
 'MES.BIN dismissal by Enter (lock local 7), SELBOMB command focus local 0x3F9 to row 8 + Enter (lock 0x3FB), BUNKI row choices with a repeat-site rule (SC4000 0xCC3 continues on row 1), '
 'attack by Enter on an attackable enemy cell (FIELD 0x3205 -> SELACT), SELACT Engage click on its own 0x12E option 0 (count = last argument local 1). Scenario loads SC2000/SC2500/SC3000/SC3500/SC4000 prepared, 0 refused. '
 'The canonical route reaches BTL.BIN without 0x086 and stops honestly at BTL 0x1F9@0x3E0C (literal resource 13363, slot 43): battle image source not prepared. Native 0x193 (operand2+operand3, progress 7; C-019 confirms order/no separator). '
 'Probe text planner prepares 0x193 combinations and pointer bank assignments. Twice identical except the live host-clock journal size (first acceptance attempt differed by 5 observations; retained). '
 '526 and 523 regressions on the same binary PASS; Unity Tier2 PASS (UnityQueueHost527Frame). No Unity player frames for the route; no battle content executed beyond its first image load.')
limitations=['BTL battle image preparation missing (frontier BTL 0x1F9@0x3E0C)','Managed 0x192 does not write native progress 5 (C-019 verified; fixed in the next milestone)',
 '0x086 stays fail-closed (C-016/C-018: VM+0x462C positive setters, cache eviction, null outcome unknown)','All menu/choice/target selections are test inputs (recorded); not proof of the user tutorial path',
 'Live host-clock journal size varied by 5 observations once between repeats (cause not established)','The turn-4 attack confirm is recorded as an accepted move (settle check read G538C2 after SELACT selected the target); attack evidence is SELACT/BTL in the script sequence','Headless probe only: no Unity player frames for the keyboard route']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_FIELD_KEY_APPROACH_TO_NEXT_PLAYER_WAIT',scope=scope,reports=reports,binaries=binaries,sources=sources,protected=[dict(path=p,sha256=h) for p,h in zip(i['protectedPaths'],i['protectedHashes'])],
 retainedFailures=failures,failureIds=[],delegation='X-002/X-003 Codex tool-control diffs reviewed by a claude-haiku-5-5 native-reviewer subagent and re-checked by Claude (coordination only, not this route)',
 productionFactoryInstalled=False,limitations=limitations,coordinationRequests=REQUESTS,coordinationResponsesIntegrated=RESPONSES),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='Keyboard player turns to the first battle entry'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='FIELD/MES/SELBOMB/SELACT/BUNKI input and control flow from authentic script bytes;0x193 from Codex export + C-019;0x086 still partial (C-016/C-018)',
 oracle='none independent (route evidence only)',
 managed='Canonical route twice identical (except live clock journal size) from New Game to BTL.BIN entry;0x193 10 checks;526/523 regressions PASS',
 unity='UnityQueueHost527Frame Tier2 PASS',production='not integrated',acceptance='open'),
 blockers='BTL battle image/resource preparation (next frontier);0x192 progress;0x086;type3 consumer;GameSession integration;user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress527:' not in s
s=s.replace(marker,'Progress527: the canonical route reaches the first battle entry (BTL.BIN) from New Game through keyboard player turns, SC3000/SC3500/SC4000, SELBOMB/MES/BUNKI answers and the SELACT Engage, without 0x086; BTL stops honestly at its first unprepared battle image (0x1F9@0x3E0C). Evidence:Tools/Artifacts/CombatC3Animated/NativeFieldTurns527Manifest.json. Next:battle-entry image/resource preparation.\n\n'+marker)
p.write_text(s,encoding='utf-8');print('PASS published FIELDTURNS527;C3 open')
