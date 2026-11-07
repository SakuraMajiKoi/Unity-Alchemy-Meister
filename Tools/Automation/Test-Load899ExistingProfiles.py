"""Sequential exact899Unity regression profiles after guarded story acceptance."""
from pathlib import Path
import hashlib,json,runpy,subprocess,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save899/UnityRegressionsA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
story=ROOT/'Tools/Artifacts/Frontend576/CodexLoad899StoryPlayerA/execution.json'
assert read(story)['status']=='PASS_ACTUAL_GUARDED_STORY_REPLACEMENT_AND_UNITY_GAMEPLAY'
OUT.mkdir(exist_ok=False);stages=[]
try:
    for mode,arg in [('workshop','workshop'),('field','field_pixels'),('map','map'),('town','town')]:
        name='CodexLoad899'+mode.title()+'PlayerA';cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(ROOT/'Tools/Automation/Test-TitleRestore873.py'),'CodexLoad899A',name,arg]
        began=time.monotonic();p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=640)
        (OUT/(mode+'.stdout.log')).write_bytes(p.stdout);(OUT/(mode+'.stderr.log')).write_bytes(p.stderr)
        stages.append(dict(mode=mode,command=cmd,exit=p.returncode,seconds=time.monotonic()-began))
        if p.returncode:raise RuntimeError(mode+' failed:\n'+p.stdout.decode(errors='replace')+'\n'+p.stderr.decode(errors='replace'))
        result=read(ROOT/'Tools/Artifacts/Frontend576'/name/'execution.json');assert result['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' and result['ownedProcessRetired'] and not result['changedPins']
        print('PASS899exactUnity '+mode+' restored input/outcome/allownerretirement',flush=True)
    with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_SAME_BINARY_FOUR_EXISTING_PROFILE_REGRESSIONS',stages=stages,story=dict(path=story.relative_to(ROOT).as_posix(),sha256=sha(story)),scope='Exact899Unitybuild;story plusWorkshop/Fieldminimapintermediatepixels/MapTown/Towndayinput. No native/allcorpus/persistence/writers/2s/C3 acceptance;normaluserstory still needs physicalentry.'),f,indent=2)
except BaseException:
    raw=traceback.format_exc();p=OUT/'failure.json'
    with p.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',raw=raw,stages=stages),f,indent=2)
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='899samebinary existingprofiles batch',build='CodexLoad899A',subsystem='native-save-load',classification='Retained exactUnity regression failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
