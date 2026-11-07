"""Retain841transition-target gate; reuse ordinary literal creation planner."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save842';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Tools/Artifacts/Save841/VerifiedA/failure.json';assert p.exists()
with (OUT/'target-dependency-A.json').open('x') as f:json.dump(dict(status='CONFIRMED_RESTORED_LITERAL_TARGET_PREPARATION_DEPENDENCY',revealedBy=['X04','X07','L03','X13'],failure=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),
    observation='841passes the source-based preview oracle and advances to authored transition creation slot1/1024x576/kind2. Cold restoration omitted the existing ordinary Sys4CanonicalMapImages literal1F8 creation/target/queue destination preparation.',
    correction='Extract existing unchanged literal-creation loop into shared helper,call from ordinary and restored preparation. Prepare exact source recipes/fresh pools and native shader queue target variants;keep other target shapes/kinds refused. No on-demand kind1/2 fallback. Validate native created occurrences during action rather than requiring on-demand allocation for an already cold-prepared literal.'),f,indent=2);f.write('\n')
for rel in ('Ported Game/Assets/Scripts/Sys4CanonicalMapImages.cs','Ported Game/Assets/Scripts/Sys4CanonicalSession.NativeRestoreText820.cs','Ported Game/Assets/Scripts/Sys4CanonicalRestoreViewDriver834.cs','Tools/Probes/CombatBoundaryProbe/RestoreMap837Tests.cs'):
    p=ROOT/rel;dest=OUT/'BeforeA'/rel;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes())
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==116;d['document_version']=117
d['requirements'].append(dict(id='X15',group='graphics',state='unfinished',target_level='integration',
    requirement='Prepare authenticated literal post-load render-target/surface occurrences and matching native shader queue/sprite destinations on the restored owner, reusing the ordinary canonical planner. Preserve fresh texture/content-knownness and recycle/retirement;unsupported dynamic target kinds/shapes stay refused. Initial Map pixels do not prove Map→Town transition target readiness.',
    stages=dict(implementation='842extracts ordinary literal1F8 planner unchanged and joins restored cold preparation;underwork.',component='841reaches missing slot1/1024x576/kind2 after font/allocator/preview progress;fresh complete action/native occurrence and affected ordinary-planner regressions required.',integration='No corrected exactUnity proof yet;837firstMapframe is insufficient.',gameplay='Not accepted;fresh ordinaryMapaction/manual entry required.'),
    evidence=['Tools/Artifacts/Save842/target-dependency-A.json'],introduced_session=d['session'],revealed_by=['X04','X07','L03','X13'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete841transition target failure;existing source-derived planner reuse,no newnativecollection or default target-kind fallback.'))
d['critical_path']['outstanding_p0']=9;d['critical_path']['first_concrete_failure']='841Map action advances past font/freshsurface/preview to missing literal transition target.842shares existing canonical literal creation/queue destination planner,then fresh complete-action verification.'
d['session_status']='ACTIVE837–842:140known47scopedDONE93outstanding14blocked/9P0;89start+4new(X12–X15)-0closed=93. Concrete downstream owners retained;no Map action acceptance yet;graphincomplete/allothergatesretained.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
for src,dest in [('Build-Save841.py','Build-Save842.py'),('Verify-Save841.py','Verify-Save842.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save841','Save842').replace('BUILT841','BUILT842').replace('frozen841','frozen842')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Retained841target failure;NEW X15/checklist117/93outstanding;prepared fresh842stages.')
