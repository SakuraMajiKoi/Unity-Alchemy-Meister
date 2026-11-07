"""Record concrete audio dependency and prepare one corrected frozen integration batch."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save851';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
p=ROOT/'Tools/Artifacts/Save850/VerifiedA/map837/restore-map850-reads.json';d=json.loads(p.read_text())
music=[r for r in d['reads'] if r['LogicalId']=='BGM040.OGG'];assert len(music)==1 and music[0]['Length']==1256230
create('audio-dependency-A.json',dict(evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),
    observation='850actual-owner metadata probe opens SE012.WAV98858B,SE020.WAV9046B,BGM040.OGG1256230B,SE020.WAV9046B during ordinary action. Music size floorKB1226matches849slowUnityframe;Sound trace records channel11/source39/38codec exchanges and no prepared stream. TOWNBF@708 reads G13EACE;SIINITliteralwrites0/40. ALLMAPBF@98C is literal37. Existing bootstrap already retains literal SE and joins owned loop preparation;restore omitted that join.',
    correction='Derive Map/Town loop IDs from authenticated B7/BF literals and the validated TOWNBFscalar/SIINITliteralwrites;reuse Sys4CanonicalLoopMusicPreparation on the same Sound. Retain only these public-menu roots literalB4bytes through existing Catalog. Prepare before first restored frame/input;do not start channels,change scripts/state,timers/semantics or invent track IDs.',
    limits='Metadata/read attribution and existing owned service reuse,not independent native sound/performance acceptance. Original/registered/protected guards unchanged;no new nativecollection.'))
create('test-intent-A.json',dict(changed='Restored Map/Town reachable loop-music and literalSE cold preparation,source-derived dynamicTownmusic planner. Existing VFS/Sound metadata diagnostics retained only in bounded headless test.',
    invariants='Same VM/source/GameSession/Sound/Streams/catalog;no live channel/start/frame/input/RNG change during prep. FirstMap/rawday/hash/callerreceipt unchanged;ordinaryMap→Town same route with no in-frame VFSreads or codec-worker reconstruction. Town0→1 regression/sourceguards/normalHost allon same frozen headless/Unitybinary. Allcomplete slow samples retained;activeUnity<33mandatory beforeuseradoption.',
    why='849actualUnityfunctionalpass but hardbudgetfailure;850concrete music IO+unprepared stream identifies missing existing service. One corrected wholeaffectedchain,then one Unitybuild and Map/Town tests. No repeated unchanged failing route.'))
for name in ['Ported Game/Assets/Scripts/Sys4CanonicalRestoreClient832.cs','Ported Game/Assets/Scripts/Sys4CanonicalTownTransition673.cs','Tools/Probes/CombatBoundaryProbe/RestoreMap837Tests.cs']:
    q=OUT/'Before'/name;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes((ROOT/name).read_bytes())
for src,dest in [('Build-Save849.py','Build-Save851.py'),('Verify-Save849.py','Verify-Save851.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save849','Save851').replace('BUILT849','BUILT851').replace('frozen849','frozen851')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
ledger=(ROOT/'Tools/Automation/Ledger-Save849.py').read_text().replace('Save849/BudgetA','Save851/BudgetA').replace("milestone='849'","milestone='851'")
ledger=ledger.replace("['838','839','840','841','843','844','845','846','847','848','849']","['850','851']")
ledger=ledger.replace('CodexLoad849MapPlayerA','CodexLoad851MapPlayerA').replace('CodexLoad849TownPlayerA','CodexLoad851TownPlayerA')
with (ROOT/'Tools/Automation/Ledger-Save851.py').open('x',encoding='utf-8') as f:f.write(ledger)
test=(ROOT/'Tools/Automation/Test-TitleRestore849Map.py').read_text().replace('original-save849','original-save851')
with (ROOT/'Tools/Automation/Test-TitleRestore851Map.py').open('x',encoding='utf-8') as f:f.write(test)
data=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert data['document_version']==121;assert not any(r['id']=='A23' for r in data['requirements'])
data['document_version']=122
data['requirements'].append(dict(id='A23',group='audio',state='unfinished',target_level='integration',
    requirement='Prepare source-proven post-load Map/Town music and menu SE on the same owned Sound/catalog/Streams graph before ordinary input. Include the authenticated dynamic Town BF scalar alternatives,retain actual byte/resource identity and native start/fade/loop order,and prove first transition avoids disk reads/codec reconstruction without starting channels during preparation.',
    stages=dict(implementation='851reuse existing canonical loop preparation/catalog retention and source-derived Town music planner underwork.',component='850metadata exposes actual1256230Bmusicread and38codec exchanges;fresh no-IO/adoption/state-unchanged action checks required.',integration='849ordinaryMap→Townfunctionallysettles but124.014ms activeframefails33ms;fresh corrected exactUnity route/Townregression required.',gameplay='Physical persistentMapentry/nativeaudible/performance/corpus acceptance unverified;A11/E03/fullnative gates retained.'),
    evidence=['Tools/Artifacts/Save851/audio-dependency-A.json'],introduced_session=data['session'],revealed_by=['E03','A07','L03'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete849Unityhardbudgetfailure and850same-owner music IO/codec attribution;reuse existing verified canonical services,no speculative native collection.'))
data['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in data['requirements'])
data['critical_path']['first_concrete_failure']='849activeMap→Town frame124ms;850identifies missing owned music coldpreparation;851joins existing service then verifies no actionIO/codecwork and exactUnity33ms.'
data['session_status']='ACTIVE851:143known47DONE96outstanding14blocked;89start+7new-0closed=96. NewA23revealedbyE03/A07/L03;851source-derived owned audio prep underway. No userprofile adopted;wholegraphincomplete.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(data,indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'additional-discovery-failures-A.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(issues=['Guessed Tools/References directory missing;actualOpenMaidEngine root discovered,and ignored reference sources searched with --no-ignore.','Guessed Sys4NativeDirectSoundPcmSound.cs missing;actualclass located in Sys4NativePcmSoundOwners.cs.','Guessed CanonicalLoopMusicPreparationTests.cs missing;actualdiscovered CanonicalLoopMusic571Tests.cs.'],correction='Use rg --files/name or class search before path reads;no data mutation or dependent execution aftererrors.'),f,indent=2)
h['record_failure'](ROOT,dict(test='Save850bounded source discovery',build='workspace-metadata-only',subsystem='workflow',classification='Retained guessed-path errors;actualpaths discovered before implementation',normalized_signature='Save850 reference and source path guesses',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Recorded A23/owned audio dependency;checklist122/96outstanding/7new;prepared fresh851batch.')
