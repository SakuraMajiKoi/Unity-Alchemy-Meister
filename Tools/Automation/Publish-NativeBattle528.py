"""Publish the first battle on the canonical route to the FIELD return (528); retain failures and exploratory runs."""
from pathlib import Path
import json,hashlib,re,difflib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
run=a/'NativeBattle528Acceptance2';i=read(run/'identity.json');assert i['status']=='PASS'
WORKER='E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B';DLL='665E4826467E0FA9EF06C85325BDA2969014AAE62D17AD4B6F8900D2AEC2CF97'
assert i['workerSha256']==WORKER and i['codecDllSha256']==DLL
for p,h in zip(i['protectedPaths'],i['protectedHashes']):verify(dict(path=p,sha256=h))
binaries=[pin(a/'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe'),pin(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')]
reports=[pin(run/'identity.json'),pin(run/'synthetic/native-target-transition-tests.json'),pin(run/'synthetic/native-operand-text-tests.json'),pin(run/'synthetic/native-concat193-tests.json')]
cc=read(run/'synthetic/native-concat193-tests.json');assert cc['status']=='PASS' and cc['checks']==12
deterministic=['native-adv-text506-synthetic.json','native-gamestart500-transition.json','native-gamestart500-setup.json','native-title499-selection.json','native-title362-prefix.json','battle-movie-sources.json']
for n in deterministic:assert (run/'repeat-0'/n).read_bytes()==(run/'repeat-1'/n).read_bytes(),n
# Route records whose battle-time counters carry the live movie timing: every difference must be one of these paths (instruction counts and pass numbers).
LIVE={'native-gamestart506-scenario.json':[r'\.ownerRuns\[\d+\]\.count'],'native-gamestart523-select.json':[r'\.afterLoad\.instructions',r'\.afterLoad\.msgClicks\[\d+\]\.n',r'\.afterLoad\.msgWaits\[\d+\]\.n',r'\.afterLoad\.stops.*',r'\.ownerRuns\[\d+\]\.count']}
def paths(x,y,p=''):
    if type(x)!=type(y):yield p;return
    if isinstance(x,dict):
        for k in sorted(set(x)|set(y)):
            if x.get(k)!=y.get(k):yield from paths(x.get(k),y.get(k),p+'.'+k)
    elif isinstance(x,list):
        if len(x)!=len(y):yield p+'#len';return
        for q,(u,v) in enumerate(zip(x,y)):
            if u!=v:yield from paths(u,v,p+f'[{q}]')
    elif x!=y:yield p
liveDiffs={}
for n,allowed in LIVE.items():
    d=list(paths(read(run/'repeat-0'/n),read(run/'repeat-1'/n)));bad=[q for q in d if not any(re.fullmatch(x,q) for x in allowed)]
    assert not bad,(n,bad[:5]);liveDiffs[n]=len(d)
# The stop sequence may differ only by iterations of BTL's movie polling loop (0xC8 sleep@0xF478 / wait completion@0xF484); pass numbers aside, nothing else.
STOPS=lambda k:[(x.get('ActiveScriptName'),x.get('StopLabel'),x.get('StopByteOffset')) for x in read(run/f'repeat-{k}'/'native-gamestart523-select.json')['afterLoad']['stops']]
LOOP={('BTL.BIN','sleep',0xF478),('BTL.BIN','native-wait-completed',0xF484)};sa,sb=STOPS(0),STOPS(1);loopDelta=[]
for op,i1,i2,j1,j2 in difflib.SequenceMatcher(a=sa,b=sb,autojunk=False).get_opcodes():
    if op=='equal':continue
    assert set(sa[i1:i2])|set(sb[j1:j2])<=LOOP,(op,sa[i1:i2],sb[j1:j2]);loopDelta.append([op,i2-i1,j2-j1])
liveDiffs['stopsBtlMoviePollDelta']=loopDelta
# field-turns527.json: identical except the live-timing fields the test script excludes and reports (live-timing-repeats.json).
for k in (0,1):
 d=run/f'repeat-{k}';g=read(d/'field-turns527.json')
 assert g['status']=='PASS_SCOPED_FIRST_BATTLE_TO_FIELD_RETURN' and g['opcode086']==0 and g['gsError'] is None and g['fieldReturn'] is not None
 assert all(x in g['fieldReturn']['scripts'] for x in ('BTL.BIN','REWARD.BIN','ADDEXP.BIN','ADDITEM.BIN','SC4500.BIN','FIELD.BIN'))
 assert [s[0] for s in g['battleMovies']['sources']]==[13412,13419,13421,13422,13441,13442,13445,13446]
 last=g['battleSamples'][-1];assert last['loads']==11 and last['eofs']==11 and last['pending']==''
 assert len(g['rewardDismissals'])>=1 and g['rewardDismissals'][0][-1]['phase']=='done'
 sl=read(d/'native-gamestart506-scenario.json')['scenarioLoads'];assert [x['name'] for x in sl]==['SC2000.BIN','SC2500.BIN','SC3000.BIN','SC3500.BIN','SC4000.BIN','SC4500.BIN'] and all(x['refused']==0 and x['rubyRefused']==0 for x in sl)
 assert read(d/'native-adv-text506-synthetic.json')['status']=='SKIPPED_ROUTE_ENDS_IN_BATTLE'
 reports+=[pin(d/n) for n in deterministic+list(LIVE)+['field-turns527.json','native-title364-menu.json','native-title364-frame-budget.json','battle-movie-preparation-timing.json','native-scenario506-preparation-timing.json']]
 b=read(d/'native-title364-frame-budget.json');assert b['status']=='PASS' and b['frameMaxMs']<=16.67
live=read(run/'live-timing-repeats.json');reports+=[pin(run/'live-timing-repeats.json')]
fail1=a/'NativeBattle528Acceptance';assert (fail1/'FAILED.txt').exists()
k526Fail=a/'NativeFieldKeys526With528Binary';assert (k526Fail/'FAILED.txt').exists();k526=a/'NativeFieldKeys526With528BinaryB';ki=read(k526/'identity.json');assert ki['status']=='PASS' and ki['probeSha256']==i['probeSha256'];reports+=[pin(k526/'identity.json'),pin(k526/'clock-journal-repeats.json')]
reg=a/'NativeSelect523With528Binary';ri=read(reg/'identity.json');assert ri['status']=='PASS' and ri['probeSha256']==i['probeSha256']
reports+=[pin(reg/'identity.json'),pin(reg/'stdout-0.log'),pin(reg/'stdout-1.log')]
u=read(a/'UnityQueueHost528Frame/identity.json');assert u['status']=='PASS' and u['unityVersion']=='6000.5.8f1'
for q in u['sources']:verify(q)
reports+=[pin(a/'UnityQueueHost528Frame/identity.json')]
ledger=r/'Tools/Artifacts/Workflow/route-runs.jsonl';reports+=[pin(ledger)]
src=['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/FieldKeyDriver.cs','Tools/Probes/CombatBoundaryProbe/NativeConcatTests.cs','Tools/Probes/CombatBoundaryProbe/Program.cs',
 'Tools/Automation/Test-NativeBattle528.ps1','Tools/Automation/Test-NativeFieldKeys526.ps1','Tools/Automation/Run-ProbeRoute.py','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeDirectText.cs','Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs',
 'Doc/CanonicalFieldInteraction.md','Doc/DevelopmentTestWorkflow.md']
sources=[pin(r/p) for p in src]+[pin(Path(__file__))]
# Exploratory runs (failed, stopped and build-failed included) are retained, not evidence.
failures=[pin(p) for p in sorted(a.glob('NativeBattle528Explore*/run.json'))+sorted(a.glob('NativeBattle528Explore*/stderr.log'))]+[pin(fail1/'FAILED.txt'),pin(fail1/'repeat-0/field-turns527.json'),pin(fail1/'repeat-1/field-turns527.json'),pin(k526Fail/'FAILED.txt'),pin(k526Fail/'repeat-0/field-keys526.json'),pin(k526Fail/'repeat-1/field-keys526.json')]
REQUESTS=['claude-request-5a1f58a5cad44b3e81c9881412c736da']
RESPONSES=['codex-response-32c37472']
RESPONSES=[next((r/'Doc/AgentCoordination/responses').glob(q+'*.json')).stem for q in RESPONSES]
sources+=[pin(r/'Doc/AgentCoordination/requests'/(q+'.json')) for q in REQUESTS]+[pin(r/'Doc/AgentCoordination/responses'/(q+'.json')) for q in RESPONSES]
mp=a/'NativeBattle528Manifest.json';assert not mp.exists()
scope=('528: the 527 keyboard route continued through the first battle to the FIELD return. BTL battle images prepared cold (four literal sites, battlers from master columns 11-14, column 9 divided, column 15 plain; authored operands checked). '
 'VM 0x236 destination check through ISys4NativeDirectMovieRuntime (the WorkspaceMovieJournal wrapper had been rejected). BTANINIT current-unit movie sources (8, same as the legacy Load-Data list) prepared once at BTL entry, one source at a time. '
 'Movie host work waited out in wall time without frames, owned-clock advance or route passes (native Run blocks the host). Nine battle 0x236 movies all reach EOF; REWARD dismissed by Enter (lock local 0x269); ADDEXP/ADDITEM; SC4500 (sixth scenario load, 0 refused); FIELD 0xC8@0x5284. '
 'Twice identical except the excluded live-timing fields (battle pass counts from the live movie backend, owned-clock offset, clock journal size; reported in live-timing-repeats.json; first attempt retained as failed); '
 'the scenario and 523 route records differ only in battle-time instruction counts and post-battle SC4500 message-click pass numbers (checked path by path). '
 '0x192 progress 5 before operand resolution (C-019). Text preparation 285 s -> 80 s with identical output. 526 (second attempt, after the 526 script got the separate live clock comparison; first attempt retained) and 523 regressions on the same binary PASS; Unity Tier2 PASS (UnityQueueHost528Frame).')
limitations=['Battle pass count depends on the live movie backend (2022 vs 2030 passes in the failed attempt); default-vs-SystemClock movie cadence unaccepted; no native timing evidence',
 'Battle visual phases (pre-hit battlers, Crossed Swords, entrances, Attack Order, HP-bar animation, rewards) not compared with the native video; no pixel/audio parity','Headless probe only: no Unity player frames for the route or battle',
 'All menu/choice/target selections, including the REWARD Enter, are test inputs (recorded); not proof of the user tutorial path','Post-route ADV synthetic fixtures skipped in this mode (the 523 regression runs them on the same binary)',
 '0x086 stays fail-closed (C-016/C-018)','Managed string variables carry no native declared length: C-019 codex-response-2315aa56 (tags 5/11 copy to the first NUL, tag 14 keeps the declared length) is not modelled; unreachable on this route (no embedded NUL produced)','Not integrated into GameSession/production; production still uses the fixture seams (ProductionActivationInventory)',
 'The published 527 manifest carries the 526 status string PASS_SCOPED_FIELD_KEY_APPROACH_TO_NEXT_PLAYER_WAIT (copy error in Publish-NativeFieldTurns527.py); its evidence and scope are unaffected']
mp.write_text(json.dumps(dict(status='PASS_SCOPED_FIRST_BATTLE_TO_FIELD_RETURN',scope=scope,reports=reports,binaries=binaries,sources=sources,protected=[dict(path=p,sha256=h) for p,h in zip(i['protectedPaths'],i['protectedHashes'])],
 retainedFailures=failures,failureIds=[],delegation='none (no subagents used for this milestone)',
 productionFactoryInstalled=False,limitations=limitations,coordinationRequests=REQUESTS,coordinationResponsesIntegrated=RESPONSES,liveTimingDifferences=liveDiffs),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);sha=pin(mp)['sha256'].lower();ident='First battle on the canonical route to the FIELD return'
assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=sha,scope=scope,stages=dict(
 native='BTL/REWARD/BTANINIT control flow and operands from authentic script bytes;movie runtime contracts reused (CombatC3Timing);0x192 progress from C-019',
 oracle='structural only: legacy checkpoint route (8 movie sources, nine 0x236 movies, REWARD/ADDITEM, FIELD return); numbers not compared (different RNG/state)',
 managed='Canonical route twice identical (except live-timing fields) from New Game through the first battle to FIELD 0xC8@0x5284;526/523 regressions PASS',
 unity='UnityQueueHost528Frame Tier2 PASS',production='not integrated',acceptance='open'),
 blockers='Battle visual/timing phases vs native video;live movie cadence;GameSession integration;0x086;type3 consumer;user acceptance open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress528:' not in s
s=s.replace(marker,'Progress528: the canonical fresh-start route completes the first battle (BTL images and BTANINIT movie sources prepared, 0x236 through the direct-movie interface, movie host work blocking the host, nine movies to EOF), REWARD, ADDEXP/ADDITEM and SC4500, and returns to the controllable FIELD selection wait; battle pass counts carry live movie timing. Evidence:Tools/Artifacts/CombatC3Animated/NativeBattle528Manifest.json. Next:compare the battle phases with the native video and integrate the route owners into GameSession.\n\n'+marker)
p.write_text(s,encoding='utf-8');print('PASS published BATTLE528;C3 open')
