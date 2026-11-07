"""Retain838font progress/allocator failure and its explicit restoration dependency."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save839';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Tools/Artifacts/Save838/VerifiedA/failure.json';assert p.exists()
with (OUT/'surface-dependency-A.json').open('x') as f:json.dump(dict(status='CONFIRMED_RESTORED_FRESH_SURFACE_OWNER_DEPENDENCY',revealedBy=['X04','L03','X12'],
    failure=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),
    observation='838headless Map navigation passes the previous font rebuild and reaches ordinary kind0 creation, slot67/200x350. Same canonical creator lacks the explicit on-demand key policy that normal canonical Title/gameplay already installs.',
    correction='Reuse Creator.EnableOnDemandKind0 with the restored session Keys owner. Preserve native fresh occurrence/unknown-content/reset/recycle policy;no guessed slot/dimensions,old texture bytes or kind1/2 fallback.',
    coverageGap='838Mapfirst/action measurements were held in local objects when the later exception unwound;they were not exported. They remain unknown,not reconstructed from837or839. Add pre-action first-probe export and finally-export of every completed action sample before next execution. Town838component measurements remain retained.'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'surface-dependency-A.json'
h['record_failure'](ROOT,dict(test='838failed Map probe/action measurement export',build='frozen838',subsystem='performance',classification='Missing failed-case sample export retained;no performance acceptance',normalized_signature='838Map probe/action samples not exported on later exception',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
for rel in ('Ported Game/Assets/Scripts/Sys4CanonicalSession.NativeRestore788.cs','Tools/Probes/CombatBoundaryProbe/RestoreMap837Tests.cs'):
    p=ROOT/rel;dest=OUT/'BeforeA'/rel;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes())
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==114;d['document_version']=115
d['requirements'].append(dict(id='X13',group='graphics',state='unfinished',target_level='integration',
    requirement='Bind the restored canonical creator to its own fresh runtime kind0 surface/key allocator for ordinary post-load selector/menu resources. Preserve fresh occurrence/content-knownness/reset/recycle/lifetime and keep unsupported target kinds fail-closed. A first loaded frame does not prove allocation readiness for the next authored action.',
    stages=dict(implementation='838restoration omitted normal canonical on-demand kind0 key policy;839reuse underwork.',component='838Map action passed previousfontgate thenfailed fresh slot67/200x350/kind0 creation. Fresh corrected action and allocator-ownership/refusal tests required;838lost failurecase samples explicit.',integration='No corrected actualUnity proof yet;do not reuse837firstframe as action acceptance.',gameplay='Not accepted;selected ordinary Map navigation and manual entry remain required.'),
    evidence=['Tools/Artifacts/Save839/surface-dependency-A.json'],introduced_session=d['session'],revealed_by=['X04','L03','X12'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete838ordinary Map action allocation failure;reuse existing proved canonical allocator policy,no newnativecollection. X04fullsavedresource/native/persistence scope remains separate.'))
d['critical_path']['outstanding_p0']=7;d['critical_path']['first_concrete_failure']='838Map action advances beyond font rebuild but requires omitted ordinary fresh kind0 surface allocation key policy;X13P0.839reuse existing same-owner allocator,retained failures/sample gap,fresh verification next.'
d['session_status']='ACTIVE837–839:137→138known;47scopedDONE91outstanding14blocked/7P0;89start+2new(X12,X13)-0closed=91. Maploadverified837,action838fontprogress butfreshsurfacegate. NoMapgameplay acceptance;graphincomplete/allgatesretained.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
print('Retained838failure/sample gap; NEW X13/checklist115/91outstanding. Reuse canonical allocator in839.')
