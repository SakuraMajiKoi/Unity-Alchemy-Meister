"""Publish bounded save-owner/screen integration and adopt one verified binary."""
from pathlib import Path
import datetime,hashlib,json,re,runpy,subprocess,uuid
r=Path.cwd();a=r/'Tools/Artifacts/Save709';b=r/'Tools/Artifacts/Frontend576/CodexSave709C';old=r/'Tools/Artifacts/Frontend576/CodexUnified708G'
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
def create(p,d):
 with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
def write(p,d):p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
py=['C:/Python314/python.exe','-I','-S','-B','-X','utf8']
assert read(a/'FinalC/result.json')['status']=='PASS'
identity=read(b/'execution.json');assert identity['status']=='PASS'
new={x['path']:x['sha256'] for x in read(b/'intent.json')['sources']};prior={x['path']:x['sha256'] for x in read(old/'intent.json')['sources']}
assert all(sha(r/p)==v for p,v in new.items())
changed=[p for p in new if new[p]!=prior.get(p)];assert not set(prior)-set(new)
assert sorted(Path(p).name for p in changed)==sorted(['Sys4Vm.cs','Sys4Vm.SaveBoundary709.cs','Sys4NativeSaveBoundary709.cs','Sys4Vm.WorkshopOutcome675.cs','Sys4CanonicalFieldDevelopment.cs','CanonicalWorkshopSave709.cs'])
vm='Ported Game/Assets/Scripts/Sys4Vm.cs';s=(r/vm).read_text()
s=s.replace('        NativeSaveBoundary709=new Sys4NativeSaveBoundary709();\n','').replace('        if(!caller.IsNativeHostCallback)NativeSaveBoundary709.ReturnedTo(_nativeInputSlot);\n','')
block='''        if (instruction.Opcode == 0x1AD)
        {
            if(!EntryControlState.TryActivate(out error))return false;
            NativeSaveBoundary709.Publish(_nativeInputSlot);
            return true;
        }
'''
assert block in s;s=s.replace(block,'        if (instruction.Opcode == 0x1AD)\n            return EntryControlState.TryActivate(out error);\n');assert s==(old/'Sources'/vm).read_text()
outcome='Ported Game/Assets/Scripts/Sys4Vm.WorkshopOutcome675.cs';s=(r/outcome).read_text();line='        result.Add("saveCutoff709",NativeSaveBoundary709.Known?NativeSaveBoundary709.Cutoff.ToString(System.Globalization.CultureInfo.InvariantCulture):"unknown");\n';assert line in s and s.replace(line,'')==(old/'Sources'/outcome).read_text()
create(a/'source-audit.json',dict(status='PASS_SCOPED',changed=[pin(r/p) for p in changed],inverseVm='Removing only fresh-root marker invalidation,1AD publication and non-host return marker cleanup exactly recovers708G VM. No other opcode/kernel/gameplay semantics changed.',inverseOutcome='Removing only the new marker comparison exactly recovers675 fingerprint source.',unchangedSources=len(new)-len(changed),scope='Other gameplay, input/slot/thumbnail guards, source admission, prepared images/movies, native kernel and presentation owners unchanged. New opt-in fixture only; shipping save/load still refused.'))
for p in (a/'PolicyH/save709-policy.json',a/'ListingF/save663.json',a/'TelemetryF/opcode-policy.json'):assert read(p)['status']=='PASS'
for p in (a/'DeferredC/run.json',a/'StrictC/run.json'):assert read(p)['result']=='PASS'
subprocess.run(py+['Tools/Automation/Retain-Save709.py'],cwd=r,check=True,timeout=120)
stages=read(a/'AcceptanceC/stages.json');assert len(stages)==19 and all(x['exit']==0 for x in stages)
runs={x['stage']:r/'Tools/Artifacts/Frontend576'/x['run'] for x in stages}
runs.update(Save=r/'Tools/Artifacts/Frontend576/CodexSave709PlayerSaveC',Arena=r/'Tools/Artifacts/Frontend576/CodexSave709PlayerArenaC',Manual=r/'Tools/Artifacts/Frontend576/CodexSave709PlayerManualC')
for path in runs.values():
 e=read(path/'execution.json');i=read(path/'intent.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256')) and '--user-room-presentation700' not in i['command']
events=(runs['Save']/'Reference/save709-events.txt').read_text();assert events.count('page PASS')==42 and events.count('denied PASS')==10 and 'clean return PASS' in events
create(a/'live-boundary.json',dict(status='PASS_SCOPED',execution=pin(runs['Save']/'execution.json'),events=pin(runs['Save']/'Reference/save709-events.txt'),census=[x for x in events.splitlines() if 'known=' in x],pageVisits=42,deniedMutationGestures=10,scope='Live native cutoff publication/ancestor retention and clean return. Read-only listing only; no gameplay file commit/load/adoption.'))
result=runs['StateRead']/'Reference/workshop675-result.txt';diff=runs['StateRead']/'Reference/workshop675-comparison.tsv';assert 'verified-reconstruct' in result.read_text() and diff.stat().st_size==0
create(a/'recipe-verification.json',dict(status='PASS_SCOPED',comparedFields=int(re.search(r'fields=(\d+)',result.read_text()).group(1)),result=pin(result),comparison=pin(diff),scope='Fresh exact-build initial recipe includes new cutoff owner; not current-progress persistence.'))
def manual(label,room=False):
 cmd=[x for x in read(runs[label]/'intent.json')['command'] if x not in ('--canonical-diagnostic-quiet','--canonical-opcode-audit707')]
 if room:
  while '--canonical-field-report' in cmd:
   n=cmd.index('--canonical-field-report');del cmd[n:n+2]
  cmd.append('--user-room-presentation700')
 return cmd
profiles={}
previous=read(r/'Tools/Artifacts/Unified708/adopted.json')
for mode,label in [('field','Field'),('dungeon','Dungeon'),('shina','Shina'),('generated','Generated'),('map','MapEntry'),('arena','ArenaEntry'),('workshop','Manual'),('state','StateRead'),('title','RoomTitle'),('room','RoomTitle')]:
 priorProfile=previous['profiles'][mode];profiles[mode]=dict(command=manual(label,mode in ('title','room')),verificationRuns=[runs[label].relative_to(r).as_posix()],scope=priorProfile['scope'],message=priorProfile['message'])
slot=r/'Ported Game/Saves/DevelopmentWorkshop675/reference709C.wds';assert slot.is_file()
pins=[pin(b/'execution.json'),pin(b/'intent.json'),pin(a/'FinalC/result.json'),pin(a/'source-audit.json'),pin(slot)]
for path in runs.values():pins.extend(pin(path/n) for n in ('intent.json','execution.json'))
layers={Path(profile['command'][profile['command'].index('--canonical-debug-field-layer')+1]) for profile in profiles.values() if '--canonical-debug-field-layer' in profile['command']}
for layer in sorted(layers):pins.extend(pin(p) for p in sorted(layer.rglob('*')) if p.is_file())
create(a/'adopted.json',dict(build=b.relative_to(r).as_posix(),pins=pins,profiles=profiles))
launcher=r/'Tools/Automation/Launch-Save709.py';assert not launcher.exists();launcher.write_text((r/'Tools/Automation/Launch-Unified708.py').read_text().replace('Tools/Artifacts/Unified708/adopted.json','Tools/Artifacts/Save709/adopted.json').replace('CodexUnified708User-','CodexSave709User-'),encoding='utf-8')
wrappers=list(r.glob('Play*.cmd'));assert len(wrappers)==11
backup=a/'prior-wrappers';backup.mkdir()
for p in wrappers:
 body=p.read_text();assert 'Launch-Unified708.py' in body
 (backup/p.name).write_bytes(p.read_bytes());p.write_text(body.replace('Launch-Unified708.py','Launch-Save709.py'),encoding='utf-8')
checks=[]
for mode in profiles:
 cmd=py+[str(launcher),mode,'--check-only'];x=subprocess.run(cmd,cwd=r,capture_output=True,timeout=150);checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode(errors='replace'),stderr=x.stderr.decode(errors='replace')));assert x.returncode==0,checks[-1]
for p in wrappers:
 cmd='C:\\Windows\\System32\\cmd.exe /d /s /c ""'+p.name+'" --check-only"';x=subprocess.run(cmd,cwd=r,capture_output=True,timeout=150);checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode(errors='replace'),stderr=x.stderr.decode(errors='replace')));assert x.returncode==0,checks[-1]
create(a/'launcher-check.json',dict(status='PASS',checks=checks,scope='All11 CMDs share709C;10 Python profiles/11 actual wrappers check-only. No user-only unguarded Room player launched.'))
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json');failures={k:v for k,v in reg['entries'].items() if v['subsystem'] in ('Save709','Room709')};create(a/'failure-snapshot.json',failures)
ledger=read(r/'Doc/FrameBudgetLedger.json');entry=next(x for x in ledger['entries'] if x['id']=='FB-074');create(a/'performance-summary.json',dict(status='OPEN_HARD_33MS_LOADING_2S',observations=entry['observations'],scope='All complete measured >16.67ms rows retained, including failed709A. Mixed diagnostic/setup/active costs; no performance acceptance or playtester.'))
p=Path('C:/Users/patri/.codex/sessions/2026/10/24/rollout-2026-10-24T20-23-10-01a16f27-0468-7263-acc2-2e6f9ef397ff.jsonl');raw=p.read_bytes();rows=[(n,json.loads(s)) for n,s in enumerate(raw.splitlines(),1)];turns=[dict(line=n,model=d['payload'].get('model'),effort=d['payload'].get('effort')) for n,d in rows if d['type']=='turn_context'];assert turns and all(x['model']=='gpt-6-luna' and x['effort']=='medium' for x in turns)
usage=[dict(line=n,info=d['payload']['info']) for n,d in rows if d['type']=='event_msg' and d['payload'].get('type')=='token_count' and d['payload'].get('info')]
delegation=dict(requestedModel='gpt-6-luna',requestedEffort='medium',contextInheritance='Initial none; only focused child Save709 context on follow-ups',observed=dict(file=str(p),turns=turns,prefixBytes=len(raw),prefixSha256=hashlib.sha256(raw).hexdigest()),lastReportedUsage=usage[-1] if usage else None,scope='Read-only documentation and cutoff review; primary native cross-check, implementation, tests and acceptance. Recorded assignment/counters, not physical backend/cost attestation.')
create(a/'delegation-final.json',dict(status='PASS_RECORDED_ASSIGNMENT',session=delegation))
scope='Save709C: native1AD now publishes save-context cutoff; normal return clears only a deeper marker, host callbacks preserve it and unproven roots remain unknown.9 focused policy/source checks,18 existing listing and12 telemetry checks PASS; both source guards PASS in normal graphics context. Workshop System Save/Load all42 pages,10 denied mutation gestures and clean return PASS; actual cutoff1 retained while current slot3.20 audited shared routes plus normal Workshop entry and new Save route PASS; all11 launchers share709C. Fresh675 recipe includes new owner and matches before local input.'
limits='No current-progress writer, saved-owner candidate adoption or native importer is enabled. Initial recipe is not a current-progress save. Native producer/resource/clock/persistence completeness, loading2s, hard33ms and C3 remain open. Failed driver/graphics-context attempts retained; no background playtester.'
user='User test MUST for first Save/Load entry: run Play Workshop Mode Development.cmd; return from Enhance to Workshop, choose System, open Save and Load, change pages and close each back to Workshop. Expected normal screens and return; slot operations deliberately remain disabled. Do not try an original save.'
nextstep='Next actionable step: implement the versioned canonical saved-script-frame and persistent-value owner packet at the proven cutoff, with complete-owner refusal and independent reconstruction verification before enabling current-progress writes.'
doc=r/'Doc/Save709Implementation.md';doc.write_text('# Save709 native boundary and Workshop screens\n\n'+scope+'\n\n'+limits+'\n\nNative1AD004172F0 publishes57FA0 into9D734; native002004184C0 clears only when greater than the restored parent. The type3 writer stores context0..cutoff, code-table target indices and return indices; the resume helper resolves those indices. Raw graphics records/resource/surface tables are also saved, so a globals-only restore cannot satisfy this boundary. Constructor state is intentionally unproved/unknown. No saved payload or protected presentation was inspected.\n\nOne independent, recorded Luna Medium focused reviewer found no defect in the frozen cutoff transitions; primary independently checked the native branches and source inverses. The709A wrong rectangle-table failure is retained and corrected to the effective STUDIO15AC table; initial source identity mismatch selected the wrong Readable variant. The709B numerical route passed but its Save/Load captures were stale System frames; review stopped that batch and709C waits for each actual owner\'s20C publication plus the completed frame. Both earlier attempts remain unadopted. Sandbox GPU failures occurred before assertions; normal-context guard runs are separate. Slow rows remain FB-074.\n\n'+user+'\n\n'+nextstep+'\n',encoding='utf-8')
proofs=[a/'source-audit.json',a/'live-boundary.json',a/'recipe-verification.json',a/'visual-review-C.json',a/'launcher-check.json',a/'PolicyH/save709-policy.json',a/'ListingF/save663.json',a/'TelemetryF/opcode-policy.json',a/'FinalC/result.json',a/'failure-snapshot.json',a/'performance-summary.json',a/'primary-native-review.json',a/'resume-contract.json',a/'cutoff-review.json',a/'delegation-final.json',a/'AuditC/coverage-summary.json',doc,r/'Doc/Opcode709Audit.md']
proofs.append(a/'next-owner-source-audit.json')
create(a/'finalized.json',dict(status='PASS_SCOPED_BOUNDARY_AND_LISTING',scope=scope,limits=limits,pins=[pin(p) for p in proofs]))
sources=[r/p for p in changed]+[launcher,Path(__file__).resolve(),r/'Tools/Automation/Run-Save709Final.py',r/'Tools/Automation/Run-Save709Acceptance.py',r/'Tools/Automation/Test-WorkshopSave709.py',r/'Tools/Automation/Retain-Save709.py',r/'Tools/Automation/Aggregate-Save709.py',r/'Tools/Probes/CombatBoundaryProbe/Save709Audit.cs',r/'Tools/Probes/CombatBoundaryProbe/Program.cs']+wrappers
sources.append(r/'Tools/Automation/Prepare-Save709.py')
create(a/'source-snapshot.json',[pin(p) for p in sources])
summary='Codex709 (2026-10-24): user confirms708G Workshop empty/Map populated Buy lists. '+scope+' '+limits+' '+user+' '+nextstep
p=r/'Doc/Game Systems/ResearchIndex.md';s=p.read_text();p.write_text(s.split('\n',1)[0]+'\n\n[Save709 native boundary and Workshop screens](../Save709Implementation.md): '+scope+' '+limits+' '+user+' '+nextstep+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text();p.write_text(s.split('\n',1)[0]+'\n\n'+summary+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
for row in d['boundaries']:
 if row['id']=='Unified708 shared development build':row['stages']['acceptance']='User confirms708G Workshop empty/Map populated Buy lists2026-10-24. Other native/C3 acceptance remains separate.'
d['boundaries'].append(dict(id='Save709 native boundary and Workshop listing',manifest='Tools/Artifacts/Save709/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='Pinned1AD/cutoff/return and writer/resume numeric contracts; native constructor/full packet still open',oracle='Native source predicates and source-inverse review; independent focused Luna review',managed='9 policy/source +18 listing +12 telemetry and both guarded suites PASS',unity='22 exact709C player routes/entries PASS; actual nested save cutoff census and42 page visits',production='All11 development launchers share709C; no writer/importer/state adoption enabled',acceptance='First Save/Load screen normal-presentation User test MUST; current-progress persistence incomplete'),blockers=limits+' '+nextstep))
passed=[a/p for p in ['source-audit.json','live-boundary.json','recipe-verification.json','visual-review-C.json','launcher-check.json','PolicyH/save709-policy.json','ListingF/save663.json','TelemetryF/opcode-policy.json','FinalC/result.json']]+[path/'execution.json' for path in runs.values()]
assert all(str(read(p).get('status','')).startswith('PASS') for p in passed)
for p in passed:d['test_evidence'].append(dict(**pin(p),category='Save709 scoped verification',scope=read(p).get('scope',scope)))
write(r/'Doc/ProjectProgress.metadata.json',d)
metrics=dict(session_id='codex-save709-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(p).get('seconds') or 0 for p in (r/'Tools/Artifacts/Frontend576').glob('CodexSave709*/execution.json')),provenance=dict(automation_seconds='Completed709 build/player counters',working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='Unavailable'),verified_results=[dict(id=str(i),category='Save709 scoped verification',scope=scope,evidence=pin(p)) for i,p in enumerate(passed)],accepted_integrations=[],failure_ids=list(failures),subagents=[delegation],delegation_reason='Focused native continuation/cutoff review only; primary owns implementation and final acceptance. No cost-saving inference.')
print(h['record_metrics'](r,metrics));ids=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
 ident='codex-response-'+uuid.uuid4().hex;record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns=limits,evidence=[dict(**pin(a/'finalized.json'),scope=scope),dict(**pin(a/'source-snapshot.json'),scope='Historical709 source snapshot')]);draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');create(draft,record)
 x=subprocess.run(py+['Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],cwd=r,capture_output=True,timeout=90);(a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr);assert x.returncode==0,x.stderr.decode(errors='replace');ids.append(ident)
create(a/'published-responses.json',ids);print('PASS709C boundary/screens published; all11 shared launchers adopted; current-progress persistence remains disabled')
