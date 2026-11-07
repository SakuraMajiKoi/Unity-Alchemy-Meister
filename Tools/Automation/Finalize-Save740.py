"""Verify and seal the bounded740 integration; never run a build or game."""
from pathlib import Path
import hashlib,json,shutil,sys,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save740'
BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad740A'
PLAYER=ROOT/'Tools/Artifacts/Frontend576/CodexLoad740PlayerA'
NATIVE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/3597d4dc74634d4a902d6637eacf294b'
SAFETY=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/1ce968a59c7c46bca03a83a6cd5a2de1'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def verify():
    head=read(OUT/'HeadlessA/execution.json');build=read(BUILD/'execution.json');player=read(PLAYER/'execution.json')
    assert head['status']=='PASS_SCOPED' and build['status']=='PASS' and not build['violations']
    assert player['status']=='PASS_COHERENT_CALLER_PRIVATE_PREFIX' and player['ownedProcessRetired'] and not player['frames'] and not player['changedPins']
    assert read(PLAYER/'intent.json')['buildIdentity']['assemblySha256']==build['assemblySha256']
    assert sha(OUT/'HeadlessA/Build/CombatBoundaryProbe.dll')==head['assemblySha256']
    assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    for folder in (OUT/'HeadlessA',BUILD):assert all(sha(ROOT/p['path'])==p['sha256'] for p in read(folder/'intent.json')['sources'])
    assert read(NATIVE/'result.json')['status']=='PASS' and read(SAFETY/'result.json')['status']=='PASS'
    log=(PLAYER/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    prefixes=('CANONICAL_TITLE_LOAD739_CALLER_COHERENT ','CANONICAL_TITLE_LOAD740_PREPARED_SOUND_COHERENT ','CANONICAL_TITLE_LOAD738_SOUND ','CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ','CANONICAL_TITLE_LOAD737_PRIVATE ')
    markers=[next(line for line in log.splitlines() if line.startswith(prefix)) for prefix in prefixes]
    assert log.index(markers[1])<log.index(markers[2]) and 'beforePrivateDevices=True' in markers[1]
    assert 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' in markers[-1]
    return head,build,player,markers
def prepare():
    _,_,_,markers=verify()
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
    p=PLAYER/'Player.log';raw='Expected development SAVE1A1@2D28 guard after prepared Sound coherence/private12instruction B7 refusal; no load/adoption.'
    h['record_failure'](ROOT,dict(test='Save740 expected native load guard',build='740UnityA',subsystem='load',classification='Expected unresolved native boundary',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
    h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==32
    d.update(document_version=33,session_status='740actual prepared-profile admission before private devices verified;602native image-helper instructions reviewed. NEW A20narrow integration DONE;NEW X10transitive virtual/import/teardown closure unfinished. B7/full load/adoption/gameplay/performance gates remain open.')
    for row in d['requirements']:
        if row['id'] in ('A16','X04','R02'):
            row['evidence'].append('Doc/NativeLoadEffects740.md')
            row['stages']['implementation']+=';740602image-helper instructions reviewed:private helper initialization/error-buffer address narrowed;435E90surface virtual ABI/import/403680cleanup effects remain explicit X10 dependency'
        if row['id']=='A19':
            row['evidence'].append('Doc/NativeLoadEffects740.md')
            row['stages']['integration']+=';740retained original startup coherence pass;A20separately verifies actual privately parsed input before private device setup'
    d['requirements'].append(dict(id='A20',group='audio',state='done',requirement='The development Title-load diagnostic must compare its actual prepared immutable Sound input against the current caller before private device setup;an earlier startup-input check alone cannot admit a different parsed profile.',target_level='integration',stages=dict(implementation='RequirePrepared740 checks fresh private preparation and its SoundInput before private device creation;no gains applied by admission',component='81prepared-profile checks including both originals and7different parsed input profiles each,plus4449retained checks',integration='Fresh740UnityAoriginal Titlecaller→slot5confirmation/prelude→actual prepared-input coherence marker before private Sound→12callback instructions/B7refusal;owners retired and observed caller unchanged',gameplay='Not accepted;no native preservation/full configuration merge/full load/adoption claim'),evidence=['Doc/NativeLoadEffects740.md'],introduced_session='20261026-740',revealed_by=['A19','A16','L04'],blocking_dependencies=[]))
    d['requirements'].append(dict(id='X10',group='graphics',state='unfinished',requirement='Close native image-load virtual/import/teardown effects for the admitted load path:435E90surface calls435F2B/43679F,private helper403680destruction,574210header-read import and corresponding renderer/allocation/destructor aliases;separate successful resource restoration from error callbacks before asserting caller audio/clock noninterference.',target_level='integration',stages=dict(implementation='740fixed602instruction collection and pinned numeric review;403650private initialization and403950error-buffer address narrowed',component='20operation safetychecks and repeated decompiler identity;not native semantic or side-effect acceptance',integration='Unverified transitive native effects/ABI/alias closure;not established by managed740profile gate',gameplay='Not accepted'),evidence=['Doc/NativeLoadEffects740.md'],introduced_session='20261026-740',revealed_by=['A16','X04','R02'],blocking_dependencies=[]))
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    create(OUT/'actual-prepared-sound-A.json',dict(markers=markers,privateMilliseconds=float(markers[3].split('ms=')[1].split(' ')[0]),scope='Private preparation/setup/prefix/retirement only;not full load or complete rendered-frame timing.'))
    print('Prepared v33:113known/34scopedDONE/79outstanding/15blocked;78+2new-1closed=79. Render/check before seal.')
def seal():
    head,build,_,markers=verify();d=read(ROOT/'Doc/SaveLoadChecklist.json')
    assert d['document_version']==33 and len(d['requirements'])==113 and sum(x['state']=='done' for x in d['requirements'])==34
    assert {r['id'] for r in read(OUT/'checklist-before.json')['requirements']} <= {r['id'] for r in d['requirements']}
    inputs=read(ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in inputs)
    dat=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/listing734/listing734.json')['pins'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in dat)
    sth=read(ROOT/'Tools/Artifacts/Save736/HeadlessD/thumbnail735/thumbnail735.json')['facts']
    for x in sth:
        p=ROOT/x['path']
        with p.open('rb',buffering=0) as f:assert hashlib.sha256(f.read(54)).hexdigest()==x['headerSha256']
        assert p.stat().st_size==x['length']
    create(OUT/'fixture-post-player-A.json',dict(status='PASS',datHashes=len(dat),sthHeadersAndLengths=len(sth),iniAndSlotPinsStable=True,scope='DAT hashes and54byteSTHheaders/lengths only;noSTHpixels.'))
    for name,names in [('ChecklistA',('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl')),('ReviewA',('NativeLoadEffects740.md',))]:
        folder=OUT/name;folder.mkdir()
        for n in names:shutil.copyfile(ROOT/'Doc'/n,folder/n)
    failures={k:v for k,v in read(ROOT/'Doc/WorkflowFailures.json')['entries'].items() if v['test'].startswith('Save740')}
    create(OUT/'ReviewA/failures740.json',failures)
    budgets=[x for x in read(ROOT/'Doc/FrameBudgetLedger.json')['entries'] if x['title'].startswith('Save740')];assert budgets
    create(OUT/'ReviewA/frame-ledger-entries.json',budgets)
    checks={k:read(OUT/'HeadlessA'/folder/file)['checks'] for k,folder,file in [('prepared740','prepared740','prepared-sound740.json'),('caller739','caller739','caller-sound739.json'),('sound738','sound738','sound-owner738.json'),('boundary737','boundary737','boundary737.json'),('preparation733','preparation733','load-preparation733.json'),('preferences726','sound726','result.json'),('startup725','sound726/physical-original-preferences','result.json')]};checks['guards']=13;assert sum(checks.values())==4530
    summary='740A4530focusedchecks and fresh740UnityAactual prepared-input admission before private devices/privateprefix12/B7guardPASS. Four native imagehelpers602instructions reviewed;20safetychecks/all4ownedprocessesretired. NEW A20narrowgateDONE;NEW X10transitiveimageeffectsunfinished.'
    limits='Native preservation/clock/import/virtual/teardown/callback/SEbuffer/configuration closure,B7/AE/fullcallback/outcome/adoption/gameplay/writes/2s/frameacceptance remainopen. Fullchecklistv33:113known/34scopedDONE/79outstanding/15blocked;78+2new-1closed=79;allprior111IDs/stagesretained,graphcompletenessunestablished. User709Cunchanged.'
    refs=[OUT/'checklist-before.json',OUT/'native-operation-review-A.json',OUT/'native-review-A.json',OUT/'HeadlessA/execution.json',OUT/'HeadlessA/intent.json',OUT/'actual-prepared-sound-A.json',OUT/'fixture-post-player-A.json',OUT/'CodexLoad740PlayerA-slow-frames.json',BUILD/'execution.json',BUILD/'preflight.json',PLAYER/'execution.json',PLAYER/'intent.json',PLAYER/'Player.log',PLAYER/'frame-journal.tsv',NATIVE/'result.json',NATIVE/'manifest.json',SAFETY/'result.json',ROOT/'Tools/Artifacts/Save739/component-result-B.json',ROOT/'Tools/Artifacts/Save738/fixture-input-pins-A.json',ROOT/'Tools/Automation/Prepare-Save740-before-syntax-fix.py']
    refs+=sorted((NATIVE/'exports').iterdir())+sorted((OUT/'ChecklistA').iterdir())+sorted((OUT/'ReviewA').iterdir())+sorted(OUT.glob('*-failure.json'))
    for folder in ('prepared740','caller739','sound738','boundary737','preparation733','sound726','sound726/physical-original-preferences','guard'):refs+=sorted((OUT/'HeadlessA'/folder).glob('*.json'))
    assert all(p.is_file() for p in refs)
    manifest=OUT/'component-result-A.json'
    create(manifest,dict(status='PASS_SCOPED_PREPARED_SOUND_ADMISSION',scope=summary,limitations=limits,checks=checks,nativeInstructions=602,nativeSafetyChecks=20,headlessAssemblySha256=head['assemblySha256'],unityAssemblySha256=build['assemblySha256'],verification=dict(implementation='actual prepared Sound-input gate before private devices',component='4530focusedchecks',integration='actual740UnityATitlecaller/private preparation/devices/prefix/retirement',gameplay='not accepted'),metrics=dict(known=113,scopedDone=34,outstandingStart=78,outstandingEnd=79,new=2,closed=1,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]))
    p=ROOT/'Doc/ProjectProgress.metadata.json';meta=read(p);relative=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    meta['boundaries'].append(dict(id='Save740 actual prepared Sound-input admission',manifest=relative,sha256=identity,scope=summary,stages=dict(native='602imagehelperinstructions partial review;X10unclosed',oracle='Actual original profiles plus changed privately parsed input refusals;not nativegameplayoracle',managed=summary,unity='Fresh740Aexactbinary hiddenmutedguardedroute,noframeexports',production='Development diagnostic only;user709C/shipping unchanged',acceptance=limits),blockers=limits))
    meta['test_evidence'].append(dict(path=relative,sha256=identity,category='Save740 actual prepared Sound-input admission',scope=summary+' '+limits));p.write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='SEALED_SCOPED',manifest=relative,sha256=identity,failures=len(failures))))
if sys.argv[1:]==['prepare']:prepare()
elif sys.argv[1:]==['seal']:seal()
else:raise ValueError('Use prepare or seal;render/check checklist between.')
