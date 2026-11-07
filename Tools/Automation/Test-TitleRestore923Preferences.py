"""Exact built guarded player:actual Title→verified replacement→normal Unity Update action→retirement."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];build,name,mode=sys.argv[1:]
pixels=mode=='field_pixels'
if pixels:mode='field'
assert mode=='workshop'
assert all(re.fullmatch('[A-Za-z0-9_-]+',x) for x in (build,name))
OUT=ROOT/'Tools/Artifacts/Frontend576'/name;OUT.mkdir(exist_ok=False);BUILD=ROOT/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
template=read(ROOT/'Tools/Artifacts/Frontend576/CodexTitle688PlayerTitleC/intent.json');cmd=list(template['command']);cmd[0]=str(BUILD/'Build/KamidoriPort.exe')
assert '--canonical-title-development' in cmd and '--canonical-title-extra688-test' not in cmd
cmd+=['--canonical-title-restore790-test','--canonical-shared-startup767-test','--canonical-title-restore836-startup-test']
if mode=='map':cmd+=['--canonical-original-map837']
if mode=='field':cmd+=['--canonical-original-field855']
if mode=='workshop':cmd+=['--canonical-original-workshop873']
if mode=='workshop':cmd+=['--canonical-restore-preferences922','--registered-scene-safety']
if pixels:cmd+=['--canonical-minimap863-pixel-test']
assert '--canonical-user-room-presentation700' not in cmd
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=read(BUILD/'intent.json');sources=pins['sources'];protected=pins['protected']
protected=protected+[dict(path=path,sha256=sha(ROOT/path)) for path in ('Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI','Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE32.DAT')]
assert all(sha(ROOT / x['path'])==x['sha256'] for x in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
create('intent.json',dict(command=cmd,buildIdentity=identity,sources=sources,protected=protected,timeoutSeconds=600,
    scope='Actual guarded manual Title/originalField01,Map02 or Town05/raw mode-day receipt before replacement/retirement/normalUnity input. Map navigates through authored region/selector into Town without changing day; Town advances one day. Not native/wholecorpus/persistence/writer/2s/C3 acceptance.',
    capturePolicy='Only safe title688.png, guarded first Map/Field restore837-first-map.rgba or restore855-first-field.rgba and settled safe Field/Town restore834.rgba. No protected scene/CG/voice/desktop capture or focus/global input.'))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;start=time.monotonic();status='FAIL_TIMEOUT';cleanup=None;outcome=None;rawFailure=None;stageSeenAt=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr)
        create('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-start<600:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            stages=re.findall(r'CANONICAL_MANUAL836_STAGE source=(\S+) opcode=([0-9A-F]+) byte=(\d+) initializing=(True|False) handedOff=(True|False) publications=(\d+) legacy=(True|False) guarded=True',log)
            if stages and stageSeenAt is None:stageSeenAt=time.monotonic()
            if 'CANONICAL_RESTORE834_COMPLETE newOwnerRetired=True soundRetired=True timingRetired=True guarded=True shippingLoad=False' in log:
                assert re.search(r'CANONICAL_RESTORE834_VERIFIED savedMode='+('6' if mode=='workshop' else '4' if mode=='field' else '2' if mode=='map' else '3')+r' savedDay=\d+ receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False',log)
                assert 'CANONICAL_RESTORE834_COMMITTED oldOwnerRetired=True firstFrameReady=True guarded=True shippingLoad=False' in log
                match=re.search(r'CANONICAL_RESTORE834_OUTCOME before=(-?\d+) after=(-?\d+) updates=(\d+) complete=(\d+) ordinal=(\d+) publications=(\d+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) sha256=([0-9a-f]{64}) milliseconds=([0-9.]+) ordinaryUnityUpdate=True guarded=True shippingLoad=False',log)
                assert match is not None
                outcome=dict(zip(('before','after','updates','complete','ordinal','publications','source','opcode','byte','sha256','milliseconds'),match.groups()))
                assert int(outcome['before'])>=0 and int(outcome['after'])==int(outcome['before'])+(0 if mode in ('map','field','workshop') else 1) and int(outcome['updates'])>1 and int(outcome['ordinal'])>0 and int(outcome['publications'])>1
                assert outcome['source']==('FIELD.BIN' if mode=='field' else 'TOWN.BIN') and outcome['opcode']=='C8' and int(outcome['byte'])==(0x5284 if mode=='field' else 0xBAC)
                raw=OUT/'Reference/restore834.rgba';assert raw.is_file() and raw.stat().st_size==1024*576*4 and sha(raw)==outcome['sha256']
                assert 'Exception:' not in log and 'Exception ' not in log
                assert 'CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True' in log
                assert 'CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False' in log
                assert 'CANONICAL_RESTORE835_REJECT rejected=True oldOwnerUnchanged=True candidateOnlyIntervention=True guarded=True shippingLoad=False' in log
                assert 'CANONICAL_RESTORE835_DUPLICATE rejected=True activeOwnerUnchanged=True guarded=True shippingLoad=False' in log
                if mode=='field':
                    assert outcome['before']==outcome['after']=='1'
                    assert 'CANONICAL_RESTORE855_FIELD_ACTION savedMode=4 minimapToggleRestored=True daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False' in log
                    first=re.search(r'CANONICAL_RESTORE855_FIRST_FIELD savedMode=4 day=1 sha256=([0-9a-f]{64}) guarded=True beforeReplacement=True',log);assert first
                    firstPath=OUT/'Reference/restore855-first-field.rgba';assert firstPath.stat().st_size==1024*576*4 and sha(firstPath)==first[1]
                    outcome['firstFieldSha256']=first[1]
                    outcome['pixelDiagnostic']=pixels
                    if pixels:
                        for stage,hidden,count in [('before','False','5'),('phase0','True','0'),('phase1','False','5')]:
                            line=next(x for x in log.splitlines() if x.startswith('CANONICAL_MINIMAP863 stage='+stage+' '))
                            assert 'hidden='+hidden+' ' in line and 'activeRecords='+count+' ' in line
                            assert 'backdropPresent=True savedBackdropPresent=True ' in line and 'canvasDefined=True canvasAllWhite=True ' in line
                            assert 'uniformBackdrop='+('True' if stage=='phase0' else 'False')+' canCheckUniformBackdrop=True ' in line
                            digest=re.search(r' sha256=([0-9a-f]{64}) ',line)[1]
                            raw=OUT/('Reference/minimap863-'+stage+'.rgba');assert raw.stat().st_size==1024*576*4 and sha(raw)==digest
                        outcome['intermediatePixelsVerified']=True
                    else:
                        assert 'CANONICAL_MINIMAP868_STATE phase=0 activeRecords=0 diagnosticReadbacks=False guarded=True' in log
                        assert 'CANONICAL_MINIMAP868_STATE phase=1 activeRecords=5 diagnosticReadbacks=False guarded=True' in log
                        assert 'CANONICAL_MINIMAP863 stage=' not in log

                if mode=='workshop':
                    change=re.search(r'CANONICAL_PREFERENCES922_CHANGED key=sound_Volume0 before=(-?\d+) changed=(-?\d+) nativeSetter=True sameLiveSound=True diskWrite=False guarded=True',log);assert change and change[1]!=change[2]
                    restored=re.search(r'CANONICAL_PREFERENCES922_RESTORED expected=(-?\d+) physical=(-?\d+) queryKnown=True query=(-?\d+) beforeReplacement=True diskWrite=False guarded=True',log);assert restored and restored[1]==restored[2]==restored[3]==change[2]
                    result=(OUT/'Reference/restore922-preference-result.txt').read_text(encoding='utf-8');assert 'beforeReplacement=True' in result and 'diskWrite=False' in result
                    outcome['preferenceBefore']=int(change[1]);outcome['preferenceChanged']=int(change[2]);outcome['restoredMaster']=int(restored[2]);outcome['restoredQuery']=int(restored[3]);outcome['preferenceVerifiedBeforeReplacement']=True
                    assert outcome['before']==outcome['after']=='0'
                    assert 'CANONICAL_TITLE_LOAD873_PAGE page=3 row=2 slot=32 guarded=True' in log
                    assert 'CANONICAL_RESTORE873_WORKSHOP_ACTION savedMode=6 afterMode=3 daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False' in log
                    first=re.search(r'CANONICAL_RESTORE873_FIRST_WORKSHOP savedMode=6 day=0 sha256=([0-9a-f]{64}) guarded=True beforeReplacement=True',log);assert first
                    raw=OUT/'Reference/restore873-first-workshop.rgba';assert raw.stat().st_size==1024*576*4 and sha(raw)==first[1]
                    outcome['firstWorkshopSha256']=first[1]
                if mode=='map':
                    assert 'CANONICAL_RESTORE837_MAP_ACTION beforeMode=2 afterMode=3 daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False' in log
                    first=re.search(r'CANONICAL_RESTORE837_FIRST_MAP savedMode=2 day=(\d+) sha256=([0-9a-f]{64}) guarded=True beforeReplacement=True',log);assert first
                    firstPath=OUT/'Reference/restore837-first-map.rgba';assert firstPath.stat().st_size==1024*576*4 and sha(firstPath)==first[2]
                    outcome['firstMapSha256']=first[2]
                    services=re.search(r'CANONICAL_RESTORE841_SERVICES coldFontExtensions=(\d+) lateFontExtensions=0 freshAllocations=(\d+) sameOwners=True guarded=True',log);assert services and int(services[1])>0 and int(services[2])>0
                    outcome['coldFontExtensions']=int(services[1]);outcome['lateFontExtensions']=0;outcome['freshAllocations']=int(services[2])
                    policy=re.search(r'CANONICAL_RESTORE849_SAVE_POLICY refusals=(\d+) beforeIoGuardBound=True shippingSave=False guarded=True',log);assert policy
                    outcome['conditionalSaveRefusals']=int(policy[1]);outcome['beforeIoSaveGuardBound']=True
                status='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY';break
            if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
            if process.poll() is not None:status='FAIL_EXIT';break
            time.sleep(.25)
except BaseException:rawFailure=traceback.format_exc();status='FAIL_VERIFIER'
finally:
    if process is not None and process.poll() is None:
        try:
            p=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20)
            (OUT/'owned-cleanup.log').write_bytes(p.stdout+p.stderr);process.wait(timeout=20)
        except BaseException as e:cleanup=repr(e);status='FAIL_CLEANUP'
    changed=[x['path'] for x in sources+protected if not (ROOT / x['path']).is_file() or sha(ROOT / x['path'])!=x['sha256']]
    if changed:status='FAIL_PIN_CHANGED'
    frames=[x.name for x in (OUT/'Reference').glob('*.png')]
    if any(x!='title688.png' for x in frames):status='FAIL_CAPTURE_POLICY'
    create('execution.json',dict(status=status,seconds=time.monotonic()-start,outcome=outcome,cleanupError=cleanup,rawFailure=rawFailure,
        ownedProcessRetired=process is None or process.poll() is not None,changedPins=changed,frames=frames,
        scope='Current native master preference changed at actual Title and checked in candidate physical/C5 owners before replacement; originalWorkshop32 City/day0. Selected pinned original Map02 or Town05 actualTitle→verified Field/Map/Town candidate before replacement→oldowner retired→same restoredGameSession normalUnityUpdate/input/day0→1/settledframe→newgraphSoundTimingretirement. No native/fulloutcome/allprofiles/physicalinput/fullrollback/persistence/2s/33ms acceptance.'))
    print(json.dumps(dict(status=status,outcome=outcome,artifacts=OUT.relative_to(ROOT).as_posix())))
if status not in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','REPRODUCED_835_MANUAL_STARTUP_STALL'):
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'execution.json'
    raw=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else status
    h['record_failure'](ROOT,dict(test='Actual original-save873 '+mode,build=build,subsystem='native-save-load',classification='Retained actualTitle/replacement/Unitygameplay failure',normalized_signature=status,raw_signature=raw+'\n'+(rawFailure or ''),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
sys.exit(0 if status in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','REPRODUCED_835_MANUAL_STARTUP_STALL') else 1)
