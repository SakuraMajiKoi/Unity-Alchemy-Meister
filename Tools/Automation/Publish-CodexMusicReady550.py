"""One-shot accounting/publication of exact 550 evidence; no acceptance promotion."""
from pathlib import Path
import json, hashlib, subprocess, sys, uuid, datetime
r=Path.cwd(); a=r/'Tools/Artifacts/CombatC3Animated'; run=a/'CodexBattleOff550C'
out=a/'CodexMusicReady550Publication'; out.mkdir()
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p,scope='Exact retained identity and scoped result only.'):
    return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
def save(p,x):
    with p.open('x',encoding='utf-8') as f: json.dump(x,f,indent=2); f.write('\n')
def command(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True,text=True)
    (out/name).write_text(p.stdout+p.stderr,encoding='utf-8'); assert p.returncode==0,p.stdout+p.stderr
    return p.stdout
rep=read(run/'canonical-session533.json'); identity=read(run/'identity.json')
plan=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-music-ready-550c.json')
timeline=read(run/'presentation-timeline.json')
assert rep['status']==identity['status']=='PASS' and rep['gatedFrameMaxMs']<33
assert all(pin(r/x['path'])['sha256']==x['sha256'].lower() for x in plan['source_pins'])
assert all(pin(r/p)['sha256']==h.lower() for p,h in zip(identity['protectedPaths'],identity['protectedHashes']))
assert rep['battleMusicReady'] and not rep['battleMusicInitiallyReady']
equiv=read(run/'native-ogg-prepared535-tests.json')
assert equiv['status']=='PASS' and (equiv['cases'],equiv['refills'],equiv['comparedBytes'])==(4,100,35280000)
cmp=a/'CodexBattleOffTimeline550D/battle-off-timeline-comparison.json'; c=read(cmp)
assert c['status']=='DIFFERENT' and sum(x['status']=='DIFFERENT' for x in c['durations'])==3
before=out/'before'; before.mkdir()
for name in ['Plan.md','CanonicalGameSessionHost.md','ProjectProgress.metadata.json','FrameBudgetLedger.json','FrameBudgetLedger.md','WorkflowFailures.json']:
    (before/name).write_bytes((r/'Doc'/name).read_bytes())
command([r/'Tools/Automation/Frame-Budget-Ledger.py','record',run],'ledger-record.txt')
command([r/'Tools/Automation/Frame-Budget-Ledger.py','check',run],'ledger-check.txt')
failures=[]
for label,path,signature,raw in [
    ('comparator-setup',run/'native-comparison.stderr.log','Off comparator invoked using animated positional CLI','argparse exit2 before comparison; corrected in fresh wrapper/output'),
    ('native-timing',cmp,'Compact550 native timing DIFFERENT at dim/cards, cards/hit1, counter/hit2','Three nonoverlapping fixed nativePTS duration intervals; route frame budget passes')]:
    event=dict(test=label,build=None,subsystem='C020 compact timing550',classification='setup failure' if label=='comparator-setup' else 'native timing mismatch',normalized_signature=signature,raw_signature=raw,evidence=pin(path),measurements=dict(nativeParity=False),manifests=[])
    p=out/(label+'-failure.json'); save(p,event)
    failures.append(command([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',p],label+'-registration.txt').strip())
loads=[x for x in rep['soundLoads'] if x['channel']==11 and x['logicalId'] in ['BGM032.OGG','BGM014.OGG']]
points=[x for x in timeline['timedPoints'] if x['opcode']==0xd3 and x['offset']==0x14030]
analysis=dict(status='READINESS_PASS_NATIVE_TIMING_DIFFERENT',gatedFrameMaxMs=rep['gatedFrameMaxMs'],battleBgm=rep['battleBgm'],initiallyReady=rep['battleMusicInitiallyReady'],ready=rep['battleMusicReady'],waitMs=rep['battleMusicWaitMs'],captureSamples=len(timeline['rows']),movieLoads=rep['movieLoads'],loads=loads,compactScheduleEntries=points,failures=failures,
    findings=['Selected preparation Task joined at existing BTL loading boundary;623.6232ms wait. Actual BGM032 load4.5681ms. This removes the observed pending-task race domain, not the unknown cause of548.',
    'Four real media replay/fallback cases,100refills,35280000bytes exact. Eleven controlled completion checks do not independently prove successful codec execution.',
    'Three pre-D3 observations at0x14030 have locals[0,600,16,38]. Before-dispatch cursor/records describe the preceding schedule, not the reset result.',
    'Native comparator has3nonoverlapping durations. Firsthit-to-counter overlaps, but native timing remains unaccepted. New loading wait may affect clock aging/visible anchors; cause not established.',
    'Strict Editor profile aborts on preparation timeout/fault; this is fixture policy, not native failure behavior. Legacy void API and codec fallback remain unchanged.'],
    next='Move eligible authored literal battle-BGM candidates into cold preparation before live.Start and reuse only exact pending/unclaimed owned tasks with matching source identity. Preserve dynamic fallback, clock/order/state and byte replay; test before one justified compact replay. Do not retune native thresholds or authored durations.')
save(out/'analysis.json',analysis)
paths=[out/'analysis.json',out/'ledger-record.txt',out/'ledger-check.txt',out/'comparator-setup-registration.txt',out/'native-timing-registration.txt',run/'identity.json',run/'canonical-session533.json',run/'presentation-timeline.json',run/'native-ogg-prepared535-tests.json',run/'native-comparison-execution.json',run/'native-comparison.stderr.log',run/'compact-comparison-execution.json',cmp,a/'CodexMusicReady550A/intent.json',a/'CodexMusicReady550A/execution.json',a/'CodexMusicReady550A/Result/result.json',a/'CodexMusicCompile550B/identity.json',a/'CodexMusicReady550Integration-77b9964d0902415a87710551b844301a/result.json',a/'CodexMusicReady550Integration-77b9964d0902415a87710551b844301a/fixture-policy-scope.json']
mp=a/'CodexMusicReady550Manifest.json'
scope='550 selected-BGM readiness completion:11checks/build/UnitycompilePASS;compact route and ledgerPASS26.7804ms,244captures/FIELDreturn;623.6232ms entry loading wait. Four media byte-equivalence cases PASS. Native timing DIFFERENT at3intervals, no parity/production/user acceptance;548cause still unknown.'
save(mp,dict(status='READINESS_PASS_NATIVE_TIMING_DIFFERENT',scope=scope,reports=[pin(p) for p in paths],sources=plan['source_pins'],nativeParity=False,productionActivated=False,retainedFailure='59dd9b0bb23a1e4217cfb71a',uncovered=analysis['next']))
p=r/'Doc/ProjectProgress.metadata.json'; m=read(p)
ident='Selected battle music completion (Codex cover)'; assert not any(x['id']==ident for x in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'],scope=scope,stages=dict(native='no new native contract',oracle='11completion checks; fixed nativePTS reports3differences',managed='build and4real media replay/fallback cases PASS',unity='compile and compact route/frame ledger PASS; timing DIFFERENT',production='not activated',acceptance='open'),blockers=analysis['next']))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
def edit(path,fn):
    s=path.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in s else '\n'; path.write_bytes(fn(s,nl).encode('utf-8'))
def planedit(s,nl):
    marker='Remaining gates, in dependency order:'; assert s.count(marker)==1 and 'Progress550:' not in s
    s=s.replace(marker,'Progress550: '+scope+' Manifest:Tools/Artifacts/CombatC3Animated/CodexMusicReady550Manifest.json.'+nl*2+marker)
    start=s.index('Next actionable step:'); end=s.index(nl,start)
    return s[:start]+'Next actionable step: '+analysis['next']+s[end:]
edit(r/'Doc/Plan.md',planedit)
section='- **550 — selected BGM readiness verified; compact native timing DIFFERENT (Codex cover).** '+scope+' '+analysis['next']+' C3 OPEN/C4 gated. Manifest:`Tools/Artifacts/CombatC3Animated/CodexMusicReady550Manifest.json`.'
def hosted(s,nl):
    marker='## Open gate-6 item: isolated live-movie frame stalls'; assert s.count(marker)==1
    return s.replace(marker,section+nl*2+marker)
edit(r/'Doc/CanonicalGameSessionHost.md',hosted)
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='Exact source/protected identities stable;11controlled task checks,actualUnitycompile,one604second authored compact run,4realmedia equality cases; fixed existing comparator, no screenshots viewed.',unknowns=analysis['next']+' Earlier548hard failure cause unresolved; full animated/compact/native/player/user/persistence/production gates remain.',evidence=[pin(mp,scope)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json'); save(draft,record)
command([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange-publication.txt')
print('Published550 readiness PASS; native timing DIFFERENT retained; C3 open.')
