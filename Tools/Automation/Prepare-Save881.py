"""Implement the observed mode1callback reset;retain broader owner uncertainty."""
from pathlib import Path
import copy,hashlib,json,runpy,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save881';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,value):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
stopped=json.loads((ROOT/'Tools/Artifacts/Save880/VerifiedA/sourceInitialization/story879-callback-stop.json').read_text())
assert stopped['Opcode']==0x137 and stopped['ByteOffset']==0x35C and stopped['FrameCount']==0
paths=['Doc/Game Systems/OpcodeInventory.json','Doc/Game Systems/Opcodes/ExhaustivePass/Audit1/fresh-export/opcode-137.txt','Doc/Game Systems/Opcodes/IndexedOwner137Constructor-Codex-2026-10-15.md','Doc/Game Systems/Opcodes/IndexedOwnerConstructorFirstInsertion-Codex-2026-10-15.md','Doc/Game Systems/Opcodes/IndexedOwnerOrdinaryLifoJoin-Codex-2026-10-15.md','Doc/Game Systems/ToolingIsolation/Attempts/b705a78972f44cd7979584adb8065f5e/result.json','Doc/AgentCoordination/responses/codex-response-63a0be47621746e79ce89cda00c21cda.json','Doc/Darkshade/docs/Game_Files/kamidori-script-opcode-analysis.md','OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Vm/VirtualMachine.MemoryCollections.cs']
assert (ROOT/paths[7]).stat().st_size<1048576
create('native-reuse-A.json',dict(evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in paths],contract='Registered137handler41F980(not oldReadablelabel41F1C0):progress3 before one4198D0 read,unsigned index<=10,retire old indexed VM+593E4 owner,create407840,publish new owner. Constructor header bound4=increment8=256,top10=-1,1024-byte buffer contents undefined. Managed successful reset preserves knownness and canonical owner identity/retirement. No sibling/growth/native allocator/exception/fullopcode claim.',
    lookup='780accepted69jobs+421historicallistings returned no137/constructor match;existing explicitly pinned opcode/source-reviewed fullhandler+constructor exports reused from opcode research instead. No new native collection.',
    external='Darkshade label and OpenMaid Stack<int>(0x100) remain hypotheses;ordinary native header/constructor-first-insertion evidence supplies semantics. Their managed zero/default/growth behavior is not used as native proof.',
    limitations='Full137native handler/allocator/destructor ABI,uninitialized buffer,other indices untouched,save serialization and whole dependency graph remain separate unknowns. No protected content emitted.'))
intent=dict(reason='880actual callback mode1 stops137@35Carg0. Add one canonical reset owner/normal dispatch and preflighted initialization use,knownness/unsigned bound/retirement and read-only outcome witness. First pure VM tests then same genuine66callback/source initializer;still no ordinary frames/adoption.',changes=['Sys4Vm.NativeIndexedOwner881.cs','Sys4Vm.cs','Sys4Vm.NativeRestoreState786.cs','Sys4Vm.WorkshopOutcome675.cs','Sys4CanonicalSession.cs'],scope='Selected ordinary successful reset only;no shipping writer,scene source/frame capability,Titleadmission or userbuild. Broad native/C3/persistence/2s acceptance remains open.')
create('test-intent-A.json',intent)
meta=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeIndexedOwner881.cs.meta'
with meta.open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
for kind in ('Build','Verify'):
    source=(ROOT/f'Tools/Automation/{kind}-Save880.py').read_text().replace('Save880','Save881').replace('BUILT880','BUILT881')
    if kind=='Verify':source=source.replace("[('sourceInitialization','--restore-story-initialization879')]","[('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879')]")
    with (ROOT/f'Tools/Automation/{kind}-Save881.py').open('x',encoding='utf-8') as f:f.write(source)
create('lookup-failures-A.json',dict(failures=['Guessed IntegerQueueNativeTests.cs missing;discover exact probe filenames first.','Third invalid literal rg glob Native*Tests.cs;source search did not run. Must use directory plus -g;do not repeat.','Guessed Sys4Script.cs missing;actual type need not be opened for existing test constructor pattern.'],limits='These read-only search errors exposed no protected content and mutated no originals. They are retained workflow deviations,not runtime passes.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'lookup-failures-A.json'
h['record_failure'](ROOT,dict(test='880–881source/test path discovery',build='metadata-only',subsystem='workflow',classification='Retained avoidable lookup failures',normalized_signature='Missing guessed test/typepaths and invalid literal glob',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==145;d['document_version']+=1
ids={r['id'] for r in d['requirements']}
for ident,group,requirement,parents,priority in [
    ('X32','VM execution restoration','Execute mode1CALLBACK_LOAD137@35C through a canonical indexed owner reset with native progress/read/unsigned range/replacement/header/unknown-buffer/retirement semantics;verify the reached callback branch before ordinary source continuation.',['X31','V06'],'P0'),
    ('X33','save writing','At any eventual permitted persistence boundary,version or evidence-backed rebuild the newly reached indexed owner bank including knownness,contents,header/top and lifetime. Current reset-only owner is not a full persistent stack;writers must not silently omit it.',['X32'],'P2')]:
    assert all(p in ids for p in parents)
    row=copy.deepcopy(d['requirements'][-1]);row.update(id=ident,group=group,state='unfinished',target_level='integration',requirement=requirement,introduced_session=d['session'],revealed_by=parents,blocking_dependencies=[],selected_route_priority=priority,priority_scope='Actual880callback137stop forX32;conditional laterwriter dependency revealed by the newly introduced canonical owner forX33.')
    row['stages']=dict(implementation='881reset-only canonical owner/normal and restore dispatcher/retirement/outcome witness underverification.' if ident=='X32' else 'Unversioned;no writer grant.',component='881pure owner tests pending.',integration='Not verified.',gameplay='Not verified;no originalVisualNovelplayer yet.')
    row['evidence']=['Tools/Artifacts/Save880/VerifiedA/sourceInitialization/story879-callback-stop.json','Tools/Artifacts/Save881/native-reuse-A.json','Tools/Artifacts/Save881/test-intent-A.json'];d['requirements'].append(row);ids.add(ident)
for row in d['requirements']:
    if row['id']=='X30':row['stages']['component']='878exact binary:11plan/order/rawkey/lease/refusal+6actual66physicaldescriptor/geometry/knownness checks PASS;no callback/frame/gameplay.';row['evidence'].append('Tools/Artifacts/Save878/VerifiedA/execution.json')
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='880genuine66mode1callback reaches137@35Carg0/progress7/no ordinaryframes;missing reset handler.881reset implementation underverification;storysource/readiness/guardedfirstframe/adoption still refused.'
d['session_status']='ACTIVE881:161known67scopedDONE94outstanding14blocked/8P0;session90start+4new-0closed=94.878resource-only construction passes;actual880callback137stop retained;881canonical reset underverification. Fullgraph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared881;161known94outstanding8P0;all earlier requirements retained.')
