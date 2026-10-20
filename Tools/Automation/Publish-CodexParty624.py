"""Retain and publish the corrected624 Party entry/visual frontier; never promotes gates."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';u=r/'Tools/Artifacts/Frontend576/CodexParty623PlayerC';run=u/'native-party-entry623';m=a/'CodexPartyEntry623D';out=a/'CodexParty624Publication';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
 with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2,ensure_ascii=False);f.write('\n')
def pin(p,scope='Frozen623 evidence; source/profile/limits in manifest'):
 return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
 p=subprocess.run([sys.executable,*map(str,args)],capture_output=True);(out/name).write_bytes(p.stdout+p.stderr)
 if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
 return p.stdout
ident=read(u/'identity.json');rep=read(run/'canonical-frontend576.json');managed=read(m/'execution.json')
assert managed['status']=='PASS' and not ident['violations']
assert rep['mode']=='native-party-entry623'
snap=[]
seen=set()
for stage,pins in [('Managed',read(m/'intent.json')['sources']),('Unity',ident['sources'])]:
 for x in pins:
  p=(m/'Sources'/x['path']) if stage=='Managed' else r/x['path']
  assert sha(p)==x['sha256'].lower(),str(p)
  q=out/'Sources'/stage/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
fids=['6c583bb71a5dc38b69038e85','ad3abcd3aaed8d04c5e4b168','ba4c45d21d154d49a6d02b61','21604ad315224ecdf2fc0dd6']
raw=(run/'Player.log').read_bytes()+b'\nCOMPLETE REPORT:\n'+(run/'canonical-frontend576.json').read_bytes()
(out/'full-player-diagnostics.bin').write_bytes(raw)
if rep['status']!='PASS':
 event=dict(test='623 actual FIELD Party entry Unity player',build=ident['player'],subsystem='Canonical Party entry/input/presentation frontier',classification='Actual player frontier or unchanged raw33ms failure; cause scoped by report',normalized_signature=rep['failure'],raw_signature=raw.decode('utf-8',errors='replace'),evidence=pin(out/'full-player-diagnostics.bin'),measurements=dict(nativeFunctional=rep['nativeFunctional'],partyEntryComplete=rep['partyEntryComplete'],rawMaxUpdateMilliseconds=rep['rawMaxUpdateMilliseconds']),manifests=[])
 save(out/'failure-event.json',event);fids.append(json.loads(cmd([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',out/'failure-event.json'],'failure-registration.txt'))['failure_id'])
ledger=r/'Doc/FrameBudgetLedger.json';d=read(ledger);assert not any(e['id']=='FB-031' for e in d['entries'])
if rep['overTarget']:
 for leaf in ('FrameBudgetLedger.json','FrameBudgetLedger.md'):(out/(leaf+'.before')).write_bytes((r/'Doc'/leaf).read_bytes())
 d['entries'].append(dict(id='FB-031',status='open',title='Canonical first FIELD to Party entry623 frontier',where='Every over-target raw View.Update from624PlayerC; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.',match=dict(driver='unity-canonical-player',profile='native-party-entry623'),likelyCause='Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.',likelySolution='Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.',failureIds=fids[4:],observations=[dict(run=run.relative_to(r).as_posix(),ms=x['milliseconds'],note=json.dumps(x,sort_keys=True)) for x in rep['overTarget']]))
 ledger.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');cmd([r/'Tools/Automation/Frame-Budget-Ledger.py','render'],'ledger-render.txt')
scope='624 corrected empty-poll accounting and bounded frozen-Party preview.19focused controller checks preserve4000active bound; ordered FIELD menus starts Party/SelectUnit. Frozen managed source/geometry/lifetime/poll-bound and startup/gameplay/owner regressions PASS; one actual startup→firstFIELD→live Party10→FELLOW frontier attempted with same canonical VM/GameSession/Unity owners. Actual result '+rep['status']+', functional='+str(rep['nativeFunctional'])+', Party frontier='+str(rep['partyEntryComplete'])+'. No full Party/physical input/native parity/user acceptance or save/load; C3OPEN C4gated.'
evidence=[m/'intent.json',m/'execution.json',m/'Result/party-entry623.json',u/'identity.json',run/'canonical-frontend576.json',out/'full-player-diagnostics.bin',r/'Doc/CanonicalPartyEntry624.md',r/'Tools/Artifacts/Workflow/CodexParty623Reference/reference.json',a/'CodexPartyEntry623AFailureManifest.json',a/'CodexPartyEntry623BFailureManifest.json',r/'Tools/Artifacts/Frontend576/CodexParty623PlayerB/identity.json',r/'Tools/Artifacts/Frontend576/CodexParty623PlayerB/cancelled-review624.json',r/'Tools/Automation/Open-CanonicalPartyEntry623.ps1',Path(__file__).resolve()]
evidence += [p for p in run.iterdir() if p.is_file() and p.name not in ('canonical-frontend576.json','Player.log')]
manifest=a/'CodexParty624Manifest.json';save(manifest,dict(schema=1,status='PARTY_ENTRY_FRONTIER_'+rep['status'],scope=scope,c3='OPEN',c4='GATED',sourceSnapshots=snap,evidence=[pin(p) for p in evidence],failureIds=fids,rawMaxUpdateMilliseconds=rep['rawMaxUpdateMilliseconds'],overTargetRows=len(rep['overTarget']),nativeFunctional=rep['nativeFunctional'],partyEntryComplete=rep['partyEntryComplete'],userTestReady=rep['nativeFunctional'] and rep['partyEntryComplete'] and (run/'party-preview623-draw.json').is_file(),unknowns=['Mandatory initial visual entry user confirmation, then full Party presentation/cancel/return and character/item action contracts','Manual input profile, major-system entry confirmation, then deep interaction batches/final acceptance','All previous native/performance/audio/persistence/quarantine gates retained; canonical saving disabled']))
for leaf in ('Plan.md','ProjectProgress.metadata.json'):(out/(leaf+'.before')).write_bytes((r/'Doc'/leaf).read_bytes())
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8');marker='Remaining gates, in dependency order:';assert s.count(marker)==1;s=s.replace(marker,'Progress624: '+scope+' Manifest:'+manifest.relative_to(r).as_posix()+'.\n\n'+marker);p.write_text(s,encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';data=read(p);data['boundaries'].append(dict(id='Corrected Party entry/preview624 (Codex cover)',manifest=manifest.relative_to(r).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing scoped contracts reused, no promotion',oracle='Exact source guard/live rectangle and independent bounded read-only review',managed='19 Party source/geometry/lifetime checks plus startup and gameplay/owner/guard regressions PASS',unity='Actual frozen player '+rep['status']+'; functional='+str(rep['nativeFunctional'])+', entry='+str(rep['partyEntryComplete']),production='Explicit development provider only; default remains unchanged; same canonical owner graph',acceptance='PartyOPEN C3OPEN C4gated saving CLOSED'),blockers='Complete Party/UI/input/return/user acceptance and all formal gates remain open'));p.write_text(json.dumps(data,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope='Frozen managed source and actual Unity entry attempt, exact artifacts and failures retained; provisional reviews independently corrected.',unknowns='Party completeness/user input/return and formal acceptance remain open. Later FIELD menus queued in user order. Save/Load limited to read-only screens; no payload application or saving.',evidence=[pin(manifest)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print(json.dumps(dict(status='PUBLISHED_SCOPED',manifest=manifest.relative_to(r).as_posix(),failureIds=fids)))
