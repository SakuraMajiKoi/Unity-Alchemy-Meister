"""One-shot post-index measurement publication; retain raw failure independently.
Fresh artifacts only. Never rerun a partially completed publication.
"""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexScenarioPreparation614A';out=a/'CodexScenarioPreparation614Publication'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
intent=read(run/'intent.json');execution=read(run/'execution.json');rep=read(run/'Result/scenario-preparation612.json')
assert execution['functionalPreparation'] and execution['status']==rep['status']
assert all(execution[k] for k in ['sourcePinsStable','dependencyPinsStable','protectedPinsStable'])
assert all(rep[k] for k in ['functional','preparationAndRetirementVerified','retired','soundRetired']) and not rep['activeGameAfterDisposeAttempt']
assert rep['checks']==36 and rep['publications']==1 and len(rep['rows'])==2
assert all(sha(r/x['path'])==x['sha256'] for group in ['sources','dependencies','protected'] for x in intent[group])
rows=rep['rows'];durations=rep['directCallMilliseconds'];ms=rep['gameSessionUpdateAndPresentMs']
scope=f"614guarded cold-context scenario11543 preparations and joined retirement verified36checks after613literal index. Method{durations[0]:.4f}/{durations[1]:.4f}ms, closure{rows[0]['closureMs']:.4f}/{rows[1]['closureMs']:.4f}ms. Overall{execution['status']}, firstLOGOcomponent{ms:.4f}ms retained independently. Same diagnostic profile, no authentic599cause/native/Unity/save/frame acceptance."
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True)
    with (out/name).open('xb') as f:f.write(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
failure_files=[];fids=[]
if rep['frameFailure']:
    assert execution['status']=='FAIL_RAW_FRAME'
    fids=[read(run/'failure-registration.txt')['failure_id']]
    failure_files=[run/x for x in ['failure-event.json','failure-registration.txt']]
else:assert execution['status']=='PASS_SCOPED_DIAGNOSTIC'
out.mkdir();snap=[]
for x in intent['sources']:
    p=r/x['path'];q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
for name in ['Plan.md','ProjectProgress.metadata.json','FrameBudgetLedger.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
if ms>16.67:
    ledger=read(r/'Doc/FrameBudgetLedger.json');entry=next(e for e in ledger['entries'] if e['id']=='FB-029')
    assert not any(x['run']==(run/'Result').relative_to(r).as_posix() for x in entry['observations'])
    entry['failureIds']=list(dict.fromkeys(entry['failureIds']+fids))
    entry['observations'].append(dict(run=(run/'Result').relative_to(r).as_posix(),ms=ms,note='Post613 traversal change, same612cold fixture; one firstLOGO Tick+Present component, excludes Unity/OnGUI. Direct preparations are separate diagnostics, not displayed frames. No common cause inferred.'))
    (r/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');cmd([r/'Tools/Automation/Frame-Budget-Ledger.py','render'],'ledger-render.txt')
evidence=[r/'Doc/CanonicalScenarioPreparation614.md',Path(__file__).resolve(),*[run/x for x in ['intent.json','execution.json','Result/scenario-preparation612.json','build.stdout.log','build.stderr.log','test.stdout.log','test.stderr.log']],*failure_files,a/'CodexLiteralCallWrites613Manifest.json',a/'CodexScenarioPreparation612Manifest.json']
unknowns=['Cold context differs from authentic599scenario entry; cross-run timing is not controlled causal attribution','FirstLOGO and all retained fullframe/native visual/audio/input/save/manual gates remain open','Full source/device/font/movie/audio/VM/clock producer restoration and canonical save admission remain incomplete']
mp=a/'CodexScenarioPreparation614Manifest.json'
save(mp,dict(schema=1,status='FAIL' if rep['frameFailure'] else 'PASS_SCOPED_DIAGNOSTIC',scope=scope,functionalPreparation=True,actualRealPreparation=True,actualNewPlayerRoute=False,actualUnity=False,c3='OPEN',c4='GATED',failureIds=fids,sourceSnapshots=snap,evidence=[pin(p) for p in evidence],productionActivated=False,unknowns=unknowns))
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1;s=s.replace(marker,'Progress614: '+scope+' Manifest:'+mp.relative_to(r).as_posix()+'.'+nl*2+marker);start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+'Next actionable step: close the next production owner/persistence dependency with focused source/contract tests; retain firstLOGO and fullframe failures, avoid unchanged timing-only replays, keep canonical-save admission closed.'+s[end:];p.write_bytes(s.encode())
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Focused post-index preparation614 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=dict(native='no native opcode/timing promotion',oracle='613old-predicate/fixed VFS proofs; authentic context unproved',managed='36real preparation checks; raw status preserved',unity='not executed',production='613index exercised in guarded shared owner; no default/save activation',acceptance='C3OPEN C4gated; failures retained'),blockers='; '.join(unknowns)));p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='Same612fixture and36numeric invariant/retirement checks after613source change; all source/helper/protected pins stable. No fullbattle or Unity run. All prior failures retained.',unknowns='; '.join(unknowns),evidence=[pin(mp)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print(json.dumps(dict(status='PUBLISHED_SCOPED',manifest=mp.relative_to(r).as_posix())))
