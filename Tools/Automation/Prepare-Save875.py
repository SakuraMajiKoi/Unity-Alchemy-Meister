"""Complete the fixture's actual mounted initializer closure; do not change production planning."""
from pathlib import Path
import copy,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save875';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
assert 'item=759' in read(ROOT/'Tools/Artifacts/Save874/VerifiedA/failure.json')['raw']
pins=[]
for n in (1,2,3):
    live=ROOT/f'Ported Game/Original Game/${n}$ITINIT.bin';reference=ROOT/f'Doc/Readable_BIN_Files/ENG_Patched/${n}$ITINIT.bin'
    assert live.read_bytes()==reference.read_bytes()
    pins.append(dict(runtime=live.relative_to(ROOT).as_posix(),reference=reference.relative_to(ROOT).as_posix(),sha256=sha(live)))
create('append-fixture-correction-A.json',dict(cause='874purefixture prepared onlythreebase sources,omitting mounted append iteminitializers already followed by production Sys4CanonicalScriptClosure.Prepare. Actual saveditem759bindsG2DBFAF→Append3image0x03000374at$3$ITINIT6518. This is an actual applicable source/namespace dependency,not proof production lacked the source.',
    correction='Purefixture now prepares each actually mounted iteminitializer through the same pre-VFS guarded preparation,validates exacteffective/Readablebytes and checks packed resourceidentity. Production saved-grid planner unchanged. Missingbasewriter refusal retained;no expectedvalues substituted.',sources=pins))
create('lookup-failures-A.json',dict(failures=['IReadOnlyVfs.cs guessed;rg discovered ReadOnlyVfs.cs.','LegacyGameVfs.cs guessed despite class located in ReadOnlyVfs.cs;read failed.'],correction='Both retained;use discovered ReadOnlyVfs.cs only. No original/process/content mutation.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'lookup-failures-A.json'
h['record_failure'](ROOT,dict(test='870–875VFSdefinition discovery',build='metadata-only',subsystem='workflow',classification='Retained guessed path failures',normalized_signature='VFSclass/interfacepaths guessed instead of discovered ReadOnlyVfs.cs',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
for kind in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{kind}-Save874.py').read_text().replace('Save874','Save875').replace('BUILT874','BUILT875').replace('frozen874','frozen875')
    with (ROOT/f'Tools/Automation/{kind}-Save875.py').open('x',encoding='utf-8') as f:f.write(s)
create('test-intent-A.json',dict(reason='875corrects purefixture closure to include actual mounted append initializer already present in ordinary cold production. FrozenWorkshop/page32implementation unchanged from873;test fixture changed from874missingwriter failure. Nine-stage batch once;actualUnity after success.',
    parent=dict(path='Tools/Artifacts/Save873/test-intent-A.json',sha256=sha(ROOT/'Tools/Artifacts/Save873/test-intent-A.json')),
    limits='No native/fullgraph/corpus/writing/2s/C3 promotion. Existing869persistentplayers remain verified;no originalWorkshopplayer offered yet. All failedfixtures/runtimeattempts retained.'))
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==141;d['document_version']+=1
row=copy.deepcopy(d['requirements'][-1]);row.update(id='X29',requirement='Preserve actual mounted append initializer/source namespace when reconstructing originalWorkshop32placed furniture,including saveditem759→Append3image0x03000374. Pure fixture must cover the same admitted source closure as production;verify exact VFS/Readable identity and rendered result.',revealed_by=['X28','X26'],selected_route_priority='P1',priority_scope='Actual saved placement/source establishes applicable append binding;production already follows mounted initializer closure,so incomplete purefixture is not automatically a new P0runtime blocker.')
row['stages']=dict(implementation='Existingcanonicalclosure follows mountedAUTORUNchildren;875pure fixture now includes actual mounted iteminitializers. Production planner unchanged.',component='874fixture omitted759writer;875corrected source/packedID/missing-writer tests pending.',integration='OriginalWorkshopactualUnity still pending.',gameplay='OriginalWorkshopphysicalentry pending.')
row['evidence']=['Tools/Artifacts/Save874/VerifiedA/failure.json','Tools/Artifacts/Save875/append-fixture-correction-A.json'];d['requirements'].append(row)
d['critical_path']['first_concrete_failure']='Pure image fixture missed actualAppend3item759writer. Production sourceclosure already includes mounted initializers;875corrects fixture and checks namespace identity. Ordinary Workshopframe/Titlereplacement not yet verified.'
d['session_status']='ACTIVE875:157known63scopedDONE94outstanding14blocked/8P0;session90start+4new-0closed=94. Pure source variant/appendfixture failures retained;changed completefixture and ordinaryWorkshopbatch under verification. Graph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared875complete mounted itemfixture;X29P1retained;157known94outstanding/8P0.')
