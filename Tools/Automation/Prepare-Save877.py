"""Join the reached saved secondary-image row through the existing canonical loader."""
from pathlib import Path
import copy,hashlib,json,runpy,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save877';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
native='Doc/Game Systems/ToolingIsolation/Attempts/431502b3d6a147f58541ef5ed6cee07c/exports/function-0047e4f0.txt'
assert sha(ROOT/native)=='0d7283f3d0b1299d2de3b6aa26794ce75ec7a9f1801a3100acd6591de675e294'
create('native-reuse-A.json',dict(metadata='876:27currentstorycases/3guardedpreparations/90checks;selected66rawmode1/day0/secondaryslot4resource68parameter0. Eight actual selected-row families retained;no content/type inference from count/name.',
    contract='40FAA0secondaryloop410C43..410D76calls47E4F0(ID,file,slot,rawParameter,0).47E4F0forwards47B700,thenwritesresource718/rawparameter71C/created728=0. Ordinary1F9handler420390calls same47E4F0withmode0;its separate movie cleanup is not part of reloadwrapper. Reuse canonical ResolveImage/LoadForCommand/ReleaseResolvedImage;pass rawpackedParameter unchanged,not PackKey.',
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in (native,'Doc/NativeLoadResources763.md','Doc/CombatForecastPortrait.md','Ported Game/Assets/Scripts/Sys4NativeSurfaceGeometry.cs')],
    mcp=dict(identityVerified=True,catalog='1d3687d9da1ac897a0528d419c7bbee10865d6bf084ffaf386e226f2dbff49cc',image='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4',functions=20,limits='47E4F0isoutsidecuratedcatalog;accepted763fullnumericexportreuseddirectly. No newcollection. Unlisted/indirect dependencies/fullnativevirtual effects remain unknown.'),
    scope='Selected DrawMode1secondary image descriptor bridge using existing verified ordinary renderer abstractions;primaryreceiver/fullnativefile/error/async/clock/device/resource fidelity remains open. No scene body/pixel/voice viewed.'
))
create('lookup-failures-A.json',dict(failures=['Guessed Doc/NativeImageOwnership.md missing;discovered actual references in CombatForecastPortrait.md and NativeSaveThumbnail735.md.','Guessed ENG_Patched/patch/SYSTEM4.TXT missing;rg discovered ALF_ORIGINAL/DATA1/SYSTEM4.TXT.'],correction='Use discovered paths only. No original data mutation,asset/scene content viewing or native execution.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'lookup-failures-A.json'
h['record_failure'](ROOT,dict(test='876–877native/image/reference discovery',build='metadata-only',subsystem='workflow',classification='Retained missing guessed paths',normalized_signature='NativeImageOwnershipandpatchedSYSTEM4paths absent',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
meta=ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalSavedImageReload877.cs.meta'
with meta.open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
for kind in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{kind}-Save876.py').read_text().replace('Save876','Save877').replace('BUILT876','BUILT877').replace('frozen876','frozen877')
    if kind=='Verify':
        s=s.replace("[('storyAudit','--restore-story876-audit')]","[('reloadPlan','--saved-image-reload877'),('resourceOnly','--saved-image-physical877')]")
        s=s.replace('PASS_STORY_METADATA_AUDIT_ONLY','PASS_SAVED_SECONDARY_RESOURCE_CONSTRUCTION_ONLY')
        s=s.replace('First frozen877metadata-only execution;no graphics/Sound/process owner or instruction execution. Sandbox device restriction is inapplicable. No rebuild/native/gameplay claim.','First frozen877saved-image plan and physical construction only. Owned hidden D3D/Sound/Timing in normal context;no scene source execution/frame/capture/voice or protected output. No rebuild/adoption/gameplay acceptance.')
    with (ROOT/f'Tools/Automation/{kind}-Save877.py').open('x',encoding='utf-8') as f:f.write(s)
create('test-intent-A.json',dict(reason='All minimalstorycandidateshave nonzero secondarysavedimage rows;canonicalfactoryzero-resourceguard preventsconstruction. Add one-shot metadata→owned canonical load transaction before callback. Existing modes/firstframe/public Step/adoption/writing guards unchanged;no storyexecution or frame capability granted.',
    stages='Pure actual66row/syntheticorder/rawkey/signedselection/lease/missingprimary/repeat/fault refusals,then same private canonical physical resource4/id68/key0/geometry/definedcontent before callback or frame. No asset/frame bytes/hashes/text/voice output.',
    downstream='After successful resource join,complete separate mode1/source/context/readiness and proven guarded story progression before any normal frame/adoption. Source/pixel/voicequarantine remains;never weakenresourceknownness/frameguards.',
    limits='Existing875verifiedfourprofiles remain current user build. Regressions/actualUnity/physical/native/fullgraph/corpus/persistence/writer/2s/C3 gates stay open. No nativecollection.'
))
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==144;d['document_version']+=1
template=d['requirements'][-1]
for ident,group,text,parents in [
    ('X30','graphics','Reconstruct selected originalVisualNovelMode save secondary image rows into the same candidate canonical descriptor/physical-source/loader owners before callback or ordinary execution,using native selection/order/rawpackedparameter/lifetime. Reject unproved primary receivers and incomplete/faulted resources before publication.',['X04','X10','E01']),
    ('X31','load execution','Admit the selected genuine originalVisualNovelMode/story source/context and rawmode1 only after resources,guarded presentation/voice/text,ordinary input readiness and independently verified first outcome are coherent;verify ordinary progression and all retirement before active replacement.',['X30','L03','L05','I02'])]:
    row=copy.deepcopy(template)
    for k in ('completed_session','reopened','reverified'):row.pop(k,None)
    row.update(id=ident,group=group,state='unfinished',target_level='integration',requirement=text,introduced_session=d['session'],revealed_by=parents,blocking_dependencies=[],selected_route_priority='P0',priority_scope='Actual876metadata:everycurrentstoryrequiresselectedsecondaryresources,andrawmode1/source/readiness isnotadmitted;source-establishedselectedsuccessful-path blockers.')
    row['stages']=dict(implementation='877one-shot orderedsecondaryimage transaction/canonicalfactory bridge underverification.' if ident=='X30' else 'Mode/source/frame/quarantine readiness remains refused. No widening yet.',component='876opaque27case/3preparation/90check audit;no runtime/source execution.877resource-only tests pending.',integration='Actualstory/Unityintegrationnotverified.',gameplay='OriginalVisualNovelMode entry is futuremustgate only after verifiedplayer;not yet user-testable.')
    row['evidence']=['Tools/Artifacts/Save876/VerifiedA/storyAudit/restore-story876-audit.json','Tools/Artifacts/Save877/native-reuse-A.json','Tools/Artifacts/Save877/test-intent-A.json'];d['requirements'].append(row)
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='Selected66rawmode1/day0requiressecondaryslot4/resource68/key0;currentfactoryneededorderedresourcebridge.877verifiesresource-onlyconstruction;story/source/readiness/guardedframe/adoption remains separatelyrefused.'
d['session_status']='ACTIVE877:159known67scopedDONE92outstanding14blocked/7P0;session90start+2new-0closed=92. Opaque27storyaudit complete,secondaryresourcejoin underverification;no scene execution/frame/adoption. Fullgraph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared877resource-only join;X30/X31retained;159known92outstanding7P0. Storyframes/adoptionremainrefused.')
