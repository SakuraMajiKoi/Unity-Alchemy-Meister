"""Publish scoped canonical opaque-navigation evidence; no native acceptance."""
from pathlib import Path
import hashlib,json,runpy,re
r=Path.cwd();a=r/'Tools/Artifacts/Room692';h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
save=lambda p,d:p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
for test,detail in [('research-index-paths','Get-Content guessed Doc/ResearchIndex.md and Doc/OpcodeIndex.md; both missing. Correct paths discovered with rg --files -uu: Doc/Game Systems/ResearchIndex.md and OpcodeIndex.md.')]:
 p=a/(test+'.json')
 if not p.exists():
  save(p,dict(status='FAIL_TOOLING',detail=detail));h['record_failure'](r,dict(test='Room692-'+test,build=None,subsystem='Room692',classification='observed-failure',normalized_signature=detail,raw_signature=detail,evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p))),reg)
run=r/'Tools/Artifacts/Frontend576/CodexRoom692PlayerTourA';build=r/'Tools/Artifacts/Frontend576/CodexRoom692A'
identity=json.loads((build/'execution.json').read_text());result=json.loads((run/'execution.json').read_text())
assert identity['status']=='PASS' and result['status']=='PASS' and result['ownedProcessRetired'] and not result['changedPins']
assert all(sha(r/p['path'])==p['sha256'] for p in json.loads((build/'intent.json').read_text())['sources'])
text=(run/'Player.log').read_text(encoding='utf-8');setup=float(re.search(r'PREPARED setupMs=([\d.]+)',text).group(1))
p=a/'loading-ceiling-failure.json';detail=f'Appendix692 diagnostic setup {setup}ms exceeds 2000ms; setup counter alone is not end-to-end readiness acceptance; background playtesting remains blocked.'
if not p.exists():
 save(p,dict(status='FAIL',setupMs=setup,maximumLoadingMs=2000,scope=detail));h['record_failure'](r,dict(test='Room692-loading-ceiling',build='CodexRoom692A',subsystem='Room692',classification='observed-failure',normalized_signature=detail,raw_signature=detail,evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p))),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
save(a/'failure-snapshot.json',{k:v for k,v in reg['entries'].items() if '692' in v['test']})
paths=['Tools/Artifacts/Frontend576/CodexRoom692A/execution.json','Tools/Artifacts/Frontend576/CodexRoom692A/intent.json','Tools/Artifacts/Frontend576/CodexRoom692PlayerTourA/execution.json','Tools/Artifacts/Frontend576/CodexRoom692PlayerTourA/Reference/appendix692-events.txt','Tools/Artifacts/Room692/GuardA/appendix-guard.json','Tools/Artifacts/Room692/GuardA/run.json','Tools/Artifacts/Room692/failure-snapshot.json','Tools/Artifacts/Room692/loading-ceiling-failure.json']
save(a/'verified-navigation.json',dict(status='PASS_SCOPED',build=build.relative_to(r).as_posix(),assemblySha256=identity['assemblySha256'],scope='Three canonical Appendix visits; native result0 top cancel; result1 repeat/result2/nested0; result2/right cancel; guard/voice/provenance retained to clean Room. No scene text/frame/voice export. Launcher remains verified691D; no shipping integration.',pins=[dict(path=p,sha256=sha(r/p)) for p in paths]))
p=r/'Doc/EushullyRoom692.md';s=p.read_text();s+='''
Exact CodexRoom692A build PASS42.905s; assembly ce238019d2c5409b76a62ee29daa65ed4e2ace88a11ea2334aa10df76fb424c8. Same binary canonical input tour PASS56.698s. Three entries/clean returns, native integer-write sequence `[-1,0,-1,1,-1,1,-1,1,-1,1,-1,2,-1,0,-1,1,-1,1,-1,2,-1,0]`: explicit top Cancel, repeated1, outcome2, nested Cancel, then outcome2/right Cancel. All calls retained background provenance/record exclusion/voice origin until clean Room idle. No choice/global/local was injected. Probe observes only G136F86; this diagnostic disables the native integer kernel and makes no performance claim. The fixture resets its probe owner before local-input handoff.

97 focused checks PASS with new fixture compiled; guard implementation unchanged. Exact source manifest stable, protected pins unchanged, owned player retired. Only Title frame saved, hash b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0 matches previously inspected Title; no protected capture/text/audio export or inspection. No new opcode/native acceptance. No runtime defect found in this tour; only development fixture/dispatch added. The user command stays on verified691D, whose production guard/owners are unchanged.

FB-057 retains all9 measured >16.67ms frames (5561 complete rows;2 >=33ms; max109.768ms). Diagnostic setup37232.2367ms fails2s ceiling; no end-to-end loading pass. Source/path/quoting tooling failures retained separately; no failed gameplay attempt or unchanged retry. Failure registry/snapshot and verified-navigation.json pin scope and limitations.

Current User test **optional**: existing Play Eushully Room Development.cmd → fourth button → background only → right-click back. This is the already-confirmed691D regression, not access to invisible opaque diagnostic choices. No new mandatory test for unchanged presentation. Next actionable step: canonical Gallery pre-resolution protected-source exclusion with real header-backed geometry, followed by safe-chrome item/cancel verification before enabling Gallery. Replay, Enhance/Clothing, Save/Load, completeness and loading prerequisite follow. No Claude return observed; no return note yet.
''';p.write_text(s,encoding='utf-8')
p=r/'Doc/Plan.md';p.write_text('''# Kamidori Unity Port Plan

Codex692 (2026-10-23): user confirms691D canonical Appendix background-only/right-cancel. Exact692A input-only diagnostic build PASS42.905s, actual player PASS56.698s: both opaque outcomes, repeated1, explicit top/nested Cancel, three re-entries and result2/RMB return; retained canonical background/record/voice guard through clean Room.97 focused checks PASS; no protected frame/text/audio export, source/protected pins unchanged, owned player retired. No runtime defect found; new fixture/opt-in test dispatch only, user launcher stays verified691D. FB-057 all9 slow rows retained,2>=33ms; setup37.232s fails2s loading ceiling. Native/opcode/performance/C3/save acceptance unchanged. User test optional: current Room command→fourth button→background only→right-click return (already-confirmed691D regression). Next actionable step: Gallery pre-resolution source exclusion/header-backed geometry and safe-chrome item/cancel; Replay, Enhance/Clothing, Save/Load, completeness/loading before playtesting follow. No new delegation: primary owns coupled fixture integration; source-wide reviews would duplicate pinned evidence. See Doc/EushullyRoom692.md and verified-navigation.json. Prior dirty work/Claude records preserved.

'''+p.read_text().split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/Game Systems/ResearchIndex.md';s=p.read_text();p.write_text(s.split('\n',1)[0]+'\n\n[Canonical Appendix692 opaque outcomes and loop/cancel](../EushullyRoom692.md):691D manual entry confirmed; exact692A three canonical visits PASS with both numeric outcomes/repeat/top and nested Cancel/RMB, retained background/record/voice protection.97 focused checks PASS. Launcher stays691D; Gallery/Replay pending. Loading2s/hard33ms/native/C3 open.\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=json.loads(p.read_text());print('metadata arrays',[(k,len(v)) for k,v in d.items() if isinstance(v,list)])
for v in d.values():
 if isinstance(v,list):
  for b in v:
   if isinstance(b,dict) and b.get('id')=='Canonical Appendix691 guarded entry and return':
    b['stages']['acceptance']='User confirms691D canonical background-only entry/right return.692A opaque navigation diagnostic PASS; Gallery/Replay/loading2s/native/hard33ms/C3 OPEN'
    b['blockers']='Next Gallery pre-resolution protected source exclusion/header-backed geometry. Loading2s maximum unmet; background playtesting blocked.'
d['decisions']+=' User confirms691D Appendix background-only/right return;692A agent proves both opaque outcomes/repeat/explicit top and nested Cancel/re-entry/RMB; current launcher remains691D. See Doc/EushullyRoom692.md. No collection/native/loading acceptance.'
save(p,d)
