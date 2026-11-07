"""Resolve reached furniture image family from saved placements/authored writers, not an ID whitelist."""
from pathlib import Path
import copy,hashlib,json,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save872';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
failure=read(ROOT/'Tools/Artifacts/Save871/VerifiedA/failure.json');assert 'resource=16378' in failure['raw']
create('furniture-dataflow-A.json',dict(revealedBy='X26:871firstordinaryframe fails at cached image resolve,resource16378;zero complete frames/no replacement.',
    source='DRAWSTUDIO254boundsG13EC55<4/28CcallsDRAWBUILD17486;DRAWBUILD85Creads savedG369B[area][25]/8E4readsG2DBCB8[item]/91Ckey=-1/938loadsnormalvariant. ITINIT E210writesG2DBE3D=16378. Derive wanted item addresses from actual saved cells,then unique literal source writers. Never infer a table extent or use the failure resource as a production whitelist.',
    external='Darkshade kamidori-alchemy-workshop-analysis.md131–150 independently documentsG369Barea*25+slot/4areas/contributions;not native image proof. OME search finds no matching numeric furniture-owner binding;no acceptance inferred.',
    scope='Prepare only originalWorkshopprofile actual saved furniture sources before execution. Missing/negative/ambiguous mapping remains fail-closed before image resolve. No state writes/script patch/defaultsprite/native collection.'
))
for rel in ('Ported Game/Assets/Scripts/Sys4CanonicalWorkshopSavedImages872.cs','Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRestoreWorkshop871.cs'):
    p=ROOT/(rel+'.meta')
    if not p.exists():
        with p.open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
for kind in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{kind}-Save871.py').read_text().replace('Save871','Save872').replace('BUILT871','BUILT872').replace('frozen871','frozen872')
    if kind=='Verify':s=s.replace("[('workshop','--restore-workshop871')]","[('images','--saved-workshop-images872'),('workshop','--restore-workshop871')]")
    with (ROOT/f'Tools/Automation/{kind}-Save872.py').open('x',encoding='utf-8') as f:f.write(s)
create('test-intent-A.json',dict(reason='Failed871actualsource runtime reaches furniture image16378 before a firstframe. New saved-grid→literalwriter image preparation and pure missing-writer refusal precede one changed872privateWorkshopfirstframe/action execution. Runtime implementation uses dataflow,not the observed ID as a specialcase.',
    reuse='870rawmode/day/caller/source proof and871actual successful saved-source completion retained. Native existing1F9/record/ADV/input/frame behavior unchanged. Source planning/sourceSHA/refusal tests plus actualprivatecontinuation needed;full affected regressions/Unity deferred until frontier ready.',
    limits='No TitleUI/adoption/user/native/fullgraph/corpus/writer/2s/C3 acceptance yet. Failure871and all measurements retained;no unchanged retry. No newnativecollection.'))
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==140;d['document_version']+=1
row=copy.deepcopy(d['requirements'][-1]);row.update(id='X28',group='graphics',requirement='Prepare originalWorkshop32placed-furniture image variants from the actual savedG369Bplacement grid and source-proven DRAWBUILD/ITINIT table binding before ordinary first frame. Reject absent/ambiguous writers;never substitute textures or infer table extents.',revealed_by=['X26','X04'],priority_scope='Concrete871firstordinaryframe fails at unprepared furniture resource16378;source-established saved-placement/table dependency.',introduced_session=d['session'])
row['stages']=dict(implementation='872dataflow planner and originalWorkshopcold preparation added;no VM/state mutation.',component='Source proof/pure mapping/refusal verification pending.',integration='871fails before any firstframe;changed872privatecontinuation pending;Unitypending.',gameplay='OriginalWorkshopphysicalload acceptance pending.')
row['evidence']=['Tools/Artifacts/Save871/VerifiedA/failure.json','Tools/Artifacts/Save872/furniture-dataflow-A.json'];d['requirements'].append(row)
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='871saved-source completion succeeds,firstordinaryframe requests furniture16378withoutpreparedimage. X28source-proven savedplacement/table planning implemented872,verification pending;Titlepage3/row2guard X27stillopen.'
d['session_status']='ACTIVE872:156known63scopedDONE93outstanding14blocked/8P0;session90start+3new-0closed=93. Furniture firstframe gap concretely identified and dataflow correction under verification. Native/fullgraph/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared872furniture-family proof and changed Workshop attempt;X28retained;156known93outstanding/8P0.')
