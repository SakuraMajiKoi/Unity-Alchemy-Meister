"""Publish scoped telemetry proofs, not a movie latency correction."""
from pathlib import Path
import json,hashlib,uuid,datetime,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def load(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p,scope='Exact retained source/report identity and stated scope only.'):
    return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope=scope)
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
assert load(a/'CodexMovieTiming547A/Result/result.json')['checks']==183
assert load(a/'CodexMovieTiming547E/execution.json')['status']=='PASS'
assert load(a/'CodexMovieTiming547F/Result/result.json')['checks']==39
assert load(a/'CodexCompactTiming547G/Result/result.json')['source']['sha256']=='8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404'
reports=['CodexMovieTiming547A/intent.json','CodexMovieTiming547A/execution.json','CodexMovieTiming547A/Result/result.json',
 'NativeMovieTiming547C/execution-result.json','NativeMovieTiming547C/source-hashes-before.json','NativeMovieTiming547C/source-hashes-after.json','NativeMovieTiming547C/Native/source-identity.json',
 'CodexMovieTiming547E/intent.json','CodexMovieTiming547E/execution.json','CodexMovieTiming547F/Result/run.json','CodexMovieTiming547F/Result/result.json','CodexMovieTiming547F/Result/before.json','CodexMovieTiming547F/Result/after.json',
 'CodexCompactTiming547G/execution.json','CodexCompactTiming547G/Result/result.json','CodexMovieTiming547Integration-5d9f380b204c4ea0bc6df7353e759769/review.json','CodexMovieTiming547Integration-5d9f380b204c4ea0bc6df7353e759769/result.json',
 'CodexMovieTiming547FixtureSelection-56b1847f622a4656ac6c4a1c8930fa76/result.json']
failures=['NativeMovieTiming547/failure-event.json','CodexMovieTiming547B/failure-event.json','CodexMovieTiming547B/execution-recovery.json','CodexMovieTiming547D/failure-event.json']
sources=['Tools/Native/MovieGraphProbe/movie_control_queue.h','Tools/Native/MovieGraphProbe/movie_worker_probe.h','Tools/Native/MovieGraphProbe/movie_runtime_control_bridge.h',
 'Ported Game/Assets/Scripts/Sys4MovieControlTiming.cs','Ported Game/Assets/Scripts/Sys4NativeMovieBridgeProbe.cs','Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs',
 'Tools/Probes/CombatBoundaryProbe/NativeMovieControlTransportTests.cs','Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs','Tools/Automation/Test-UnityCanonicalSession533.ps1']
scope='547 Codex C020 cover: KMB5 optional split timing implemented without adding/reordering COM calls; KMB1..4 unknownness retained.183 synthetic parser checks and39 actual muted KMB4/KMB5 control/retirement checks pass. Future editor fixture selects newly built helper; Unity/game timing not yet measured.'
mp=a/'CodexMovieTiming547Manifest.json'
save(mp,dict(status='PARTIAL_SPLIT_TELEMETRY_TRANSPORT_VERIFIED_LATENCY_OPEN',scope=scope,reports=[pin(a/x) for x in reports],sources=[pin(r/x) for x in sources],retainedFailures=[pin(a/x) for x in failures],failureIds=['fc9f4cd5fb6c024f5a0835e6','a28307eb49681e5673b6565e','adb08fc111828514ca8190db'],
    knownness='Legacy split is null, KMB5 measured zero stays known zero, unexecuted groups null. Flags report measured calls, not successful HRESULT. NativeRun command13 excludes the post-query triple; workerMs retains old scope.',
    timingScope='run_ms is existing COM Run duration; run_mute_ms is existing pre-Run volume-query duration. run_ack_ms spans submission-to-reply AFTER awaited gain, excludes that gain wait, and includes queue/pipe/host scheduling; not COM-only. Direct command14 stop-query timing is not covered by the post-query triple.',
    currentBtlIdentityOnly=True,nativeParity=False,productionActivated=False,limitations=['Current effective BTL matches Readable English source; cannot retroactively pin old runs.','No causal attribution or correction of FB012155-186ms delay yet; must capture actual battle with reviewed helper.','Build547E has98 warnings/0errors; no broad regression or Unity execution.','Initial shell and two isolated build configuration failures retained; final build excludes historical obj sources using a single evaluated pattern.','No shipping helper/player change; C3 open/C4 gated.']))
before=a/'CodexMovieTiming547PublicationBefore';before.mkdir()
for name in ['Plan.md','CanonicalGameSessionHost.md','ProjectProgress.metadata.json']:(before/name).write_bytes((r/'Doc'/name).read_bytes())
p=r/'Doc/ProjectProgress.metadata.json';m=load(p);ident='Movie split telemetry transport proof (Codex cover)';assert not any(x['id']==ident for x in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'],scope=scope,stages=dict(native='no new engine contract; existing DirectShow call order retained',oracle='synthetic packet boundaries/knownness and actual ordinary retained graph',managed='183 parser checks; frozen runtime build98warnings/0errors;39 actual transport checks',unity='new fixture selection not yet executed',production='not activated',acceptance='open'),blockers='Actual battle split telemetry/queue and clock correlation, compact schedule/input markers, FB006 and remaining C3 gates.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
def edit(p,fn):
    b=p.read_bytes();s=b.decode('utf-8');nl='\r\n' if '\r\n' in s else '\n';p.write_bytes(fn(s,nl).encode('utf-8'))
entry='Progress547: FB012 split telemetry implemented and verified at its transport boundary:183 parser checks,39 actual muted legacy/new runtime control checks, freshly built x86/x64 helper, current full runtime compilation (98warnings/0errors). Existing call order and legacy unknownness retained. Editor fixture now selects the new helper but no Unity battle timing result yet;155-186ms gap cause remains open. Current BTL identity independently matches8687... English Readable source; old reports cannot be repinned retroactively. Evidence:Tools/Artifacts/CombatC3Animated/CodexMovieTiming547Manifest.json. Next:exact parsed-input/schedule markers plus frozen animated integration, then FB006. C3 OPEN/C4 gated.'
def plan(s,nl):
    marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress547:' not in s
    return s.replace(marker,entry+nl*2+marker)
edit(r/'Doc/Plan.md',plan)
section='''
- **547 — movie split telemetry transport verified (Codex cover, 2026-10-15).** KMB5 now carries measured/unexecuted flags and the existing Run, pre-Run volume-query and post-query-triple durations. KMB1..4 still consume no timing bytes and report unknown; measured zero remains known. No COM calls added/reordered and no source/playback epoch invented. Runtime acknowledgment duration begins after gain-await; it includes command transport/host scheduling and is not COM-only or the whole gain/start lifecycle.
  - 183 exact-linked parser checks pass (13valid/29malformed/44truncated/6legacy cases). Fresh VS18/SDK10.0.26100.0 x86/x64 helper builds; frozen current managed runtime builds with98warnings/0errors.39 actual muted ordinary MVB010 controls/seek/audio-packet/retirement checks pass across legacy KMB4 and runtime KMB5. These prove transport, not gameplay latency or native visual parity.
  - The editor fixture selects `NativeMovieTiming547C/Native/x86/movie_graph_probe.exe` and pins the parser/bridge; shipping helper/player unchanged. No Unity run yet against this selection. FB012155-186ms gap attribution remains open pending actual battle telemetry; command13 bypasses post-query triple as already established in the pinned source correction. Direct command14 query timing is outside these triple fields.
  - Current effective VFS BTL is86728bytes/SHA8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404/3076instructions, matching ENG_Patched, distinct from DATA1. This new observation cannot retroactively identify bytes parsed in545/546. Selected numeric metadata retained without executing instructions or exposing strings.
  - Initial Windows PowerShell command-resolution and two isolated intermediate-path/encoded-exclusion build failures retained; the final single-pattern exclusion was evaluated before rebuilding. A launcher result-writing TypeError is separately retained with exact original source recovery. No failed binary executed. Manifest:`Tools/Artifacts/CombatC3Animated/CodexMovieTiming547Manifest.json`. C3 remains OPEN/C4 gated; compact timing still DIFFERENT, FB006 and production/player/persistence/manual gates remain.
'''
edit(r/'Doc/CanonicalGameSessionHost.md',lambda s,nl:s.replace('## Open gate-6 item: isolated live-movie frame stalls',section.replace('\n',nl)+nl+'## Open gate-6 item: isolated live-movie frame stalls'))
ident='codex-response-'+uuid.uuid4().hex
record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope+' Actual battle delay remains unresolved; next instrument parsed BTL/schedule events and run a single justified frozen animated integration, then FB006. No ordinary milestone stop.',verification_scope='Reviewed exact candidates applied with original bytes retained;183 parser checks/39 actual ordinary transport checks; runtime98warnings0errors; native x86/x64 fresh source-pinned build. Current effective BTL English reference identity verified through exact compiled VFS. No new Unity/game latency proof.',unknowns='FB012 actual Run versus queue/pipe/host/gain split and compact authored dispatch-to-present timing remain open. New editor helper selection not yet Unity-tested. C020 ongoing; C3open/C4gated; no native opcode promotion or shipping build.',evidence=[pin(mp,'Scoped telemetry implementation/test identities, preserved failures and precise remaining gates.')])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record)
subprocess.run([sys.executable,str(r/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],check=True)
print('Published547 scoped transport verification; latency/Unity/acceptance remain open')
