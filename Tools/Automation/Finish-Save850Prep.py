"""Complete interrupted850metadata preparation without rerunning exclusive stages."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save850'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'workflow-discovery-failures-A.json';issues=json.loads(p.read_text())['issues']
h['record_failure'](ROOT,dict(test='Save849–850 source discovery',build='workspace-metadata-only',subsystem='workflow',classification='Retained path/output discovery failures;corrected before dependent execution',normalized_signature='Save849–850 bounded path-discovery corrections',raw_signature='\n'.join(issues),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
p=OUT/'failed-preparation-A.json'
with p.open('x',encoding='utf-8') as f:
    json.dump(dict(error='ValueError: Conflicting identity for existing occurrence: Tools/Artifacts/Save850/workflow-discovery-failures-A.json',cause='Start850attempted four distinct failure identities for the same evidence path;registry enforces one occurrence identity per path. In-memory changes were not saved. No build/test ran after failedprep.',correction='Record the four related discovery failures as one aggregate occurrence,retain this prep failure separately,and complete remaining metadata without rerunning exclusive Start850.'),f,indent=2)
h['record_failure'](ROOT,dict(test='Save850 metadata preparation',build='workspace-metadata-only',subsystem='workflow',classification='Failure-registry occurrence-identity collision;preserved and corrected',normalized_signature='Distinct failures reused one occurrence evidence path',raw_signature=json.dumps(json.loads(p.read_text())),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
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
print('Completed850metadata prep;original failed attempt retained, no build/test repeated.')
