"""Publish diagnostic pass, leave548 failure/cause and native acceptance open."""
from pathlib import Path
import json,hashlib,statistics,subprocess,sys,uuid,datetime
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexBattleSound549C';out=a/'CodexSoundLoad549Publication';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p,scope='Exact retained identity and recorded scope only.'):
    return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
rep=read(run/'canonical-session533.json');identity=read(run/'identity.json');plan=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-sound-load-549c.json');t=read(run/'presentation-timeline.json')
assert rep['status']==identity['status']=='PASS' and rep['gatedFrameMaxMs']<33
assert all(pin(r/x['path'])['sha256']==x['sha256'].lower() for x in plan['source_pins'])
assert all(pin(r/p)['sha256']==h.lower() for p,h in zip(identity['protectedPaths'],identity['protectedHashes']))
loads=rep['soundLoads'];assert len(loads)==69 and all(s['completed'] for s in loads)
btl=next(s for s in loads if s['pass']==25992 and s['channel']==11);ret=next(s for s in loads if s['pass']==26615 and s['channel']==11)
assert btl['logicalId']=='BGM032.OGG' and btl['readinessBefore']==[19,19,15,0]
assert ret['logicalId']=='BGM014.OGG' and ret['outcomesAfter']==['(no transcript):rebuilt-after-2']
cmp=a/'CodexBattleTimeline549C/battle-timeline-comparison.json';c=read(cmp)
assert c['status']=='REVIEW_REQUIRED' and len(c['durations'])==8 and all(x['status']=='OVERLAP' for x in c['durations'])
before=out/'before';before.mkdir()
for name in ['Plan.md','CanonicalGameSessionHost.md','ProjectProgress.metadata.json','FrameBudgetLedger.json','FrameBudgetLedger.md']:(before/name).write_bytes((r/'Doc'/name).read_bytes())
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Frame-Budget-Ledger.py'),'record',str(run)],capture_output=True,text=True);(out/'ledger-record.txt').write_text(p.stdout+p.stderr,encoding='utf-8');assert p.returncode==0
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Frame-Budget-Ledger.py'),'check',str(run)],capture_output=True,text=True);(out/'ledger-check.txt').write_text(p.stdout+p.stderr,encoding='utf-8');assert p.returncode==0
analysis=dict(status='PASS_DIAGNOSTIC_ROUTE_CAUSE_UNRESOLVED',sourcePinsStable=True,protectedPinsStable=True,seconds=identity['seconds'],gatedFrameMaxMs=rep['gatedFrameMaxMs'],soundLoads=len(loads),captureSamples=len(t['rows']),btlLoad=btl,returnLoad=ret,
 findings=['Corresponding current BTL pass25992 loadsBGM032.OGG/source31/channel11 in6.0507ms,8globalcodec exchanges; all19preparation tasks complete, one unclaimed transcript becomes claimed. Empty load outcomes do not establish final adoption; it can complete in Start.',
 'Later FIELD-return loading pass26615 loadsBGM014.OGG/source13/channel11 in5.413ms, with no-transcript rebuild-after2. Aggregate outcome therefore cannot locate the earlier548 hard failure.',
 'Prepared property18 versus host preparedMusic19 is a snapshot-counter distinction, not evidence of missing/pending work. Readiness directly reports19complete at current BTL load.',
 '548 active86.5473ms/sound69.2009ms failure remains unresolved and retained. A diagnostic-only pass does not fix it or prove which stage caused it.',
 'Current source has an independent readiness gap: Prepare starts a Task, whereas CreateCodec selects only completed tasks; the BTL entry PrepareMusic call does not await its selected task. A bounded source-specific completion guarantee at the existing loading boundary can remove that race domain, without claiming it caused548.',
 'Existing actualPTS comparator gives8overlaps and REVIEW_REQUIRED. Exchange intervals are broad and participant dependent; HP-drain list empty. No new HP, native visual/timing or user acceptance.'],
 next='Expose completion of the selected BGM preparation and join it at the existing BTL loading boundary; retain exact replay/fallback/order/bytes and measure readiness. Keep548failure cause open; no third diagnostic replay without this concrete contract change.',
 reports=[pin(run/'identity.json'),pin(run/'canonical-session533.json'),pin(run/'presentation-timeline.json'),pin(cmp),pin(out/'ledger-check.txt')])
save(out/'analysis.json',analysis)
reports=[out/'analysis.json',out/'ledger-record.txt',out/'ledger-check.txt',a/'CodexSoundLoad549A/intent.json',a/'CodexSoundLoad549A/execution.json',a/'CodexSoundLoad549A/Result/result.json',a/'CodexSoundCompile549B/identity.json',a/'CodexSoundCompile549B/unity.log',run/'identity.json',run/'canonical-session533.json',run/'presentation-timeline.json',run/'native-comparison-execution.json',cmp,
 a/'CodexSoundLoad549Integration-a2d0225e780c4962ad76918971822c85/result.json',a/'CodexSoundLoad549Integration-a2d0225e780c4962ad76918971822c85/readiness-interpretation.json']
mp=a/'CodexSoundLoad549Manifest.json';scope='549 opt-in per-load diagnostics: Unity route/frame ledgerPASS26.2388ms,69sound loads, source/protected pins stable. BTL BGM32 load6.0507ms/all19tasks complete; no-transcript outcome belongs to later BGM14return.54886.5473ms failure/cause remain open; current native timeline REVIEW_REQUIRED.'
save(mp,dict(status='PASS_SCOPED_DIAGNOSTICS_PRIOR_FAILURE_UNRESOLVED',scope=scope,reports=[pin(p) for p in reports],sources=plan['source_pins'],nativeParity=False,productionActivated=False,retainedFailure='59dd9b0bb23a1e4217cfb71a',uncovered='Historical source/readiness cause not recovered, compact timing, readiness guarantee, FB006 and remaining production/persistence/player/manual gates. No source/adoption/semantic correction yet.'))
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Sound-load identity diagnostics (Codex cover)';assert not any(x['id']==ident for x in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'],scope=scope,stages=dict(native='no new engine contract',oracle='9held-task metadata checks; existing fixedPTS comparator',managed='current build; observation only, no fix',unity='549BcompilePASS;549Croute/ledgerPASS; native timelineREVIEW_REQUIRED',production='not activated',acceptance='open;548failure retained'),blockers=analysis['next']+' C3 open/C4 gated.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
def edit(p,fn):
    s=p.read_bytes().decode('utf-8');nl='\r\n' if '\r\n' in s else '\n';p.write_bytes(fn(s,nl).encode('utf-8'))
entry='Progress549: sound-load identity diagnostic route and ledger PASS26.2388ms/69loads;54886.5473ms failure remains unresolved. Current corresponding BTL BGM032 load6.0507ms with19complete tasks; aggregate no-transcript rebuild belongs to later BGM014return, so it does not identify548cause.9readiness checks and exact Unity compilePASS;355captures/11movies/FIELD return/source-protected stable. Native comparator8overlaps but REVIEW_REQUIRED, no HP/native acceptance. Manifest:Tools/Artifacts/CombatC3Animated/CodexSoundLoad549Manifest.json. Next:source-specific BGM readiness completion at existing loading boundary, not another unchanged diagnostic route; compact timing/FB006 and other C3 gates remain.'
def planedit(s,nl):
    marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress549:' not in s;s=s.replace(marker,entry+nl*2+marker)
    start=s.index('Next actionable step:');end=s.index(nl,start)
    return s[:start]+'Next actionable step: expose and join selected battle BGM preparation completion at the existing loading boundary, preserving exact replay/fallback/source/order/bytes.549proved current ready BGM32 and localized aggregate rebuild to return BGM14;548failure cause remains open. Verify the concrete readiness contract, then corrected compact timing/FB006 and handed-off ownership/production gates; do not repeat the unchanged diagnostic route.'+s[end:]
edit(r/'Doc/Plan.md',planedit)
section='''
- **549 — sound-load identity diagnostic PASS; prior failure unresolved (Codex cover, 2026-10-15).** Runtime compile/9held-task metadata checks and actual Unity release compile-only pass; one frozen608second animated route/ledger passes26.2388ms,69completed sound loads,355captures,11movie runs/FIELD return, source/protected pins stable. This adds observation, not a fix.
  - Current corresponding BTL pass25992: channel11/source31 BGM032.OGG load6.0507ms,8globalcodec exchanges, readiness[19started,19complete,15unclaimed,0failed]→14unclaimed. A load can claim a transcript before Start records adoption, so empty load-outcome list is not failure. Later return pass26615/source13 BGM014.OGG5.413ms owns the aggregate no-transcript rebuild-after2. Prepared18 versus requested19 is a counter snapshot, not current task readiness.
  - 548active86.5473ms/sound69.2009ms failure remains open; no retrospective source/readiness/causality claim. Current PrepareMusic starts work without joining its selected Task, while codec selection excludes incomplete tasks: fix that explicit readiness guarantee at the existing loading boundary, preserving replay/fallback and native state, then measure. No third unchanged diagnostic route.
  - Fixed actualPTS comparator reports8overlaps but REVIEW_REQUIRED; broad exchange intervals and emptyHP-drain observations do not prove native parity. No frames viewed or thresholds changed. Manifest:`Tools/Artifacts/CombatC3Animated/CodexSoundLoad549Manifest.json`. C3 OPEN/C4 gated; compact timing/FB006/production/persistence/player/user gates remain.
'''
edit(r/'Doc/CanonicalGameSessionHost.md',lambda s,nl:s.replace('## Open gate-6 item: isolated live-movie frame stalls',section.replace('\n',nl)+nl+'## Open gate-6 item: isolated live-movie frame stalls'))
ident='codex-response-'+uuid.uuid4().hex
record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope+' Next concrete change is selected-BGM preparation completion at existing loading boundary; do not infer old cause or repeat unchanged diagnostics.',verification_scope='9held-task metadata checks/no worker execution, actualUnitycompile76seconds, one608second actualroute69loads/355captures/11runs/FIELD return/source-protectedstable;31over-target observations recorded. Existing actualPTS8overlaps REViewRequired, no new native/player/HP/user acceptance.',unknowns=analysis['next']+' Earlier548failure remainsunresolved; compact timing and C3remaininggates remainopen.',evidence=[pin(mp,'Current scoped diagnostics, precise operation/readiness data and prior-failure limits.')])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record)
subprocess.run([sys.executable,str(r/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],check=True)
print('Published549 diagnostic pass;548failure and native acceptance remain open')
