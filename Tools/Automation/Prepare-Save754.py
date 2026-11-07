"""Fixed random-prefix and allocation normal-path dependencies from753A."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save754';OUT.mkdir(exist_ok=False);HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==60
create(OUT/'checklist-before.json',d);d.update(document_version=61,session='20261027-754',session_status='Normal randomprefix/allocator audit inprogress afterverified753bufferpreflight.82inheritedoutstanding;RNG/allocator/alias/preservation/adoption gatesretained.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/f429d0a91c5044bd9507c2f5367b6489/exports/function-00409d50.txt';t=p.read_text(encoding='utf-8');assert 'CALL 0x00558368' in t and 'CALL 0x00556878' in t
targets=['00558368','00556878'];old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new='0x558368L,0x556878L'
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    text=(HERE/name).read_text(encoding='utf-8').replace('749a','754a').replace('749A','754A').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed bank random-prefix generator and allocation wrapper')
    with (HERE/name.replace('749a','754a').replace('749A','754A')).open('x',encoding='utf-8') as f:f.write(text)
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save754a';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save754a.py','owned_job.py','NativeSave754A.java')};create(HERE/'profile_save754a.json',profile)
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))],delta='Fixednames/targets/scope onlyfrom749A;bothdirectcalltargetsfromcompleted753Ainitializer. Allfreshproject/source/input/install/research/resource/ownership/numeric-output/quarantine gatesretained. No original/RNG/allocator execution,arbitrarytarget/table/script or heapmemorydump.20safetychecks beforejob.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save754a.py','NativeSave754A.java','test_save754a.py','profile_save754a.json','owned_job.py')]))
with (HERE/'Save754.md').open('x',encoding='utf-8') as f:f.write('# Fixed bank random-prefix/allocation dependencies754\n\nExactly558368/556878derivefrom753A409D50directcalls. Reviewed749Afixedname/target/scope delta retainsallresource/source/input/install/research/ownership/numeric/quarantine/freshproject gates.20safetychecks beforejob. No original/nativeRNG/allocator execution or semantic/adoption grant. Review:Tools/Artifacts/Save754/native-operation-review-A.json.\n\nNo GameSystemsmetadata edits while live.\n')
p=HERE/'OperatingMode.md';text=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in text
text=text.replace(mark,mark+'\nThe separately reviewed fixed **`native-save754a`** bank-prefix/allocation operation is allowlisted under [Save754](Save754.md). Exactly558368/556878from753Ainitializerdirectcalls;ownreviewedsource/profile/test/launcherretain749Acompletegates;20safetychecks precede freshjob. No arbitrarytarget/table/script/nativeRNG/allocator execution or acceptance grant.\n',1);p.write_text(text,encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'resume-terminal-lookup-failure.json';raw='write_stdin returned Unknown process id40675after asynchronous user continuation. Didnotretry/controlanotherprocess. Fresh Update-ProjectProgress.py --check verified completedreport unchanged;newtoolhandles used. No actualownedprocessfailure inferred.';create(p,dict(raw=raw))
h['record_failure'](ROOT,dict(test='Save754 resume terminal lookup',build=None,subsystem='workflow/tool handle',classification='Retained invalidated terminal handle',normalized_signature='Unknown prior terminal session after user continuation',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Prepared754A twofixeddependencies;v61baseline;no execution;invalidatedterminalhandle retained.')
