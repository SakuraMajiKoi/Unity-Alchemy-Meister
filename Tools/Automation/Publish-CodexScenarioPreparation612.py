"""One-shot612 publication; preserve overall raw FAIL independently of preparation."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexScenarioPreparation612A';out=a/'CodexScenarioPreparation612Publication'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
scope='612guarded real11543 cold-context preparation twice and joined retirement verified36checks; first method919.6212ms/closure664.7799ms vs repeat34.3681ms. OverallFAIL raw firstLOGO GameSessionTick+Present65.8377ms retained FB029. Context differs from authentic11543, no599cause/native/Unity/save/frame acceptance.'
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True)
    with (out/name).open('xb') as f:f.write(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
intent=read(run/'intent.json');execution=read(run/'execution.json');rep=read(run/'Result/scenario-preparation612.json')
assert execution['status']==rep['status']=='FAIL_RAW_FRAME' and execution['functionalPreparation']
assert all(execution[k] for k in ['sourcePinsStable','dependencyPinsStable','protectedPinsStable'])
assert all(rep[k] for k in ['functional','preparationAndRetirementVerified','retired','soundRetired']) and not rep['activeGameAfterDisposeAttempt']
assert rep['checks']==36 and rep['publications']==1 and len(rep['rows'])==2 and rep['frameFailure'] and rep['gameSessionUpdateAndPresentMs']==65.8377
assert all(sha(r/x['path'])==x['sha256'] for group in ['sources','dependencies','protected'] for x in intent[group])
fid=read(run/'failure-registration.txt')['failure_id'];assert fid=='c3b0635d55aa1b11e9ff5b0f'
ledger=read(r/'Doc/FrameBudgetLedger.json');assert not any(e['id']=='FB-029' for e in ledger['entries'])
out.mkdir();snap=[]
for x in intent['sources']:
    p=r/x['path'];q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
for name in ['Plan.md','ProjectProgress.metadata.json','FrameBudgetLedger.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
ledger['entries'].append(dict(id='FB-029',status='open',title='.NET native bootstrap first LOGO step and presentation component',where='612guarded FirstBattle fixture: one GameSession Tick plus PresentCanonicalFrame at LOGO17731@652, excluding Unity/OnGUI overhead.',match=dict(driver='dotnet-canonical-game-session',profile='scenario-preparation612'),likelyCause='Unknown; no VM/frame split or common cause with Unity/scenario stalls established.',likelySolution='Keep gate open; focused cause-directed work at meaningful integration boundaries, no timing-only fullbattle replay.',failureIds=[fid],observations=[dict(run=(run/'Result').relative_to(r).as_posix(),ms=rep['gameSessionUpdateAndPresentMs'],note='Single measured component sample, all intervals above16.67ms retained. Direct scenario preparation is separate diagnostic work, not a displayed frame.')]))
(r/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');cmd([r/'Tools/Automation/Frame-Budget-Ledger.py','render'],'ledger-render.txt')
evidence=[r/'Doc/CanonicalScenarioPreparation612.md',Path(__file__).resolve(),*[run/p for p in ['intent.json','execution.json','Result/scenario-preparation612.json','failure-event.json','failure-registration.txt','build.stdout.log','build.stderr.log','test.stdout.log','test.stderr.log']],a/'CodexScenarioStages606Manifest.json',a/'CodexFrontend599Manifest.json',a/'CodexBootstrap604Manifest.json']
mp=a/'CodexScenarioPreparation612Manifest.json';unknowns=['Cold node10/globals/direct-bank context differs from authentic11543; no599cause attribution','Closure includes parser/VFS/guards/call-table traversal; subcause unisolated','Raw65.8377ms failure and all previous fullframe/native visual/audio/window/input/save/manual gates open','No full canonical source/resource/VM/clock/audio checkpoint or default activation']
save(mp,dict(schema=1,status='FAIL',scope=scope,functionalPreparation=True,actualRealPreparation=True,actualNewPlayerRoute=False,actualUnity=False,c3='OPEN',c4='GATED',failureIds=[fid],sourceSnapshots=snap,evidence=[pin(p) for p in evidence],productionActivated=False,unknowns=unknowns))
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1;s=s.replace(marker,'Progress612: '+scope+' Manifest:'+mp.relative_to(r).as_posix()+'.'+nl*2+marker);start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+'Next actionable step: differentially verify per-call immutable-script literal-write index preserving closure snapshots/order/duplicates/uint bounds/guards, then one bounded real preparation run after code change; no timing-only battle replay or checkpoint activation.'+s[end:];p.write_bytes(s.encode())
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Focused real scenario preparation612 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=dict(native='no native opcode/timing promotion',oracle='numeric scopes/source review; authentic context unproved',managed='36real preparation checks; overall rawFAIL',unity='not run612;604/599separate',production='606stage fields exercised with guarded real resources, no default/save activation',acceptance='C3OPEN C4gated rawFAIL'),blockers='; '.join(unknowns)));p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='Guarded same-owner .NET step/present then2direct11543preparations. Scalar RNG/journal/clock/input/node unchanged; numeric scopes and joined retirement. Source/helper/protected pins stable; overall rawfailure retained. No authenticphase/fullVM/Unity/native/visual/audible/save acceptance.',unknowns='; '.join(unknowns),evidence=[pin(mp)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print(json.dumps(dict(status='PUBLISHED_RETAINED_FAIL',manifest=mp.relative_to(r).as_posix())))
