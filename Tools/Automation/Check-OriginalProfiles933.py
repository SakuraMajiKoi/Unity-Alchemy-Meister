"""Run each actual CMD with --check-only; never start a user player."""
from pathlib import Path
import hashlib,json,runpy,subprocess,traceback
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save933/CheckOnlyA';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
stages=[]
try:
    names=['Play Original Saves Workshop Mode Reload Development 933.cmd','Play Original Saves Visual Novel Mode Development 931.cmd','Play Original Saves Workshop Mode Development 923.cmd','Play Original Saves Workshop Mode Development 920.cmd','Play Original Saves Visual Novel Mode Development.cmd','Play Original Saves Workshop Mode Development.cmd','Play Original Saves Field Mode Development.cmd','Play Original Saves Map Mode Development.cmd','Play Original Saves Development.cmd']
    for i,name in enumerate(names):
        # Fixed workspace basenames only, not user input or interpolated paths.
        assert not any(c in name for c in '&|<>^!%"')
        command='C:\\Windows\\System32\\cmd.exe /d /s /c ""'+name+'" --check-only"'
        p=subprocess.run(command,cwd=ROOT,capture_output=True,timeout=40,creationflags=subprocess.CREATE_NO_WINDOW)
        (OUT/(str(i)+'.stdout.log')).write_bytes(p.stdout);(OUT/(str(i)+'.stderr.log')).write_bytes(p.stderr)
        stages.append(dict(launcher=name,sha256=sha(ROOT/name),command=command,exit=p.returncode,stdout=p.stdout.decode(errors='replace'),stderr=p.stderr.decode(errors='replace')))
        assert p.returncode==0 and b'no player launched' in p.stdout,(name,p.returncode,p.stdout,p.stderr)
    result=dict(status='PASS_NINE_ACTUAL_COMMAND_CHECK_ONLY',stages=stages,userPlayerLaunched=False,scope='New933repeat,931story,923Workshop,920Workshop,899story andfour875 launchers;actual CMD quoting,helperpins/fixtures/exactbinaries/manualarguments verified. No unguarded player/output inspection or normalstory physical acceptance.')
except BaseException:
    raw=traceback.format_exc();result=dict(status='FAIL',raw=raw,stages=stages,userPlayerLaunched=False)
    with (OUT/'failure.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json');path=OUT/'failure.json'
    h['record_failure'](ROOT,dict(test='933actualCMD check-only',build='933repeat plus eightunchangedpriorprofiles',subsystem='workflow',classification='Retained launcher verification failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=path.relative_to(ROOT).as_posix(),sha256=sha(path))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
    print(raw);raise SystemExit(1)
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
print('PASS all9actualCMD check-only;933repeat,931story,923Workshop,920Workshop,899story,four875;no user player launched.')
