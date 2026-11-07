"""Adopt only exact-player repeat evidence; retain all open acceptance gates."""
from pathlib import Path
import json,hashlib,difflib,runpy,subprocess,datetime,uuid
r=Path.cwd();a=r/'Tools/Artifacts/Room699';b=r/'Tools/Artifacts/Frontend576/CodexReplay699D'
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def write(p,d):
 with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
def update(p,d):p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
assert not (a/'finalized.json').exists()
tooling=dict(status='RETAINED_TOOLING_ERRORS',errors=[dict(command='Get-Content Tools/Automation/Audit-CanonicalReplay698.py -TotalCount 15',diagnostic="Cannot find path 'Tools/Automation/Audit-CanonicalReplay698.py' because it does not exist.",correction='Discovered existing Audit-Replay698Dependencies.py with rg --files; read it successfully.'),dict(command='Python -c edit of699 finalizer containing incorrectly PowerShell-escaped nested quotes',diagnostic="SyntaxError: '(' was never closed",correction='Used apply_patch and a simple non-nested Python replacement; no target mutation occurred on failed command.')],scope='Read-only discovery and authoring command failures; no game failure or unchanged game retry. Diagnostics transcribed from tool results, not re-executed.')
tooling['errors'].append(dict(command='Numeric HMODE dump selection assumed offset key and later interpreted decimal integer at as hexadecimal',diagnostic="KeyError: 'offset'; subsequent successful selection used the wrong address base",correction='Inspected numeric schema: at/op/args, integer decimal at. Repeated only numeric bounded selection with direct integer comparisons. No native/runtime claim based on the wrong subset.'))
tooling['errors'].append(dict(command='apply_patch attempted Delete and Add of Test-CodexReplay699.py in one patch',diagnostic='apply_patch verification failed: invalid patch: multiple operations target Test-CodexReplay699.py',correction='Used one Update File operation; rejected patch changed no file.'))
write(a/'additional-tooling-failures.json',tooling)
hygiene=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));registry=hygiene['load'](r,'Doc/WorkflowFailures.json')
hygiene['record_failure'](r,dict(test='Replay699-additional-tooling',subsystem='Room699',build=None,classification='observed-failure',normalized_signature='699 source discovery and shell-quoting authoring errors',raw_signature=json.dumps(tooling),evidence=dict(path='Tools/Artifacts/Room699/additional-tooling-failures.json',sha256=sha(a/'additional-tooling-failures.json'))),registry);hygiene['save'](r,'Doc/WorkflowFailures.json',registry)
identity=read(b/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert len(read(a/'AcceptanceD2/stages.json'))==2 and all(s['exit']==0 for s in read(a/'AcceptanceD2/stages.json'))
runs={k:'Tools/Artifacts/Frontend576/CodexReplay699Player'+tag+'D' for k,tag in [('repeatRun','Repeat'),('titleRun','Title')]}
runs['repeatRun']+='2'
for path in runs.values():
 e=read(r/path/'execution.json');i=read(r/path/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 assert e['frames'] and all(Path(f['path']).name=='title688.png' and f['sha256']=='b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' for f in e['frames'])
events=(r/runs['repeatRun']/'Reference/replay699-events.txt').read_text(encoding='utf-8')
for visit in (1,2):
 for phrase in ('registered entry yielded before first opcode PASS visit=', 'held native Ctrl action advanced PASS visit=', 'held skip release rearmed native wait PASS visit='):
  assert phrase+str(visit) in events,phrase
assert events.count('first native message ID-only/black publication/voice PASS')==2
assert events.count('opaque native progression returned HMODE PASS')==2
assert 'two visits held skip/release/Confirm clean ROOM return PASS' in events
# Strong dependency proof: invert only diagnostic dispatch, then exact compare.
pins=read(b/'intent.json')['sources'];changes=[];diff=[]
for pin in pins:
 p=r/pin['path'];assert sha(p)==pin['sha256'],pin['path']
 if not pin['path'].endswith('.cs'):continue
 prior=r/'Tools/Artifacts/Frontend576/CodexReplay698D/Sources'/pin['path']
 if not prior.exists() or sha(prior)!=pin['sha256']:
  changes.append(dict(path=pin['path'],sha256=pin['sha256'],priorSha256=sha(prior) if prior.exists() else None))
  diff.extend(difflib.unified_diff(prior.read_text(encoding='utf-8').splitlines(True) if prior.exists() else [],p.read_text(encoding='utf-8').splitlines(True),fromfile='698D/'+pin['path'],tofile='699D/'+pin['path']))
assert {c['path'] for c in changes}=={'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalReplay699.cs'}
p=r/'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs';s=p.read_text(encoding='utf-8')
s=s.replace('private static CanonicalReplay698? replay698;private static CanonicalReplay699? replay699;','private static CanonicalReplay698? replay698;').replace('and not "replayentry" and not "replayrepeat")','and not "replayentry")')
start=s.index('        if(roomTest689=="replayrepeat"&&!replayPlayback698)');end=s.index('        if((roomTest689=="replayshell"',start);s=s[:start]+s[end:]
assert s==(r/'Tools/Artifacts/Frontend576/CodexReplay698D/Sources'/p.relative_to(r)).read_text(encoding='utf-8')
write(a/'runtime-changes-vs698D.json',changes);(a/'runtime-vs698D.diff').write_text(''.join(diff),encoding='utf-8')
old=read(r/'Tools/Artifacts/Room698/adopted-room.json')
for dependency in ('Tools/Automation/Test-CodexReplay696.py','Tools/Automation/Test-CodexRoom694.py','Tools/Automation/Launch-CodexReplay697.py'):
 pin=next(p for p in old['pins'] if p['path']==dependency);assert sha(r/dependency)==pin['sha256'],dependency
reused=[]
for key in ('galleryRun','musicRun','appendixRun','extraRun'):
 q=r/old[key];e=read(q/'execution.json');assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 reused.append(dict(run=old[key],path=(q/'execution.json').relative_to(r).as_posix(),sha256=sha(q/'execution.json'),scope='Historical698D regression reused through exact unchanged production C# identity; not a fresh699 run.'))
write(a/'dependency-audit.json',dict(status='PASS_EXACT_PRODUCTION_SOURCE',changed=changes,reused=reused,scope='Only new fixture and diagnostic dispatch; inverse dispatch exactly698D. No new native/opcode acceptance.'))
# New launcher, preserving698 launcher and published evidence intact.
p=r/'Tools/Automation/Launch-CodexReplay699.py'
source=(r/'Tools/Automation/Launch-CodexReplay697.py').read_text(encoding='utf-8')
source=source.replace('Room697','Room699').replace('CodexReplay697','CodexReplay699').replace("('navigationRun','titleRun')","('repeatRun','titleRun')")
source=source.replace("and '--canonical-replay696' in cmd","and '--canonical-replay696' in cmd and '--canonical-replay-playback698' in cmd")
source=source.replace('exact697 Room Replay navigation','exact699 Room repeated guarded Replay')
source=source.replace('Replay page/category navigation, black previews/right return. No scene selection; registered playback and shipping persistence disabled.','First Replay entry only; retained black/voice guard. Held native skip/release/reentry verified; other registered entries and shipping persistence refused.')
source=source.replace('Room player ready to launch. In Replay, hover a preview, use Left/Right for pages and wheel for categories; right-click returns. Do not select an entry; playback remains refused.','Room player ready to launch. Select only the first Replay preview. Hold Ctrl to skip, release to pause at the next message, then hold to finish. Repeat the same entry; right-click returns from the menu to Room. Presentation stays black and scene voices suppressed. Other entries remain refused.')
with p.open('x',encoding='utf-8') as f:f.write(source)
cmd=r/'Play Eushully Room Development.cmd';s=cmd.read_text(encoding='utf-8');assert 'Launch-CodexReplay698.py' in s
(a/'prior-room-wrapper.cmd').write_text(s,encoding='utf-8');cmd.write_text(s.replace('Launch-CodexReplay698.py','Launch-CodexReplay699.py'),encoding='utf-8')
paths=[b.relative_to(r).as_posix()+'/'+n for n in ('execution.json','intent.json')]+[path+'/'+n for path in runs.values() for n in ('execution.json','intent.json')]+['Tools/Artifacts/Room699/'+n for n in ('runtime-changes-vs698D.json','dependency-audit.json','AcceptanceD2/stages.json')]+[p.relative_to(r).as_posix(),cmd.relative_to(r).as_posix(),'Tools/Automation/Test-CodexReplay699.py']
paths+=['Tools/Automation/Test-CodexReplay696.py','Tools/Automation/Test-CodexRoom694.py']
write(a/'adopted-room.json',dict(build=b.relative_to(r).as_posix(),**runs,pins=[dict(path=p,sha256=sha(r/p)) for p in paths],scope='Two first-scene visits with held native action6/release/Confirm and retained opaque origin; no broader registered admission.'))
checks=[]
for command in [['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(p),'--check-only'],['C:/Windows/System32/cmd.exe','/d','/c',str(cmd),'--check-only']]:
 x=subprocess.run(command,cwd=r,capture_output=True,timeout=30);checks.append(dict(command=command,exit=x.returncode,stdout=x.stdout.decode('utf-8',errors='replace'),stderr=x.stderr.decode('utf-8',errors='replace')))
 assert x.returncode==0,checks[-1]
write(a/'launcher-check.json',dict(status='PASS',checks=checks))
# Ledger every completed journal, including failed attempts if any.
src=(r/'Tools/Automation/Ledger-CodexRoom693.py').read_text(encoding='utf-8').replace('693','699').replace('FB-058','FB-064').replace('CodexRoom699Player','CodexReplay699Player')
exec(compile(src,'Ledger-Replay699','exec'),{})
src=(r/'Tools/Automation/Record-CodexRoom694Status.py').read_text(encoding='utf-8').replace('694','699').replace('CodexRoom699Player','CodexReplay699Player')
exec(compile(src,'Status-Replay699','exec'),{})
fail=read(a/'failure-snapshot.json')
scope='Input-only diagnostic verifies two canonical first registered Replay visits, held native action6 skip, release/rearmed wait, Confirm, natural HMODE return and Room cleanup under unchanged698 guard. Production contracts exact698D; broader admission/native/loading2s/hard33ms/C3/shipping persistence remain open.'
with (r/'Doc/EushullyRoom699.md').open('a',encoding='utf-8') as f:
 f.write('\n## Retained diagnostic failures\n\nA injected held0x40 without a key-down edge, leaving the native consuming-input wait pending. Corrected to the already-proven678 edge plus held-level hook. B reached HMODE return but its combined post-Update assertion failed; exact false operand was not logged. The host can service many messages before that observer. C releases at the next ManagedInstruction after one proved skip, verifies release/Confirm/natural return, then stalls because the fixture leaves its pointer unchanged. Matched HMODE7C0–818 compares current raw position with saved14A/14B; re-hover uses authored second then first thumbnail centers, never clicks another entry. D completes both visits and Room return; its outer nested adapter retains an obsolete expected event string and reports FAIL_EVENTS. The adapter is flattened/corrected and D2 reruns the exact same successful D binary. No failed execution/result is rewritten or reclassified PASS; all emitted blocks and numeric traces retained, no unchanged failure repeated. Production guard/VM/input code remains unchanged throughout.\n')
 f.write('\n## Verified result\n\nFrozen CodexReplay699D build PASS; assembly `'+identity['assemblySha256']+'`. Repeat and normal Title exact-player runs PASS, all owned players retired and pins unchanged. Production-source inverse comparison exactly698D; Gallery/Music/reset/Appendix/default-off Extra Stories regressions reused explicitly through dependency identity, not rerun. Only safe Title PNG hashes recorded; no protected export/view. Numeric events:\n\n```text\n'+events+'\n```\n\n')
 f.write('Python and actual CMD admission PASS; Room launcher adopts699D. Every measured slow frame retained in FB-064; hard33ms/native/C3 open. Startup setup still exceeds2s, complete readiness not separately measured; playtester blocked. Discovery/tooling and performance/loading failures retained in failure-snapshot.json. No new native/opcode promotion.\n\nCurrent User test **must**: close old player, run Play Eushully Room Development.cmd → Replay → first initial preview only. Hold Ctrl, release to pause at the next message, then hold until the menu returns; enter that same preview again and finish with Ctrl. Right-click the menu back to Room. Expect black presentation and no scene voice. This physical Ctrl/reentry/audio check is required because injected native action levels do not establish OS-key routing or subjective output. No screenshots/text/audio requested. Next actionable step: audit maintained registered entries for bounded source/helper/header preparation before broader guarded admission, excluding SC5300.\n')
paths=['Doc/EushullyRoom699.md']+['Tools/Artifacts/Room699/'+n for n in ('adopted-room.json','dependency-audit.json','runtime-changes-vs698D.json','launcher-check.json','failure-snapshot.json','loading-observations.json','performance-summary.json')]
write(a/'finalized.json',dict(status='PASS_SCOPED',scope=scope,build=b.relative_to(r).as_posix(),pins=[dict(path=p,sha256=sha(r/p)) for p in paths]))
summary='Codex699 (2026-10-24): user confirms698D first guarded Replay entry. Frozen699D input-only fixture verifies two entries, held native skip/release/rearmed wait/Confirm and natural HMODE/Room cleanup. Fresh ID-only/black publication each visit; guards/source capability unchanged. Production C# exact698D after inverse diagnostic dispatch; historical Room/default-off regressions reused by identity, fresh Title PASS. Only Room launcher adopts699D; Python/CMD admission PASS. User test MUST: first preview only, Ctrl hold/release/finish, repeat same entry, menu right return; black/silent expected. Next actionable step: bounded broader registered-entry dependency audit, excludingSC5300. Failures/slow frames FB-064 retained; loading2s/hard33ms/native/C3/shipping persistence open, no playtester. See Doc/EushullyRoom699.md. No new delegation/model/token/cost claim; dirty work/Claude records preserved.'
for path,entry in [('Doc/Plan.md',summary),('Doc/Game Systems/ResearchIndex.md','[Replay699 repeat and held skip](../EushullyRoom699.md): two guarded first-entry lifecycles/skip release/Confirm/Room and exact production-source reuse PASS; physical Ctrl/reentry MUST, broader admission/loading/native/C3 open.')]:
 p=r/path;s=p.read_text(encoding='utf-8');p.write_text(s.split('\n',1)[0]+'\n\n'+entry+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
for row in d['boundaries']:
 if row['id']=='Canonical Replay698 first guarded native entry and return':row['stages']['acceptance']='User confirms698D first guarded entry2026-10-24; repeated lifecycle/physical Ctrl/broader admission/native acceptance remain separate.';row['blockers']='Initial physical entry confirmed; physical Ctrl/reentry and broader admission/loading remain.'
d['boundaries'].append(dict(id='Canonical Replay699 repeat and held skip',manifest='Tools/Artifacts/Room699/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='Unchanged698 native evidence reused; no new native promotion',oracle='Native action-level injection; physical Ctrl mapping not an independent oracle',managed='Exact production-source dependency comparison698D',unity='Two first-scene visits, held skip/release/native Confirm/HMODE/Room and separate ordinary Title PASS',production='Room development launcher only; other registered entries refused',acceptance='Physical Ctrl/reentry/black/silent User test MUST; native/loading/performance/C3 open'),blockers='Broader Replay admission, Enhance, Save/Load, completeness/loading2s before playtester.'))
proofs=[(path+'/execution.json',key) for key,path in runs.items()]+[('Tools/Artifacts/Room699/dependency-audit.json','Exact production source reuse'),('Tools/Artifacts/Room699/launcher-check.json','Launcher admission')]
for path,category in proofs:d['test_evidence'].append(dict(path=path,sha256=sha(r/path),category=category,scope=scope))
d['decisions']+=' User confirms698D guarded entry.699D repeated native held-skip/release/Confirm lifecycle PASS; physical Ctrl/reentry check MUST before broader admission. Loading<=2s/hard33ms/native/C3 remain open.';update(p,d)
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'))
session=dict(session_id='codex-replay699-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(q)['seconds'] for q in (r/'Tools/Artifacts/Frontend576').glob('CodexReplay699*/execution.json')),automation_scope='Completed699 builds/players only; not total work/cost.',provenance=dict(working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='No allowance counter'),verified_results=[dict(id=str(i),category=cat,scope=scope,evidence=dict(path=path,sha256=sha(r/path))) for i,(path,cat) in enumerate(proofs)],accepted_integrations=[],failure_ids=list(fail),subagents=[],delegation_reason='Primary integration/acceptance of bounded diagnostic-only lifecycle; existing production evidence reused by exact source. No new delegated session/model/context/token/cost claim.')
print(h['record_metrics'](r,session))
ids=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
 ident='codex-response-'+uuid.uuid4().hex
 record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns='Physical Ctrl/reentry pending, broader admission/Enhance/SaveLoad/completeness/loading2s/native/performance/C3 remain. No playtester or Claude return.',evidence=[dict(path='Tools/Artifacts/Room699/finalized.json',sha256=sha(a/'finalized.json'),scope=scope)])
 draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');write(draft,record)
 x=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],capture_output=True,timeout=60)
 (a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr);assert x.returncode==0,x.stderr.decode('utf-8');ids.append(ident)
write(a/'published-responses.json',ids)
print('PASS699 adopted and published')
