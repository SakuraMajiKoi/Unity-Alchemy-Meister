"""One-shot actual composed first-battle frontend result, including failed prefixes.
Do not rerun after partial completion. Source snapshots precede further edits.
"""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=r/'Tools/Artifacts/Frontend576/CodexFrontend596PlayerB';native=run/'native-firstbattle-route';out=a/'CodexFrontend596Publication';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2,ensure_ascii=False);f.write('\n')
def pin(p,scope='596actual composed frontend evidence; no default/native acceptance'):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True)
    with (out/name).open('xb') as f:f.write(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
    return p.stdout.decode()
ident=read(run/'identity.json');rep=read(native/'canonical-frontend576.json');assert not ident['violations']
assert rep['mode']=='native-firstbattle-route' and rep['status'] in ['PASS','FAIL']
assert all(read(run/m/'canonical-frontend576.json')['status']=='PASS' for m in ['normal','factory-failure','missing-provider'])
fake=read(run/'update-failure/canonical-frontend576.json');assert fake['status']=='FAIL' and fake['failureCleanupCompleted'] and fake['attempts']==fake['inputs']==fake['inputOrdinal']==1 and fake['updates']==0 and fake['retirements']==fake['clients']==fake['borrowed']==1
prefix=run/'native-observer-failure';pfx=read(prefix/'canonical-frontend576.json')
assert pfx['status']=='FAIL' and pfx['routeFailure']=='EXPECTED native observer failure589 after completed native Update'
assert pfx['failureJournalAttempted'] and pfx['failureJournalWritten'] and not pfx['failureJournalFailure'] and pfx['failureCleanupCompleted'] and pfx['nativeRetired'] and not pfx['cleanupFailure']
assert pfx['attempts']==pfx['observations']==pfx['updates']==pfx['inputs']==pfx['inputOrdinal']==pfx['inputCaptures']==pfx['publications']==pfx['borrowed']==1 and pfx['lastUpdateFailed'] is True
assert (prefix/'native-clock-failure589.bin').stat().st_size>0
assert sha(run/'Build/KamidoriPort.exe')==ident['player']['executableSha256'].lower() and sha(run/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==ident['player']['assemblySha256'].lower()
assert all(sha(r/p)==h.lower() for p,h in zip(ident['protectedPaths'],ident['protectedHashes']))
snap=[]
for x in ident['sources']:
    p=r/x['path'];assert sha(p)==x['sha256'].lower();q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
rows=rep['overTarget'];attempts=[x['attempt'] for x in rows]
assert len(set(attempts))==len(attempts) and all(1<=x<=rep['observations'] for x in attempts) and all(x['milliseconds']>16.67 for x in rows)
if rep['rawMaxUpdateMilliseconds']>16.67:assert rows and max(x['milliseconds'] for x in rows)==rep['rawMaxUpdateMilliseconds']
functional=rep['nativeFunctional']
if functional:
    assert rep['firstBattleComplete'] and rep['fieldReached'] and rep['firstBattleStage']=='Complete' and rep['fieldIdlePasses']==64 and rep['gameStartIdlePasses']==64
    assert rep['battleStartPass']>=0 and rep['fieldReturnPass']>rep['battleStartPass'] and rep['rewardDismissals']>0 and rep['movieRuns']==rep['movieEofs']==11
    assert rep['nativeRetired'] and rep['soundReady'] and rep['soundRetired'] and rep['startupInputJournalVerified'] and rep['gpuBytes']==2359696
    assert rep['observations']==rep['attempts']==rep['updates']>=rep['inputOrdinal']==rep['inputs']==rep['inputCaptures'] and rep['inputOrdinal']>0
    assert rep['selected'] and not rep['legacyOwners'] and rep['activeGameAfterRetirement'] is False and rep['lastUpdateFailed'] is False
    assert rep['startupInputs']==len(rep['startupInputOrdinals']) and all(1<=x<=rep['inputOrdinal'] for x in rep['startupInputOrdinals'])
else:assert rep['status']=='FAIL'
if rep['status']=='PASS':assert functional and rep['rawMaxUpdateMilliseconds']<33
numericEvidence=[]
for case,report in [(native,rep),(prefix,pfx)]:
    scenarios=read(case/'native-scenarios596.json');allocations=read(case/'native-allocation-deltas596.json');staged=read(case/'native-staged-inputs596.json')
    assert isinstance(scenarios,list) and isinstance(allocations,list) and isinstance(staged,list)
    assert allocations and allocations[0]['baseline'] is True and allocations[0]['inputOrdinal']==0 and allocations[0]['count']>=0
    current=allocations[0]['count']
    for row in allocations[1:]:
        assert row['baseline'] is False and row['delta']>0 and current+row['delta']==row['count']
        assert 1<=row['attempt']<=report['attempts'] and 0<=row['inputOrdinal']<=report['inputOrdinal'];current=row['count']
    for row in scenarios:
        assert row['outerMs'] is None and row['preparedMs']>=0 and -1<=row['inputOrdinal']<=report['inputOrdinal']
        assert (row['attemptObserved'] and 0<=row['attempt']<=report['attempts']) or (not row['attemptObserved'] and row['attempt']==-1)
    assert len(staged)==report['startupInputs']
    for row in staged:
        assert row['index']>=0
        if row['observed']:assert row['actual'] is not None and row['equal']==(row['actual']==row['intended'])
        else:assert row['actual'] is None and row['equal'] is None
    if report['nativeFunctional']:assert all(x['observed'] and x['equal'] for x in staged)
    numericEvidence.extend(case/name for name in ['native-scenarios596.json','native-allocation-deltas596.json','native-staged-inputs596.json'])
raw=(r/'Tools/Artifacts/Workflow/CodexFrontend596StagesB/build-and-player-bunki-readiness.log').read_bytes()+b'\nFULL REPORT\n'+(native/'canonical-frontend576.json').read_bytes()+b'\nFULL NATIVE PLAYER LOG\n'+(native/'Player.log').read_bytes();(out/'full-diagnostics.bin').write_bytes(raw)
fid=None
if rep['status']=='FAIL':
    event=dict(test='596actual composed firstbattle frontend',build=ident['player'],subsystem='C3 actual canonical frontend fullroute',classification='Functional fullroute with failed raw gate' if functional else 'Composed route failed before complete firstbattle acceptance; reached prefix only',normalized_signature=rep['failure'],raw_signature=raw.decode(errors='replace'),evidence=pin(out/'full-diagnostics.bin'),measurements=rep,manifests=[])
    save(out/'failure-event.json',event);fid=json.loads(cmd([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',out/'failure-event.json'],'registration.txt'))['failure_id']
for name in ['FrameBudgetLedger.json','FrameBudgetLedger.md','Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
if rows or pfx['overTarget']:
    ledger=read(r/'Doc/FrameBudgetLedger.json');entry=next(x for x in ledger['entries'] if x['id']=='FB-025')
    entry['observations'].extend(dict(run=native.relative_to(r).as_posix(),ms=x['milliseconds'],note=json.dumps(x,sort_keys=True)) for x in rows)
    entry['where']+=';596retained BUNKI readiness attempt, every new row retained and original588not accepted.'
    if fid and fid not in entry['failureIds']:entry['failureIds'].append(fid)
    prefixFid=None
    if pfx['rawMaxUpdateMilliseconds']>16.67:assert pfx['overTarget'] and max(x['milliseconds'] for x in pfx['overTarget'])==pfx['rawMaxUpdateMilliseconds']
    if pfx['rawMaxUpdateMilliseconds']>=33:
        save(out/'prefix-raw-failure-event.json',dict(test='596focused native observer fault raw body',build=ident['player'],subsystem='C3 native LOGO failure fixture raw Update',classification='Expected observer fault contract passes, raw body hard33ms cost remains failed',normalized_signature='Focused native LOGO raw Update >=33ms',raw_signature=(prefix/'canonical-frontend576.json').read_text(),evidence=pin(prefix/'canonical-frontend576.json'),measurements=pfx,manifests=[]))
        prefixFid=json.loads(cmd([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',out/'prefix-raw-failure-event.json'],'prefix-raw-registration.txt'))['failure_id']
    if pfx['overTarget']:
        entry=next(x for x in ledger['entries'] if x['id']=='FB-026')
        assert not any(x['run']==prefix.relative_to(r).as_posix() for x in entry['observations'])
        entry['observations'].extend(dict(run=prefix.relative_to(r).as_posix(),ms=x['milliseconds'],note=json.dumps(x,sort_keys=True)) for x in pfx['overTarget'])
        if prefixFid and prefixFid not in entry['failureIds']:entry['failureIds'].append(prefixFid)
    repeated=[x for x in rows if x['script']==11543 and x['offset']==107724 and x['milliseconds']>=33]
    if repeated:
        tracked=next(x for x in ledger['entries'] if x['id']=='FB-027')
        tracked['observations'].extend(dict(run=native.relative_to(r).as_posix(),ms=x['milliseconds'],note=json.dumps(x,sort_keys=True)) for x in repeated)
        if fid and fid not in tracked['failureIds']:tracked['failureIds'].append(fid)
    battleSlow=[x for x in rows if x['script']==17551 and x['offset']==16268 and x['milliseconds']>=33]
    if battleSlow:
        assert not any(x['id']=='FB-028' for x in ledger['entries'])
        ledger['entries'].append(dict(id='FB-028',status='open',title='Battle-entry VM stall terminating at BTL graphics-wait boundary',where='596actual standalone canonical firstbattle, attempt799041/script17551@16268; final0x21Cwait identifies terminal boundary, not instruction cost. All rows also retained FB025.',match=dict(driver='unity-canonical-player',profile='native-firstbattle-route',script=17551,offset=16268),likelyCause='Unknown.16552.9716ms total/16539.4448msTick/13.5267msframe, same-input host Manager gap16540ms. No fresh Creator source allocation delta on this Update. Existing movie/music preparation hooks were not measured; no FB012/553Fcommon cause inferred.',likelySolution='Inspect current shared preparation owners and use focused producer/music/pool fixtures with retained authentic parameter provenance. Measure callback/substage costs only at a meaningful integration boundary; preserve ordering/state/RNG/native timing. No timing-only fullbattle replay or gate waiver.',failureIds=[fid] if fid else [],observations=[dict(run=native.relative_to(r).as_posix(),ms=x['milliseconds'],note=json.dumps(x,sort_keys=True)) for x in battleSlow]))
    (r/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');cmd([r/'Tools/Automation/Frame-Budget-Ledger.py','render'],'ledger-render.txt')
assert rep['hostPassLimit']==1000000
scope=f"596retained firstBUNKI readiness actual composed587firstbattle attempt: overall{rep['status']}, functionalFullRoute={functional}, stage={rep['firstBattleStage']}, FIELD={rep['fieldReached']}, battleStart={rep['battleStartPass']}, return={rep['fieldReturnPass']}, FIELDidle={rep['fieldIdlePasses']}, movies={rep['movieRuns']}/{rep['movieEofs']}. Updates={rep['updates']}, inputs={rep['inputs']}, observations={rep['observations']}; passiveNarrativePolls={rep['passiveNarrativePolls']}, explicit1mhost diagnostic cap, rawMax{rep['rawMaxUpdateMilliseconds']}ms/{len(rows)}rows FB025. Callback mark/count={rep['startReleaseCallbackMark']}/{rep['startCallbacks']}, waits={rep['startReleaseCallbackWaits']}/{rep['startReleaseTransitionWaits']}. Retired native/Sound={rep['nativeRetired']}/{rep['soundRetired']}, failure cleanup={rep['failureCleanupCompleted']}. Focused nativeLOGO expected fault journal/readback/once-retirement contract remains scoped; rawFAIL{pfx['rawMaxUpdateMilliseconds']}ms retained FB026. Every earlier failed raw/native/default/save/manual gate remains open."
(out/'scope-and-delegation.md').write_text('''#596 firstbattle integration scope

Primary owns composed controller/actualfrontend integration and frozen serialized Unity/player tests. The same explicitly selected Luna reviewer became available after its stated reset and completed a later bounded read-only591passive-accounting review, finding no concrete defect. No model reroute, tests or actual596review were delegated. A separate production input/window/lifetime source review identified explicit Unity HWND provenance and replay binding composition as open dependencies; the initial missing-journal claim is corrected separately by primary/reviewer inspection of existing native poll journal; findings remain source-only pending primary integration. Prior bounded dependencies and595C11/48/39/26/77/16managed source snapshots reused within scope. Three numeric guards and one expected fakeowner input-failure case precede the actual route; expected raw failure remains FAIL, launcher independently verifies counters and one retirement. All sources, shipping/settings/protected checkpoints rehashed; no original process, physical input/global capture, restricted investigation or competing device/performance workload.

Same prepared native VM/GameSession/View/Creator/Keys/closure/native device, real diagnostic-muted Sound and owned hidden fixture window. Next eligible pointer snapshots are checked against exact GameSession journal entries only if full completion succeeds; failed prefixes leave that check unresolved. Budget continuations legitimately retain current input and atomic publication; fullroute records captures==inputOrdinal<=HostUpdates and no pending work at completion. Startup-only prior1input/Update and zero-continuation fixture checks are not redefined for their old scope. Native/raw performance unchanged: all >16.67rows preserved, raw max must have an explicit row, no failed run accepted. Raw Viewbody excludes fixture observer/OnGUI/total rendered-frame overhead; complete frame gate remains open even if raw body passes. Cold setup is separate. Old battle2700sactive and shorter outer20min limits remain; explicit1mhost diagnostic cap is one quarter of unchanged4mjournal observations versus590measured ratio3.67, not a completion guarantee. Older200k/paced profiles are unchanged. Passive narrative waits still tick/present/journal and evaluate input; only fixture progress/guard counts differ.595retains the firstBUNKI readiness mark while tutorial releases, but gates input until tutorial complete and press until a fresh postmove exact hit.596adds numeric existing ScenarioLoaded metadata, explicit allocation baseline/deltas and staged-prefix intent/actual comparisons. PreparedMs excludes source guard, outer preload and music; outerMs is explicitly null/unmeasured. No text/voice/image content is emitted; callbacks do not add VM clock observations. Metadata hook/observer cost limits are retained. These are profile bounds, not native timing.

Synthetic587proof stops at firstFIELD/tutorial sink; this actual attempt alone determines fullbattle reachability. Scoped route completion is not native intermediate animation/timing, audiovisual, complete state/RNG/golden/save/replay, full protected-scene policy or default frontend acceptance. Failure fields retain explicit observed state/counter/cleanup markers; defaults on unvisited success paths are not proof. No exact native allocation/retirement counts/process-exit reap proof. Nativeclock file is a journal, not a complete producer checkpoint. Raw capture legacy filename title-hover581.rgba, if present, is final FIELD frame in this mode; exact game-owned GPU comparison is internal transport only. Source/admission guards are unchanged; no new protected content capture or text/voice disclosure.

Any failed route contract is a focused next dependency, not a global research stop. Retain failure before source changes, fix via decisive source inspection/cheap fixtures, then meaningful integration when warranted. Every prior failed native/raw/default/save/manual gate remains open, C3OPEN/C4gated.
''',encoding='utf-8')
evidence=[run/'identity.json',run/'build.log',native/'canonical-frontend576.json',native/'Player.log',out/'full-diagnostics.bin',out/'scope-and-delegation.md',a/'CodexFirstBattle587Manifest.json',a/'CodexFirstBattle587FailureAManifest.json',r/'Tools/Artifacts/Workflow/codex-frontend-596-player-B.json']
evidence.extend(numericEvidence)
for name in ['native-inputs577.json','native-profile579.json','native-clock577.bin','title-hover581.rgba']:
    if (native/name).exists():evidence.append(native/name)
if (native/'native-clock-failure589.bin').exists():evidence.append(native/'native-clock-failure589.bin')
evidence.extend([r/'Doc/CanonicalFirstBattleFrontend596.md',r/'Tools/Artifacts/Workflow/CodexClock596CompletedAudit.json',r/'Tools/Artifacts/Workflow/CodexClock592OutlierAudit.json',a/'CodexBunkiReadiness595Manifest.json',a/'CodexFrontend594Manifest.json',a/'CodexFrontend596BuildFailureAManifest.json',a/'CodexInputJournalReview594Manifest.json',r/'Doc/CanonicalInputJournalReviewCorrection594.md',r/'Doc/CanonicalBunkiReadiness595.md',prefix/'canonical-frontend576.json',prefix/'Player.log',prefix/'native-clock-failure589.bin',a/'CodexRelease589Manifest.json',a/'CodexFrontend588Manifest.json',a/'CodexPassiveWait591Manifest.json',a/'CodexFrontend590Manifest.json'])
for mode in ['normal','factory-failure','missing-provider','update-failure']:evidence.extend([run/mode/'canonical-frontend576.json',run/mode/'Player.log'])
mp=a/'CodexFrontend596Manifest.json';save(mp,dict(schema=1,status=rep['status'],scope=scope,c3='OPEN',c4='GATED',functionalFullRoute=functional,failureId=fid,sourceSnapshots=snap,player=ident['player'],evidence=[pin(p) for p in evidence],productionActivated=False,defaultCanonicalProviderInstalled=False,unknowns=['Any failed-prefix dependency remains unresolved until focused correction and actual integration','Native intermediate rendering/timing/state/RNG/save/replay/default/native window/physical/audible/manual acceptance and every previous failure','No actual596independent verification; counts/deltas are diagnostic owner observations, exact native allocation/retirement/fullframe/hardware acceptance unmeasured']))
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1;s=s.replace(marker,'Progress596: '+scope+' Manifest:Tools/Artifacts/CombatC3Animated/CodexFrontend596Manifest.json.'+nl*2+marker);start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+('Next actionable step: investigate596first concrete route failure with focused source/state fixtures, retaining full failure and all raw/native gates; proceed to meaningful corrected firstbattle integration only after that contract is verified.' if not functional else 'Next actionable step: isolate severe596battle-entry VM preparation stall with focused shared producer/music fixtures, retaining terminal-opcode attribution limits; advance replay-binding/production ownership integration and compare scoped570/537outcome invariants without assuming identical seeds. No timing-only fullbattle replay; all gates remain open.')+s[end:];p.write_bytes(s.encode())
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Actual composed firstbattle frontend596 (Codex cover)',manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=dict(native='no new semantics/timing/opcode promotion',oracle='bounded Luna early-firstBUNKI/local-state gate and numeric diagnostic review, source-only; prior delayed-mark review and missed Host API failure retained',managed='595C11composition and48/39/26/77/16controller/numeric tests+selected562reused within scope',unity='actual frozen standalone attempt; functionalFullRoute='+str(functional)+' raw/result='+rep['status'],production='same owners under explicit dev provider only; no default activation',acceptance='C3OPEN C4gated, every failed native/raw sample retained'),blockers='Failed-prefix dependency if any; native visuals/timing/fullframe/state/RNG/save/replay/default/physical/audio/manual and prior gates'));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='One frozen release build,3numeric guards+1expected input-failure fixture then actual composed canonical firstbattle attempt. Exact reached stage, raw/performance/cleanup fields and full logs/source snapshots retained; failed prefix is not complete route. Primary implementation and serialized tests; same Luna reviewer later reviewed591accounting source after reset, no model reroute or actual596independent verification.',unknowns='Failed-prefix dependency if any; native/default/physical/audible/producer save/replay/state/RNG/manual and every failed raw/native timing gate',evidence=[pin(mp)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print(json.dumps(dict(status=rep['status'],functionalFullRoute=functional,failureId=fid,manifest=mp.relative_to(r).as_posix())))



