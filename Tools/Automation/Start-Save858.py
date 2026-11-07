"""Retain857next honest stop;join the existing divided-image load family."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save858';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Tools/Artifacts/Save857/VerifiedA/failure.json'
with (OUT/'divided-load-dependency-A.json').open('x',encoding='utf-8') as f:json.dump(dict(evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),observation='857passes previous216stop and reaches SETMAPTEX.BIN@0x6C0/op249 beforefirstframe. Ordinary native surface handler already supports both1F9and249;generic canonicalFieldplanner prepares divided map objects. RestoreResources789onlyadmits1F9.',correction='Admit249with same3known scalar operands/sourcebounds/PackKey identity;require exact prepared divided=truevariant and reuse ordinary canonical surface handler. No source guessing/defaultpixels/no-op or newnativecollection.'),f,indent=2)
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreResources789.cs';q=OUT/'Before'/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
for old,new in [('Build-Save857.py','Build-Save858.py'),('Verify-Save857.py','Verify-Save858.py')]:
    s=(ROOT/'Tools/Automation'/old).read_text().replace('Save857','Save858').replace('BUILT857','BUILT858').replace('frozen857','frozen858')
    with (ROOT/'Tools/Automation'/new).open('x',encoding='utf-8') as f:f.write(s)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==129 and not any(r['id']=='X18' for r in d['requirements']);d['document_version']=130
d['requirements'].append(dict(id='X18',group='graphics',state='unfinished',target_level='integration',requirement='Execute reached divided-image loads during restored Field initialization through the existing canonical loader/surface owner,checking exact prepared divided/key/resource variant and source bounds before the ordinary249handler. Do not skip objects or supply placeholder pixels.',stages=dict(implementation='858extends existing1F9source-load admission to249with dividedvariant check;underwork.',component='857reaches SETMAPTEX@6C0/249 after216progress;fresh initialization/firstframe/action and affected regression required.',integration='Not verified on actualFieldUnityplayer.',gameplay='Native/resource/corpus/physical Field acceptance remains separate.'),evidence=['Tools/Artifacts/Save858/divided-load-dependency-A.json'],introduced_session=d['session'],revealed_by=['X04','X16','L03'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete857sourceinitstop;existing ordinary same-owner249implementation and Fieldpreparation are available.'))
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='857sourceinitialization reaches SETMAPTEX@6C0/249;858joins existing divided-image load variant with strict owner/source/key admission.'
d['session_status']='ACTIVE858:146known53scopedDONE93outstanding14blocked;90start+3newX16/X17/X18-0closed=93. Fieldinitialization advances to dividedload;existing handler reuseunderwork. No Fieldplayeroffered;graph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
print('Prepared858dividedimage load join;newX18/checklist130/93outstanding.853userprofiles unchanged.')
