"""Retain856source stop;reuse the existing canonical surface-identity query."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save857';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Tools/Artifacts/Save856/VerifiedA/failure.json'
create('surface-query-dependency-A.json',dict(evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),
    observation='856Field preparation reached sourceinitialization stop0x216@0x148 before ordinaryframes. Existing canonicalMapImages READICON contract reads current surface resource identity before loading master column6;ordinary Vm.NativeSurfaces already implements216 against the same registry. Sourceinitialization wrapper lacks this query admission.',
    correction='Admit only the existing216handler through the witnessed private resource owner. Check known writable destination without reading it,known bounded source ID and known resource identity;preserve native operand/progress/write order and refuse unknowns. Add active source name to future init failures. No newopcode semantics/default value/no-op/native collection.',
    evidenceScope='READICONnumeric listing has216@148 and ordinary MapImages validates current15instruction/load dataflow. Exact active-source identity is not yet exported by856;857adds source name rather than guessing an offset alone. MCPidentity verified catalog1d3687...,image977923...,20functions;not completegraph.'))
for name in ['Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreResources789.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreMarkers806.cs','Ported Game/Assets/Scripts/Sys4CanonicalRestoreClient832.cs']:
    p=ROOT/name;q=OUT/'Before'/name;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
for old,new in [('Build-Save856.py','Build-Save857.py'),('Verify-Save856.py','Verify-Save857.py')]:
    s=(ROOT/'Tools/Automation'/old).read_text().replace('Save856','Save857').replace('BUILT856','BUILT857').replace('frozen856','frozen857')
    with (ROOT/'Tools/Automation'/new).open('x',encoding='utf-8') as f:f.write(s)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==128 and not any(r['id']=='X17' for r in d['requirements']);d['document_version']=129
d['requirements'].append(dict(id='X17',group='graphics',state='unfinished',target_level='integration',requirement='Allow reached native surface-resource identity query during restored Field source initialization through the existing canonical surface registry. Preserve destination knownness,source bounds/resource identity/native progress and write semantics;never substitute an unknown identity or skip a reload.',
    stages=dict(implementation='857joins existing216handler with known-destination/source preconditions;underwork.',component='856stops216@148 beforefirstframe;ordinarycanonical handler and READICONdataflow exist. FreshField initialization/frame/action and affected regressions pending.',integration='No corrected actualFieldUnityproof yet.',gameplay='Not accepted;native graphics/corpus/physical Field entry/persistence remain separate.'),evidence=['Tools/Artifacts/Save857/surface-query-dependency-A.json'],introduced_session=d['session'],revealed_by=['X04','V07','L03','X16'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete856Field sourceinitialization stop;reuse existing same-owner handler,not an adjacent native investigation.'))
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='856sourceinitialization refuses216@148 beforefirstFieldframe;857joins same canonical surface-identity query with strict knownness and source diagnostics.'
d['session_status']='ACTIVE857:145known53scopedDONE92outstanding14blocked;90start+2newX16/X17-0closed=92. FirstFieldinitialization reachesmissing216admission;existingservice reuseunderwork. No Field userplayer offered;graph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
create('lookup-failures-A.json',dict(issues=['Guessed Sys4Vm.NativeRestoreSequence806.cs missing;actualfunction located in NativeRestoreMarkers806.cs.','PowerShellrg literalpath wildcards Doc/NativeSave* and Doc/CombatNative* invalid;corrected to rg fileglobs.'],correction='Use discovered exact files and -g patterns;no dependent test followed these lookup errors.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'lookup-failures-A.json'
h['record_failure'](ROOT,dict(test='856source-init failure lookup',build='source-only',subsystem='workflow',classification='Retained filename/wildcard lookup mistakes;correctedbeforehandleredit',normalized_signature='856sourceinit lookup filename and Windowswildcard syntax',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared857canonical216query join;newX17/checklist129/92outstanding;no frame or native acceptance claim.')
