"""One-shot evidence accounting: cold readiness proven, fixed timing extractor failed."""
from pathlib import Path
import json,hashlib,subprocess,sys,uuid,datetime
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexBattleOff551C';out=a/'CodexColdMusic551Publication';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p,scope='Exact retained identity and scoped result only.'):
    return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def command(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True,text=True);(out/name).write_text(p.stdout+p.stderr,encoding='utf-8');assert p.returncode==0,p.stdout+p.stderr
    return p.stdout.strip()
rep=read(run/'canonical-session533.json');identity=read(run/'identity.json');plan=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-cold-music-551c.json')
assert rep['status']==identity['status']=='PASS' and rep['gatedFrameMaxMs']<33
assert rep['battleMusicTaskReused'] and rep['battleMusicInitiallyReady'] and rep['battleMusicReady'] and rep['battleMusicCandidates']==[8,32,31]
assert all(pin(r/x['path'])['sha256']==x['sha256'].lower() for x in plan['source_pins'])
assert all(pin(r/p)['sha256']==h.lower() for p,h in zip(identity['protectedPaths'],identity['protectedHashes']))
equiv=read(run/'native-ogg-prepared535-tests.json');assert equiv['status']=='PASS' and (equiv['cases'],equiv['refills'],equiv['comparedBytes'])==(4,100,35280000)
assert read(run/'compact-comparison-execution.json')['exit']==1
before=out/'before';before.mkdir()
for name in ['Plan.md','CanonicalGameSessionHost.md','ProjectProgress.metadata.json','FrameBudgetLedger.json','FrameBudgetLedger.md','WorkflowFailures.json']:(before/name).write_bytes((r/'Doc'/name).read_bytes())
command([r/'Tools/Automation/Frame-Budget-Ledger.py','record',run],'ledger-record.txt');command([r/'Tools/Automation/Frame-Budget-Ledger.py','check',run],'ledger-check.txt')
event=dict(test='compact551 fixed comparator counter detection',build=None,subsystem='C020 compact timing551',classification='comparison extraction failure',normalized_signature='Fixed off comparator StopIteration while finding counter after chosen hit1',raw_signature=(run/'compact-comparison.stderr.log').read_text(),evidence=pin(run/'compact-comparison.stderr.log'),measurements=dict(routeFrameBudgetPass=True,nativeTimingAccepted=False),manifests=[])
save(out/'comparator-failure.json',event);failure=command([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',out/'comparator-failure.json'],'comparator-registration.txt')
analysis=dict(status='COLD_READINESS_PASS_NATIVE_COMPARISON_FAILED',waitMs=rep['battleMusicWaitMs'],initiallyReady=True,taskReused=True,candidates=rep['battleMusicCandidates'],gatedFrameMaxMs=rep['gatedFrameMaxMs'],captureSamples=rep['captureSamples'],loads=[v for v in rep['soundLoads'] if v['logicalId']=='BGM032.OGG'],failureRegistration=failure,
    findings=['Selected BGM32 reuses an exact cold-owned ready task. Entry wait0.0068ms versus550623.6232ms; same runtime selection/codec matching/fallback, actual load5.4264ms/8globalexchanges.21tasks complete at load. This is readiness evidence, not historical548cause proof.',
    'Fixed comparator cannot find counter after its selected hit1. Metrics diagnosis shows cards chosen at1.727s and hit1 at3.074s; earlier550cards1.176/hit1=1.774. These predicates are observation heuristics, not native semantic anchors. No phase relabeling or threshold change accepted; no current native timing result.',
    'Four realmedia cases/100refills/35280000bytes exact,244-to242sample difference not semantic coverage. C3/player/HP/production/manual/548cause remain open.'],
    next='Prioritize reproduced positive-delay sampling boundary552: preserve native pre-sleep elapsed for callback selection and correct manager-specific sleep/journal/replay contract before another live route. Inspect actual timed-point dispatch choices and full host ordering; retain comparator failure and use independent phase evidence before any extractor revision.')
save(out/'analysis.json',analysis)
reports=[out/'analysis.json',out/'ledger-record.txt',out/'ledger-check.txt',out/'comparator-registration.txt',run/'identity.json',run/'canonical-session533.json',run/'presentation-timeline.json',run/'native-ogg-prepared535-tests.json',run/'compact-comparison-execution.json',run/'compact-comparison.stderr.log',a/'CodexCompact551ComparatorDiagnosis/result.json',a/'CodexColdMusic551A/execution.json',a/'CodexColdMusic551A/Result/result.json',a/'CodexColdMusic551Supplemental/result.json',a/'CodexColdMusicCompile551B/identity.json',a/'CodexColdMusic551Integration-4639edb656db423e86f3c66c81af268d/result.json',a/'CodexColdMusic551Integration-4639edb656db423e86f3c66c81af268d/before-image-recovery.json']
scope='551cold authored literal BGM candidates and exact task reuse:12focused checks plus11completion/9readiness/49parsed-input checks, UnitycompilePASS, compact route/ledgerPASS27.0104ms/242captures/FIELDreturn. SelectedBGM32 alreadyready/reused, entrywait0.0068ms;4realmedia byte casesPASS. Fixed native comparator FAILED counter extraction; native timing unaccepted,548cause unknown.'
mp=a/'CodexColdMusic551Manifest.json';save(mp,dict(status='COLD_READINESS_PASS_NATIVE_COMPARISON_FAILED',scope=scope,reports=[pin(p) for p in reports],sources=plan['source_pins'],nativeParity=False,productionActivated=False,uncovered=analysis['next']))
audit=r/'Doc/Game Systems/Opcodes/timed-delay-sampling-codex-496a30cd3db04b2fa8563f65347e4962';test=a/'CodexTimedDelay552A'
assert read(test/'execution.json')['status']=='PASS' and read(test/'Result/result.json')['checks']==9
proof=a/'CodexTimedDelay552Manifest.json'
scope552='552retained native short-positive-delay source-order gap plus9current551VM synthetic-clock checks reproduce wake33 selecting overdue where pre-sleep native equation selects on-time. Source-derived arithmetic, not native/live execution or visible mismatch cause. Journal lacks manager10..49ms sleep purpose; caller listing truncation retained.'
save(proof,dict(status='SOURCE_ORDER_GAP_MANAGED_FIXTURE_REPRODUCED',scope=scope552,reports=[pin(p) for p in [audit/'result.json',audit/'host-journal-supplement.json',test/'intent.json',test/'execution.json',test/'Result/result.json',r/'Doc/Game Systems/Opcodes/TimedBranchPositiveDelaySampling-Codex-2026-10-15.md']],nativeExecution=False,nativeParity=False,productionActivated=False))
p=r/'Doc/ProjectProgress.metadata.json';m=read(p)
for ident,manifest,scope_,stages in [
    ('Cold selected battle music (Codex cover)',mp,scope,dict(native='no new native contract',oracle='literal/task fixtures; native event extractor failed',managed='build and4realmedia byte cases PASS',unity='compile/compact route ledger PASS27.0104ms; native timing unavailable',production='not activated',acceptance='open')),
    ('Timed positive-delay sampling gap (Codex cover)',proof,scope552,dict(native='retained manager instruction source-order review',oracle='root-authored ordinary arithmetic, not independent native execution',managed='9current VM synthetic-clock checks reproduce discrepancy',unity='no corrected implementation or Unity proof',production='not activated',acceptance='open'))]:
    assert not any(x['id']==ident for x in m['boundaries']);m['boundaries'].append(dict(id=ident,manifest=manifest.relative_to(r).as_posix(),sha256=pin(manifest)['sha256'],scope=scope_,stages=stages,blockers=analysis['next']))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
def edit(p,fn):
    s=p.read_bytes().decode('utf-8');nl='\r\n' if '\r\n' in s else '\n';p.write_bytes(fn(s,nl).encode('utf-8'))
def planned(s,nl):
    marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress551:' not in s
    s=s.replace(marker,'Progress551: '+scope+' Manifest:Tools/Artifacts/CombatC3Animated/CodexColdMusic551Manifest.json.'+nl*2+'Progress552: '+scope552+' Manifest:Tools/Artifacts/CombatC3Animated/CodexTimedDelay552Manifest.json.'+nl*2+marker)
    start=s.index('Next actionable step:');end=s.index(nl,start);return s[:start]+'Next actionable step: '+analysis['next']+s[end:]
edit(r/'Doc/Plan.md',planned)
def hosted(s,nl):
    marker='## Open gate-6 item: isolated live-movie frame stalls';assert s.count(marker)==1
    return s.replace(marker,'- **551–552 (Codex cover):** '+scope+' '+scope552+' '+analysis['next']+' C3 OPEN/C4 gated.'+nl*2+marker)
edit(r/'Doc/CanonicalGameSessionHost.md',hosted)
rec=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope+' '+scope552,verification_scope='One changed-source613.8second compact route, source/protected pins stable, readiness/media/frame evidence separated from failed native extraction. Actual current VM source-order fixture9checks; no native execution/threshold changes/image views.',unknowns=analysis['next']+' Remaining C3 production/HP/player/persistence/manual gates and548cause remain open.',evidence=[pin(mp,scope),pin(proof,scope552)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,rec);command([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange-publication.txt')
print('Published551 readiness/frame PASS; comparator failure retained.552source/managed gap reproduced, no native parity.')
