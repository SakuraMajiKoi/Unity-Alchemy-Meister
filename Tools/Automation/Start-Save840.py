"""Retain839selector image dependency and prepare the exact source-derived fix."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save840';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Tools/Artifacts/Save839/VerifiedA/failure.json';assert p.exists()
with (OUT/'selector-image-dependency-A.json').open('x') as f:json.dump(dict(status='CONFIRMED_SELECTOR_PREVIEW_PREPARATION_DEPENDENCY',revealedBy=['X04','L03','X13'],failure=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),
    observation='839clears font and fresh-kind0 gates; SELSTAGE Town-preview image is unprepared(resource81 observed). Effective selector4D8C assigns L363D=G13EACD for regiontype2,then4DBC authors key-1 and4DD8loads L363D into slot66. Existing Town image planner includes G13EACC but not G13EACD.',
    source=dict(path='Doc/Readable_BIN_Files/ENG_Patched/patch/SELSTAGE.BIN',sha256=sha(ROOT/'Doc/Readable_BIN_Files/ENG_Patched/patch/SELSTAGE.BIN'),sites=['4D8C','4DBC','4DD8']),
    correction='Extend existing Map image planner with structurally validated SELSTAGE scalar-preview source and all corresponding authored literal global writes. No hard-coded resource81, runtime image fallback, active decode or source admission expansion. Preserve loader/VFS/guard/knownness.'),f,indent=2);f.write('\n')
for rel in ('Ported Game/Assets/Scripts/Sys4CanonicalMapPreparation681.cs','Tools/Probes/CombatBoundaryProbe/RestoreMap837Tests.cs'):
    p=ROOT/rel;dest=OUT/'BeforeA'/rel;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes())
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==115;d['document_version']=116
d['requirements'].append(dict(id='X14',group='graphics',state='unfinished',target_level='integration',
    requirement='Prepare source-proven downstream Map Mode selector preview images before ordinary input, including SELSTAGE Town-type G13EACD→L363D→slot66. Derive resource IDs/key/mode from authenticated authored sources and state, keep VFS/quarantine immutable-input guards, and verify actual selector navigation rather than only initial ALLMAP pixels.',
    stages=dict(implementation='840extends existing Map image planner with authenticated selector scalar-preview dataflow;underwork.',component='839ordinary navigation reaches missing image81 after font/surface gates;fresh planner/image availability and complete action proof required.',integration='No corrected Unity selector/navigation proof yet;837first Mapframe alone insufficient.',gameplay='Not accepted;selected full action/manual test still pending.'),
    evidence=['Tools/Artifacts/Save840/selector-image-dependency-A.json'],introduced_session=d['session'],revealed_by=['X04','L03','X13'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete839Map selector failure;source-derived cold image planning before action,not newnativecollection or all-resource closure.'))
d['critical_path']['outstanding_p0']=8;d['critical_path']['first_concrete_failure']='839Map action passes font/fresh-allocation gates;SELSTAGE Town preview sourceG13EACD image missing from cold plan. X14P0;840source-validated existing Map planner expansion next.'
d['session_status']='ACTIVE837–840:139known47scopedDONE92outstanding14blocked/8P0;89start+3new(X12/X13/X14)-0closed=92. ConcreteMapnavigation font/allocator/image dependencies retained;fresh corrected action/Unity proof pending. Graphincomplete/allothergatesretained.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
for src,dest in [('Build-Save839.py','Build-Save840.py'),('Verify-Save839.py','Verify-Save840.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save839','Save840').replace('BUILT839','BUILT840').replace('frozen839','frozen840')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Retained839first concrete image failure;NEW X14/checklist116/92outstanding;prepared fresh840stages.')
