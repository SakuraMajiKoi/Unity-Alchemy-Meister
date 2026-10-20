"""One-shot scoped publication; never promotes historical failed frame gates."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexViewObservation573UnityA';reg=a/'CodexViewObservation573RegressionA';out=a/'CodexViewObservation573Publication';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2,ensure_ascii=False);f.write('\n')
def pin(p,scope):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/name).write_bytes(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
rep=read(run/'canonical-view-observation573.json');old=read(reg/'canonical-view-unity559.json');plan=read(r/'Tools/Artifacts/Workflow/Plans/codex-view-observation-573-unity.json')
assert rep['status']=='PASS' and rep['checks']==43 and rep['phases']==6 and len(rep['rows'])==11 and rep['expectedEngineExceptions']==3
assert old['status']=='PASS' and old['checks']==16 and old['completedUpdates']==3 and old['budgetUpdates']==2
snapshots=[]
for item in plan['sourcePins']:
    p=r/item['path'];assert sha(p)==item['sha256'].lower(),item['path']
    q=out/'Sources'/item['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snapshots.append(pin(q,'Frozen573 source, not native or gameplay acceptance.'))
for directory in [run,reg]:
    ident=read(directory/'identity.json');assert ident['status']=='PASS' and ident['exit']==0 and ident['unity']=='6000.5.8f1'
    assert all(sha(r/x['path'])==x['sha256'].lower() for x in ident['sources'])
    assert all(sha(r/p)==h.lower() for p,h in zip(ident['protectedPaths'],ident['protectedHashes']))
    assert all(sha(r/x['path'])==x['sha256'].lower() for x in ident['assemblies'])
log=(run/'unity.log').read_text(encoding='utf-8-sig');start=log.index('InvalidOperationException: EXPECTED owned capture failure573');end=log.index('MonoPathRemapper:',start)
(out/'expected-exceptions.txt').write_text(log[start:end],encoding='utf-8')
assert 'Rethrow as AggregateException: Canonical Update and diagnostic observer both failed.' in log[start:end]
(out/'delegation.md').write_text('''# 573 bounded delegation and primary verification

Explicit gpt-6-luna read-only reviewer /root/route570_controller_review supplied572 fixture design and573 observer/lifetime review. No edits, tests, native tools or competing processes delegated. Primary owned implementation, actual Unity runs, full diagnostic inspection, identity checks and publication. Earlier570 review counterexample and exhausted564 guard/save reviewer remain retained; no reroute.

Reviewer found no concrete defect: callback snapshotted before body, exactly once in finally per entered Update; stopped view inert; clearing tick avoids capture-failure reuse; final callback survives release inside onStopped; combined failures retained by AggregateException. Null observer does not invoke callback. Bookkeeping overhead unmeasured; retained LastTick/failure after Release intentional. This is source review, provisional until primary checked source and actual engine fixtures.

Primary independently read all expected emitted exception blocks and verified43checks/6phases/11rows, plus unmodified559 regression16checks. Source pins are the frozen Sources manifest. Observer failure occurs after row capture, so phase4 row.failed=false describes body state at observation, while fixture separately asserts final failed/stopped state. 572 updated full-profile collector compiled but not rerun;572A retains incomplete observation coverage and failed84.8715ms gate.
''',encoding='utf-8')
scope='573actual Unity view observation:43checks/6phases/11rows PASS; one callback per entered Update, normal budget continuation/complete publication, refusal, release during stop, capture/observer/combined failure and inert teardown. Existing559 four-argument Attach regression16checks PASS. Updated572synchronous collector compiled but full profile not rerun; earlier timing coverage and all failed frames remain open.'
mp=a/'CodexViewObservation573Manifest.json'
save(mp,dict(schema=1,status='SCOPED_ACTUAL_UPDATE_OBSERVATION_PASS',scope=scope,productionActivated=False,productionIntegrationAccepted=False,c3='OPEN',c4='GATED',checks=43,phases=6,observedRows=11,expectedEngineExceptions=3,regressionChecks=16,sourceSnapshots=snapshots,evidence=[pin(p,scope) for p in [run/'canonical-view-observation573.json',run/'identity.json',run/'unity.log',reg/'canonical-view-unity559.json',reg/'identity.json',out/'expected-exceptions.txt',out/'delegation.md',r/'Tools/Artifacts/Workflow/CodexViewObservation573UnityStagesA/stages.json']],limits=['Pure numeric VM/fake VFS/frame owner and real2x3texture; no assets/native graph/Sound/bootstrap/player/OnGUI proof.','First synthetic budget chunk17.2212ms retained; no complete active rendered gameplay frame or performance acceptance. Observer diagnostic time follows body timing and must not be used to exclude production work.','572A84.8715ms and570Csevenhard failures unchanged. Updated572collector has not executed full profile; no retroactive timing-coverage claim.','Observer failure is known only after observer callback returns/throws; row metadata at callback entry is not final observer outcome.']))
for name in ['Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1
s=s.replace(marker,'Progress573: '+scope+' Manifest:Tools/Artifacts/CombatC3Animated/CodexViewObservation573Manifest.json.'+nl*2+marker)
start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+'Next actionable step: compose shared canonical bootstrap/presenter/view activation and joined lifetime behind explicit development capabilities; use focused actual Unity numeric/lifetime fixtures. Preserve572and570raw failed frames; no timing-only full-route replay or default activation before safety/window/audio/save/native/manual gates.'+s[end:];p.write_bytes(s.encode())
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Actual view observation573 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=dict(native='no new native contract',oracle='independent bounded source review, not native oracle',managed='actual Unity compile; numeric VM supplied fixture',unity='43new checks/6phases/11rows and16existing regression checks PASS; expected exception logs retained',production='optional actual view diagnostic observer; default frontend/player not activated',acceptance='C3OPEN; all historical frame/native/manual gates retained'),blockers='Default/player/bootstrap lifetime/input/audio/guards/save/native/manual acceptance; updated572full-profile timing collector not exercised.'));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='Actual engine Update on numeric VM/supplied frame owner and real Unity textures. Three expected failing engine updates retained/read including combined exception. Frozen source/protected/build identities verified. Independent source review integrated.',unknowns='Full guarded572collector only compiled, not rerun; historical timing coverage and failed frames unchanged. Default production activation/player/window/physical cursor/audible audio/full quarantine/persistence/native/manual acceptance open.',evidence=[pin(mp,scope)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt')
cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt')
print(json.dumps(dict(status='SCOPED_PASS',checks=43,regression=16,manifest=mp.relative_to(r).as_posix())))
