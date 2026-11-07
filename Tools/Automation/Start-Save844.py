"""Retain843auto-save boundary and reuse the explicit no-write Map policy."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save844';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Tools/Artifacts/Save843/VerifiedA/failure.json';assert p.exists()
with (OUT/'save-refusal-dependency-A.json').open('x') as f:json.dump(dict(status='CONFIRMED_RESTORED_MAP_AUTOSAVE_POLICY_DEPENDENCY',revealedBy=['W02','L03','L06'],failure=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),
    observation='843ordinary Map navigation advances through prior presentation gates to authenticated ALLMAP19E@12E4. Normal canonical development attaches an explicit pre-IO failure-result policy;restoration omitted that attachment. Default unimplemented19Estopped without writing.',
    correction='Reuse unchanged AttachDevelopmentMapSaveRefusal681 on same restored ALLMAP script/VM. Evaluate operand and return source-proven result1 before root lookup/IO,follow authored failure branch,never claim auto-save success. Keep all shipping writers disabled. Verify counter and ordinary Town/day result.',
    limits='Explicit development divergence already used by normal canonical Map profile;does not implement native auto-save or close native writer/serialization acceptance.'),f,indent=2);f.write('\n')
with (OUT/'failed-path-search-A.json').open('x') as f:json.dump(dict(status='FAILED_GUESSED_SEARCH_PATH',raw='rg: Ported Game/Assets/Scripts/Sys4Vm.NativeFileIo.cs: file does not exist. Other supplied files returned decisive19Eguard result.',correction='Discover actual source files first;actual guard is Sys4DevelopmentMapSaveRefusal681.cs,read successfully. No retry of guessed path.'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failed-path-search-A.json'
h['record_failure'](ROOT,dict(test='843file-io search path',build='pre844',subsystem='workflow',classification='Guessed nonexistent filename in search;retained and corrected',normalized_signature='Missing Sys4Vm.NativeFileIo.cs search path',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==117;d['document_version']=118
d['requirements'].append(dict(id='W11',group='save writing',state='unfinished',target_level='integration',
    requirement='Bind the explicit development-only Map automatic-save refusal policy to the restored ALLMAP owner before ordinary transitions. Preserve authored operand evaluation/failure return/branch,refuse before path/IO and keep shipping/native saving disabled. Verify navigation can continue without reporting a save or mutating immutable roots.',
    stages=dict(implementation='844reuses unchanged normal canonical source-validated Map19Erefusal attachment;underwork.',component='843stops at ALLMAP19E@12E4without writer. Fresh corrected counter/operand/ordinary navigation and writer/source guards required.',integration='No corrected exactUnity proof yet;initial Mapadoption alone insufficient.',gameplay='Not accepted;normal Mapnavigation/manualtest pending. Native auto-save remains unimplemented/unaccepted.'),
    evidence=['Tools/Artifacts/Save844/save-refusal-dependency-A.json'],introduced_session=d['session'],revealed_by=['W02','L03','L06'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete843Map transition writer-boundary stop;reuse explicit no-IO policy,not native opcode completion or shippingwriter permission.'))
d['critical_path']['outstanding_p0']=10;d['critical_path']['first_concrete_failure']='843Map navigation reaches unchanged native auto-save site;restored graph needs normal development pre-IO refusal policy.844attaches source-validated policy and tests ordinary continuation without any save.'
d['session_status']='ACTIVE837–844:141known47scopedDONE94outstanding14blocked/10P0;89start+5new(X12–X15,W11)-0closed=94. AllconcreteMapdependencies retained;fresh action/Unity proof pending;graphincomplete/remaininggatesunchanged.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
for src,dest in [('Build-Save843.py','Build-Save844.py'),('Verify-Save843.py','Verify-Save844.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save843','Save844').replace('BUILT843','BUILT844').replace('frozen843','frozen844')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Retained843Map writer-boundary stop;NEW W11/checklist118/94outstanding;fresh844stages prepared.')
