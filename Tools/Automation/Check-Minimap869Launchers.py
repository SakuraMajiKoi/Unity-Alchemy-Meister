"""Exercise real CMD wrappers in check-only mode; never start a user player."""
from pathlib import Path
import hashlib,json,runpy,subprocess,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save869'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
records=[]
try:
    for profile,wrapper in [('field','Play Original Saves Field Mode Development.cmd'),('map','Play Original Saves Map Mode Development.cmd'),('town','Play Original Saves Development.cmd')]:
        # Same PowerShell invocation already proved directly; avoid CMD /c quoting.
        shell=Path('C:/Program Files/PowerShell/7/pwsh.exe');assert shell.is_file()
        command="& '.\\"+wrapper.replace("'","''")+"' --check-only"
        cmd=[str(shell),'-NoProfile','-NonInteractive','-Command',command]
        p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=30,creationflags=subprocess.CREATE_NO_WINDOW)
        (OUT/('launcher-'+profile+'-C.stdout.log')).write_bytes(p.stdout)
        (OUT/('launcher-'+profile+'-C.stderr.log')).write_bytes(p.stderr)
        raw=p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace')
        assert p.returncode==0 and 'PASS869 '+profile+' ' in raw and 'no player launched' in raw,raw
        records.append(dict(profile=profile,wrapper=wrapper,sha256=sha(ROOT/wrapper),exit=p.returncode,command=cmd))
    with (OUT/'user-launcher-check-A.json').open('x',encoding='utf-8') as f:
        json.dump(dict(status='PASS_THREE_PERSISTENT_COMMANDS_CHECK_ONLY',checks=records,scope='Actual rootCMDwrappers/exact same869binary/all proofs and fixture pins/persistent args;no user player launched,protected output read or physical input claim.'),f,indent=2)
    print('PASS869 all three actual CMD wrappers check-only;no user player launched.')
except BaseException:
    raw=traceback.format_exc();p=OUT/'user-launcher-check-failure-C.json'
    with p.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',raw=raw,completed=records),f,indent=2)
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
    h['record_failure'](ROOT,dict(test='869persistent launcher check-only',build='CodexLoad869A',subsystem='workflow',classification='Retained launcher verification failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
    h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw);raise SystemExit(1)
