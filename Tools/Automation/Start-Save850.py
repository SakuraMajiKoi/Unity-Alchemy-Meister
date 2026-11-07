"""Retain849 functional passes and hard-budget failure; prepare bounded IO attribution."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save850';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
p=ROOT/'Tools/Artifacts/Save849/BudgetA/execution.json';b=json.loads(p.read_text());assert not b['activeHardBudgetPassed']
create('active-budget-failure-A.json',dict(evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),
    observation='849exactUnity Map→Town and Town0→1 functional tests pass. Map active frame1984 is124.014ms,VM110.426/present13.396,VFS1226KB,ogg0,ENTERMAP@6E0. This violates33ms;all retained complete frames838–849 ledgered FB136–152. No user profile adopted;849Adopt/Launch tools remain unexecuted.',
    next='One bounded frozen headless Map action with metadata-only VFS read attribution and existing Sound load trace. Locate actual in-frame work before moving preparation;do not blame cold construction phases without a call path. Keep all semantics/state/native timing and hard budget gates.'))
files=['Ported Game/Assets/Scripts/ReadOnlyVfs.cs','Tools/Probes/CombatBoundaryProbe/RestoreMap837Tests.cs']
for name in files:
    q=OUT/'Before'/name;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes((ROOT/name).read_bytes())
create('test-intent-A.json',dict(changed='Optional null-default VFS metadata read observer plus scoped Map probe recorder/existing Sound load trace;no behavior/state/timing change or protected data output.',
    scope='Cheapest actual-owner Map action attribution using genuine immutable save on frozen headless binary. Not rendered/performance acceptance; no Unity rebuild until attributable fix. Other849affected regressions retained by pins;final corrected binary reruns required chain.',
    files=[dict(path=x,sha256=sha(ROOT/x)) for x in files]))
for src,dest in [('Build-Save849.py','Build-Save850.py'),('Verify-Save849.py','Verify-Save850.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save849','Save850').replace('BUILT849','BUILT850').replace('frozen849','frozen850')
    if src.startswith('Verify'):
        start="[('map837','--restore-map837'),('townRegression','--restore-owned832'),('caller','--native-caller736'),('boundary','--native-boundary737'),('normalHost','--canonical-budget562-regression'),('guard','--canonical-guard567')]"
        assert s.count(start)==1;s=s.replace(start,"[('map837','--restore-map837')]").replace('PASS_SELECTED_MAP_CORE_AND_AFFECTED_REGRESSIONS','PASS_SELECTED_MAP_DIAGNOSTIC_ONLY')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/30/rollout-2026-10-30T13-51-26-01a18cdd-75e5-7902-9a2e-b00b6e91308e.jsonl')
rows=[(i,json.loads(l)) for i,l in enumerate(rollout.open(encoding='utf-8'),1)]
meta=next(x['payload'] for _,x in rows if x['type']=='session_meta');assert meta['agent_path']=='/root/luna850_transition_cost'
contexts=[(i,x['payload']) for i,x in rows if x['type']=='turn_context'];assert contexts and all(x['model']=='gpt-6-luna' and x['effort']=='low' for _,x in contexts)
usage=[(i,x['payload']['info']) for i,x in rows if x['type']=='event_msg' and x['payload'].get('type')=='token_count' and x['payload'].get('info')];last=usage[-1] if usage else None
create('delegation-review-A.json',dict(requested=dict(model='gpt-6-luna',reasoningEffort='low',contextInheritance='none'),
    observed=dict(session=meta['id'],agent=meta['agent_path'],contexts=[dict(line=i,model=x['model'],effort=x['effort']) for i,x in contexts],
        usageLine=last[0] if last else None,totalTokenUsage=last[1].get('total_token_usage') if last else None,lastTokenUsage=last[1].get('last_token_usage') if last else None,
        source=str(rollout),sha256=sha(rollout)),
    review='Accepted measured VM/VFS cost and uncertainty. Rejected suggested attribution to broad cold continuation preparation:that happens before first privateframe and replacement,not proved in activeframe1984. ENTERMAPcontrolflow independently checked:1788bytes/hash d1a7...,no image/music load. One diagnostic will correlate actual VFS reads and existing Sound loads;no route pruning/speculative move. No child edits/processes/tests/other agents.',
    limits='Recorded assignment only,not physical backend;counters reported as cumulative/last-turn,not cost/savings. No native/rendered acceptance.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
issues=[
    'Resume discovery recursively listed849build files and exceeded output budget;Get-Process with no matching process returnedexit1. Corrected with bounded top-level manifests and read-only CIM query.',
    'Guessed Tools/Artifacts/Save837/route-audit-A.json did not exist;actual discovered files were intent-A.json/test-intent-A.json/selection-A.json.',
    'Guessed Sys4CanonicalTownPreparation.cs did not exist;discovered actual Sys4CanonicalTownTransition673.cs and read it.',
    'Guessed Sys4CanonicalRestoreOwned832.cs did not exist;remaining source searches used actual discovered paths.']
create('workflow-discovery-failures-A.json',dict(issues=issues,correction='Discover paths with rg --files first;bound outputs;never guess a second filename or hide a nonzero dependent command. No game/reference/save mutation occurred.'))
p=OUT/'workflow-discovery-failures-A.json'
for issue in issues:
    h['record_failure'](ROOT,dict(test='Save849–850 source discovery',build='workspace-metadata-only',subsystem='workflow',classification='Retained path/output discovery failure;corrected before dependent execution',normalized_signature=issue,raw_signature=issue,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==120;d['document_version']=121
for r in d['requirements']:
    if r['id']=='E03':
        r['selected_route_priority']='P0';r['priority_scope']='849actualUnity ordinaryMap→Town frame124.014ms violates hard33ms;demonstrated selected-route acceptance blocker. Other performance/native scope retained.'
        r['evidence'].append('Tools/Artifacts/Save850/active-budget-failure-A.json');r['stages']['integration']+=';849functional Map→Town and Town0→1 pass;Map activeframe124.014ms failshard33ms. FB136–152retain allcomplete slow measurements;838missingMaptimings remainunknown.850bounded metadata-only read attribution before any preparation change.'
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='849functional Map→Town settles;activeENTERMAPtransition124.014ms/VM110.426/VFS1226KB fails33ms.850single bounded IO/Sound attribution;no userprofile adoption.'
d['session_status']='ACTIVE850:849exactUnityMap/Townfunctionalpass;Mapactive124.014ms hardbudgetfailure.142known47DONE95outstanding14blocked;session89start+6new-0closed=95. Five new integration contracts functionally verified,not yet sealed;allrequirements/graphunknown retained. No routine stop.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
print('Retained849functional proofs/hardbudgetfailure;prepared850single diagnostic;verifiedfreshLuna/low identity and usage;checklist121.')
