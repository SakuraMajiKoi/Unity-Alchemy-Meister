"""One-shot combined shared-owner result. Never rerun after any mutation."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=r/'Tools/Artifacts/Frontend576/CodexFrontend599PlayerA';native=run/'native-firstbattle-route';prefix=run/'native-observer-failure';out=a/'CodexFrontend599Publication'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def pin(p,scope='599combined owner evidence only; all acceptance gates retained'):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True);(out/name).write_bytes(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
    return p.stdout.decode()
ident=read(run/'identity.json');rep=read(native/'canonical-frontend576.json');pfx=read(prefix/'canonical-frontend576.json');prep=read(native/'native-battle-preparation599.json')
assert not ident['violations'] and not out.exists() and not (a/'CodexFrontend599Manifest.json').exists()
assert all(sha(r/x['path'])==x['sha256'].lower() for x in ident['sources'])
assert all(sha(r/p)==h.lower() for p,h in zip(ident['protectedPaths'],ident['protectedHashes']))
assert sha(run/'Build/KamidoriPort.exe')==ident['player']['executableSha256'].lower() and sha(run/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==ident['player']['assemblySha256'].lower()
assert all(read(run/m/'canonical-frontend576.json')['status']=='PASS' for m in ['normal','factory-failure','missing-provider'])
assert pfx['routeFailure']=='EXPECTED native observer failure589 after completed native Update' and pfx['failureJournalWritten'] and pfx['failureCleanupCompleted'] and pfx['nativeRetired'] and not pfx['cleanupFailure']
functional=rep['nativeFunctional'];rows=rep['overTarget']
assert rep['status'] in ['PASS','FAIL'] and len({x['attempt'] for x in rows})==len(rows)
assert all(x['milliseconds']>16.67 and 1<=x['attempt']<=rep['attempts'] for x in rows)
if rep['rawMaxUpdateMilliseconds']>16.67:assert max(x['milliseconds'] for x in rows)==rep['rawMaxUpdateMilliseconds']
if functional:
    assert rep['firstBattleComplete'] and rep['firstBattleStage']=='Complete' and rep['fieldIdlePasses']==64 and rep['movieRuns']==rep['movieEofs']==11
    assert rep['nativeRetired'] and rep['soundRetired'] and rep['startupInputJournalVerified'] and rep['gpuBytes']==1024*576*4
    assert rep['updates']==rep['attempts']==rep['observations'] and rep['inputs']==rep['inputOrdinal']==rep['inputCaptures']<=rep['updates'] and not rep['activeGameAfterRetirement']
if rep['status']=='PASS':assert functional and rep['rawMaxUpdateMilliseconds']<33
for case,report in [(native,rep),(prefix,pfx)]:
    staged=read(case/'native-staged-inputs596.json');assert len(staged)==report['startupInputs']
    for row in staged:
        assert (row['actual'] is not None and row['equal']==(row['actual']==row['intended'])) if row['observed'] else row['actual'] is None and row['equal'] is None
    if report['nativeFunctional']:assert all(x['observed'] and x['equal'] for x in staged)
    assert all(x['outerMs'] is None for x in read(case/'native-scenarios596.json'))
for e in prep['entries']:
    assert e['stage'] in ['starting-after-music','finished'] and 0<=e['inputOrdinal']<=rep['inputOrdinal'] and 0<=e['attempt']<=rep['attempts']
    assert all(s['width']>0 and s['height']>0 for s in e['sources'])
    if e['stage']=='finished':assert e['totalMs']>=0 and 0<=e['preparedAhead']<=len(e['sources'])
    else:assert e['totalMs'] is None and e['preparedAhead'] is None
assert prep['exactPoolRetirementCount'] is None
doc=r/'Doc/CanonicalSharedOwnerFrontend599.md';assert doc.is_file()
# Validate external inputs before the first filesystem/registry mutation.
ledger=read(r/'Doc/FrameBudgetLedger.json');meta=read(r/'Doc/ProjectProgress.metadata.json')
planText=(r/'Doc/Plan.md').read_bytes().decode()
assert planText.count('Remaining gates, in dependency order:')==1 and planText.count('Next actionable step:')>=1
assert isinstance(meta['boundaries'],list)
for key,case in [('FB-025',native),('FB-026',prefix),('FB-027',native),('FB-028',native)]:
    entries=[x for x in ledger['entries'] if x['id']==key];assert len(entries)==1
    assert not any(x['run']==case.relative_to(r).as_posix() for x in entries[0]['observations'])
externalEvidence=[doc,Path(__file__).resolve(),run/'identity.json',run/'build.log',r/'Tools/Artifacts/Workflow/codex-frontend-599-player-A.json',r/'Tools/Artifacts/Workflow/CodexFrontend599StagesA/stages.json',r/'Tools/Artifacts/Workflow/CodexClock599CompletedAudit.json',a/'CodexBattlePump597Manifest.json',a/'CodexReplayBinding598Manifest.json',a/'CodexFrontend596Manifest.json']
for mode in ['normal','factory-failure','missing-provider','update-failure','native-observer-failure','native-firstbattle-route']:
    externalEvidence.extend(run/mode/name for name in ['canonical-frontend576.json','Player.log'])
for case in [native,prefix]:
    externalEvidence.extend(case/name for name in ['native-scenarios596.json','native-allocation-deltas596.json','native-staged-inputs596.json','native-battle-preparation599.json'])
    externalEvidence.extend(p for p in [case/'native-clock577.bin',case/'native-clock-failure589.bin',case/'native-inputs577.json',case/'native-profile579.json',case/'title-hover581.rgba'] if p.exists())
assert all(p.is_file() for p in externalEvidence)
externalPins=[pin(p) for p in externalEvidence]
starts=[e for e in prep['entries'] if e['stage']=='starting-after-music'];ends=[e for e in prep['entries'] if e['stage']=='finished']
def sourceKeys(e):return [(s['id'],s['width'],s['height']) for s in e['sources']]
queueAdoptionVerified=bool(len(starts)==len(ends)==1 and sourceKeys(starts[0]) and sourceKeys(starts[0])==sourceKeys(ends[0]) and starts[0]['entryOffset']==ends[0]['entryOffset'] and starts[0]['inputOrdinal']==ends[0]['inputOrdinal'] and starts[0]['attempt']==ends[0]['attempt'] and prep['speculativeSets']>0 and prep['speculativeQueued']>0 and ends[0]['preparedAhead']>0 and all(s['pooled'] and s['ready'] for s in ends[0]['sources']) and len(ends[0]['waits'])==len(ends[0]['sources']) and sorted(w['id'] for w in ends[0]['waits'])==sorted(s['id'] for s in ends[0]['sources']) and not any(w['failed'] for w in ends[0]['waits']))
out.mkdir();snap=[]
for x in ident['sources']:
    p=r/x['path'];q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
raw=(r/'Tools/Artifacts/Workflow/CodexFrontend599StagesA/combined-owner-player.log').read_bytes()+b'\nFULL REPORT\n'+(native/'canonical-frontend576.json').read_bytes()+b'\nPLAYER LOG\n'+(native/'Player.log').read_bytes();(out/'full-diagnostics.bin').write_bytes(raw)
def failure(report,label,evidence,rawText):
    path=out/(label+'-failure-event.json');save(path,dict(test='599 '+label,build=ident['player'],subsystem='C3 combined canonical owner integration',classification='Functional and raw acceptance are separate; all failures retained',normalized_signature=report['failure'],raw_signature=rawText,evidence=pin(evidence),measurements=report,manifests=[]))
    return json.loads(cmd([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',path],label+'-registration.txt'))['failure_id']
fid=failure(rep,'fullroute',out/'full-diagnostics.bin',raw.decode(errors='replace')) if rep['status']=='FAIL' else None
pfid=failure(pfx,'focused-native-raw',prefix/'canonical-frontend576.json',(prefix/'canonical-frontend576.json').read_text()) if pfx['rawMaxUpdateMilliseconds']>=33 else None
for name in ['FrameBudgetLedger.json','FrameBudgetLedger.md','Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
ledger=read(r/'Doc/FrameBudgetLedger.json')
for key,case,observations,failureId in [('FB-025',native,rows,fid),('FB-026',prefix,pfx['overTarget'],pfid),('FB-027',native,[x for x in rows if x['script']==11543 and x['offset']==107724 and x['milliseconds']>=33],fid),('FB-028',native,[x for x in rows if x['script']==17551 and x['offset']==16268 and x['milliseconds']>=33],fid)]:
    entry=next(x for x in ledger['entries'] if x['id']==key);assert not any(x['run']==case.relative_to(r).as_posix() for x in entry['observations'])
    entry['observations'].extend(dict(run=case.relative_to(r).as_posix(),ms=x['milliseconds'],note=json.dumps(x,sort_keys=True)) for x in observations)
    if observations and failureId and failureId not in entry['failureIds']:entry['failureIds'].append(failureId)
(r/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');cmd([r/'Tools/Automation/Frame-Budget-Ledger.py','render'],'ledger-render.txt')
scope=f"599combined shared GameSession movie queue and native input attach integration attempt: queueAdoptionVerified={queueAdoptionVerified}, functional={functional}, overall={rep['status']}, stage={rep['firstBattleStage']}, movies={rep['movieRuns']}/{rep['movieEofs']}, FIELDidle={rep['fieldIdlePasses']}, updates={rep['updates']}, inputs={rep['inputs']}, speculativeSets={prep['speculativeSets']}, queued={prep['speculativeQueued']}, rawMax={rep['rawMaxUpdateMilliseconds']}ms/{len(rows)}rows. All failed raw/native/default/save/physical/audible/manual gates remain open. C3OPEN/C4gated."
evidence=[doc,Path(__file__).resolve(),run/'identity.json',run/'build.log',out/'full-diagnostics.bin',r/'Tools/Artifacts/Workflow/codex-frontend-599-player-A.json',r/'Tools/Artifacts/Workflow/CodexFrontend599StagesA/stages.json',a/'CodexBattlePump597Manifest.json',a/'CodexReplayBinding598Manifest.json',a/'CodexFrontend596Manifest.json']
for mode in ['normal','factory-failure','missing-provider','update-failure','native-observer-failure','native-firstbattle-route']:
    evidence.extend(run/mode/name for name in ['canonical-frontend576.json','Player.log'])
for case in [native,prefix]:
    evidence.extend(case/name for name in ['native-scenarios596.json','native-allocation-deltas596.json','native-staged-inputs596.json','native-battle-preparation599.json'])
    evidence.extend(p for p in [case/'native-clock577.bin',case/'native-clock-failure589.bin',case/'native-inputs577.json',case/'native-profile579.json',case/'title-hover581.rgba'] if p.exists())
mp=a/'CodexFrontend599Manifest.json';unknowns=['Whole rendered-frame/native audiovisual/state/RNG/default/window/physical/manual acceptance','Full producer input/audio/clock/resource capture/restore/replay','Music-only versus movie subcost unmeasured; total includes music, per-source values cumulative; exact movie pool retirement count unexposed','All prior failed samples including FB012/FB027/FB028 remain preserved, no common cause or accepted timing inferred']
save(mp,dict(schema=1,status=rep['status'],scope=scope,functionalFullRoute=functional,queueAdoptionVerified=queueAdoptionVerified,c3='OPEN',c4='GATED',failureId=fid,sourceSnapshots=snap,player=ident['player'],evidence=externalPins+[pin(out/'full-diagnostics.bin')],productionActivated=False,defaultCanonicalProviderInstalled=False,unknowns=unknowns))
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1;s=s.replace(marker,'Progress599: '+scope+' Manifest:'+mp.relative_to(r).as_posix()+'.'+nl*2+marker);start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+'Next actionable step: use599numeric owner results to isolate the next blocking contract with focused fixtures, advance versioned pure-input component persistence and production input/source ownership; no timing-only fullbattle replay and no acceptance checkpoint before startup/live gates pass.'+s[end:];p.write_bytes(s.encode())
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Combined shared owner frontend599 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=dict(native='no opcode/native timing promotion',oracle='bounded Luna owner/guard/callback scope reviews checked by primary; actual measurement primary-owned',managed='597B/598A retained scoped tests on their exact frozen builds',unity='actual frozen combined player: '+rep['status']+' functional='+str(functional),production='same shared GameSession graph under explicit dev selection; no default activation',acceptance='C3OPEN C4gated; all failures retained'),blockers='; '.join(unknowns)));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='One frozen Unity6000.5.8f1 build; numeric/failure guards then actual canonical fullroute, source/build/protected pins and joined retirement. Full scope/limits in pinned document. No native/default/full replay promotion.',unknowns='; '.join(unknowns),evidence=[pin(mp)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print(json.dumps(dict(status=rep['status'],functional=functional,failureId=fid,manifest=mp.relative_to(r).as_posix())))
