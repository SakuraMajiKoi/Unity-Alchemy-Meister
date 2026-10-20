"""One-shot bounded Unity bootstrap result; preserve every failed raw gate."""
from pathlib import Path
import json,hashlib,subprocess,sys,uuid,datetime
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=r/'Tools/Artifacts/Frontend576/CodexFrontend604PlayerA';native=run/'native-firstbattle-bootstrap';prefix=run/'native-observer-failure';out=a/'CodexBootstrap604Publication'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def pin(p,scope='604bounded bootstrap/source evidence only; all acceptance gates retained'):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True)
    with (out/name).open('xb') as f:f.write(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
    return p.stdout.decode()
ident=read(run/'identity.json');rep=read(native/'canonical-frontend576.json');pfx=read(prefix/'canonical-frontend576.json');cold=read(native/'native-cold-music604.json')
assert not out.exists() and not (a/'CodexBootstrap604Manifest.json').exists() and not ident['violations']
assert all(sha(r/x['path'])==x['sha256'].lower() for x in ident['sources'])
assert all(sha(r/p)==h.lower() for p,h in zip(ident['protectedPaths'],ident['protectedHashes']))
assert sha(run/'Build/KamidoriPort.exe')==ident['player']['executableSha256'].lower() and sha(run/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==ident['player']['assemblySha256'].lower()
assert all(read(run/m/'canonical-frontend576.json')['status']=='PASS' for m in ['normal','factory-failure','missing-provider'])
assert rep['nativeFunctional'] and rep['nativeRetired'] and rep['soundReady'] and rep['soundRetired'] and not rep['activeGameAfterRetirement'] and not rep['cleanupFailure']
assert rep['updates']==rep['attempts']==rep['observations']==rep['inputs']==rep['inputOrdinal']==rep['inputCaptures']==rep['publications']==1
assert rep['terminalScript']==17731 and rep['terminalOffset']==652 and rep['gpuBytes']==1024*576*4 and not rep['firstBattleComplete']
assert cold['candidates']==[8,32,31] and cold['inputOrdinal']==0 and cold['loopPrepared']==rep['loopMusicPrepared'] and cold['streamsStarted']==cold['streamsComplete']==rep['streamTasks'] and cold['streamsFailed']==0 and cold['perIdTaskReadiness'] is None
assert pfx['routeFailure']=='EXPECTED native observer failure589 after completed native Update' and pfx['failureJournalWritten'] and pfx['failureCleanupCompleted'] and pfx['nativeRetired']
ledger=read(r/'Doc/FrameBudgetLedger.json');meta=read(r/'Doc/ProjectProgress.metadata.json');plan=(r/'Doc/Plan.md').read_bytes().decode();assert plan.count('Remaining gates, in dependency order:')==1 and 'Next actionable step:' in plan
for key,case,report in [('FB-023',native,rep),('FB-026',prefix,pfx)]:
    entry=next(e for e in ledger['entries'] if e['id']==key);assert not any(x['run']==case.relative_to(r).as_posix() for x in entry['observations'])
    assert report['overTarget'] and max(x['milliseconds'] for x in report['overTarget'])==report['rawMaxUpdateMilliseconds'] and all(x['milliseconds']>16.67 for x in report['overTarget'])
evidence=[r/'Doc/CanonicalColdBootstrap604.md',Path(__file__).resolve(),run/'identity.json',run/'build.log',r/'Tools/Artifacts/Workflow/codex-frontend-604-player-A.json',r/'Tools/Artifacts/Workflow/CodexFrontend604StagesA/stages.json',a/'CodexBattleMusic603Manifest.json',a/'CodexFrontend599Manifest.json']
for mode in ['normal','factory-failure','missing-provider','update-failure','native-observer-failure','native-firstbattle-bootstrap']:evidence.extend(run/mode/name for name in ['canonical-frontend576.json','Player.log'])
for case in [native,prefix]:
    evidence.extend(case/name for name in ['native-cold-music604.json','native-battle-preparation599.json','native-scenarios596.json','native-allocation-deltas596.json','native-staged-inputs596.json'])
    evidence.extend(p for p in [case/'native-clock577.bin',case/'native-clock-failure589.bin',case/'native-inputs577.json',case/'native-profile579.json',case/'title-hover581.rgba'] if p.exists())
assert all(p.is_file() for p in evidence);external=[pin(p) for p in evidence]
out.mkdir();snap=[]
for x in ident['sources']:
    p=r/x['path'];q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
fids=[]
for key,case,report in [('FB-023',native,rep),('FB-026',prefix,pfx)]:
    raw=(r/'Tools/Artifacts/Workflow/CodexFrontend604StagesA/bounded-cold-bootstrap-player.log').read_bytes()+(case/'canonical-frontend576.json').read_bytes()+(case/'Player.log').read_bytes();rawPath=out/(key+'-full-diagnostics.bin');rawPath.write_bytes(raw)
    event=out/(key+'-failure-event.json');save(event,dict(test='604 '+key,build=ident['player'],subsystem='Canonical bounded bootstrap raw Update',classification='Functional/expected-failure contract is scoped; raw hard33ms remains FAIL',normalized_signature='604 raw '+str(report['rawMaxUpdateMilliseconds'])+'ms',raw_signature=raw.decode(errors='replace'),evidence=pin(rawPath),measurements=report,manifests=[]))
    fid=json.loads(cmd([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',event],key+'-registration.txt'))['failure_id'];fids.append(fid)
    entry=next(e for e in ledger['entries'] if e['id']==key);entry['observations'].extend(dict(run=case.relative_to(r).as_posix(),ms=x['milliseconds'],note=json.dumps(x,sort_keys=True)) for x in report['overTarget']);entry['failureIds'].append(fid)
for name in ['FrameBudgetLedger.json','FrameBudgetLedger.md','Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
(r/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');cmd([r/'Tools/Automation/Frame-Budget-Ledger.py','render'],'ledger-render.txt')
scope=f"604bounded actual Unity FirstBattle bootstrap functional through firstLOGOframe and joined retirement, no fullbattle. FIELD candidates{cold['candidates']} observed ordinal0; loopPrepared{cold['loopPrepared']}, streams{cold['streamsComplete']}/{cold['streamsStarted']}, failed0, per-ID metadata unknown. RawFAIL{rep['rawMaxUpdateMilliseconds']}ms FB023; prefix rawFAIL{pfx['rawMaxUpdateMilliseconds']}ms FB026 retained. C3OPEN/C4gated; no native/default/save/physical/audible/manual acceptance."
mp=a/'CodexBootstrap604Manifest.json';unknowns=['Corrected603fullbattle under new cold task composition not run;603isolated exact task/adoption proof remains separate','Whole rendered-frame/native audiovisual/state/RNG/default/window/physical/audible/manual acceptance','Complete canonical producer checkpoint/restore equality;601only pure component','Every prior failed sample including FB012/FB027/FB028 retained; no source/cause promotion']
save(mp,dict(schema=1,status='FAIL',scope=scope,functionalBootstrap=True,functionalFullRoute=False,c3='OPEN',c4='GATED',failureIds=fids,sourceSnapshots=snap,evidence=external+[pin(p) for p in out.glob('*diagnostics.bin')],productionActivated=False,defaultCanonicalProviderInstalled=False,unknowns=unknowns))
nl='\r\n' if '\r\n' in plan else '\n';marker='Remaining gates, in dependency order:';plan=plan.replace(marker,'Progress604: '+scope+' Manifest:'+mp.relative_to(r).as_posix()+'.'+nl*2+marker);start=plan.index('Next actionable step:');end=plan.index(nl,start);plan=plan[:start]+'Next actionable step: publish precise scenario timer scope correction, then validate focused scenario-stage instrumentation and producer/input ownership; preserve all raw/native gates and avoid timing-only battle replay.'+plan[end:];(r/'Doc/Plan.md').write_bytes(plan.encode())
meta['boundaries'].append(dict(id='Bounded actual cold bootstrap604 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=dict(native='no new native/opcode promotion',oracle='bounded readonly Luna scope and source review checked by primary; per-ID task proof603separate',managed='603focused tests/recovered regressions reused by frozen identity',unity='actual fresh frozen firstLOGObootstrap functional; rawFAIL',production='same shared cold bootstrap/Sound/GameSession/View graph, explicit dev selection only',acceptance='C3OPEN C4gated; all failures retained'),blockers='; '.join(unknowns)));(r/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='Exact Unity6000.5.8f1 build once, numeric/failure guards then existing bounded firstLOGOprofile, aggregate cold metadata and joined retirement. All source/settings/protected identities stable. Fullbattle deliberately not repeated; all raw gates unchanged.',unknowns='; '.join(unknowns),evidence=[pin(mp)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print(json.dumps(dict(status='FAIL',functionalBootstrap=True,failureIds=fids,manifest=mp.relative_to(r).as_posix())))
